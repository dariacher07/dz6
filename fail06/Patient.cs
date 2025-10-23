class Patient
{
    private string name;
    private string surname;
    private DateTime dateOfBirth; // встроенный тип данных для даты
    public Patient(string name, string surname, DateTime dateOfBirth) //конструктор
    {
        this.name = name;
        this.surname = surname;
        this.dateOfBirth = dateOfBirth;
    }
    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            name = value;
        }
    }

    public string Surname
    {
        get
        {
            return surname;
        }
        set
        {
            surname = value;
        }
    }
    public DateTime DateOfBirth
    {
        get
        {
           return dateOfBirth;
        }
        set
        {
            dateOfBirth = value;
        }
    }
    public int Age
    {
        get
        {
            return DateTime.Now.Year - DateOfBirth.Year;
        }
        set
        {
            Age = value;
        }
    }
    public void Filling3()
    {
        Console.WriteLine($"Пациент: {Name} {Surname}, возраст: {Age}");
    }
    public string Name1
    {
        get
        {
           return $"{Name} {Surname}";
        }
        set
        {
            Name1 = value;
        }
    }
    public bool Majority
    {
        get
        {
            return Age >= 18;
        }
        set
        {
            Majority = value;
        }
    }
    public void BirthYear()
    {
        Console.WriteLine($"Год рождения: {DateOfBirth.Year}");
    }
    public void BirthDate()
    {
        Console.WriteLine($"Дата рождения: {DateOfBirth:dd.MM.yyyy}");
    }
}


   