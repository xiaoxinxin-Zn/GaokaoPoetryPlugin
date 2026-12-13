using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Threading;
using ClassIsland.Core.Abstractions.Controls;
using ClassIsland.Core.Attributes;
using GaokaoPoetryPlugin.Services;

namespace GaokaoPoetryPlugin.Components;

[ComponentInfo("12345678-1234-1234-1234-123456789012", "高考古诗文", "随机展示高考必背古诗文名句")]
public partial class PoetryComponent : ComponentBase<PoetryComponentSettings>
{
    private readonly PoetryService _poetryService;
    private System.Timers.Timer? _timer;
    private bool _dataReady = false;
    private string? _currentMeta;
    private string _currentSentence = string.Empty;
    private double _metaBudget;
    private Size _availableSize = new(double.PositiveInfinity, double.PositiveInfinity);
    private TopLevel? _topLevel;

    /// <summary>
    /// 构造函数：通过 DI 注入 PoetryService。
    /// 如需自行创建实例（如设计时），可传入 null 使用默认 new。
    /// </summary>
    public PoetryComponent() : this(new PoetryService()) { }

    public PoetryComponent(PoetryService poetryService)
    {
        _poetryService = poetryService;
        InitializeComponent();
        Loaded += OnLoadedAsync;
        Unloaded += OnUnloaded;
        // 宿主给的可用尺寸变化时重新走一遍测量，从而重新判断副标题能否完整显示
        SizeChanged += (_, _) => InvalidateMeasure();
    }

