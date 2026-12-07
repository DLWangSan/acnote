# 文献选择回归测试

在 Windows 安装 .NET 10 SDK 后运行：

```powershell
dotnet run --project tests/AcNote.App.Smoke -c Release
```

测试在临时文献库和未显示的 WPF 窗口中触发实际选择、搜索事件，覆盖主程序及插件选择窗口的跨搜索选择、隐藏计数、全选与取消全选。不打开用户文献库，不修改工作区设置。

安装 Microsoft Word 后，可额外运行原生锚点定位集成测试：

```powershell
dotnet run --project tests/AcNote.App.Smoke -c Release -- --word-anchors
```

它调用 MCP 命令的实际处理入口，仅操作独立创建的未保存 Word 文档，覆盖前向串行插入、已有控件/超链接造成的坐标差异、前后定位、重复锚点、字面量特殊符号、空文档和空 Selection，并检查正文保留。
