class Program
{
    static void Main()
    {
        Console.Write("Введите имя пациента: ");
        string name = Console.ReadLine();
        Console.Write("Введите фамилию пациента: ");
        string surname = Console.ReadLine();
        DateTime birthDate;
        bool isValidDate = false;
        do
        {
            Console.Write("Введите дату рождения: ");
            string input = Console.ReadLine();
            if (DateTime.TryParse(input, out birthDate))
            {
                isValidDate = true;
            }
            else
            {
                Console.WriteLine("Ошибка.Попробуйте ещё раз.");
            }
        } while (!isValidDate);
        Patient patient = new Patient(name, surname, birthDate);
        Console.Write("Введите болезнь: ");
        string disease = Console.ReadLine();
        Console.Write("Введите анализы: ");
        string analysis = Console.ReadLine();
        Console.Write("Введите ФИО врача: ");
        string doctorName = Console.ReadLine();
        Console.Write("Введите причину: ");
        string visitReason = Console.ReadLine();
        Console.Write("Введите рекомендации: ");
        string recommendations = Console.ReadLine();
        DoctorVisit doctorVisit = new DoctorVisit(patient, analysis, disease, doctorName, visitReason, recommendations);
        Console.Write("Введите тип услуги: ");
        string takingTests = Console.ReadLine();
        Console.Write("Введите специалиста: ");
        string specialist = Console.ReadLine();
        Console.Write("Введите болезнь: ");
        string disease2 = Console.ReadLine();
        Console.Write("Введите анализы: ");
        string analysis2 = Console.ReadLine();
        Method method = new Method(patient, analysis2, disease2, takingTests, specialist);
        patient.Filling3();
        patient.BirthDate();
        Console.WriteLine($"Совершеннолетний: {(patient.Majority ? "Да" : "Нет")}\n");
        doctorVisit.PrintMedCard();
        method.PrintMedCard();
        method.НelloPatient(); 
        method.Info2();
        doctorVisit.NewRecommendations("Отдыхать");
        method.Transfer(DateTime.Now.AddDays(5));
    }
}