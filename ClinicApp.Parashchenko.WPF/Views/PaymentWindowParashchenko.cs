namespace ClinicApp.Parashchenko.WPF.Views;

public class PaymentWindowParashchenko : ClinicWindow
{
    public PaymentWindowParashchenko(int id,decimal total) : base("Учебная оплата",710)
    {
        Add(LabelText($"Запись № {id}  •  {total:N2} ₽",true),
            LabelText("Списания денег не будет. Выберите тестовую карту."));
        var card=Choices("Демонстрационная карта",new[]{"•••• 4242  —  успешная оплата","•••• 0000  —  отказ банка"});
        Add(Btn("Оплатить",()=>{
            bool success=card.SelectedIndex==0;
            BookingService.Pay(id,success);
            MessageBox.Show(this,success?"Оплата прошла успешно. Запись видна в истории.":"Платёж отклонён. Попробуйте другую карту.",Title);
            if(success) DialogResult=true;
        },true));
    }
}
