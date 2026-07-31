namespace YeniTekrarLab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Account account = new Account();
            Console.WriteLine(account.Register("nurlan", "1234", "Suleymanov", "nurlanssu@code.edu.az"));
            Console.WriteLine(account.Login("nurlan", "1234"));
            Console.WriteLine(account.ChangePassword("1234", "5588"));
            Console.WriteLine(account.Login("nurlan", "5588"));
            Console.WriteLine(account.ForgotPassword("nurlan", "1244", "7894"));
            Console.WriteLine(account.Login("nurlan", "7894"));
            Console.WriteLine(account.TwoFAA("nurlan", 1234));
            account.EditProfile();



            //BankAccount account1 = new BankAccount("AZ1001", "Nurlan", 1500);
            //BankAccount account2 = new BankAccount("AZ1002", "Ali", 300);

            //Console.WriteLine(account1.Deposit(100));
            //Console.WriteLine(account1.Withdraw(60));
            //account1.ShowAccountInfo();
            //Console.WriteLine(account1.Transfer(account2, 200));
            //Console.WriteLine(account1.Balance);
            //Console.WriteLine(account2.Balance);
            //Console.WriteLine(account1.CalculateInterest(3, 10));
            //account1.Atm(account1);






        }
    }
}
