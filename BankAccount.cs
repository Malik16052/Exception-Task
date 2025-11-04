using System.Security.AccessControl;

namespace ConsoleApp1;

internal class BankAccount
{
    public int Id { get; set; }
    private string _owner;
    public string Owner 
    {
        get
        {
            return _owner;
        } 
      private set 
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOwnerException("Owner deyeri null ve ya bos ola bilmez!");
            }
        }
    }
    public decimal Balance { get; set; }

    public BankAccount(int id, string owner, decimal balance)
    {
        Id = id;
        Owner = owner;
        Balance = balance;
    }


    public void Deposit(decimal amount)
    {
        if (amount < 0)
        {
            throw new InvalidDepositException("Balans menfi ola bilmez!");
        }
        
            Balance += amount;
            Console.WriteLine($"Balansa {amount} azn elave olundu: {Balance}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount < 0)
        {
            throw new InvalidWithdrawException("Cixaris qiymeti menfidir!");
        }
        else if(amount > Balance)
        {
            throw new InsufficientFundsException("Balans cixarmag istediyiniz meblegden azdir!");
        }
        Balance -= amount;
        Console.WriteLine($"Balansdan {amount} azn cixildi: {Balance}");
    }

    

    public void ShowBalance()
    {
        Console.WriteLine($"Balance: {Balance}");
    }

    public class InvalidDepositException : Exception
    { 
       public InvalidDepositException(string message) : base(message) { }
    }

    public class InvalidWithdrawException : Exception
    {
        public InvalidWithdrawException(string message) : base(message) { }
    }

    public class InsufficientFundsException : Exception
    {
        public InsufficientFundsException(string message) : base(message) { }
        
    }

    public class InvalidOwnerException : Exception
    {
        public InvalidOwnerException(string message) : base(message) { }
        
    }
    public static void Main()
    {


        try
        {
            BankAccount test1 = new BankAccount(12324, "Malik", 1243);
            test1.Deposit(45);
            test1.Withdraw(213);
            test1.ShowBalance();
        }
        catch (InvalidDepositException ex)
        {
            Console.WriteLine($"Deposit Error: {ex.Message}");
        }

        try
        {
            BankAccount test2 = new BankAccount(12331542, "Kamal", 5739);
            test2.Deposit(-349);
        }
        catch (InvalidWithdrawException ex)
        {
            Console.WriteLine($"Withdraw Error: {ex.Message}");
        }

        try
        {
            BankAccount test2 = new BankAccount(123867542, "Tural", 570);
            test2.Withdraw(1256);
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine($"Balance Error: {ex.Message}");
        }

        try
        {
            BankAccount test3 = new BankAccount(13243, " ", 7932);

        }
        catch (InvalidOwnerException ex)
        {
            Console.WriteLine($"Owner Error: {ex.Message}");
        }
    }
}


