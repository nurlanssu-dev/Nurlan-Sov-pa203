namespace YeniTekrarLab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Account account = new Account();
            //Console.WriteLine(account.Register("abba", "1234", "Mehtioglu"));
            //Console.WriteLine(account.Login("abba", "1234"));
            //Console.WriteLine(account.ChangePassword("1234", "5588"));
            //Console.WriteLine(account.Login("abba", "5588"));
            //Console.WriteLine(account.ForgotPassword("abba", "1244", "7894"));
            //Console.WriteLine(account.Login("abba", "7894"));
            //Console.WriteLine(account.TwoFAA("abba", 1234));




            BankAccount account1 = new BankAccount("AZ1001", "Nurlan", 1500);
            BankAccount account2 = new BankAccount("AZ1002", "Ali", 300);

            Console.WriteLine(account1.Deposit(100));
            Console.WriteLine(account1.Withdraw(60));
            account1.ShowAccountInfo();
            Console.WriteLine(account1.Transfer(account2, 200));
            Console.WriteLine(account1.Balance);
            Console.WriteLine(account2.Balance);






        }
    }
}
