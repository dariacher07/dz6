class BankAccountTwo
{
    private static long generationAccountNumber = 0; // начальное значение нмера счета

    private long accountNumber;
    private decimal balance;
    private BankAccount bankAccountType;

    public BankAccountTwo(decimal bal, BankAccount type)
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
    public override string ToString() // выводит инфу override выводит вместо BankAccountTwo значения
    {
        return $"Номер счёта: {accountNumber}\n" +
               $"Баланс: {balance:C}\n" +
               $"Тип счёта: {bankAccountType}";
    }
}

