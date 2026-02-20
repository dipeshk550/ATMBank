class ATMAccount
{
    public string Name;
    public int AccountNumber;
    private int Pin;
    private double Balance;

    // Constructor
    public ATMAccount(string name, int accNo, int pin, double balance)
    {
        Name = name;
        AccountNumber = accNo;
        Pin = pin;
        Balance = balance;
    }

    // Check PIN
    public bool CheckPin(int inputPin)
    {
        return Pin == inputPin;
    }

    public void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine("Deposited: " + amount);
    }

    public void Withdraw(double amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine("Withdrawn: " + amount);
        }
        else
        {
            Console.WriteLine("Insufficient Balance!");
        }
    }

    public void ShowBalance()
    {
        Console.WriteLine("Balance: " + Balance);
    }
}
