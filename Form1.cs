using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace RobocopyDesktop;

public partial class Form1 : Form
{
    private static readonly Regex PercentRegex = new(@"(?<!\d)(100|\d{1,2})(?:\.\d+)?\s*%", RegexOptions.Compiled);

    private readonly int _logicalProcessorCount = Environment.ProcessorCount;
    private readonly ConcurrentQueue<string> _pendingLogLines = new();
    private readonly System.Windows.Forms.Timer _logFlushTimer;
    private CancellationTokenSource? _copyCts;
    private Process? _currentProcess;
    private bool _isCopying;
    private long _lastStatusUpdateTick;

    public Form1()
    {
        InitializeComponent();
        _logFlushTimer = new System.Windows.Forms.Timer
        {
            Interval = 250
        };
        _logFlushTimer.Tick += LogFlushTimer_Tick;
        _logFlushTimer.Start();

        ConfigureThreadSelector();
    }

    private void ConfigureThreadSelector()
    {
        var maxThreads = Math.Min(128, Math.Max(1, _logicalProcessorCount - 1));
        threadCountUpDown.Minimum = 1;
        threadCountUpDown.Maximum = maxThreads;
        threadCountUpDown.Value = Math.Min(8, maxThreads);
        threadHintLabel.Text = $"系统逻辑处理器: {_logicalProcessorCount}，可选 1-{maxThreads}";
    }

