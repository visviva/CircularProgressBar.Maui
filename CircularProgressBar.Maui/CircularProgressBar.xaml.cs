namespace CircularProgressBar.Maui;

public partial class CircularProgressBar : ContentView
{
    public static readonly BindableProperty CenterContentProperty = BindableProperty.Create(
        nameof(CenterContent),
        typeof(View),
        typeof(CircularProgressBar)
    );

    public static readonly BindableProperty RingThicknessProperty = BindableProperty.Create(
        nameof(RingThickness),
        typeof(float),
        typeof(CircularProgressBar),
        8.0f,
        propertyChanged: OnRingPropertiesChanged
    );

    public static readonly BindableProperty RingSpacingProperty = BindableProperty.Create(
        nameof(RingSpacing),
        typeof(float),
        typeof(CircularProgressBar),
        4.0f,
        propertyChanged: OnRingPropertiesChanged
    );

    public static readonly BindableProperty StartAngleProperty = BindableProperty.Create(
        nameof(StartAngle),
        typeof(float),
        typeof(CircularProgressBar),
        90.0f,
        propertyChanged: OnRingPropertiesChanged
    );

    public static readonly BindableProperty DisabledOpacityProperty = BindableProperty.Create(
        nameof(DisabledOpacity),
        typeof(float),
        typeof(CircularProgressBar),
        0.38f,
        propertyChanged: OnRingPropertiesChanged
    );

    public static readonly BindableProperty InnerTrackColorProperty = BindableProperty.Create(
        nameof(InnerTrackColor),
        typeof(Color),
        typeof(CircularProgressBar),
        Colors.DarkSlateGrey,
        propertyChanged: OnRingPropertiesChanged
    );

    public static readonly BindableProperty InnerProgressColorProperty = BindableProperty.Create(
        nameof(InnerProgressColor),
        typeof(Color),
        typeof(CircularProgressBar),
        Colors.DeepSkyBlue,
        propertyChanged: OnRingPropertiesChanged
    );

    public static readonly BindableProperty OuterTrackColorProperty = BindableProperty.Create(
        nameof(OuterTrackColor),
        typeof(Color),
        typeof(CircularProgressBar),
        Colors.DarkSlateGrey,
        propertyChanged: OnRingPropertiesChanged
    );

    public static readonly BindableProperty OuterProgressColorProperty = BindableProperty.Create(
        nameof(OuterProgressColor),
        typeof(Color),
        typeof(CircularProgressBar),
        Colors.DeepSkyBlue,
        propertyChanged: OnRingPropertiesChanged
    );

    public static readonly BindableProperty TrackColorProperty = BindableProperty.Create(
        nameof(TrackColor),
        typeof(Color),
        typeof(CircularProgressBar),
        Colors.DarkSlateGrey,
        propertyChanged: OnLegacyTrackColorChanged
    );

    public static readonly BindableProperty ProgressColorProperty = BindableProperty.Create(
        nameof(ProgressColor),
        typeof(Color),
        typeof(CircularProgressBar),
        Colors.DeepSkyBlue,
        propertyChanged: OnLegacyProgressColorChanged
    );

    public static readonly BindableProperty InnerProgressProperty = BindableProperty.Create(
        nameof(InnerProgress),
        typeof(float),
        typeof(CircularProgressBar),
        0.0f,
        propertyChanged: OnRingProgressChanged
    );

    public static readonly BindableProperty OuterProgressProperty = BindableProperty.Create(
        nameof(OuterProgress),
        typeof(float),
        typeof(CircularProgressBar),
        0.0f,
        propertyChanged: OnRingProgressChanged
    );

    private static readonly BindablePropertyKey ContentDiameterPropertyKey = BindableProperty.CreateReadOnly(
        nameof(ContentDiameter),
        typeof(float),
        typeof(CircularProgressBar),
        0.0f
    );

    public static readonly BindableProperty ContentDiameterProperty =
        ContentDiameterPropertyKey.BindableProperty;

    private static readonly BindablePropertyKey CenterContentMaxPropertyKey = BindableProperty.CreateReadOnly(
        nameof(CenterContentMax),
        typeof(double),
        typeof(CircularProgressBar),
        0.0
    );

    public static readonly BindableProperty CenterContentMaxProperty =
        CenterContentMaxPropertyKey.BindableProperty;

    private CircularProgressBarDrawable? _drawable;
    private GraphicsView? _graphicsView;

