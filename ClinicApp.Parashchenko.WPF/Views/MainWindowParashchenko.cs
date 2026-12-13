namespace ClinicApp.Parashchenko.WPF.Views;

public class MainWindowParashchenko : ClinicWindow
{
    readonly StackPanel menu=Stack();
    readonly WrapPanel cards=Row();
    readonly StackPanel upcoming=Stack();
    readonly TextBox search=new(){Width=260,Padding=new Thickness(7),Margin=new Thickness(5)};
    readonly ComboBox category=new(){Margin=new Thickness(5)}, sort=new(){Margin=new Thickness(5)};
    List<Service> services=new();
    public MainWindowParashchenko() : base("Каталог услуг",1540)
    {
        WindowState=WindowState.Maximized;
        var scroll=(ScrollViewer)Content;
        Content=null;
        var layout=new DockPanel();
        var side=new ScrollViewer{Content=menu,Width=370,Background=Blue,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
        DockPanel.SetDock(side,Dock.Left);
        layout.Children.Add(side); layout.Children.Add(scroll);Content=layout;
        menu.Margin=new Thickness(12,28,12,16);
        var logo=LabelText("Здоровье+",true);logo.Foreground=Brushes.White;logo.FontSize=36;
        menu.Children.Add(logo);
        var who=LabelText(App.CurrentUser?.Name??"Гость"); who.Foreground=Pale;menu.Children.Add(who);
        void Link(string text,Action action,bool active=false)
        {
            var b=Btn(text,action,active); b.HorizontalContentAlignment=HorizontalAlignment.Left;
            menu.Children.Add(b);
        }
        Link("Услуги",Reload,true);
        Link("Врачи",()=>Open(new DoctorsWindowParashchenko()));
        if(App.CurrentUser?.Role=="patient")
        {
            Link("Профиль",()=>Open(new ProfileWindowParashchenko()));
            Link("История приёмов",()=>Open(new HistoryWindowParashchenko()));
        }
        if(App.CurrentUser?.Role=="admin")
        {
            Link("Админ-панель",()=>Open(new AdminWindowParashchenko()));
            Link("Изменить врачей",()=>Open(new AdminDoctorsWindowParashchenko()));
            Link("Расписание",()=>Open(new ScheduleWindowParashchenko()));
            Link("Все записи",()=>Open(new HistoryWindowParashchenko()));
        }
        Link(App.CurrentUser==null?"Войти":"Выйти",()=>{
            App.CurrentUser=null;
            var login=new LoginWindowParashchenko();
            Application.Current.MainWindow=login;login.Show();Close();
        });
        sort.ItemsSource=new[]{"По названию","Сначала дешевле","Сначала дороже"};sort.SelectedIndex=0;
        Add(upcoming,Row(LabelText("Поиск"),search,category,sort),cards);
        search.TextChanged+=(_,_)=>Try(Render);
        category.SelectionChanged+=(_,_)=>Try(Render);
        sort.SelectionChanged+=(_,_)=>Try(Render);
        Reload();
    }
    void Reload()
    {
        services=ServiceService.GetAll();
        category.ItemsSource=new[]{"Все категории"}.Concat(services.Select(s=>s.Category).Distinct()).ToList();
        category.SelectedIndex=0;
        RefreshVisit();
    }
    void RefreshVisit()
    {
        upcoming.Children.Clear();
        if(App.CurrentUser?.Role!="patient")return;
        // ИЗЮМИНКА: №18. Ближайшая запись текущего пациента.
        var next=HistoryService.GetHistory().Where(v=>v.Starts>DateTime.Now && v.Status!="cancelled").MinBy(v=>v.Starts);
        var panel=Card(LabelText(next==null?"У вас пока нет предстоящих приёмов":$"Ближайшая запись • {next.Starts:dd.MM.yyyy HH:mm}\n{next.Doctor}",true));
        panel.Background=Pale;
        upcoming.Children.Add(panel);
    }
    void Render()
    {
        cards.Children.Clear();
        var filtered=services.Where(s=>(category.SelectedIndex<=0 || s.Category==category.SelectedItem as string)
            && (s.Name+" "+s.Description).Contains(search.Text.Trim(),StringComparison.CurrentCultureIgnoreCase));
        if(sort.SelectedIndex==1) filtered=filtered.OrderBy(s=>s.Price);
        if(sort.SelectedIndex==2) filtered=filtered.OrderByDescending(s=>s.Price);
        foreach(var s in filtered)
        {
            var price=LabelText($"{s.Price:N2} ₽   •   {s.DurationMin} мин",true);
            var card=Card(Stack(Picture(s.PhotoPath),LabelText(s.Name,true),price,LabelText(s.Description),Btn("Подробнее",()=>Details(s))));
            card.Width=425;
            card.Cursor=System.Windows.Input.Cursors.Hand;
            card.MouseLeftButtonUp+=(_,_)=>Try(()=>Details(s));
            cards.Children.Add(card);
        }
        if(cards.Children.Count==0)cards.Children.Add(LabelText("Ничего не найдено. Измените поиск или категорию."));
    }
    void Details(Service s)=>Open(new ServiceDetailsWindowParashchenko(s));
    new void Open(Window w)
    {
        base.Open(w);
        if(App.CurrentUser?.Role=="admin") Reload();
        else RefreshVisit();
    }
}
