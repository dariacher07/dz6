abstract class MedicalCard
{
    private Patient patient;
    private string analysis;
    private string disease;
    private DateTime creationDate;
    public MedicalCard(Patient patient, string analysis, string disease)
    {
        this.patient = patient;
        this.analysis = analysis;
        this.disease = disease;
        creationDate = DateTime.Now;
    }
    public Patient Patient
    {
        get
        {
            return patient;
        }
        set
        {
            patient = value;
        }
    }
    public string Analysis
    {
        get
        {
            return analysis;
        }
        set
        {
            analysis = value;
        }
    }
    public string Disease
    {
        get
        {
            return disease;
        }
        set
        {
            disease = value;
        }
    }
    public DateTime CreationDate
    {
        get
        {
            return creationDate;
        }
        set
        {
            creationDate = value;
        }
    }
    //virtual — ключевое слово для полиморфизма
    public virtual void DiseaseInfo(string newDisease) 
    {
        Disease = newDisease;
        Console.WriteLine("Болезнь обновлена.");
    }
    public virtual void AssignAnalysis(string newAnalysis)
    {
        Analysis = newAnalysis;
        Console.WriteLine("Анализы назначены");
    }
    public virtual void CreationDateInfo()
    {
        Console.WriteLine($"Карта создана: {creationDate:dd.MM.yyyy}");
    }

    public virtual void Info()
    {
        Console.WriteLine($"Анализы сданные: {Analysis}");
        Console.WriteLine($"Болезнь: {Disease}");
        Console.WriteLine($"Карта создана: {creationDate:dd.MM.yyyy}");
    }
    public abstract void PrintMedCard();
}
class DoctorVisit : MedicalCard
{
    private DateTime visitDate;
    private string visitReason;
    private string recommendations;
    private string doctorName;
    public DoctorVisit(Patient patient, string analysis, string disease,string doctorName, string visitReason, string recommendations)
        : base(patient, analysis, disease) // base передаёт данные родителю, родитель инциализирует своий конструктор, дочерный свой
    {
        this.doctorName = doctorName;
        this.visitReason = visitReason;
        this.recommendations = recommendations;
        visitDate = DateTime.Now;
    }
    public DoctorVisit(Patient patient, string analysis, string disease, string doctorName, string visitReason, string recommendations, DateTime visitDate)
        : base(patient, analysis, disease)
    {
        this.doctorName = doctorName;
        this.visitReason = visitReason;
        this.recommendations = recommendations;
        this.visitDate = visitDate;
    }
    public DateTime VisitDate
    {
        get
        {
           return visitDate;
        }
        set
        {
            visitDate = value;
        }
    }
    public string VisitReason
    {
        get
        {
            return visitReason;
        }
        set
        {
            visitReason = value;
        }
    }
    public string Recommendations
    {
        get
        {
            return recommendations;
        }
        set
        {
            recommendations = value;
        }
    }
    public string DoctorName
    {
        get
        {
            return doctorName;
        }
        set
        {
            doctorName = value;
        }
    }
    public override void PrintMedCard()
    {
        Patient.Filling3();
        Console.WriteLine($"Врач: {DoctorName}");
        Console.WriteLine($"Дата визита: {visitDate:dd.MM.yyyy}");
        Console.WriteLine($"Проблема: {VisitReason}");
        Console.WriteLine($"Диагноз: {Disease}");
        Console.WriteLine($"Анализы: {Analysis}");
        Console.WriteLine($"Рекомендации: {Recommendations}");
        Console.WriteLine($"Карта создана: {CreationDate:dd.MM.yyyy}");
    }
    public void NewRecommendations(string newRecommendations)
    {
        Recommendations = newRecommendations;
        Console.WriteLine("Добавлены новые рекоминдации.");
    }
    public virtual void NewDoctor(string doctorName)
    {
        DoctorName = doctorName;
        Console.WriteLine($"Ваш врач: {doctorName}");
    }
    public void Rewatch(int days = 7)
    {
        Console.WriteLine($"Назначен повторный визит через {days} дней.");
    }
    public void DisplayVisitInfo()
    {
        Console.WriteLine($"Визит к {DoctorName}: {VisitReason}");
    }
}
class Method : MedicalCard
{
    private DateTime dateOfAdmission;
    private string takingTests;
    private string specialist;
    public Method(Patient patient, string analysis, string disease, DateTime dateOfAdmission, string takingTests, string specialist)
        : base(patient, analysis, disease)
    {
        this.dateOfAdmission = dateOfAdmission;
        this.takingTests = takingTests;
        this.specialist = specialist;
    }
    public Method(Patient patient, string analysis, string disease, string takingTests, string specialist)
        : base(patient, analysis, disease)
    {
        dateOfAdmission = DateTime.Now;
        this.takingTests = takingTests;
        this.specialist = specialist;
    }
    public DateTime DateOfAdmission
    {
        get
        {
            return dateOfAdmission;
        }
        set
        {
            dateOfAdmission = value;
        }
    }

    public string TakingTests
    {
        get
        {
            return takingTests;
        }
        set
        {
            takingTests = value;
        }
    }

    public string Specialist
    {
        get
        {
            return specialist;
        }
        set
        {
            specialist = value;
        }
    }
    public void НelloPatient()
    {
        Console.WriteLine($"Здравствуйте, {Patient.Name}!");
    }
    public override void PrintMedCard()
    {
        Patient.Filling3();
        Console.WriteLine($"Тип услуги: {takingTests}");
        Console.WriteLine($"Специалист/лаборатория: {specialist}");
        Console.WriteLine($"Дата и время: {dateOfAdmission:dd.MM.yyyy}");
        Console.WriteLine($"Диагноз: {Disease}");
        Console.WriteLine($"Назначенные анализы: {Analysis}");
        Console.WriteLine($"Карта создана: {CreationDate:dd.MM.yyyy}");
    }
    public void DoctorVisited(string doctorSpecialt)
    {
        takingTests = "Приём у врача";
        specialist = $"{doctorSpecialt}";
        dateOfAdmission = DateTime.Today;
    }
    public void Transfer(DateTime newDate)
    {
        dateOfAdmission = newDate;
        Console.WriteLine($"Запись перенесена на {newDate:dd.MM.yyyy}");
    }
    public void Info2()
    {
        Console.WriteLine($"{DateOfAdmission:dd.MM} — {TakingTests} у {Specialist}");
    }
}



