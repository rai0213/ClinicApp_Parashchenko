namespace ClinicApp.Parashchenko.WPF.Views;

public static class Ui
{
    public static readonly Brush Blue=ColorOf("#144E88"), Pale=ColorOf("#BEDAF4"), Orange=ColorOf("#FF6E00");
    public static Brush ColorOf(string hex) => (Brush)new BrushConverter().ConvertFromString(hex)!;
    public static TextBlock LabelText(string text,bool bold=false) => new()
    {
        Text=text,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(5,5,5,8),
        Foreground=bold?Blue:ColorOf("#232E3E"),FontWeight=bold?FontWeights.Bold:FontWeights.Normal
    };
    public static void Try(Action action)
    {
        try { action(); }
        catch(Exception ex)
        {
            MessageBox.Show(ex switch {
                PostgresException {SqlState:"23505"} => "Такие данные уже есть. Проверьте логин, почту или время.",
                PostgresException {SqlState:"23503"} => "Элемент используется в записях. Удаление невозможно.",
                PostgresException {SqlState:"22001"} => "Слишком длинное значение поля.",
                NpgsqlException => "Ошибка PostgreSQL. Проверьте подключение и структуру базы.",
                _ => ex.Message
            },"Здоровье+");
        }
    }
    public static Button Btn(string text,Action action,bool accent=false)
    {
        var b=new Button {Content=text,Background=accent?Orange:Blue,Foreground=Brushes.White,
            Padding=new Thickness(14,9,14,9), Margin=new Thickness(5), BorderThickness=new Thickness(0),
            Cursor=System.Windows.Input.Cursors.Hand};
        b.Click+=(_,_)=>Try(action);
        return b;
    }
    public static StackPanel Stack(params UIElement[] elements)
    {
        var p=new StackPanel();
        foreach(var x in elements)p.Children.Add(x);
        return p;
    }
    public static WrapPanel Row(params UIElement[] elements)
    {
        var p=new WrapPanel();
        foreach(var x in elements)p.Children.Add(x);
        return p;
    }
    public static Border Card(UIElement content) => new()
    {
        Child=content,Background=Brushes.White,Padding=new Thickness(14),Margin=new Thickness(10),
        CornerRadius=new CornerRadius(14),BorderBrush=Pale,BorderThickness=new Thickness(1),
        Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=12,ShadowDepth=3,Opacity=.14}
    };
    public static ImageSource? Photo(string path)
    {
        try
        {
            var file=Path.GetFullPath(path,AppContext.BaseDirectory);
            if(!file.StartsWith(Path.Combine(AppContext.BaseDirectory,"Assets","Images")+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)
                || !File.Exists(file))return null;
            var img=new BitmapImage();
            img.BeginInit();img.CacheOption=BitmapCacheOption.OnLoad;
            img.DecodePixelWidth=720;img.UriSource=new Uri(file);img.EndInit();img.Freeze();
            return img;
        }
        catch {return null;}
    }
    public static FrameworkElement Picture(string path,bool round=false)
    {
        if(Photo(path) is not {} image)return LabelText("Фото недоступно");
        if(round)return new System.Windows.Shapes.Ellipse{Width=144,Height=144,Fill=new ImageBrush(image){Stretch=Stretch.UniformToFill}};
        return new Border{Height=190,CornerRadius=new CornerRadius(10),Background=new ImageBrush(image){Stretch=Stretch.UniformToFill}};
    }
}

public class ClinicWindow : Window
{
    protected readonly StackPanel Body=Stack();
    protected ClinicWindow(string heading,int width=850)
    {
        Title=GetType().Name;
        FontFamily=new FontFamily(new Uri("pack://application:,,,/"),"/ClinicApp.Parashchenko.WPF;component/Assets/Fonts/#Montserrat");
        FontSize=26;
        Width=Math.Min(width,SystemParameters.WorkArea.Width);
        Height=Math.Min(860,SystemParameters.WorkArea.Height);
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        Body.Margin=new Thickness(24);
        var title=LabelText(heading,true);title.FontSize=36;
        Add(title);
        Content=new ScrollViewer{Content=Body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
    }
    protected void Add(params UIElement[] items){foreach(var x in items) Body.Children.Add(x);}
    protected TextBox Field(string caption,string value="")
    {
        var box=new TextBox{Text=value,Padding=new Thickness(7),Margin=new Thickness(5),BorderBrush=Blue};
        Add(LabelText(caption),box);
        return box;
    }
    protected ComboBox Choices(string caption,System.Collections.IEnumerable values)
    {
        var box=new ComboBox{ItemsSource=values,SelectedIndex=0,Margin=new Thickness(5),Padding=new Thickness(7)};
        Add(LabelText(caption),box);
        return box;
    }
    protected void Open(Window window){window.Owner=this;window.ShowDialog();}
}
