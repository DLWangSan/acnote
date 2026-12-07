<div align="center">

# AcNote

<img src="src/AcNote.App/Assets/acnote.png" width="88" alt="AcNote logo"/>

### 按稿件要求排参考文献。

用来管理文献、套用可共享的版式，并在 Word 里更新引用。中文作者列表用「等」，英文用 et al.，不另建一套作者字段。

[GitHub 项目主页](https://github.com/DLWangSan/acnote) · [下载与更新](https://github.com/DLWangSan/acnote/releases) · [English](README.md) · [能做什么](#能做什么) · [文献库和版式](#文献库和版式) · [运行](#运行)

![Focus](https://img.shields.io/badge/focus-citation%20formatting-3949ab?style=flat-square)
![Languages](https://img.shields.io/badge/languages-English%20%2B%20Chinese-00897b?style=flat-square)

</div>

## 视频教程

[![AcNote 教程：EndNote 中英文混排与 Word/WPS 引用](images/acnote-tutorial.png)](https://www.bilibili.com/video/BV18bJY6cE9U/)

[在哔哩哔哩观看](https://www.bilibili.com/video/BV18bJY6cE9U/) · [在 YouTube 观看](https://youtu.be/OCK8M3gybHE)

## 为什么做

收集和阅读论文，现有工具已经够用。难的是按学校或期刊把参考文献排出来，尤其是一篇稿子里中英文都有：

- 中文要「等」，英文要 et al.。为了这一处显示去给每条文献加冗余字段，很烦。
- 学校版式往往只改国标的几处。为了一个逗号或作者人数去改一大段样式，不值当。
- 缺卷号、期号、页码时，生成结果只是空一截，交稿前不容易发现。
- 引用进 Word 之后，换版式或增删文献，应该能更新，而不是留下一段不能再改的文字。

文献记录负责把出处记清楚。印成什么样，由版式文件决定。

## 能做什么

### 中英文作者列表

语种优先用条目上的设置；没设时看题名里是汉字多还是拉丁字母多。每条文献可以改成中文或 English。作者只存一份。

| 文献语种 | 示例 |
| --- | --- |
| 中文 | 张三, 李四, 王五, 等. … |
| 英文 | Smith J, Johnson A, Brown R, et al. … |

GB/T 7714：三人及以下全部列出，超过三人列前三位，再加「等」或 et al.。版式文件可以改人数，也可以改「等」前面要不要逗号。

中文名按录入原样输出。英文名若是 `Smith, John`，印成 `Smith J`。

Author-Year 的文中引用用姓：`(袁隆平, 1966)`、`(Watson and Crick, 1953)`。文中和文末的人数分开写在版式里。内置文中规则是三人及以上只留第一作者，再加「等」或 et al.。

### 文献类型

期刊论文、图书、学位论文、图书章节、会议论文、数据集。数据集保留网址。新建文献库时可以放入这些已发表的例子：袁隆平 1966、青蒿素结构论文 1979、Watson 与 Crick 1953、王国维《人间词话》、图灵 1938 年学位论文、Vaswani 等 2017、MNIST 数据集。

### Word

运行 AcNote 后，会在当前 Windows 用户下登记 Word 插件。**保存文档，退出所有 Word 窗口后重新打开**，即可加载新版功能区。插件按版本安装，不覆盖 Word 正在使用的旧文件。

1. 在主程序列表中勾选文献；支持复选框、Ctrl / Shift 多选。
2. 在 Word 正文中放好光标，点击 **AcNote → 插入已选文献**。直接使用主程序的选择，不再弹出选择列表。
3. 没有提前选文献时，使用旁边的 **查找并插入**。
4. 光标放在引用中，可 **编辑引用** 或 **移除此处引用**；移除后重新编号。
5. 按住 **Ctrl 并单击引用标记**，可跳转到文末对应条目；一组多篇引用中的每个可见标记分别跳转到自己的条目。
6. **更新引用和列表** 刷新整篇文档；版式下拉框用于切换格式。
7. **字体、段落与版式** 设置文中及文末字体、字号、上标，以及文末行距、段前段后、悬挂缩进和对齐。

参考文献列表在独立段落生成，与正文之间保留空行。插入后光标移出引用控件，便于继续写正文。删除最后一处引用后，更新会清理对应列表。

文档记录使用的文献库路径和版式。切换主程序文献库后，插件更新仍读取文档绑定的库。缺失条目时会停止更新，保留原有引用文字；移动文献库后需要恢复绑定路径。著者—出版年模式会在当前文档内统一生成 `2020a / 2020b`，文中与文末使用同一后缀，原始年份不改。

主程序快捷键：`Ctrl+2` 插入已选文献，`Ctrl+N` 新建文献，`Ctrl+S` 保存。右侧编辑当前条目，底部预览所选文献；预览中的年份消歧以当前选择为范围，Word 中以整篇文档为范围。

插件使用 Word 与 WPS 都支持的 CustomUI 基础命名空间。安装包同时包含 64 位和 32 位 COM 插件，并分别登记对应的 Office/WPS 注册表视图；安装器会补齐缺少的 .NET 10 x64/x86 Desktop Runtime。安装前会等待用户关闭 Word/WPS 后再继续。主程序侧栏的“检查/修复 Word、WPS 插件”可以重新检查并修复注册。Office 只会在启动时加载插件；安装或修复后，请保存文档并完全退出所有 Word 与 WPS 进程再重开。若仍未显示，可检查 `%AppData%\AcNote\word-registration.log` 中的实际 COM 路径。

### Codex 与 MCP

安装包包含本机 `AcNote.Mcp.exe` 和 `acnote` Skill。Skill 规定 AI 应该怎样查找、核对和插入文献；MCP 服务提供受控的本机操作。Codex 通过正在运行的 AcNote 使用当前文献库和 Word 文档，不会直接读写 `.acnote` 数据库，也不需要另建一套 AI 专用文献库。

当前提供 9 个 MCP 工具：

| 工具 | 用途 |
| --- | --- |
| `get_status` | 检查 AcNote、当前文献库和活动 Word 文档 |
| `create_library` | 在绝对路径新建并打开 `.acnote` 文献库；不覆盖已有文件 |
| `open_library` | 打开已有的 `.acnote` 文献库 |
| `import_references` | 一次向当前库导入最多 20 个 EndNote、BibTeX、RIS、CSL JSON 或 Zotero 文件 |
| `update_reference` | 按稳定的 AcNote ID 修正文献记录 |
| `install_style` | 安装并启用本地 `.style` 版式文件 |
| `search_references` | 按题名、作者、年份、期刊、DOI、URL 或来源键搜索当前库 |
| `get_references` | 按稳定 ID 读取准确记录，并按当前版式检查缺项 |
| `get_word_context` | 查看活动 Word 文档的选择位置、附近正文和 AcNote 绑定信息 |
| `insert_citation` | 在当前光标或唯一的精确文本锚点前后插入托管引用 |
| `update_citations` | 按文档绑定的文献库和版式刷新全部引用与文末列表 |

安装 AcNote 后，在 PowerShell 中运行：

```powershell
& "$env:LOCALAPPDATA\Programs\AcNote\codex\Install-Codex.ps1"
```

脚本会把 Skill 安装到 Codex 的 skills 目录，并登记本机 MCP 服务。它会优先使用 `CODEX_CLI_PATH`，也能自动寻找 Codex Desktop 自带的 `codex.exe`；通常不需要另装全局 CLI。安装成功后必须重启 Codex，随后启动 AcNote，并按任务需要打开目标文献库和 Word 文档。

例如，可以告诉 Codex：

> 新建 `D:\论文\综述.acnote`，导入我给出的三个 `.enl` 路径；逐个报告导入结果，然后在当前 Word 文档中查找和核对文献。先说明建议插入的文献和位置，得到确认后再插入，最后更新引用和文末列表。

MCP 接受绝对路径；导入 `.enl` 时必须保留同名 `.Data` 目录。批量导入会分别返回每个文件的新增、更新、警告和错误，部分文件失败时不会掩盖已经成功导入的记录。Skill 要求 Codex 使用 AcNote 返回的稳定 ID，不猜测文献，不用手工编号替代托管引用，也不为放置引用而覆盖正文。文本锚点不唯一时，工具会拒绝写入，直到位置能够明确。

升级 AcNote 前，请完全退出 Codex Desktop、AcNote、Word 和 WPS。正在运行的 `AcNote.Mcp.exe` 可能占用 `AcNote.Core.dll`；如果安装器提示 `DeleteFile failed; code 5`，退出这些程序后选择 **Try again**，不要选择 **Skip this file**。

### 导入

可以导入 EndNote X9.3 及以后的 `.enl`、压缩的 `.enlx`，以及 EndNote XML。只读，不改原来的库。更早的 EndNote 库请先导出 XML。

## 文献库和版式

文献库是一个 `.acnote` 文件。**新建文献库** 建一份，**打开文献库** 换成另一份，下次启动会打开上次那份。同一个人可以分开做学位论文和期刊稿。文献加在当前打开的文件里。

缺哪些字段，由当前版式和文献类型决定，只列在文献库里。Word 里空字段会连同旁边多出来的标点一起省掉。

版式是扩展名为 `.style` 的 JSON，可以继承基础版式。内置版式只读，修改时另存为新命名的自定义版式；导入也会创建独立副本。自定义版式保存在 `%AppData%\AcNote\styles`，可在“管理版式”中重命名或删除。

版式列表先显示经典版式，再显示大学版式：

- `GB/T 7714`：顺序编码。
- `MDPI`：顺序编码，包含预印本格式。
- `Author-Year`：著者—出版年。
- `Elsevier - Harvard`：保留题名的著者—年份制，文末列全部作者、附 DOI。可[单独安装版式文件](docs/styles/elsevier-harvard.md)，无需重装软件即可识别；旧引擎的姓名缩写标点限制见说明。
- `中山大学`、`北京大学`、`清华大学`：依据各版式文件注明的研究生论文规范来源。
- `武汉科技大学博士论文（理工类）`：依据用户提供的博士论文编排模板，支持中英文分别使用全角/半角标点及多种文献类型，见[核对说明](docs/styles/wust-doctoral-science.md)。

```json
{
  "id": "sysu",
  "name": "中山大学",
  "extends": "gb-t-7714-2015-numeric",
  "group": "university"
}
```

## 程序怎么分

排版不写在 Word 插件里。打开的文献库和版式在主程序中。Word 负责选文献，再把排好的文字写回文档。

```mermaid
flowchart TD
    A[EndNote 库或 XML] --> B[.acnote 文献库]
    H[Codex + AcNote Skill] --> I[本机 MCP 服务]
    I --> B
    I --> G
    B --> C[语种与作者]
    C --> D[版式文件]
    D --> E[参考文献正文]
    D --> F[文献库中的缺项]
    E --> G[Word 功能区]
```

## 给谁用

在按某一套版式写学位论文或期刊稿，而且参考文献里中英文都有的时候用。不做 PDF 阅读，也不做检索、推荐和批注。

主程序左侧的“管理版式”支持新增副本、导入、编辑、重命名和删除。内置版式只读，修改后另存为自定义名称；自定义版式重命名保留 ID。旧版覆盖内置版式的修改会保留为“旧版自定义”副本。

## 快速开始

主程序顶部的“检查更新”默认连接 [国内更新服务](https://update.ygs.plus/api/v1/apps/acnote/latest?platform=windows)，可直接下载安装包，也可切换 GitHub。安装包已包含所需运行时，无需另行下载运行时文件。


1. 从 [GitHub Releases](https://github.com/DLWangSan/acnote/releases) 下载最新的 **Windows x64 安装包**。
2. 运行安装程序。它会检查 .NET 10 Desktop Runtime，缺少时会提示并引导安装；安装过程中按提示关闭 Word 和 WPS。
3. 首次启动 AcNote 后，完全退出并重新打开 Word 或 WPS，让插件功能区加载。
4. 在 AcNote 中新建或打开 `.acnote` 文献库，选择文献，再从 Word/WPS 的 AcNote 功能区插入和更新引用。
5. 如需让 Codex 使用 AcNote，运行上面的 `Install-Codex.ps1`，重启 Codex，再让它通过 AcNote Skill 和 MCP 操作当前文献库与 Word 文档。

AcNote 目前要求 64 位 Windows。如果功能区没有出现，可在 AcNote 中使用“检查/修复 Word、WPS 插件”，然后重启文字处理程序。

## 交流群

QQ群：**1127285199**。欢迎交流使用问题、功能建议和版式经验。

<a href="images/QQgroup.jpg"><img src="images/QQgroup.jpg" alt="AcNote QQ 交流群二维码，群号 1127285199" width="280" /></a>

点击图片可查看原图，也可以在 QQ 中搜索群号加入。

## 参与

欢迎挑选下面任何一项参与：

- [ ] 发现了问题或有功能建议？[提交 Issue](https://github.com/DLWangSan/acnote/issues/new)，请尽量附上 AcNote 版本、Word/WPS 版本、复现步骤和预期结果。
- [ ] 想分享学校或期刊版式？完善 `styles/` 目录中的 `.style` 文件，用示例文献测试后[发起 Pull Request](https://github.com/DLWangSan/acnote/compare)。请附上版式要求或规范来源，以及示例输出。第一次提交可参考 GitHub 的[从 Fork 创建 Pull Request 指南](https://docs.github.com/en/pull-requests/how-tos/create-pull-requests/creating-a-pull-request-from-a-fork)。
- [ ] 用 Word 或 WPS 试过 AcNote？欢迎通过 [Issue](https://github.com/DLWangSan/acnote/issues/new) 分享版本信息和使用反馈。

## 几个约定

1. 库存的是出处，版式文件决定印出来的样子。
2. 文献库是文件，不同的稿子可以分开。
3. 缺项只显示在文献库，不写进稿子。
4. 学校版式尽量只写和基础版式不同的几行。
5. Word 里保存的是文献编号，以后刷新可以改显示文字。

<div align="center">

[English](README.md)

</div>

<details>
<summary>从源码构建与验证</summary>

安装 [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)，然后运行：

```powershell
dotnet run --project src/AcNote.App
dotnet build AcNote.sln -c Release
dotnet test AcNote.sln -c Release
```

在装有桌面版 Word 的 Windows 环境中，还可运行 `dotnet run --project tests/AcNote.Word.Smoke`，使用临时文档检查引用和文献列表行为。功能区点击及 WPS 兼容性需另行检查，详见 [TESTING.md](TESTING.md)。
</details>

## Star 历史

<a href="https://www.star-history.com/?repos=DLWangSan%2Facnote&amp;type=date&amp;legend=top-left">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/chart?repos=DLWangSan/acnote&amp;type=date&amp;theme=dark&amp;legend=top-left" />
    <source media="(prefers-color-scheme: light)" srcset="https://api.star-history.com/chart?repos=DLWangSan/acnote&amp;type=date&amp;legend=top-left" />
    <img alt="AcNote Star 历史" src="https://api.star-history.com/chart?repos=DLWangSan/acnote&amp;type=date&amp;legend=top-left" />
  </picture>
</a>
