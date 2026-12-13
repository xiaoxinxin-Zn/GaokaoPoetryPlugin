# v1.3.0.0 更新说明

> **发布日期**: 2026-12-13
> **下载**: [GaokaoPoetryPlugin.cipx](https://github.com/xiaoxinxin-Zn/GaokaoPoetryPlugin/releases/download/1.3.0.0/GaokaoPoetryPlugin.cipx)

---

## 一、排版重构：主标题 + 副标题

组件不再是「一句话 + 一行出处」的平铺结构，而是分成两层：

- **主标题**：古诗文名句本身，加粗、字号可调（10–45），默认左对齐、垂直居中
- **副标题**：作者 / 篇目 / 册别，弱化显示（字号约为主标题的 0.58 倍、默认透明度 0.65），
  带「——」前缀，如 `—— 佚名 · 《静女》 · [必修上]`
- **行间距随字号自动调整**（2–9px）：小字号不显松散，大字号也不会挤在一起
- **副标题放不下时整行隐藏**：宽度或高度任一不够，副标题直接隐藏而不是截断成半截字，
  隐藏后古诗文正文自动回到组件中央

## 二、副标题内容改为三个独立开关（issue #4）

设置页「副标题内容」：

| 开关 | 说明 |
| --- | --- |
| 显示作者 | 如「苏轼」 |
| 显示篇目 | 如「《赤壁赋》」 |
| 显示册别 | 如「[必修上]」 |

三个都可以单独关掉；全部关闭时副标题整行不显示，只留古诗文。

## 三、字体与颜色可分开设置（issue #4）

设置页新增「字体与颜色」区域，古诗文与信息文本（副标题）互不影响：

- **字号**：古诗文 10–45；信息 0–45，设为 **0 表示自动**（跟随主字号 0.58 倍）
- **颜色**：`#RRGGBB` 或 `#AARRGGBB`，**留空即跟随 ClassIsland 主题色**；输入框旁有实色块预览
- **信息透明度**：0.10–1.00
- **对齐方式**：古诗文与信息文本都可选左对齐 / 居中 / 右对齐（默认古诗文左对齐、信息右对齐）
- 样式在每次换句时统一应用，改设置立即生效

## 四、修复

- 古诗文字号上限由 60 调整到 **45**：60 在常见组件尺寸下会被裁切；组件内另做一次夹取
  （古诗文 8–45、信息 6–45），此前保存过超大字号的老配置不会再把组件撑破
- 移除排查排版问题时用的「显示布局调试信息」开关，设置页更干净
- 副标题不再把组件顶宽导致被宿主硬裁切（宽度上限锁定为主标题自身宽度）

---

## 五、安装 & 升级

### 新安装
1. 下载 `GaokaoPoetryPlugin.cipx`
2. 拖入 ClassIsland 插件页面（或解压到数据目录 `data/Plugins/gaokao-poetry/`）

### 从 v1.2.x 升级
直接覆盖安装即可。原有的册别筛选、轮播间隔、仅背诵篇目等设置会自动保留；
字体大小会沿用旧值（若此前设得比 45 大，将按 45 显示）。

---

## 六、数据来源 & 许可

- 古诗文数据来自 [gaokao-poetry](https://clover-yan.github.io/gaokao-poetry/) by Clover Yan（CC BY-SA 4.0）
- 插件代码基于 MIT License

---

## 七、致谢

- 感谢 **[#3](https://github.com/xiaoxinxin-Zn/GaokaoPoetryPlugin/issues/3)**：反馈了主标题 / 副标题的层次、
  副标题对齐与「放不下时应整行隐藏」的排版问题，本次重构据此完成
- 感谢 **[#4](https://github.com/xiaoxinxin-Zn/GaokaoPoetryPlugin/issues/4)**（@6JinQuan）：提出增加「册别」
  显示开关，并把古诗文与信息文本的字体样式拆开设置，本版已全部实现

---

## 完整文件清单

```
GaokaoPoetryPlugin/
├── Assets/                        # 嵌入的题库数据（60 篇名句 + 背诵篇目 + 易错字）
├── Components/
│   ├── PoetryComponent.cs         # 主组件（轮播、副标题自适应隐藏、样式应用）
│   ├── PoetryComponent.xaml       # UI 布局
│   ├── PoetryComponentSettings.cs # 设置类（册别开关、字号 / 颜色 / 透明度 / 对齐）
│   ├── PoetryComponentSettingsControl.xaml
│   └── PoetryComponentSettingsControl.xaml.cs
├── Converters/
│   └── HexToBrushConverter.cs     # 颜色字符串 → 画刷（为空时回落主题色）★新增
├── Models/PoetryItem.cs
├── Services/{PoetryService,RecitationCatalog}.cs
├── Plugin.cs
├── manifest.yml                   # 插件清单 v1.3.0.0
├── gaokao-poetry.yml              # 插件市场条目 v1.3.0.0
├── README.md / CHANGELOG.md / RELEASE_NOTES.md
└── icon.png / icon.svg
```

<!-- CLASSISLAND_PKG_MD5 {"GaokaoPoetryPlugin.cipx": "7f046d7147f595a0c1e71634351cbaf3"} -->
