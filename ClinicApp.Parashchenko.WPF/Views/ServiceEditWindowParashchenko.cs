namespace ClinicApp.Parashchenko.WPF.Views;

public class ServiceEditWindowParashchenko : Editor
{
    public ServiceEditWindowParashchenko(Service? item):base(item==null?"Новая услуга":"Изменить услугу")
    {
        var name=Field("Название",item?.Name??"");
        var category=Field("Категория",item?.Category??"");
        var desc=Field("Описание",item?.Description??"");
        var price=Field("Цена, ₽",item?.Price.ToString()??"");
        var minutes=Field("Длительность, мин",item?.DurationMin.ToString()??"30");
        var photo=Photos("Services",item?.PhotoPath??"");
        Add(Btn("Сохранить",()=>{
            if(!decimal.TryParse(price.Text,out var value)||value<0||value>99999999.99m||
                !int.TryParse(minutes.Text,out int duration)||duration<=0)
                throw new InvalidOperationException("Проверьте цену и длительность.");
            var s=new Service{Id=item?.Id??0,Name=Required(name),Category=Required(category),
                Description=Required(desc),Price=value,DurationMin=duration,PhotoPath=SelectedPhoto(photo)};
            if(item==null)ServiceService.Insert(s);else ServiceService.Update(s);
            Close();
        },true));
    }
}
