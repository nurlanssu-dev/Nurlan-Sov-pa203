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



        public BankAccount(string accountNumber, string ownerName, double balance)
        {
            OwnerName = ownerName;
            AccountNumber = accountNumber;
            Balance = balance;
            Currency = "AZN";
            IsBlocked = false;
        }
        public BankAccount(string accountNumber, string ownerName)
        {
            OwnerName = ownerName;
            AccountNumber = accountNumber;
            Balance = 0f;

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
                return "mebleg ugurla gonderildi";
            }
            return "Transfer failed.";
        }
    }
}
