namespace ClinicApp.Parashchenko.WPF.Views;

public class ScheduleWindowParashchenko : ClinicWindow
{
    public ScheduleWindowParashchenko() : base("Расписание")
    {
        App.RequireAdmin();
        var doctor=Choices("Врач",DoctorService.GetAll());
        var date=new DatePicker{SelectedDate=DateTime.Today.AddDays(1),DisplayDateStart=DateTime.Today};
        Add(LabelText("Дата"),date);
        var time=Field("Время (ЧЧ:ММ)","10:00");
        var slots=Choices("Свободные часы",Array.Empty<Slot>());
        void Refresh()
        {
            if(doctor.SelectedItem is Doctor d)slots.ItemsSource=BookingService.Slots(d.Id);
            slots.SelectedIndex=0;
        }
        doctor.SelectionChanged+=(_,_)=>Try(Refresh);
        Refresh();
        Add(Row(Btn("Добавить время",()=>{
            if(doctor.SelectedItem is Doctor d && date.SelectedDate is DateTime day &&
                TimeOnly.TryParseExact(time.Text,"HH:mm",out var hour))
                BookingService.AddSlot(d.Id,day.Date+hour.ToTimeSpan());
            else throw new InvalidOperationException("Проверьте врача, дату и время.");
            Refresh();
        },true),Btn("Убрать выбранное",()=>{
            if(slots.SelectedItem is Slot s && MessageBox.Show($"Убрать {s}?","Расписание",MessageBoxButton.YesNo)==MessageBoxResult.Yes)
                BookingService.RemoveSlot(s.Id);
            Refresh();
        })));
    }
}
