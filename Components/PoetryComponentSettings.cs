using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GaokaoPoetryPlugin.Components;

/// <summary>
/// 插件设置：轮播间隔、显示选项、册别筛选。
/// </summary>
public class PoetryComponentSettings : INotifyPropertyChanged
{
    // ---- 轮播 & 显示设置 ----
    private int _intervalSeconds = 30;
    private bool _showAuthor = true;
    private bool _showTitle = true;
    private bool _showBook = true;
    private double _fontSize = 14;
    private bool _showOnlyRecitation = false;
    private double _metaFontSize = 0;
    private int _sentenceAlignIndex = 0;
    private int _metaAlignIndex = 2;
    private string _sentenceColor = "";
    private string _metaColor = "";
    private double _metaOpacity = 0.65;

    public int IntervalSeconds
    {
        get => _intervalSeconds;
        set { _intervalSeconds = value; OnPropertyChanged(); }
    }

    public bool ShowAuthor
    {
        get => _showAuthor;
        set { _showAuthor = value; OnPropertyChanged(); }
    }

    public bool ShowTitle
    {
        get => _showTitle;
        set { _showTitle = value; OnPropertyChanged(); }
    }

    /// <summary>副标题中是否保留课本来源（如「[必修上]」）。</summary>
    public bool ShowBook
    {
        get => _showBook;
        set { _showBook = value; OnPropertyChanged(); }
    }

    public double FontSize
    {
        get => _fontSize;
        set { _fontSize = value; OnPropertyChanged(); }
    }

    /// <summary>副标题（作者 / 篇目 / 册别）字号；为 0 时按主字号的 0.58 倍自动计算。</summary>
    public double MetaFontSize
    {
        get => _metaFontSize;
        set { _metaFontSize = value; OnPropertyChanged(); }
    }

    /// <summary>主句对齐方式：0 左对齐、1 居中、2 右对齐。</summary>
    public int SentenceAlignIndex
    {
        get => _sentenceAlignIndex;
        set { _sentenceAlignIndex = value; OnPropertyChanged(); }
    }

    /// <summary>副标题对齐方式：0 左对齐、1 居中、2 右对齐。</summary>
    public int MetaAlignIndex
    {
        get => _metaAlignIndex;
        set { _metaAlignIndex = value; OnPropertyChanged(); }
    }

    /// <summary>主句颜色（#RRGGBB / #AARRGGBB）；留空表示跟随主题。</summary>
    public string SentenceColor
    {
        get => _sentenceColor;
        set { _sentenceColor = value ?? ""; OnPropertyChanged(); }
    }

    /// <summary>副标题颜色（#RRGGBB / #AARRGGBB）；留空表示跟随主题。</summary>
    public string MetaColor
    {
        get => _metaColor;
        set { _metaColor = value ?? ""; OnPropertyChanged(); }
    }

    /// <summary>副标题整体透明度（0–1），在颜色之上再弱化一层。</summary>
    public double MetaOpacity
    {
        get => _metaOpacity;
        set { _metaOpacity = value; OnPropertyChanged(); }
    }

    /// <summary>仅展示高考背诵篇目（含指定段落）。</summary>
    public bool ShowOnlyRecitation
    {
        get => _showOnlyRecitation;
        set { _showOnlyRecitation = value; OnPropertyChanged(); }
    }

    // ---- 册别筛选 ----
    // 使用字典集中管理，减少样板代码；保留独立属性以兼容 XAML 绑定

    private readonly Dictionary<string, bool> _bookFilters = new()
    {
        ["必修上"] = true,
        ["必修下"] = true,
        ["选择性必修上"] = true,
        ["选择性必修中"] = true,
        ["选择性必修下"] = true,
        ["其他"] = true,
    };

    public bool BookRequiredUp
    {
        get => _bookFilters["必修上"];
        set { _bookFilters["必修上"] = value; OnPropertyChanged(); }
    }

    public bool BookRequiredDown
    {
        get => _bookFilters["必修下"];
        set { _bookFilters["必修下"] = value; OnPropertyChanged(); }
    }

    public bool BookSelectiveUp
    {
        get => _bookFilters["选择性必修上"];
        set { _bookFilters["选择性必修上"] = value; OnPropertyChanged(); }
    }

    public bool BookSelectiveMiddle
    {
        get => _bookFilters["选择性必修中"];
        set { _bookFilters["选择性必修中"] = value; OnPropertyChanged(); }
    }

    public bool BookSelectiveDown
    {
        get => _bookFilters["选择性必修下"];
        set { _bookFilters["选择性必修下"] = value; OnPropertyChanged(); }
    }

    public bool BookOther
    {
        get => _bookFilters["其他"];
        set { _bookFilters["其他"] = value; OnPropertyChanged(); }
    }

    /// <summary>获取当前勾选的册别列表。</summary>
    public List<string> GetAllowedBooks()
    {
        var list = new List<string>();
        foreach (var (book, enabled) in _bookFilters)
            if (enabled) list.Add(book);
        return list;
    }

    /// <summary>检查是否所有册别都被选中。</summary>
    public bool AllBooksSelected =>
        _bookFilters.Values.All(v => v);

    // ---- INotifyPropertyChanged ----

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
