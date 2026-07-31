using System;
using System.Collections.Generic;
using System.Text;

namespace YeniTekrarLab
{
    internal class Account
    {
        public string UserName;
        public string Surname;
        public string Password;
        public string Email;
        public string[] Backup;
        public int[] TwoFaa;
        public bool TwoFAEnabled;



        public string Login(string username, string password)
        {
            if (UserName == username && Password == password)
            {
                return "login success";
            }
            return "login failed";
        }
        public string Register(string username, string password, string surname, string email)
        {
            UserName = username;
            Password = password;
            Surname = surname;
            Email = email;
            Backup = new string[4];
            Backup[0] = "1244";
            Backup[1] = "1655";
            Backup[2] = "2266";
            Backup[3] = "5589";
            TwoFaa = new int[4];
            TwoFaa[0] = 1234;
            TwoFaa[1] = 1256;
            TwoFaa[2] = 1254;
            TwoFaa[3] = 1245;

            return "registering success";
        }
        public string ChangePassword(string oldpassword, string newpassword)
        {
            if (oldpassword == Password)
            {
                Password = newpassword;
                return "password changed";
            }
            return "password not changed";
        }
        public string ForgotPassword(string emailOrusername, string backup, string newpassword)
        {
            if (emailOrusername == UserName || emailOrusername == Email)
            {
                for (int i = 0; i < Backup.Length; i++)
                {
                    if (backup == Backup[i])
                    {
                        Password = newpassword;
                        return "password changed";
                    }

                }
                return "backup password is wrong";
            }
            return "Your Username is false";
        }
        public string TwoFAA(string username, int twoFa)
        {
            if (!TwoFAEnabled)
            {
                return "TwoFA is disabled";
            }
            if (UserName == username)
            {
                for (int i = 0; i < TwoFaa.Length; i++)
                {
                    if (TwoFaa[i] == twoFa)
                    {
                        return "login success";
                    }
                }
            }
            return "accout do not login";
        }
        public string TwoFAEnableDisable()
        {
            if (TwoFAEnabled)
            {
                TwoFAEnabled = false;
                return "TwoFA disabled";
            }

            TwoFAEnabled = true;
            return "TwoFA enabled";
        }
        public void EditProfile()
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("Nəyi dəyişmək istəyirsiniz?");
                Console.WriteLine("1. Username");
                Console.WriteLine("2. Surname");
                Console.WriteLine("3. Email");
                Console.WriteLine("4. Password");
                Console.WriteLine("5. Exit");

                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        Console.Write("Yeni username daxil edin: ");
                        UserName = Console.ReadLine();
                        Console.WriteLine("Username dəyişdirildi.");
                        break;

                    case "2":
                        Console.Write("Yeni surname daxil edin: ");
                        Surname = Console.ReadLine();
                        Console.WriteLine("Surname dəyişdirildi.");
                        break;

                    case "3":
                        Console.Write("Yeni email daxil edin: ");
                        Email = Console.ReadLine();
                        Console.WriteLine("Email dəyişdirildi.");
                        break;

                    case "4":
                        Console.Write("Yeni password daxil edin: ");
                        Password = Console.ReadLine();
                        Console.WriteLine("Password dəyişdirildi.");
                        break;

                    case "5":
                        Console.WriteLine("Edit Profile-dən çıxıldı.");
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Yanlış seçim.");
                        break;
                }
            }
        }
    }
}