namespace ClinicApp.Parashchenko.WPF.Views;

public class DoctorEditWindowParashchenko : Editor
{
    public DoctorEditWindowParashchenko(Doctor? item):base(item==null?"Новый врач":"Изменить врача")
    {
        var last=Field("Фамилия",item?.LastName??"");
        var first=Field("Имя",item?.FirstName??"");
        var middle=Field("Отчество (если есть)",item?.MiddleName??"");
        var specialty=Field("Специальность",item?.Specialty??"");
        var qual=Field("Квалификация",item?.Qualification??"");
        var years=Field("Стаж, лет",item?.ExperienceYears.ToString()??"0");
        var desc=Field("Описание",item?.Description??"");
        var photo=Photos("Doctors",item?.PhotoPath??"");
        Add(LabelText("Оказываемые услуги",true));
        var selected=item==null?new HashSet<int>():ServiceService.GetAll(item.Id).Select(x=>x.Id).ToHashSet();
        var checks=new Dictionary<int,CheckBox>();
        foreach(var s in ServiceService.GetAll())
        {
            checks[s.Id]=new CheckBox{Content=s.Name,IsChecked=selected.Contains(s.Id),Margin=new Thickness(6)};
            Add(checks[s.Id]);
        }
        Add(Btn("Сохранить",()=>{
            if(!int.TryParse(years.Text,out int experience)||experience<0)
                throw new InvalidOperationException("Укажите стаж целым неотрицательным числом.");
            var d=new Doctor{Id=item?.Id??0,LastName=Required(last),FirstName=Required(first),
                MiddleName=middle.Text.Trim(),Specialty=Required(specialty),Qualification=qual.Text.Trim(),
                ExperienceYears=experience,Description=desc.Text.Trim(),PhotoPath=SelectedPhoto(photo)};
            var ids=checks.Where(x=>x.Value.IsChecked==true).Select(x=>x.Key).ToArray();
            if(item==null)DoctorService.Insert(d,ids);else DoctorService.Update(d,ids);
            Close();
        },true));
    }
}
