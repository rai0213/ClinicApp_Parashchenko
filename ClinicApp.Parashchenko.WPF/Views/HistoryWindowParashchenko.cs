namespace ClinicApp.Parashchenko.WPF.Views;

public class HistoryWindowParashchenko : ClinicWindow
{
    readonly StackPanel list=Stack();
    public HistoryWindowParashchenko() : base(App.CurrentUser?.Role=="admin"?"Все записи":"История приёмов",980)
    {
        Add(list);Reload();
    }
    void Reload()
    {
        list.Children.Clear();
        var visits=HistoryService.GetHistory();
        if(visits.Count==0)list.Children.Add(LabelText("Записей пока нет."));
        foreach(var v in visits)
        {
            var p=Stack(LabelText($"{v.Starts:dd.MM.yyyy HH:mm}  •  {v.Service}",true),LabelText(v.Doctor));
            if(App.CurrentUser?.Role=="admin")p.Children.Add(LabelText($"Пациент: {v.Patient}"));
            string state=v.Status switch {"cancelled"=>"Отменена","completed"=>"Завершена","paid"=>"Подтверждена",_=>"Запланирована"};
            p.Children.Add(LabelText($"{state}  •  {v.TotalAmount:N2} ₽  •  {(v.IsPaid?"Оплачено":"Не оплачено")}",true));
            if(v.Diagnosis.Length>0)
            {
                p.Children.Add(LabelText($"Диагноз: {v.Diagnosis}\nЗаключение: {v.Conclusion}\nРекомендации: {v.Recommendations}"));
            }
            if(!v.IsPaid && v.Status=="planned" && App.CurrentUser?.Role=="patient")
                p.Children.Add(Btn("Оплатить",()=>{Open(new PaymentWindowParashchenko(v.Id,v.TotalAmount));Reload();},true));
            p.Children.Add(Btn("Детали приёма",()=>Open(new AppointmentDetailsWindowParashchenko(v))));
            list.Children.Add(Card(p));
        }
    }
}
