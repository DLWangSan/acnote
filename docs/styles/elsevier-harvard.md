# Elsevier - Harvard

独立的 `styles/elsevier-harvard.style`，不依赖其他 `.style` 文件。

依据 [Elsevier 官方参考文献说明的 Harvard 部分](https://www.elsevier.support/publishing/answer/how-should-i-prepare-the-references-in-my-manuscript)，核对日期：2026-12-07。此文件是 AcNote 原生版式，不是 CSL 文件，也不承诺适用于所有 Elsevier 期刊；具体期刊的 Guide for Authors 优先。

## 输出规则

- 文中采用半角括号：`(Mendoza, 1990)`、`(Knebel and Mecke, 1990)`、`(Mendoza et al., 1990)`；主语形式为 `Mendoza (1990)`。
- 三位及以上作者的文中引用保留第一位加 `et al.`；文末列出全部作者。
- 文末不编号，保留题名，不使用国标的 `[J]`、`[M]` 等文献类型代码。
- 英文作者写成 `Hollin, S.A., Drapkin, A.J., ...`；中文作者不转拼音，但使用该版式统一的半角标点和英文连接词。
- 期刊文章输出刊名、卷号、页码或文章编号，不单列期号；DOI 有值时输出 `https://doi.org/...`。
- 默认西文 Times New Roman、中文宋体、五号（10.5 磅）、1.5 倍行距、两端对齐，21 磅悬挂缩进、段前段后为零；字体段落可在插件中覆盖。中文字体避免使用 Times New Roman，以免 Word 拒绝东亚字体设置、中断后续排版。

官方期刊示例：

```text
Hollin, S.A., Drapkin, A.J., Wancier, J., Huang, Y.P., 1978. Mobile schwannoma of the cauda equina. J. Neurosurg. 48, 135–137.
```

## 单独安装

推荐在主程序点击“导入版式”选择文件，导入会创建并选中一个独立的自定义副本，不需要重装软件。

如果已安装的软件尚未内置同 ID 的版式，也可以复制到 `%APPDATA%\AcNote\styles\elsevier-harvard.style` 后重启 AcNote。**0.1.25 已内置此版式；在用户目录放同 ID 的不同文件，会被保护逻辑转存为“旧版自定义”，不会替换原来的内置选项。** 此时应选择导入后的副本，或同步实际安装目录中的以下三份内置文件（先备份）：

```text
<AcNote安装目录>\styles\elsevier-harvard.style
<AcNote安装目录>\addin\styles\elsevier-harvard.style
<AcNote安装目录>\addin-x86\styles\elsevier-harvard.style
```

默认安装目录通常为 `%LOCALAPPDATA%\Programs\AcNote`，以实际运行程序的位置为准。替换后重新打开 AcNote 和 Word/WPS，选择 **Elsevier - Harvard** 再更新引用。文档已单独保存的字体段落设置优先于版式默认值；要跟随版式，需在插件窗口恢复默认设置。

复制文件即可让已有软件识别新版式，不必为了新增列表项目重装软件。但 **0.1.24 及更早引擎会误删姓名缩写后紧接的逗号**，例如 `Smith, J., 2020` 变成 `Smith, J. 2020`。该问题属于格式引擎，无法仅靠版式文件修复；本次代码一并修正。旧版若要求严格符合这些标点，需使用包含修复的后续构建。

## 元数据填写

- 刊名：填写目标期刊要求的缩写，版式不会自动查询刊名缩写。
- 页码：页码范围或文章编号按字段原值输出；需要 en dash 时填写 `135–137`。
- `edition`：填写完整文本，如 `fourth ed.` 或 `third edition`，不只填数字。
- `editors`：填写完整已格式化文本，如 `Jones, B.S., Smith, R.Z. (Eds.)`；一个编者用 `(Ed.)`。
- `accessed`：访问日期按目标期刊要求填写，如 `12.7.26`。
- `thesis-level`、`report-number`、`standard-number`、`patent-number`：填写对应的学位、报告号、标准号、专利号。
- `version`：数据集版本，如 `v1`；预印本可填写仓储名称和 `archive-id`。
- 机构作者请把完整名称填为作者的姓，名留空，以免被当作个人姓名缩写。无年份可明确填写 `n.d.`。

## 当前引擎的范围

- 文末继承引擎已有的西文优先、全体作者字母序、年份升序。尚不支持 Elsevier 指南中“同一第一作者的三人以上条目不按后续作者、只按年份”的特殊排序。
- 同处多篇引文保留用户选择顺序，尚未自动按作者重排或折叠同作者的多个年份。
- 同作者同年 `2020a / 2020b` 在文中和文末保持一致。
- 缺作者时不会自动把题名替代为引文作者；需补作者/机构作者，或按期刊要求人工核对。
- 这份文件覆盖 AcNote 当前全部文献类型；期刊、图书、章节、网页和引文形式有自动化示例测试。

以上边界明确保留在版式备注中，避免把新增 `.style` 误认为完整 CSL 引擎支持。
