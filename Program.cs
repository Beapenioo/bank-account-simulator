class BankAccount
{
    public string Name {get; set;}
    public int AccountNo {get; set;}
    public double Balance {get; private set;}

    public BankAccount(string name, int accountNo, double balance)
    {
        Name = name;
        AccountNo = accountNo;
        Balance = balance;
    }

    public override string ToString()
    {
        return $"Name: {Name}, Account No: {AccountNo}, Balance: {Balance} ";
    }
}