    private void BrowseSourceButton_Click(object? sender, EventArgs e)
    {
        using var dialog = CreateFolderDialog("选择源文件夹", sourceTextBox.Text);
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            sourceTextBox.Text = dialog.SelectedPath;
        }
    }

    private void BrowseDestinationButton_Click(object? sender, EventArgs e)
    {
        using var dialog = CreateFolderDialog("选择目标文件夹", destinationTextBox.Text);
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            destinationTextBox.Text = dialog.SelectedPath;
        }
    }

    private static FolderBrowserDialog CreateFolderDialog(string description, string initialPath)
    {
        var dialog = new FolderBrowserDialog
        {
            Description = description,
            UseDescriptionForTitle = true,
            ShowNewFolderButton = true
        };

        if (!string.IsNullOrWhiteSpace(initialPath) && Directory.Exists(initialPath))
        {
            dialog.SelectedPath = initialPath;
        }

        return dialog;
    }

    private async void StartButton_Click(object? sender, EventArgs e)
    {
        if (_isCopying)
        {
            return;
        }

        if (!TryGetValidatedPaths(out var sourcePath, out var destinationPath))
        {
            return;
        }

        var threadCount = (int)threadCountUpDown.Value;
        _copyCts = new CancellationTokenSource();
        var token = _copyCts.Token;

        SetCopyUiState(isCopying: true);
        ResetProgress();
        AppendLog($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 开始准备复制任务");

        try
        {
            Directory.CreateDirectory(destinationPath);
            statusLabel.Text = "正在扫描源文件夹...";
            var plan = await Task.Run(() => BuildCopyPlan(sourcePath, token), token);

            AppendLog($"扫描完成：{plan.Items.Count:N0} 个文件，{FormatBytes(plan.TotalBytes)}");
            var monitorTask = Task.Run(() => MonitorProgressAsync(plan, destinationPath, token), token);
            var exitCode = await RunRobocopyAsync(sourcePath, destinationPath, threadCount, token);

            _copyCts.Cancel();
            await IgnoreCancellationAsync(monitorTask);
            await Task.Run(() => UpdateProgressFromDestination(plan, destinationPath, forceComplete: exitCode <= 7));

            if (exitCode <= 7)
            {
                progressBar.Value = 100;
                progressLabel.Text = $"完成：{plan.Items.Count:N0} 个文件，{FormatBytes(plan.TotalBytes)}";
                statusLabel.Text = $"Robocopy 已完成，退出码 {exitCode}。";
                AppendLog($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 复制完成，Robocopy 退出码 {exitCode}");
            }
            else
            {
                statusLabel.Text = $"Robocopy 失败，退出码 {exitCode}。详情见下方日志。";
                AppendLog($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Robocopy 失败，退出码 {exitCode}");
            }
        }
        catch (OperationCanceledException)
        {
            statusLabel.Text = "复制已取消。";
            AppendLog($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 复制已取消");
        }
        catch (Exception ex)
        {
            statusLabel.Text = "复制失败。详情见下方日志。";
            AppendLog($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 错误：{ex.Message}");
            MessageBox.Show(this, ex.Message, "复制失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _currentProcess?.Dispose();
            _currentProcess = null;
            _copyCts?.Dispose();
            _copyCts = null;
            SetCopyUiState(isCopying: false);
        }
    }

    private bool TryGetValidatedPaths(out string sourcePath, out string destinationPath)
    {
        sourcePath = sourceTextBox.Text.Trim();
        destinationPath = destinationTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(sourcePath) || !Directory.Exists(sourcePath))
        {
            MessageBox.Show(this, "请选择有效的源文件夹。", "路径无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (string.IsNullOrWhiteSpace(destinationPath))
        {
            MessageBox.Show(this, "请选择或输入目标文件夹。", "路径无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        sourcePath = Path.GetFullPath(sourcePath);
        destinationPath = Path.GetFullPath(destinationPath);

        if (PathsEqual(sourcePath, destinationPath))
        {
            MessageBox.Show(this, "源文件夹和目标文件夹不能相同。", "路径无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (IsSubPathOf(destinationPath, sourcePath))
        {
            MessageBox.Show(this, "目标文件夹不能位于源文件夹内部，否则复制会递归包含自身。", "路径无效", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private CopyPlan BuildCopyPlan(string sourcePath, CancellationToken token)
    {
        var items = new List<CopyItem>();
        long totalBytes = 0;
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true,
            AttributesToSkip = 0,
            ReturnSpecialDirectories = false
        };

        foreach (var filePath in Directory.EnumerateFiles(sourcePath, "*", options))
        {
            token.ThrowIfCancellationRequested();

            try
            {
                var info = new FileInfo(filePath);
                if (!info.Exists)
                {
                    continue;
                }

                var relativePath = Path.GetRelativePath(sourcePath, filePath);
                items.Add(new CopyItem(relativePath, info.Length));
                totalBytes += info.Length;

                if (items.Count % 500 == 0)
                {
                    var count = items.Count;
                    var bytes = totalBytes;
                    QueueStatusText($"正在扫描源文件夹... {count:N0} 个文件，{FormatBytes(bytes)}");
                }
            }
            catch (IOException ex)
            {
                AppendLog($"扫描跳过：{filePath} ({ex.Message})");
            }
            catch (UnauthorizedAccessException ex)
            {
                AppendLog($"扫描跳过：{filePath} ({ex.Message})");
            }
        }

        return new CopyPlan(items, totalBytes);
    }

    private async Task<int> RunRobocopyAsync(string sourcePath, string destinationPath, int threadCount, CancellationToken token)
    {
        var arguments = BuildRobocopyArguments(sourcePath, destinationPath, threadCount);
        AppendLog("执行命令：robocopy " + string.Join(" ", arguments.Select(QuoteArgument)));

        using var process = new Process();
        process.StartInfo.FileName = "robocopy";
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.CreateNoWindow = true;
        process.StartInfo.RedirectStandardOutput = true;
        process.StartInfo.RedirectStandardError = true;
        var robocopyOutputEncoding = GetRobocopyOutputEncoding();
        process.StartInfo.StandardOutputEncoding = robocopyOutputEncoding;
        process.StartInfo.StandardErrorEncoding = robocopyOutputEncoding;

        foreach (var argument in arguments)
        {
            process.StartInfo.ArgumentList.Add(argument);
        }

        process.Start();
        _currentProcess = process;

        var outputTask = ReadProcessOutputAsync(process.StandardOutput, token);
        var errorTask = ReadProcessOutputAsync(process.StandardError, token);
        await process.WaitForExitAsync(token);
        await Task.WhenAll(outputTask, errorTask);

        return process.ExitCode;
    }

    private List<string> BuildRobocopyArguments(string sourcePath, string destinationPath, int threadCount)
    {
        var arguments = new List<string>
        {
            sourcePath,
            destinationPath,
            "*"
        };

        arguments.Add(copyEmptyDirectoriesCheckBox.Checked ? "/E" : "/S");

        if (restartableModeCheckBox.Checked)
        {
            arguments.Add("/Z");
        }

        arguments.Add($"/MT:{threadCount}");
        arguments.Add("/R:3");
        arguments.Add("/W:5");
        arguments.Add("/BYTES");
        arguments.Add("/ETA");
        arguments.Add("/FP");

        return arguments;
    }

    private async Task ReadProcessOutputAsync(TextReader reader, CancellationToken token)
    {
        var buffer = new char[2048];
        var segment = new StringBuilder();
        string? pendingCarriageReturn = null;

        while (true)
        {
            var read = await reader.ReadAsync(buffer.AsMemory(0, buffer.Length), token);
            if (read == 0)
            {
                break;
            }

            for (var i = 0; i < read; i++)
            {
                var current = buffer[i];

                if (pendingCarriageReturn != null)
                {
                    if (current == '\n')
                    {
                        HandleRobocopyOutput(pendingCarriageReturn, appendToLog: true);
                        pendingCarriageReturn = null;
                        continue;
                    }

                    HandleRobocopyOutput(pendingCarriageReturn, appendToLog: ShouldLogCarriageReturnSegment(pendingCarriageReturn));
                    pendingCarriageReturn = null;
                }

                if (current == '\r')
                {
                    pendingCarriageReturn = segment.ToString();
                    segment.Clear();
                    continue;
                }

                if (current == '\n')
                {
                    HandleRobocopyOutput(segment.ToString(), appendToLog: true);
                    segment.Clear();
                    continue;
                }

                segment.Append(current);
            }
        }

        if (pendingCarriageReturn != null)
        {
            HandleRobocopyOutput(pendingCarriageReturn, appendToLog: ShouldLogCarriageReturnSegment(pendingCarriageReturn));
        }

        if (segment.Length > 0)
        {
            HandleRobocopyOutput(segment.ToString(), appendToLog: true);
        }
    }

    private void HandleRobocopyOutput(string text, bool appendToLog)
    {
        var line = text.TrimEnd();
        if (string.IsNullOrWhiteSpace(line))
        {
            return;
        }

        var percentMatch = PercentRegex.Match(line);
        if (percentMatch.Success)
        {
            QueueStatusText($"Robocopy 当前文件：{line.Trim()}");
        }

        if (appendToLog)
        {
            AppendLog(line);
        }
    }

    private static bool ShouldLogCarriageReturnSegment(string text)
    {
        return !PercentRegex.IsMatch(text);
    }

    private async Task MonitorProgressAsync(CopyPlan plan, string destinationPath, CancellationToken token)
    {
        UpdateProgressFromDestination(plan, destinationPath);

        using var timer = new PeriodicTimer(GetProgressRefreshInterval(plan.Items.Count));
        while (await timer.WaitForNextTickAsync(token))
        {
            UpdateProgressFromDestination(plan, destinationPath);
        }
    }

    private void UpdateProgressFromDestination(CopyPlan plan, string destinationPath, bool forceComplete = false)
    {
        if (forceComplete)
        {
            SafeUi(() =>
            {
                progressBar.Value = 100;
                progressLabel.Text = $"100% - {plan.Items.Count:N0}/{plan.Items.Count:N0} 个文件，{FormatBytes(plan.TotalBytes)}/{FormatBytes(plan.TotalBytes)}";
            });
            return;
        }

        long copiedBytes = 0;
        var copiedFiles = 0;

        foreach (var item in plan.Items)
        {
            try
            {
                var destinationFile = Path.Combine(destinationPath, item.RelativePath);
                if (!File.Exists(destinationFile))
                {
                    continue;
                }

                var length = new FileInfo(destinationFile).Length;
                copiedBytes += Math.Min(length, item.Length);

                if (length >= item.Length)
                {
                    copiedFiles++;
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        var percent = CalculatePercent(plan, copiedBytes, copiedFiles);
        SafeUi(() =>
        {
            progressBar.Value = percent;
            progressLabel.Text = $"{percent}% - {copiedFiles:N0}/{plan.Items.Count:N0} 个文件，{FormatBytes(copiedBytes)}/{FormatBytes(plan.TotalBytes)}";
        });
    }

    private static int CalculatePercent(CopyPlan plan, long copiedBytes, int copiedFiles)
    {
        if (plan.Items.Count == 0)
        {
            return 0;
        }

        if (plan.TotalBytes > 0)
        {
            return (int)Math.Clamp(copiedBytes * 100 / plan.TotalBytes, 0, 100);
        }

        return (int)Math.Clamp(copiedFiles * 100L / plan.Items.Count, 0, 100);
    }

    private void CancelButton_Click(object? sender, EventArgs e)
    {
        _copyCts?.Cancel();

        try
        {
            if (_currentProcess is { HasExited: false })
            {
                _currentProcess.Kill(entireProcessTree: true);
            }
        }
        catch (InvalidOperationException)
        {
        }

        cancelButton.Enabled = false;
        statusLabel.Text = "正在取消复制...";
    }

    private void ClearLogButton_Click(object? sender, EventArgs e)
    {
        while (_pendingLogLines.TryDequeue(out _))
        {
        }

        detailsTextBox.Clear();
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_isCopying)
        {
            return;
        }

        var result = MessageBox.Show(this, "复制正在运行，关闭窗口会取消当前任务。确定关闭吗？", "确认关闭", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
        {
            e.Cancel = true;
            return;
        }

        CancelButton_Click(sender, EventArgs.Empty);
    }

    private void SetCopyUiState(bool isCopying)
    {
        _isCopying = isCopying;
        startButton.Enabled = !isCopying;
        cancelButton.Enabled = isCopying;
        sourceTextBox.Enabled = !isCopying;
        destinationTextBox.Enabled = !isCopying;
        browseSourceButton.Enabled = !isCopying;
        browseDestinationButton.Enabled = !isCopying;
        threadCountUpDown.Enabled = !isCopying;
        copyEmptyDirectoriesCheckBox.Enabled = !isCopying;
        restartableModeCheckBox.Enabled = !isCopying;
    }

    private void ResetProgress()
    {
        progressBar.Value = 0;
        progressLabel.Text = "0% - 正在准备";
        statusLabel.Text = "正在准备复制任务...";
    }

    private void AppendLog(string text)
    {
        _pendingLogLines.Enqueue(text);
    }

    private void LogFlushTimer_Tick(object? sender, EventArgs e)
    {
        FlushPendingLog(maxLines: 400);
    }

    private void FlushPendingLog(int maxLines)
    {
        if (_pendingLogLines.IsEmpty)
        {
            return;
        }

        var builder = new StringBuilder();
        var lines = 0;
        while (lines < maxLines && _pendingLogLines.TryDequeue(out var line))
        {
            builder.AppendLine(line);
            lines++;
        }

        if (builder.Length == 0)
        {
            return;
        }

        if (detailsTextBox.TextLength > 250_000)
        {
            detailsTextBox.Select(0, Math.Min(60_000, detailsTextBox.TextLength));
            detailsTextBox.SelectedText = string.Empty;
        }

        detailsTextBox.AppendText(builder.ToString());
    }

    private void QueueStatusText(string text)
    {
        var now = Environment.TickCount64;
        var last = Interlocked.Read(ref _lastStatusUpdateTick);
        if (now - last < 250)
        {
            return;
        }

        Interlocked.Exchange(ref _lastStatusUpdateTick, now);
        SafeUi(() => statusLabel.Text = text);
    }

    private void SafeUi(Action action)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(action);
            return;
        }

        action();
    }

    private static async Task IgnoreCancellationAsync(Task task)
    {
        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
        }
    }

    private static bool PathsEqual(string first, string second)
    {
        return string.Equals(
            TrimTrailingDirectorySeparator(first),
            TrimTrailingDirectorySeparator(second),
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsSubPathOf(string candidatePath, string parentPath)
    {
        var candidate = TrimTrailingDirectorySeparator(candidatePath) + Path.DirectorySeparatorChar;
        var parent = TrimTrailingDirectorySeparator(parentPath) + Path.DirectorySeparatorChar;
        return candidate.StartsWith(parent, StringComparison.OrdinalIgnoreCase);
    }

    private static string TrimTrailingDirectorySeparator(string path)
    {
        return path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }

    private static string QuoteArgument(string argument)
    {
        return argument.Contains(' ') ? $"\"{argument}\"" : argument;
    }

    private static string FormatBytes(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double value = bytes;
        var unitIndex = 0;

        while (value >= 1024 && unitIndex < units.Length - 1)
        {
            value /= 1024;
            unitIndex++;
        }

        return $"{value:0.##} {units[unitIndex]}";
    }

    private static TimeSpan GetProgressRefreshInterval(int fileCount)
    {
        return fileCount switch
        {
            > 200_000 => TimeSpan.FromSeconds(10),
            > 50_000 => TimeSpan.FromSeconds(5),
            > 10_000 => TimeSpan.FromSeconds(2),
            _ => TimeSpan.FromSeconds(1)
        };
    }

    private static Encoding GetRobocopyOutputEncoding()
    {
        try
        {
            var oemCodePage = CultureInfo.CurrentCulture.TextInfo.OEMCodePage;
            return Encoding.GetEncoding(oemCodePage);
        }
        catch (ArgumentException)
        {
            return Encoding.Default;
        }
        catch (NotSupportedException)
        {
            return Encoding.Default;
        }
    }

    private sealed record CopyItem(string RelativePath, long Length);

    private sealed record CopyPlan(IReadOnlyList<CopyItem> Items, long TotalBytes);
}
