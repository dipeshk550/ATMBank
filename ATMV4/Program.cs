class Program
{
    static void Main(string[] args)
    {
        // Multiple Users
        ATMAccount user1 = new ATMAccount("Dipesh", 101, 1234, 5000);
        ATMAccount user2 = new ATMAccount("Ram", 102, 4321, 3000);

        ATMAccount[] users = { user1, user2 };

        Console.WriteLine("---- Welcome to ATM ----");

        Console.Write("Enter Account Number: ");
        int accNo = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter PIN: ");
        int pin = Convert.ToInt32(Console.ReadLine());

        ATMAccount currentUser = null;

        // Login Check
        foreach (var user in users)
        {
            if (user.AccountNumber == accNo && user.CheckPin(pin))
            {
                currentUser = user;
                break;
            }
        }

        if (currentUser == null)
        {
            Console.WriteLine("Invalid Account or PIN!");
            return;
        }

        Console.WriteLine("Login Successful 🎉");

        ATM atm = new ATM();
        int choice;

        do
        {
            atm.ShowMenu();
            Console.Write("Enter choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter amount: ");
                    double d = Convert.ToDouble(Console.ReadLine());
                    currentUser.Deposit(d);
                    break;

                case 2:
                    Console.Write("Enter amount: ");
                    double w = Convert.ToDouble(Console.ReadLine());
                    currentUser.Withdraw(w);
                    break;

                case 3:
                    currentUser.ShowBalance();
                    break;

                case 4:
                    Console.WriteLine("Thank you!");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

        } while (choice != 4);
    }
}
