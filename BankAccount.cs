using System;
using System.Collections.Generic;
using System.Text;

namespace YeniTekrarLab
{
    public class BankAccount
    {
        public string OwnerName;
        public string AccountNumber;
        public double Balance;
        public string Currency;
        public bool IsBlocked;
        public int PinCode;
        public string[] TransactionHistory;
        public int TransactionCount;


        public BankAccount(string accountNumber, string ownerName, double balance)
        {
            OwnerName = ownerName;
            AccountNumber = accountNumber;
            Balance = balance;
            Currency = "AZN";
            IsBlocked = false;
            PinCode = 1234;
            TransactionHistory = new string[100];
            TransactionCount = 0;
        }
        public BankAccount(string accountNumber, string ownerName)
        {
            OwnerName = ownerName;
            AccountNumber = accountNumber;
            Balance = 0;
            Currency = "AZN";
            IsBlocked = false;
            PinCode = 1234;
            TransactionHistory = new string[100];
            TransactionCount = 0;

        }
        public string Deposit(double amount)
        {
            if (IsBlocked)
            {
                return "XƏTA: Hesab bloklanıb! Əməliyyat aparıla bilməz.";

            }
            if (amount > 0)
            {
                Balance += amount;
                AddTransaction("Deposit: " + amount);
                return "Deposit successful.";
            }
            return "Deposit not successful.";
        }
        public string Withdraw(double amount)
        {
            if (IsBlocked)
            {
                return "XƏTA: Hesab bloklanıb! Əməliyyat aparıla bilməz.";

            }
            if (amount <= 0)
            {
                return "mebleg duzgun daxil edilmeyib";
            }
            if (Balance >= amount)
            {
                Balance -= amount;
                AddTransaction("Withdraw: " + amount);
                return "Balans ugurla cixarildi";
            }
            return "Kifayət qədər vəsait yoxdur";
        }
        public void ShowAccountInfo()
        {
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Owner Name: {OwnerName}");
            Console.WriteLine($"Balance: {Balance} {Currency}");
            Console.WriteLine($"Blocked: {IsBlocked}");


        }
        public void BlockAccount()
        {
            if (IsBlocked)
            {
                Console.WriteLine("Hesab artıq bloklanıb.");
                return;
            }

            IsBlocked = true;
            Console.WriteLine("XƏBƏRDARLIQ: Hesab uğurla bloklandı!");
        }

        public void UnblockAccount()
        {
            if (!IsBlocked)
            {
                Console.WriteLine("Hesab artıq aktivdir.");
                return;
            }

            IsBlocked = false;
            Console.WriteLine("MƏLUMAT: Hesab blokdan çıxarıldı və aktivdir.");
        }
        public string Transfer(BankAccount targetAccount, double amount)
        {
            if (IsBlocked)
            {
                return "XƏTA: Hesab bloklanıb! Əməliyyat aparıla bilməz.";

            }
            if (amount <= 0)
            {
                return "mebleg duzgun daxil edilmeyib";
            }
            if (Balance >= amount)
            {
                Balance -= amount;
                targetAccount.Balance += amount;
                AddTransaction($"Transfer: {amount}  {targetAccount.AccountNumber} ugurla gonderildi");
                return "mebleg ugurla gonderildi";
            }
            return "Kifayet qeder vəsait yoxdur.";
        }
        public double CalculateInterest(int months, double yearlyRate)
        {
            double illikQazanc = Balance * yearlyRate / 100;
            double faiz = illikQazanc * months / 12;
            return faiz;
        }
        public void Atm(BankAccount targetAccount)
        {
            if (IsBlocked)
            {
                Console.WriteLine("Hesab bloklanıb.");
                return;
            }
            Console.Write("Kod daxil edin");
            int code = int.Parse(Console.ReadLine());

            if (PinCode == code)
            {
                Console.WriteLine("Kod düzgündür. Əməliyyat davam edir.");
                bool exit = false;
                while (!exit)
                {


                    Console.WriteLine("1. Balansı göstər");
                    Console.WriteLine("2. Pul çıxart");
                    Console.WriteLine("3. pul qoymaq");
                    Console.WriteLine("4. pul kocurma"); 
                    Console.WriteLine("5. Transaction History");
                    Console.WriteLine("6. Çıxış");
                    

                    string option = (Console.ReadLine());
                    switch (option)
                    {
                        case "1":
                            ShowAccountInfo();
                            break;
                        case "2":
                            Console.Write("Çıxarılacaq məbləği daxil edin: ");
                            double withdrawAmount = double.Parse(Console.ReadLine());
                            Console.WriteLine(Withdraw(withdrawAmount));
                            break;
                        case "3":
                            Console.Write("Əlavə ediləcək məbləği daxil edin: ");
                            double depositAmount = double.Parse(Console.ReadLine());
                            Console.WriteLine(Deposit(depositAmount));
                            break;
                        case "4":
                            Console.Write("Köçürülməli məbləği daxil edin: ");
                            double transferAmount = double.Parse(Console.ReadLine());
                            Console.WriteLine(Transfer(targetAccount, transferAmount));
                            break;
                        case "5":
                            ShowTransactionHistory();
                            break;
                        case "6":
                            Console.WriteLine("ATM-dən çıxıldı.");
                            exit = true;
                            break;
                        default:
                            Console.WriteLine("Yanlış seçim.");
                            break;

                    }
                }
            }
            else
            {
                Console.WriteLine("Kod səhvdir.");
            }

        }
        public void AddTransaction(string transaction)
        {
            if (TransactionCount < TransactionHistory.Length)
            {
                TransactionHistory[TransactionCount] = transaction;
                TransactionCount++;
            }
            else
            {
                Console.WriteLine("History doludur.");
            }
        }
        public void ShowTransactionHistory()
        {
            Console.WriteLine("Transaction History");

            for (int i = 0; i < TransactionCount; i++)
            {
                Console.WriteLine(TransactionHistory[i]);
            }
        }
    }
}
