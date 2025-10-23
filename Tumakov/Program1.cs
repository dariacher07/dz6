class AccountBank
{
    private string accountNumber;
    private decimal balance;
    private BankAccount bankAccountType;

    public AccountBank(string number, decimal bal, BankAccount type) // конструктор 
    {
        accountNumber = number;
        balance = bal;
        bankAccountType = type;
    }
    public string AccountNumber
    {
        get
        {
            return accountNumber; // возвращает значение закрытого поля accountNumber
        }
        set
        {
            accountNumber = value; // вызывается при чтении accountNumber, value значение accountNumber
        }
    }
    public decimal Balance
    {
        get
        {
            return balance; // возвращает значение закрытого поля balance
        }
        set
        {
            balance = value;
        }
    }

    public BankAccount BankAccountType
    {
        get
        {
            return bankAccountType;  // возвращает значение закрытого поля bankAccountType
        }
        set
        {
            bankAccountType = value;
        }
    }
    public void Filling()
    {
        Console.WriteLine($"Номер счёта: {accountNumber}");
        Console.WriteLine($"Баланс: {balance}");
        Console.WriteLine($"Тип счёта: {bankAccountType}");
    }
}

