//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace YeniTekrarLab
//{ 
//internal class Account
//{
//    public string UserName;
//    public string Surname;
//    public string Password;
//    public string Email;
//    public string[] Backup;
//    public int[] TwoFaa;



//    public string Login(string username, string password)
//    {
//        if (UserName == username && Password == password)
//        {
//            return "login success";
//        }
//        return "login failed";
//    }
//    public string Register(string username, string password, string surname)
//    {
//        UserName = username;
//        Password = password;
//        Surname = surname;
//        Backup = new string[4];
//        Backup[0] = "1244";
//        Backup[1] = "1655";
//        Backup[2] = "2266";
//        Backup[3] = "5589";
//        TwoFaa = new int[4];
//        TwoFaa[0] = 1234;
//        TwoFaa[1] = 1256;
//        TwoFaa[2] = 1254;
//        TwoFaa[3] = 1245;

//        return "registering success";
//    }
//    public string ChangePassword(string oldpassword, string newpassword)
//    {
//        if (oldpassword == Password)
//        {
//            Password = newpassword;
//            return "password changed";
//        }
//        return "password not changed";
//    }
//    public string ForgotPassword(string emailOrusername, string backup, string newpassword)
//    {
//        if (emailOrusername == UserName || emailOrusername == Email)
//        {
//            for (int i = 0; i < Backup.Length; i++)
//            {
//                if (backup == Backup[i])
//                {
//                    Password = newpassword;
//                    return "password changed";
//                }
                
//            }
//                return "backup password is wrong";
//        }
//        return "Your Username is false";
//    }
//    public string TwoFAA(string username, int twoFa)
//    {
//        if (UserName == username)
//        {
//            for (int i = 0; i < TwoFaa.Length; i++)
//            {
//                if (TwoFaa[i] == twoFa)
//                {
//                    return "login success";
//                }
//            }
//        }
//        return "accout do not login";
//    }

//}
//}