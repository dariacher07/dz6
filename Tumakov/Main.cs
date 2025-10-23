class Program
{
    static void Main()
    {
        Console.WriteLine("№7.1");
        AccountBank account = new AccountBank("10101010101", 100000.00m, BankAccount.Current);
        account.Filling();
        Console.WriteLine("№7.2");
        BankAccountTwo account1 = new BankAccountTwo(1000.00m, BankAccount.Savings);
        BankAccountTwo account2 = new BankAccountTwo(100.00m, BankAccount.Current);
        Console.WriteLine("Номер счета 1 пользователя:");
        Console.WriteLine(account1);
        Console.WriteLine("Номер счета 2 пользователя:");
        Console.WriteLine(account2);
        Console.WriteLine("№7.3");
        BankAccountThree account3 = new BankAccountThree(BankAccount.Savings, 8000);
        Console.WriteLine(account3);
        account3.Deposit(5000);
        account3.Withdrawal(3000);
        Console.WriteLine("ДЗ№7.1");
        Building house = new Building(300, 10, 10, 10);
        house.Filling1();
    }
}