    /// <summary>
    /// 宿主在测量阶段交给组件的可用尺寸，就是组件真正能占用的空间
    /// （含主窗口高度不足时的压缩）。记下来作为副标题是否放得下的依据。
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        AttachTopLevel();
        _availableSize = availableSize;
        UpdateMetaVisibility();
        return base.MeasureOverride(availableSize);
    }

    /// <summary>跟随宿主窗口尺寸变化重新测量（窗口比内容小时，组件并不会被重新排布）。</summary>
    private void AttachTopLevel()
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (ReferenceEquals(topLevel, _topLevel))
            return;

        if (_topLevel != null)
            _topLevel.SizeChanged -= OnTopLevelSizeChanged;

        _topLevel = topLevel;
        if (_topLevel != null)
            _topLevel.SizeChanged += OnTopLevelSizeChanged;
    }

    private void OnTopLevelSizeChanged(object? sender, SizeChangedEventArgs e) => InvalidateMeasure();

    private async void OnLoadedAsync(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        AttachTopLevel();
        await LoadDataAsync();
        _dataReady = true;
        RefreshPoetry();
        StartTimer();

        if (Settings != null)
            Settings.PropertyChanged += OnSettingsPropertyChanged;
    }

    /// <summary>
    /// 加载数据：优先嵌入资源，失败后尝试网络回退。
    /// </summary>
    private async Task LoadDataAsync()
    {
        // 0. 背诵篇目数据（与主数据相互独立，失败不影响主数据）
        _poetryService.LoadRecitationFromEmbeddedResource();

        // 1. 尝试嵌入资源（离线模式）
        var ok = _poetryService.LoadFromEmbeddedResource();
        if (ok) return;

        // 2. 网络回退
        ok = await _poetryService.LoadFromNetworkAsync();
        if (ok) return;

        // 3. 全部失败 — 在下次 Refresh 时显示错误
    }

    private void OnUnloaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _timer?.Stop();
        _timer?.Dispose();
        _timer = null;

        if (Settings != null)
            Settings.PropertyChanged -= OnSettingsPropertyChanged;

        if (_topLevel != null)
        {
            _topLevel.SizeChanged -= OnTopLevelSizeChanged;
            _topLevel = null;
        }
    }

    private void OnSettingsPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(PoetryComponentSettings.IntervalSeconds):
                Dispatcher.UIThread.Invoke(() =>
                {
                    _timer?.Stop();
                    _timer?.Dispose();
                    StartTimer();
                });
                break;
            case nameof(PoetryComponentSettings.BookRequiredUp):
            case nameof(PoetryComponentSettings.BookRequiredDown):
            case nameof(PoetryComponentSettings.BookSelectiveUp):
            case nameof(PoetryComponentSettings.BookSelectiveMiddle):
            case nameof(PoetryComponentSettings.BookSelectiveDown):
            case nameof(PoetryComponentSettings.BookOther):
            case nameof(PoetryComponentSettings.ShowOnlyRecitation):
                Dispatcher.UIThread.Invoke(() => RefreshPoetry());
                break;
            default:
                Dispatcher.UIThread.Invoke(() => RefreshPoetry());
                break;
        }
    }

    private void StartTimer()
    {
        _timer?.Stop();
        _timer?.Dispose();
        _timer = new System.Timers.Timer((Settings?.IntervalSeconds ?? 30) * 1000);
        _timer.Elapsed += (_, _) => Dispatcher.UIThread.Invoke(() => RefreshPoetry());
        _timer.AutoReset = true;
        _timer.Start();
    }

    private void RefreshPoetry()
    {
        if (Settings == null)
            return;

        // 显示错误状态
        if (!_dataReady || !_poetryService.IsLoaded)
        {
            var error = _poetryService.LastError;
            SetStatus(string.IsNullOrEmpty(error)
                ? "⏳ 正在加载数据..."
                : $"❌ 数据加载失败\n{error}");
            return;
        }

        var allowed = Settings.GetAllowedBooks();
        if (allowed.Count == 0)
        {
            SetStatus("请至少选择一个册别");
            return;
        }

        var item = _poetryService.GetRandom(allowed, Settings.ShowOnlyRecitation);
        if (item == null)
        {
            if (Settings.ShowOnlyRecitation)
                SetStatus(_poetryService.RecitationCount == 0
                    ? "背诵篇目数据未加载"
                    : "暂无匹配的背诵篇目条目\n请检查册别筛选");
            else
                SetStatus("暂无匹配的古诗文条目");
            return;
        }

        var sentence = item.content.Length > 0 ? item.content[0] : "";

        // 构建副标题信息行
        var parts = new List<string>();
        if (Settings.ShowAuthor && !string.IsNullOrEmpty(item.author))
            parts.Add(item.author);
        if (Settings.ShowTitle && !string.IsNullOrEmpty(item.title))
            parts.Add("《" + item.title + "》");
        if (Settings.ShowBook && !string.IsNullOrEmpty(item.book))
            parts.Add("[" + item.book + "]");

        var meta = parts.Count == 0 ? null : "—— " + string.Join(" · ", parts);
        SetDisplay(sentence, meta);
    }

    /// <summary>
    /// 主句作为标题突出显示，作者 / 篇目 / 课本来源作为弱化的副标题。
    /// 副标题为空或宽度放不下时整个隐藏，避免留下空行或截断的字。
    /// </summary>
    private void SetDisplay(string sentence, string? meta)
    {
        if (Settings == null)
            return;

        // 字号上限 45：再大在常见组件尺寸下会被裁切
        var fontSize = Math.Clamp(Settings.FontSize, 8, 45);

        PoetrySentenceTextBlock.Text = sentence;
        PoetrySentenceTextBlock.FontSize = fontSize;
        PoetrySentenceTextBlock.TextAlignment = ToTextAlignment(Settings.SentenceAlignIndex);
        ApplyForeground(PoetrySentenceTextBlock, Settings.SentenceColor);
        _currentSentence = sentence;

        // 行间距跟着主字号走：小字号不会太松，大字号也不会贴在一起
        PoetryMetaTextBlock.Margin = new Avalonia.Thickness(0, Math.Clamp(fontSize * 0.16, 2, 9), 0, 0);
        PoetryMetaTextBlock.FontSize = Settings.MetaFontSize > 0
            ? Math.Clamp(Settings.MetaFontSize, 6, 45)
            : Math.Round(Math.Max(9, fontSize * 0.58));
        PoetryMetaTextBlock.TextAlignment = ToTextAlignment(Settings.MetaAlignIndex);
        PoetryMetaTextBlock.Opacity = Math.Clamp(Settings.MetaOpacity, 0, 1);
        ApplyForeground(PoetryMetaTextBlock, Settings.MetaColor);

        // 副标题的宽度上限 = 主句自身宽度。StackPanel 的宽度取子元素最大值，
        // 若副标题不设上限，它会顶宽整个组件、超出宿主可见区域后被硬裁切。
        _metaBudget = MeasureText(
            PoetrySentenceTextBlock,
            sentence,
            double.PositiveInfinity,
            TextWrapping.NoWrap).Width;
        PoetryMetaTextBlock.MaxWidth = _metaBudget > 0 ? _metaBudget : double.PositiveInfinity;

        _currentMeta = string.IsNullOrEmpty(meta) ? null : meta;
        PoetryMetaTextBlock.Text = _currentMeta ?? string.Empty;
        UpdateMetaVisibility();
    }

    /// <summary>状态 / 错误提示：只占用主句位置，不显示副标题。</summary>
    private void SetStatus(string text) => SetDisplay(text, null);

    /// <summary>
    /// 副标题放不下（宽度超限，或加上主句后高度超出组件可用高度）时整行隐藏，
    /// 不做省略号。隐藏后该行不参与布局，古诗文正文自动回到垂直居中位置。
    /// </summary>
    private void UpdateMetaVisibility()
    {
        if (string.IsNullOrEmpty(_currentMeta))
        {
            if (PoetryMetaTextBlock.IsVisible)
                PoetryMetaTextBlock.IsVisible = false;
            return;
        }

        // 组件可用空间：优先用宿主给的测量约束，其次用上一趟排布的尺寸
        var availW = _availableSize.Width;
        var availH = _availableSize.Height;
        if (double.IsInfinity(availW) && Bounds.Width > 1)
            availW = Bounds.Width;
        if (double.IsInfinity(availH) && Bounds.Height > 1)
            availH = Bounds.Height;

        // 去掉外层 Margin(8,4)
        if (!double.IsInfinity(availW))
            availW -= 16;
        if (!double.IsInfinity(availH))
            availH -= 8;

        // 宿主窗口的可见底线才是真正的硬边界：窗口比组件内容小时，ClassIsland
        // 不会重新排布组件，文字会被窗口边缘直接裁掉。
        if (_topLevel != null)
        {
            var origin = this.TranslatePoint(new Point(0, 0), _topLevel);
            if (origin.HasValue)
            {
                var remaining = _topLevel.ClientSize.Height - origin.Value.Y;
                if (remaining > 0)
                    availH = double.IsInfinity(availH) ? remaining : Math.Min(availH, remaining);
            }
        }

        // 主句若被宿主压窄（换行），可用宽度以它实际排布到的宽度为准
        var budget = _metaBudget;
        if (!double.IsInfinity(availW) && availW > 1)
            budget = budget > 1 ? Math.Min(budget, availW) : availW;

        var metaSize = MeasureText(PoetryMetaTextBlock, _currentMeta, double.PositiveInfinity, TextWrapping.NoWrap);
        var fitsWidth = budget <= 1 || metaSize.Width <= budget + 0.5;

        var fitsHeight = true;
        if (!double.IsInfinity(availH) && availH > 1)
        {
            var sentenceHeight = MeasureText(
                PoetrySentenceTextBlock,
                _currentSentence,
                double.IsInfinity(availW) ? double.PositiveInfinity : Math.Max(1, availW),
                PoetrySentenceTextBlock.TextWrapping).Height;
            var needHeight = sentenceHeight + PoetryMetaTextBlock.Margin.Top + metaSize.Height;
            fitsHeight = needHeight <= availH + 0.5;
        }

        // 宽度还未知时只按高度判断；两者都未知则先按可显示处理，等宿主给出约束后自动重算
        var fits = fitsHeight && (budget <= 1 || fitsWidth);
        if (PoetryMetaTextBlock.IsVisible != fits)
            PoetryMetaTextBlock.IsVisible = fits;
    }

    private static TextAlignment ToTextAlignment(int index) => index switch
    {
        1 => TextAlignment.Center,
        2 => TextAlignment.Right,
        _ => TextAlignment.Left,
    };

    /// <summary>颜色留空时清掉本地值，回落到主题前景色。</summary>
    private static void ApplyForeground(TextBlock block, string? hex)
    {
        if (!string.IsNullOrWhiteSpace(hex) && Color.TryParse(hex.Trim(), out var color))
            block.Foreground = new SolidColorBrush(color);
        else
            block.ClearValue(TextBlock.ForegroundProperty);
    }

    /// <summary>用与 TextBlock 相同的排版引擎量出文本排布后的尺寸（DIP）。</summary>
    private static Size MeasureText(TextBlock block, string? text, double maxWidth, TextWrapping wrapping)
    {
        if (string.IsNullOrEmpty(text))
            return default;

        var typeface = new Typeface(block.FontFamily, block.FontStyle, block.FontWeight, block.FontStretch);
        var layout = new TextLayout(
            text: text,
            typeface: typeface,
            fontSize: block.FontSize,
            foreground: Brushes.White,
            textAlignment: block.TextAlignment,
            textWrapping: wrapping,
            textTrimming: null,
            textDecorations: null,
            flowDirection: FlowDirection.LeftToRight,
            maxWidth: double.IsInfinity(maxWidth) ? double.PositiveInfinity : Math.Max(1, maxWidth),
            maxHeight: double.PositiveInfinity);

        return new Size(layout.WidthIncludingTrailingWhitespace, layout.Height);
    }
}
