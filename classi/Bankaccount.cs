public class Bankacount
{
    private int account;
    private decimal balance;
    public string? Ownername {get;set;}
    private bool izfrozen;

    public Bankacount(int account , decimal balance , string Ownername)
    {
        this.account = account;
        this.balance = balance;
        this.Ownername = Ownername;
    }

    public void Deposit(decimal amount)
    {
        balance+=amount;
    }

    public void Withdraw(decimal amount)
    {
        if (balance > amount)
        {
            balance-=amount;
        }
        else
        {
            System.Console.WriteLine("nedostatochno srestv");
        }
    }

    public void FreezeAccount()
    {
        izfrozen = false;
    }

    public void UnfreezeAccount()
    {
        izfrozen = true;
    }
}