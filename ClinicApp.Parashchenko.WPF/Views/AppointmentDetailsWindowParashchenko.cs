namespace ClinicApp.Parashchenko.WPF.Views;

public class AppointmentDetailsWindowParashchenko : ClinicWindow
{
    public AppointmentDetailsWindowParashchenko(Visit v):base($"Приём № {v.Id}")
    {
        Add(LabelText($"{v.Service} • {v.Starts:dd.MM.yyyy HH:mm}",true),
            LabelText(v.Patient),LabelText(v.Doctor),
            LabelText($"{v.TotalAmount:N2} ₽ • {(v.IsPaid?"Оплачено":"Не оплачено")}",true));
        if(v.Diagnosis.Length==0) Add(LabelText("Медицинская запись пока не заполнена."));
        else Add(LabelText("Диагноз",true),LabelText(v.Diagnosis),LabelText("Заключение",true),
            LabelText(v.Conclusion),LabelText("Рекомендации",true),LabelText(v.Recommendations));
    }
}
