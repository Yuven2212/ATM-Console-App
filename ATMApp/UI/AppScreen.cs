using ATMApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ATMApp.UI
{
    internal  class AppScreen
    {
        internal const string cur = "N ";
        internal static void Welcome()
        {
            Console.Clear();
            Console.Title = "U1s ATM";
            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine("\n Hello, Welcome to My ATM \n\n");

            Console.WriteLine("Enter the ATM Card");
            Console.WriteLine("NOTE: It works on ATM But here use the card number to validate.");

            Utility.PressEnterTocontinue();
        }

        internal static UserAccount UserLoginForm()
        {
            UserAccount tempUserAccount = new UserAccount();

            tempUserAccount.CardNumber = Validator.Convert<long>("Your Card Number.");
            tempUserAccount.CardPin = Convert.ToInt32(Utility.GetSecretInput("Enter your Card PIN"));
            return tempUserAccount;
        }

        internal static void LoginProgress()
        {
            Console.WriteLine("\nChecking card number and PIN...");
            Utility.PrintDotAnimation();
        }

        internal static void PrintLockScreen()
        {
            Console.Clear();
            Utility.PrintMessage("Your account is locked. Go to the Nearest branch to unlock your account", true);
            Utility.PressEnterTocontinue();
            Environment.Exit(1);
        }

        internal static void WelcomeCustomer(string fullName)
        {
            Console.WriteLine($"Welcome Back, {fullName}");
            Utility.PressEnterTocontinue();
        }

        internal static void DesplayAppMenu()//to display atm app menu
        {
            Console.Clear();
            Console.WriteLine("---------My ATM App Menu---------");
            Console.WriteLine(":                               :");
            Console.WriteLine("1. Account Balance              :");
            Console.WriteLine("2. Cash Deposit                 :");
            Console.WriteLine("3. Withdrawl                    :");
            Console.WriteLine("4. Transfer                     :");
            Console.WriteLine("5. Transactions                 :");
            Console.WriteLine("6. Logout                       :");
        }
        internal static void LogOutProgress()
        {
            Console.WriteLine("Invalied Option", false);
            Utility.PrintDotAnimation();
            Console.Clear();
        }

        internal static int SelectAmount()
        {
            Console.WriteLine();
            Console.WriteLine($":1. 500{cur}     5. 10,000{cur}");
            Console.WriteLine($":2. 1000{cur}    6. 15,000{cur}");
            Console.WriteLine($":3. 2000{cur}    7. 20,000{cur}");
            Console.WriteLine($":4. 5000{cur}    8. 40,000{cur}");
            Console.WriteLine($":0. Other");

            int selectedAmount = Validator.Convert<int>("Option");
            switch (selectedAmount)
            {
                case 1: return 500; break;
                case 2: return 1000; break;
                case 3: return 2000; break;
                case 4: return 5000; break;
                case 5: return 10000; break;
                case 6: return 15000; break;
                case 7: return 20000; break;
                case 8: return 40000; break;
                case 0: return 0; break;
                default:
                    Utility.PrintMessage("Invalid input, Try again", false);
                    SelectAmount();
                    return -1;
                    break;

            }
        }
        internal InternalTransfer InternalTransferForm()
        {
            var internalTransfer = new InternalTransfer();
            internalTransfer.RecipeintBankAccountNumber = Validator.Convert<long>("recipient's account number:");
            internalTransfer.TransferAmount = Validator.Convert<decimal>($"amount {cur}");
            internalTransfer.RecipeintBankAccountName = Utility.GetUserInput("recipients name:");
            return internalTransfer;
        }
    }
}
