# WinCopyTool

WinCopyTool 是一个 Windows 桌面文件夹复制工具，基于 .NET WinForms 封装 Robocopy。

## 功能

- 选择源文件夹和目标文件夹
- 按系统逻辑处理器数量限制 Robocopy `/MT` 线程数
- 显示总体复制进度、已复制文件数量和字节数
- 显示 Robocopy 当前状态和详细日志
- 支持取消正在运行的复制任务
- 自动按 Windows OEM 编码读取 Robocopy 输出，避免中文乱码
- 对大文件夹复制做了进度采样和日志刷新节流，减少界面卡顿

## 运行

下载 Release 中的 Windows x64 压缩包，解压后运行 `RobocopyDesktop.exe`。

## 本地构建

需要 Windows 和 .NET 9 SDK。

```powershell
dotnet build -c Release
```

发布自包含版本：

```powershell
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
```
