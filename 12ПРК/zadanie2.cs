using System;
public class Account
{
    public string AccountNumber { get; set; }
    public decimal Balance { get; set; }
    public string Owner { get; set; }
    public Account(string accountNumber, string owner, decimal initialBalance = 0)
    {
        AccountNumber = accountNumber;
        Owner = owner;
        Balance = initialBalance;
    }
    public virtual void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма должна быть положительной");

        Balance += amount;
        Console.WriteLine($"На счет {AccountNumber} внесено: {amount}. Новый баланс: {Balance}");
    }
    public virtual void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма должна быть положительной");

        if (amount > Balance)
            throw new InvalidOperationException("Недостаточно средств на счете");

        Balance -= amount;
        Console.WriteLine($"Со счета {AccountNumber} снято: {amount}. Новый баланс: {Balance}");
    }
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Счет: {AccountNumber}");
        Console.WriteLine($"Владелец: {Owner}");
        Console.WriteLine($"Баланс: {Balance}");
    }
}
public class CheckingAccount : Account
{
    public decimal OverdraftLimit { get; set; }
    public CheckingAccount(string accountNumber, string owner, decimal overdraftLimit, decimal initialBalance = 0)
        : base(accountNumber, owner, initialBalance)
    {
        OverdraftLimit = overdraftLimit;
    }
    public override void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма должна быть положительной");
        if (amount > Balance + OverdraftLimit)
            throw new InvalidOperationException("Превышен лимит овердрафта");

        Balance -= amount;
        Console.WriteLine($"Со счета {AccountNumber} снято: {amount}. Новый баланс: {Balance}");
        if (Balance < 0)
        {
            Console.WriteLine($"Внимание: используется овердрафт. Задолженность: {-Balance}");
        }
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Лимит овердрафта: {OverdraftLimit}");
        Console.WriteLine($"Доступно для снятия: {Balance + OverdraftLimit}");
        if (Balance < 0)
        {
            Console.WriteLine($"Текущая задолженность по овердрафту: {-Balance}");
        }
    }
}
public class SavingsAccount : Account
{
    public decimal InterestRate { get; set; }
    public SavingsAccount(string accountNumber, string owner, decimal interestRate, decimal initialBalance = 0)
        : base(accountNumber, owner, initialBalance)
    {
        InterestRate = interestRate;
    }
    public void ApplyInterest()
    {
        decimal interest = Balance * InterestRate / 100;
        Balance += interest;
        Console.WriteLine($"Начислены проценты: {interest}. Новый баланс: {Balance}");
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Процентная ставка: {InterestRate}%");
    }
}
public class CreditAccount : Account
{
    public decimal CreditLimit { get; set; }
    public DateTime DueDate { get; set; }
    public CreditAccount(string accountNumber, string owner, decimal creditLimit, DateTime dueDate)
        : base(accountNumber, owner, 0)
    {
        CreditLimit = creditLimit;
        DueDate = dueDate;
        Balance = creditLimit;
    }
    public override void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма должна быть положительной");
        Balance += amount;
        Console.WriteLine($"На кредитный счет {AccountNumber} внесено: {amount}. Остаток долга: {CreditLimit - Balance}");
    }
    public override void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма должна быть положительной");
        if (amount > Balance)
            throw new InvalidOperationException("Превышен кредитный лимит");

        Balance -= amount;
        Console.WriteLine($"С кредитного счета {AccountNumber} снято: {amount}. Остаток доступных средств: {Balance}");
    }
    public override void DisplayInfo()
    {
        Console.WriteLine($"Кредитный счет: {AccountNumber}");
        Console.WriteLine($"Владелец: {Owner}");
        Console.WriteLine($"Кредитный лимит: {CreditLimit}");
        Console.WriteLine($"Использовано: {CreditLimit - Balance}");
        Console.WriteLine($"Доступно: {Balance}");
        Console.WriteLine($"Дата погашения: {DueDate.ToShortDateString()}");
    }
}
class Program
{
    static void Main()
    {
        try
        {
            CheckingAccount checking = new CheckingAccount("CHK001", "Иван Иванов", 1000, 500);
            SavingsAccount savings = new SavingsAccount("SAV001", "Иван Иванов", 5.0m, 1000);
            CreditAccount credit = new CreditAccount("CRD001", "Иван Иванов", 5000, DateTime.Now.AddYears(1));
            checking.DisplayInfo();
            checking.Deposit(200);
            checking.Withdraw(300);
            Console.WriteLine();
            savings.DisplayInfo();
            savings.ApplyInterest();
            Console.WriteLine();
            credit.DisplayInfo();
            credit.Withdraw(2000);
            credit.Deposit(500);
            Console.WriteLine();
            checking.Withdraw(1500);
            checking.DisplayInfo();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}
