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
        bool booling = true;
        int result = 0;

        Dictionary<int, BankAccount> accounts = new Dictionary<int, BankAccount>();

        while (booling)
        {
            Console.WriteLine("---Bank Operations---");
            Console.WriteLine("1- Open new account");
            Console.WriteLine("2- Deposit");
            Console.WriteLine("3- Withdraw");
            Console.WriteLine("4- Searching balance");
            Console.WriteLine("5- List all accounts");
            Console.WriteLine("6- Exit");

            Console.WriteLine("Please enter operation:");
            string? selection = Console.ReadLine();
            if (int.TryParse(selection, out result))
            {
                Console.WriteLine("Your selection is: " + result);
                break;
            }
            else
            {
                Console.WriteLine("Please enter correct selection!");
                continue;
            }

        }

        switch (result)
        {
            case 1:
                int accountNo = 0;
                double balance = 0;
                string? name;

                Console.WriteLine("Enter your name:");
                while (true)
                {
                    name = Console.ReadLine();
                    if (string.IsNullOrEmpty(name))
                    {
                        continue;
                    }
                    break;
                }

                Console.WriteLine("Enter account number:");
                while (true)
                {
                    string? an = Console.ReadLine();
                    if (int.TryParse(an, out accountNo)) { break; }
                    else { Console.WriteLine("Please enter valid account number."); continue; }
                }

                Console.WriteLine("Enter Balance:");
                while (true)
                {
                    string? bl = Console.ReadLine();
                    if (double.TryParse(bl, out balance)) { break; }
                    else { Console.WriteLine("Please enter valid balance."); continue; }
                }

                BankAccount account = new BankAccount(name, accountNo, balance);
                accounts.Add(accountNo, account);
                break;


            case 2:
                int accnum;
                double depositVal;
                Console.WriteLine("Enter your account number:");
                while (true)
                {
                    string? a = Console.ReadLine();
                    if (int.TryParse(a, out accnum)) { break; }
                    else { continue; }
                }

                if (accounts.ContainsKey(accnum))
                {
                    Console.WriteLine("Enter deposit value:");
                    while (true)
                    {
                        depositVal = AutoDoubleConvert(Console.ReadLine());
                        if (depositVal != -1) break;
                        else
                        {
                            Console.WriteLine("Please enter valid value.");
                            continue;
                        }
                    }
                    accounts[accnum].Deposit(depositVal);
                }
                else
                {
                    Console.WriteLine("Account has not been found.");
                }
                break;

            default:
                break;

        }





        /*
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
        */

    }

    static int AutoIntConvert(string? s)
    {
        if (int.TryParse(s, out int result))
        {
            return result;
        }
        else return -1;
    }

    static double AutoDoubleConvert(string? s)
    {
        if (double.TryParse(s, out double result))
        {
            return result;
        }
        else return -1;
    }
}
