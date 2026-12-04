# 文献选择回归测试

在 Windows 安装 .NET 10 SDK 后运行：

```powershell
dotnet run --project tests/AcNote.App.Smoke -c Release
```

测试在临时文献库和未显示的 WPF 窗口中触发实际选择、搜索事件，覆盖主程序及插件选择窗口的跨搜索选择、隐藏计数、全选与取消全选。不打开用户文献库，不修改工作区设置。
