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
        int result = 0;

        Dictionary<int, BankAccount> accounts = new Dictionary<int, BankAccount>();

        while (true)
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
            }
            else
            {
                Console.WriteLine("Please enter correct selection!");
                continue;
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
                    Console.WriteLine("You created account.");
                    break;



                case 2:
                    int accnum;
                    double depositVal;
                    Console.WriteLine("Enter your account number:");
                    while (true)
                    {
                        string? a = Console.ReadLine();
                        if (int.TryParse(a, out accnum)) { break; }
                        else
                        {
                            Console.WriteLine("Please enter valid number.");
                            continue;
                        }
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

                case 3:
                    int accnum2;
                    double withdrawVal;
                    Console.WriteLine("Enter your account number:");
                    while (true)
                    {
                        accnum2 = AutoIntConvert(Console.ReadLine());
                        if (accnum2 != -1) break;
                        else { Console.WriteLine("Please enter valid number."); continue; }
                    }

                    if (accounts.ContainsKey(accnum2))
                    {
                        Console.WriteLine("Enter withdraw value:");
                        while (true)
                        {
                            withdrawVal = AutoDoubleConvert(Console.ReadLine());
                            if (withdrawVal == -1 || withdrawVal < 0)
                            {
                                Console.WriteLine("Please enter valid value.");
                                continue;
                            }
                            else
                            {
                                if (accounts[accnum2].Balance > withdrawVal)
                                {
                                    accounts[accnum2].Withdraw(withdrawVal);
                                }
                                else
                                {
                                    Console.WriteLine("Balance is smaller than withdraw value");
                                }
                                break;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Account has not been found.");
                    }

                    break;

                case 4:
                    int accnum3;
                    Console.WriteLine("Enter your account number:");
                    while (true)
                    {
                        accnum3 = AutoIntConvert(Console.ReadLine());
                        if (accnum3 != -1) break;
                        else { Console.WriteLine("Please enter valid number."); continue; }
                    }

                    if (accounts.ContainsKey(accnum3))
                    {
                        Console.WriteLine($"Balance is: {accounts[accnum3].Balance}");
                    }
                    else
                    {
                        Console.WriteLine("Account has not been found.");
                    }

                    break;

                case 5:
                    foreach (BankAccount item in accounts.Values)
                    {
                        Console.WriteLine(item.ToString());
                    }

                    break;

                case 6:
                    return;

                default:
                    break;

            }
        }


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
