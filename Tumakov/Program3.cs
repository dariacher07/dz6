class BankAccountThree
{
    private static long generationAccountNumber = 1; // начальное значение нмера счета

    private long accountNumber;
    private decimal balance;
    private BankAccount bankAccountType;

    public BankAccountThree(BankAccount type, decimal bal = 0)
    {
        accountNumber = AccountNumberGeneration();
        balance = bal;
        bankAccountType = type;
    }
    private static long AccountNumberGeneration()
    {
        return generationAccountNumber++;
    }
    public long AccountNumber
    {
        get
        {
            return accountNumber;
        }
        set
        {
            AccountNumber = value;
        }
    }
    public decimal Balance
    {
        get
        {
            return balance;
        }
        set
        {
            balance = value;
        }
    }
    public BankAccount BankAccountTypes
    {
        get
        {
            return bankAccountType;
        }
        set
        {
            bankAccountType = value;
        }
    }
    public bool Deposit(decimal summa) // метод чтобы положить на счет
    {
        if (summa <= 0)
        {
            Console.WriteLine("Ошибка.Введите сумму больше 0");
            return false;
        }
        else
        {
            balance += summa;
            Console.WriteLine($"Зачислено {summa}.Ваш баланс: {balance}");
            return true;
        }
    }
    public bool Withdrawal(decimal summa) // метод чтобы снять со счета
    {
        if (summa <= 0)
        {
            Console.WriteLine("Ошибка.Введите сумму больше 0");
            return false;
        }
        else if (summa > balance)
        {
            Console.WriteLine("Недостаточно средств на счёте.");
            return false;
        }
        else
        {
            balance -= summa;
            Console.WriteLine($"Снятие {summa}.Ваш баланс: {balance}");
            return true; 
        }
    }
    public override string ToString() // выводит инфу, override выводит вместо BankAccountTwo значения
    {
        return $"Номер счёта: {accountNumber}\n" +
               $"Баланс: {balance}\n" +
               $"Тип счёта: {bankAccountType}";
    }
}

