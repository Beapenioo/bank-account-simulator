class BankAccount
{
    public string Name { get; set; }
    public int AccountNo { get; set; }
    public double Balance { get; private set; }

    public BankAccount(string name, int accountNo, double balance)
    {
        Name = name;
        AccountNo = accountNo;
        Balance = balance;
    }

    public override string ToString()
    {
        return $"Name: {Name}, Account No: {AccountNo}, Balance: {Balance:C} ";
    }

    public void Deposit(double amount)
    {

        if (amount > 0)
        {
            Balance += amount;
        }
        else
        {
            throw new Exception("Amount must be bigger than 0.");
        }

    }
    public void Withdraw(double amount)
    {
        if (amount < Balance && amount > 0)
        {
            Balance -= amount;
        }
        else
        {
            throw new Exception("Amount should be higher than 0 and not higher than balance.");
        }
    }
}

public class Program
{
    public static void Main()
    {
        BankAccount account = new BankAccount("Ali", 100, 14500.50);
        Console.WriteLine(account);

        account.Deposit(500);
        Console.WriteLine(account);

        account.Withdraw(200);
        Console.WriteLine(account);

        try
        {
            account.Withdraw(-100);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        Console.WriteLine(account);

        try
        {
            account.Deposit(-100);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        Console.WriteLine(account);

        Dictionary<int, BankAccount> accounts = new Dictionary<int, BankAccount>();

        BankAccount account2 = new BankAccount("John", 101, 12500.25);

        accounts.Add(account.AccountNo, account);
        accounts.Add(account2.AccountNo, account2);

        Console.WriteLine("Enter account number:");
        int anum = Convert.ToInt32(Console.ReadLine());

        if (accounts.ContainsKey(anum))
        {
            BankAccount acc = accounts[anum];
            acc.Deposit(500);
            Console.WriteLine(acc);
        }
        else
        {
            Console.WriteLine("Not found");
        }

    }
}