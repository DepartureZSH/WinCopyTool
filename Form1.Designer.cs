namespace RobocopyDesktop;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
            _logFlushTimer.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        sourceLabel = new Label();
        destinationLabel = new Label();
        sourceTextBox = new TextBox();
        destinationTextBox = new TextBox();
        browseSourceButton = new Button();
        browseDestinationButton = new Button();
        threadLabel = new Label();
        threadCountUpDown = new NumericUpDown();
        threadHintLabel = new Label();
        threadPanel = new FlowLayoutPanel();
        copyEmptyDirectoriesCheckBox = new CheckBox();
        restartableModeCheckBox = new CheckBox();
        startButton = new Button();
        cancelButton = new Button();
        progressBar = new ProgressBar();
        progressLabel = new Label();
        statusLabel = new Label();
        detailsTextBox = new TextBox();
        clearLogButton = new Button();
        topLayoutPanel = new TableLayoutPanel();
        buttonPanel = new FlowLayoutPanel();
        optionsPanel = new FlowLayoutPanel();
        progressPanel = new TableLayoutPanel();
        ((System.ComponentModel.ISupportInitialize)threadCountUpDown).BeginInit();
        topLayoutPanel.SuspendLayout();
        threadPanel.SuspendLayout();
        buttonPanel.SuspendLayout();
        optionsPanel.SuspendLayout();
        progressPanel.SuspendLayout();
        SuspendLayout();
        // 
        // sourceLabel
        // 
        sourceLabel.Anchor = AnchorStyles.Left;
        sourceLabel.AutoSize = true;
        sourceLabel.Location = new Point(14, 17);
        sourceLabel.Name = "sourceLabel";
        sourceLabel.Size = new Size(68, 20);
        sourceLabel.TabIndex = 0;
        sourceLabel.Text = "源文件夹";
        // 
        // destinationLabel
        // 
        destinationLabel.Anchor = AnchorStyles.Left;
        destinationLabel.AutoSize = true;
        destinationLabel.Location = new Point(14, 63);
        destinationLabel.Name = "destinationLabel";
        destinationLabel.Size = new Size(83, 20);
        destinationLabel.TabIndex = 3;
        destinationLabel.Text = "目标文件夹";
        // 
        // sourceTextBox
        // 
        sourceTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        sourceTextBox.Location = new Point(111, 14);
        sourceTextBox.Name = "sourceTextBox";
        sourceTextBox.Size = new Size(675, 27);
        sourceTextBox.TabIndex = 1;
        // 
        // destinationTextBox
        // 
        destinationTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        destinationTextBox.Location = new Point(111, 60);
        destinationTextBox.Name = "destinationTextBox";
        destinationTextBox.Size = new Size(675, 27);
        destinationTextBox.TabIndex = 4;
        // 
        // browseSourceButton
        // 
        browseSourceButton.Anchor = AnchorStyles.Left;
        browseSourceButton.Location = new Point(792, 12);
        browseSourceButton.Name = "browseSourceButton";
        browseSourceButton.Size = new Size(96, 31);
        browseSourceButton.TabIndex = 2;
        browseSourceButton.Text = "浏览...";
        browseSourceButton.UseVisualStyleBackColor = true;
        browseSourceButton.Click += BrowseSourceButton_Click;
        // 
        // browseDestinationButton
        // 
        browseDestinationButton.Anchor = AnchorStyles.Left;
        browseDestinationButton.Location = new Point(792, 58);
        browseDestinationButton.Name = "browseDestinationButton";
        browseDestinationButton.Size = new Size(96, 31);
        browseDestinationButton.TabIndex = 5;
        browseDestinationButton.Text = "浏览...";
        browseDestinationButton.UseVisualStyleBackColor = true;
        browseDestinationButton.Click += BrowseDestinationButton_Click;
        // 
        // threadLabel
        // 
        threadLabel.Anchor = AnchorStyles.Left;
        threadLabel.AutoSize = true;
        threadLabel.Location = new Point(14, 110);
        threadLabel.Name = "threadLabel";
        threadLabel.Size = new Size(54, 20);
        threadLabel.TabIndex = 6;
        threadLabel.Text = "线程数";
        // 
        // threadCountUpDown
        // 
        threadCountUpDown.Anchor = AnchorStyles.Left;
        threadCountUpDown.Location = new Point(3, 3);
        threadCountUpDown.Name = "threadCountUpDown";
        threadCountUpDown.Size = new Size(120, 27);
        threadCountUpDown.TabIndex = 7;
        // 
        // threadHintLabel
        // 
        threadHintLabel.Anchor = AnchorStyles.Left;
        threadHintLabel.AutoSize = true;
        threadHintLabel.ForeColor = SystemColors.GrayText;
        threadHintLabel.Location = new Point(129, 7);
        threadHintLabel.Margin = new Padding(6, 7, 3, 0);
        threadHintLabel.Name = "threadHintLabel";
        threadHintLabel.Size = new Size(69, 20);
        threadHintLabel.TabIndex = 8;
        threadHintLabel.Text = "线程限制";
        // 
        // threadPanel
        // 
        threadPanel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        threadPanel.Controls.Add(threadCountUpDown);
        threadPanel.Controls.Add(threadHintLabel);
        threadPanel.Location = new Point(111, 100);
        threadPanel.Name = "threadPanel";
        threadPanel.Size = new Size(675, 39);
        threadPanel.TabIndex = 7;
        // 
        // copyEmptyDirectoriesCheckBox
        // 
        copyEmptyDirectoriesCheckBox.AutoSize = true;
        copyEmptyDirectoriesCheckBox.Checked = true;
        copyEmptyDirectoriesCheckBox.CheckState = CheckState.Checked;
        copyEmptyDirectoriesCheckBox.Location = new Point(3, 3);
        copyEmptyDirectoriesCheckBox.Name = "copyEmptyDirectoriesCheckBox";
        copyEmptyDirectoriesCheckBox.Size = new Size(136, 24);
        copyEmptyDirectoriesCheckBox.TabIndex = 0;
        copyEmptyDirectoriesCheckBox.Text = "复制空目录 (/E)";
        copyEmptyDirectoriesCheckBox.UseVisualStyleBackColor = true;
        // 
        // restartableModeCheckBox
        // 
        restartableModeCheckBox.AutoSize = true;
        restartableModeCheckBox.Checked = true;
        restartableModeCheckBox.CheckState = CheckState.Checked;
        restartableModeCheckBox.Location = new Point(145, 3);
        restartableModeCheckBox.Name = "restartableModeCheckBox";
        restartableModeCheckBox.Size = new Size(143, 24);
        restartableModeCheckBox.TabIndex = 1;
        restartableModeCheckBox.Text = "断点续传模式 (/Z)";
        restartableModeCheckBox.UseVisualStyleBackColor = true;
        // 
        // startButton
        // 
        startButton.Location = new Point(3, 3);
        startButton.Name = "startButton";
        startButton.Size = new Size(110, 34);
        startButton.TabIndex = 0;
        startButton.Text = "开始复制";
        startButton.UseVisualStyleBackColor = true;
        startButton.Click += StartButton_Click;
        // 
        // cancelButton
        // 
        cancelButton.Enabled = false;
        cancelButton.Location = new Point(119, 3);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(110, 34);
        cancelButton.TabIndex = 1;
        cancelButton.Text = "取消";
        cancelButton.UseVisualStyleBackColor = true;
        cancelButton.Click += CancelButton_Click;
        // 
        // progressBar
        // 
        progressBar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        progressBar.Location = new Point(3, 3);
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(885, 28);
        progressBar.TabIndex = 0;
        // 
        // progressLabel
        // 
        progressLabel.Anchor = AnchorStyles.Left;
        progressLabel.AutoSize = true;
        progressLabel.Location = new Point(3, 39);
        progressLabel.Name = "progressLabel";
        progressLabel.Size = new Size(98, 20);
        progressLabel.TabIndex = 1;
        progressLabel.Text = "等待开始复制";
        // 
        // statusLabel
        // 
        statusLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        statusLabel.AutoEllipsis = true;
        statusLabel.ForeColor = SystemColors.GrayText;
        statusLabel.Location = new Point(3, 64);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(885, 24);
        statusLabel.TabIndex = 2;
        statusLabel.Text = "选择源文件夹和目标文件夹后开始。";
        // 
        // detailsTextBox
        // 
        detailsTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        detailsTextBox.BackColor = Color.FromArgb(18, 18, 18);
        detailsTextBox.BorderStyle = BorderStyle.FixedSingle;
        detailsTextBox.Font = new Font("Consolas", 9F);
        detailsTextBox.ForeColor = Color.Gainsboro;
        detailsTextBox.Location = new Point(12, 342);
        detailsTextBox.Multiline = true;
        detailsTextBox.Name = "detailsTextBox";
        detailsTextBox.ReadOnly = true;
        detailsTextBox.ScrollBars = ScrollBars.Both;
        detailsTextBox.Size = new Size(891, 277);
        detailsTextBox.TabIndex = 3;
        detailsTextBox.WordWrap = false;
        // 
        // clearLogButton
        // 
        clearLogButton.Location = new Point(235, 3);
        clearLogButton.Name = "clearLogButton";
        clearLogButton.Size = new Size(110, 34);
        clearLogButton.TabIndex = 2;
        clearLogButton.Text = "清空详情";
        clearLogButton.UseVisualStyleBackColor = true;
        clearLogButton.Click += ClearLogButton_Click;
        // 
        // topLayoutPanel
        // 
        topLayoutPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        topLayoutPanel.ColumnCount = 3;
        topLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 97F));
        topLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        topLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        topLayoutPanel.Controls.Add(sourceLabel, 0, 0);
        topLayoutPanel.Controls.Add(sourceTextBox, 1, 0);
        topLayoutPanel.Controls.Add(browseSourceButton, 2, 0);
        topLayoutPanel.Controls.Add(destinationLabel, 0, 1);
        topLayoutPanel.Controls.Add(destinationTextBox, 1, 1);
        topLayoutPanel.Controls.Add(browseDestinationButton, 2, 1);
        topLayoutPanel.Controls.Add(threadLabel, 0, 2);
        topLayoutPanel.Controls.Add(threadPanel, 1, 2);
        topLayoutPanel.Controls.Add(optionsPanel, 1, 3);
        topLayoutPanel.Location = new Point(12, 12);
        topLayoutPanel.Name = "topLayoutPanel";
        topLayoutPanel.RowCount = 4;
        topLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        topLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        topLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        topLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
        topLayoutPanel.Size = new Size(891, 178);
        topLayoutPanel.TabIndex = 0;
        // 
        // buttonPanel
        // 
        buttonPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        buttonPanel.Controls.Add(startButton);
        buttonPanel.Controls.Add(cancelButton);
        buttonPanel.Controls.Add(clearLogButton);
        buttonPanel.Location = new Point(12, 196);
        buttonPanel.Name = "buttonPanel";
        buttonPanel.Size = new Size(891, 43);
        buttonPanel.TabIndex = 1;
        // 
        // optionsPanel
        // 
        optionsPanel.Anchor = AnchorStyles.Left;
        optionsPanel.Controls.Add(copyEmptyDirectoriesCheckBox);
        optionsPanel.Controls.Add(restartableModeCheckBox);
        optionsPanel.Location = new Point(111, 141);
        optionsPanel.Name = "optionsPanel";
        optionsPanel.Size = new Size(550, 33);
        optionsPanel.TabIndex = 9;
        // 
        // progressPanel
        // 
        progressPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        progressPanel.ColumnCount = 1;
        progressPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        progressPanel.Controls.Add(progressBar, 0, 0);
        progressPanel.Controls.Add(progressLabel, 0, 1);
        progressPanel.Controls.Add(statusLabel, 0, 2);
        progressPanel.Location = new Point(12, 245);
        progressPanel.Name = "progressPanel";
        progressPanel.RowCount = 3;
        progressPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        progressPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        progressPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        progressPanel.Size = new Size(891, 91);
        progressPanel.TabIndex = 2;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(915, 631);
        Controls.Add(progressPanel);
        Controls.Add(buttonPanel);
        Controls.Add(topLayoutPanel);
        Controls.Add(detailsTextBox);
        MinimumSize = new Size(780, 560);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Robocopy 文件夹复制工具";
        FormClosing += Form1_FormClosing;
        ((System.ComponentModel.ISupportInitialize)threadCountUpDown).EndInit();
        topLayoutPanel.ResumeLayout(false);
        topLayoutPanel.PerformLayout();
        threadPanel.ResumeLayout(false);
        threadPanel.PerformLayout();
        buttonPanel.ResumeLayout(false);
        optionsPanel.ResumeLayout(false);
        optionsPanel.PerformLayout();
        progressPanel.ResumeLayout(false);
        progressPanel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label sourceLabel;
    private Label destinationLabel;
    private TextBox sourceTextBox;
    private TextBox destinationTextBox;
    private Button browseSourceButton;
    private Button browseDestinationButton;
    private Label threadLabel;
    private NumericUpDown threadCountUpDown;
    private Label threadHintLabel;
    private FlowLayoutPanel threadPanel;
    private CheckBox copyEmptyDirectoriesCheckBox;
    private CheckBox restartableModeCheckBox;
    private Button startButton;
    private Button cancelButton;
    private ProgressBar progressBar;
    private Label progressLabel;
    private Label statusLabel;
    private TextBox detailsTextBox;
    private Button clearLogButton;
    private TableLayoutPanel topLayoutPanel;
    private FlowLayoutPanel buttonPanel;
    private FlowLayoutPanel optionsPanel;
    private TableLayoutPanel progressPanel;
}