    public CircularProgressBar()
    {
        PropertyChanged += OnViewPropertyChanged;

        InitializeComponent();
        ControlTemplate = Resources["CircularProgressBarTemplate"] as ControlTemplate;
    }

    public View? CenterContent
    {
        get => (View?)GetValue(CenterContentProperty);
        set => SetValue(CenterContentProperty, value);
    }

    public float RingThickness
    {
        get => (float)GetValue(RingThicknessProperty);
        set => SetValue(RingThicknessProperty, value);
    }

    public float RingSpacing
    {
        get => (float)GetValue(RingSpacingProperty);
        set => SetValue(RingSpacingProperty, value);
    }

    public float StartAngle
    {
        get => (float)GetValue(StartAngleProperty);
        set => SetValue(StartAngleProperty, value);
    }

    public float DisabledOpacity
    {
        get => (float)GetValue(DisabledOpacityProperty);
        set => SetValue(DisabledOpacityProperty, value);
    }

    public Color InnerTrackColor
    {
        get => (Color)GetValue(InnerTrackColorProperty);
        set => SetValue(InnerTrackColorProperty, value);
    }

    public Color InnerProgressColor
    {
        get => (Color)GetValue(InnerProgressColorProperty);
        set => SetValue(InnerProgressColorProperty, value);
    }

    public Color OuterTrackColor
    {
        get => (Color)GetValue(OuterTrackColorProperty);
        set => SetValue(OuterTrackColorProperty, value);
    }

    public Color OuterProgressColor
    {
        get => (Color)GetValue(OuterProgressColorProperty);
        set => SetValue(OuterProgressColorProperty, value);
    }

    public Color TrackColor
    {
        get => (Color)GetValue(TrackColorProperty);
        set => SetValue(TrackColorProperty, value);
    }

    public Color ProgressColor
    {
        get => (Color)GetValue(ProgressColorProperty);
        set => SetValue(ProgressColorProperty, value);
    }

    public float InnerProgress
    {
        get => (float)GetValue(InnerProgressProperty);
        set => SetValue(InnerProgressProperty, value);
    }

    public float OuterProgress
    {
        get => (float)GetValue(OuterProgressProperty);
        set => SetValue(OuterProgressProperty, value);
    }

    public float ContentDiameter => (float)GetValue(ContentDiameterProperty);

    public double CenterContentMax => (double)GetValue(CenterContentMaxProperty);

    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _graphicsView = GetTemplateChild("GraphicsView") as GraphicsView;
        ReplaceDrawable();
    }

    private static void OnRingPropertiesChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is CircularProgressBar view)
        {
            view.ReplaceDrawable();
        }
    }

    private static void OnLegacyTrackColorChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is CircularProgressBar view && newValue is Color color)
        {
            view.InnerTrackColor = color;
            view.OuterTrackColor = color;
        }
    }

    private static void OnLegacyProgressColorChanged(
        BindableObject bindable,
        object oldValue,
        object newValue
    )
    {
        if (bindable is CircularProgressBar view && newValue is Color color)
        {
            view.InnerProgressColor = color;
            view.OuterProgressColor = color;
        }
    }

    private static void OnRingProgressChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is CircularProgressBar view)
        {
            view.UpdateDrawable();
        }
    }

    private void UpdateDrawable()
    {
        if (_drawable is null)
        {
            return;
        }

        _drawable.InnerProgress = InnerProgress;
        _drawable.OuterProgress = OuterProgress;
        _drawable.IsEnabled = IsEnabled;
        _graphicsView?.Invalidate();
    }

    private void ReplaceDrawable()
    {
        if (_graphicsView is null)
        {
            return;
        }

        if (_drawable is not null)
        {
            _drawable.ContentDiameterChanged -= OnContentDiameterChanged;
        }

        _drawable = new CircularProgressBarDrawable(
            new RingProperties(
                RingThickness,
                RingSpacing,
                StartAngle,
                DisabledOpacity,
                InnerTrackColor,
                InnerProgressColor,
                OuterTrackColor,
                OuterProgressColor
            )
        );

        _drawable.ContentDiameterChanged += OnContentDiameterChanged;
        _graphicsView.Drawable = _drawable;
        UpdateDrawable();
    }

    private void OnViewPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(IsEnabled))
        {
            UpdateDrawable();
        }
    }

    private void OnContentDiameterChanged(float contentDiameter)
    {
        Dispatcher.Dispatch(() =>
        {
            SetValue(ContentDiameterPropertyKey, contentDiameter);
            SetValue(CenterContentMaxPropertyKey, (double)contentDiameter);
        });
    }
}
