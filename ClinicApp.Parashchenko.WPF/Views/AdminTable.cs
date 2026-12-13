namespace ClinicApp.Parashchenko.WPF.Views;

using System.Windows.Data;
using System.Windows.Controls.Primitives;

public abstract class AdminTable<T> : ClinicWindow where T:class
{
    readonly DataGrid grid=new(){IsReadOnly=true,AutoGenerateColumns=false,Height=455,RowHeight=58,
        HeadersVisibility=DataGridHeadersVisibility.Column,SelectionMode=DataGridSelectionMode.Single,
        GridLinesVisibility=DataGridGridLinesVisibility.Horizontal,HorizontalGridLinesBrush=Pale,
        AlternatingRowBackground=ColorOf("#F2F8FF"),Background=Brushes.White};
    protected AdminTable(string title,Func<List<T>> read, Func<T?,Window> form,Action<T> delete,
        params (string caption,string property)[] columns):base(title,1250)
    {
        App.RequireAdmin();
        foreach(var (caption,property) in columns)
            grid.Columns.Add(new DataGridTextColumn{Header=caption,Binding=new Binding(property)});
        void Refresh()=>grid.ItemsSource=read();
        void Edit(T? item){Open(form(item));Refresh();}
        T Selected()=>grid.SelectedItem as T ?? throw new InvalidOperationException("Сначала выберите строку.");
        Add(grid,Row(Btn("Добавить",()=>Edit(null),true),Btn("Изменить",()=>Edit(Selected())),Btn("Удалить",()=>{
            var item=Selected();
            if(MessageBox.Show($"Удалить «{item}»?",Title,MessageBoxButton.YesNo)==MessageBoxResult.Yes)
            {delete(item);Refresh();}
        })));
        Refresh();
    }
}

public abstract class Editor : ClinicWindow
{
    protected Editor(string title):base(title)
    {
        App.RequireAdmin();
    }
    protected ComboBox Photos(string folder,string path)
    {
        var photos=Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Assets","Images",folder),"*.jpg")
            .Select(f=>$"Assets/Images/{folder}/{Path.GetFileName(f)}").ToList();
        var box=Choices("Фотография",photos);
        if(photos.Contains(path))box.SelectedItem=path;
        return box;
    }
    protected static string Required(TextBox box)=>!string.IsNullOrWhiteSpace(box.Text)?box.Text.Trim():
        throw new InvalidOperationException("Заполните обязательные поля.");
    protected static string SelectedPhoto(ComboBox box)=>box.SelectedItem as string ??
        throw new InvalidOperationException("Выберите фотографию.");
}
