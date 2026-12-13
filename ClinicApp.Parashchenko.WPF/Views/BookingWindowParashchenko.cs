namespace ClinicApp.Parashchenko.WPF.Views;

public class BookingWindowParashchenko : ClinicWindow
{
    public BookingWindowParashchenko(Doctor d,Service? selected) : base("Запись на приём")
    {
        Add(LabelText(d.Name,true),LabelText(d.Specialty));
        var services=ServiceService.GetAll(d.Id);
        var service=Choices("Услуга",services);
        if(selected!=null)service.SelectedItem=services.FirstOrDefault(s=>s.Id==selected.Id);
        var days=BookingService.Slots(d.Id).GroupBy(x=>x.Starts.Date).ToList();
        if(days.Count==0 || services.Count==0)
        {
            Add(LabelText("Нет доступных услуг или свободного времени."));
            return;
        }
        var date=Choices("Дата",days.Select(g=>g.Key.ToString("dd.MM.yyyy • dddd")));
        var time=Choices("Свободное время",days[0]);
        date.SelectionChanged+=(_,_)=>{
            time.ItemsSource=days[date.SelectedIndex]; time.SelectedIndex=0;
        };
        Add(Btn("Записаться и перейти к оплате",()=>{
            if(service.SelectedItem is not Service s || time.SelectedItem is not Slot slot)
                throw new InvalidOperationException("Выберите услугу и время.");
            int id=BookingService.Book(d.Id,s,slot.Id);
            Open(new PaymentWindowParashchenko(id,s.Price));
            Close();
        },true),LabelText("Запись сохраняется сразу. Вернуться к оплате можно из истории приёмов."));
    }
}
