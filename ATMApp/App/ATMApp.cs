using ATMApp.Domain.Entities;
using ATMApp.Domain.Enums;
using ATMApp.Domain.Interfaces;
using ATMApp.UI;
using ConsoleTables;
using System;

namespace ATMApp.App
{
    public class ATMApp : IUserLogin, IUserAccountActions, ITransaction
    {
        private List<UserAccount> userAccountList;
        private UserAccount selectedAccount;
        private List<Transaction> _listoftransactions;
        private IEnumerable<object> listOfTransactions;
        private IEnumerable<object> _listOfTransactions;
        private const decimal minimumKeptAmount = 500;
        private readonly AppScreen screen;

        public ATMApp()
        {
            screen = new AppScreen();
        }

        public void Run()
        {
            AppScreen.Welcome();
            CheckUserCardNumAndPassword();
            AppScreen.WelcomeCustomer(selectedAccount.FullName);
            AppScreen.DesplayAppMenu();
            ProcesMenuoption();
        }

        public void CheckUserCardNumAndPassword()
        {
            bool isCorrectLogin = false;
            while (isCorrectLogin == false)
            {
                UserAccount inputAccount = AppScreen.UserLoginForm();
                AppScreen.LoginProgress();
                foreach (UserAccount account in userAccountList)
                {
                    selectedAccount = account;
                    if (inputAccount.CardNumber.Equals(selectedAccount.CardNumber))
                    {
                        selectedAccount.TotalLogin++;

                        if (inputAccount.CardPin.Equals(selectedAccount.CardPin))
                        {
                            selectedAccount = account;

                            if (selectedAccount.IsLocked || selectedAccount.TotalLogin > 3)
                            {
                                AppScreen.PrintLockScreen();
                            }
                            else
                            {
                                selectedAccount.TotalLogin = 0;
                                isCorrectLogin = true;
                                break;

                            }
                        }
                    }
                    if (isCorrectLogin == false)
                    {
                        Utility.PrintMessage("\n Invalied Card Number or PIN.", false);
                        selectedAccount.IsLocked = selectedAccount.TotalLogin == 3;
                        if (selectedAccount.IsLocked)
                        {
                            AppScreen.PrintLockScreen();
                        }
                    }
                    Console.Clear();
                }
            }
        }

        private void ProcesMenuoption()//use this method to process the menu oution
        {
            switch(Validator.Convert<int>("an option"))
            {
                case (int)AppMenu.CheckBalance:
                    CheckBalance();
                    break;

                case (int)AppMenu.PlaceDeposit:
                    PlaceDeposit();
                    break;

                case (int)AppMenu.MakeWithdrawal:
                    MakeWithDrawal();
                    break;

                case (int)AppMenu.InternalTransfe:
                    var internalTransfer = screen.InternalTransferForm();
                    break;

                case (int)AppMenu.ViewTransaction:
                    ViewTransaction();
                    break;

                case (int)AppMenu.Logout:
                    AppScreen.LogOutProgress();
                    Utility.PrintMessage("You have successfully logged out");
                    Run();
                    break;

                default:
                    Utility.PrintMessage("Invalid Option", false);
                    break;
            }
        }






        public void InitializeDate()
        {
            userAccountList = new List<UserAccount>
            {
                new UserAccount{Id=1, FullName = "Yuven",
                    AccountNumber=150150,
                    CardNumber =505050,
                    CardPin=221203,
                    AccountBalance=50000.00m,
                    IsLocked=false},

                new UserAccount{Id=2, FullName = "Charan",
                    AccountNumber=654321,
                    CardNumber =100100,
                    CardPin=100707,
                    AccountBalance=60000.00m,
                    IsLocked=false},

                new UserAccount{Id=3, FullName = "Magi",
                    AccountNumber=123456,
                    CardNumber =500500,
                    CardPin=190825,
                    AccountBalance=70000.00m,
                    IsLocked=false}
            };
            _listoftransactions = new List<Transaction>();
        }

        public void CheckBalance()
        {
            Utility.PrintMessage($"Your account balance is: {Utility.FormatAmount(selectedAccount.AccountBalance)}");
        }

        public void PlaceDeposit()
        {
            Console.WriteLine("\n Only Multiple of 500 and 1000 $ Allowed. \n");
            var transaction_amt = Validator.Convert<int>($"amount {AppScreen.cur}");

            Console.WriteLine("\n Checking and Counting bank notes");
            Utility.PrintDotAnimation();
            Console.WriteLine("");

            if (transaction_amt <= 0)
            {
                Utility.PrintMessage("Amount needs to be greater than zero", false);
                return;
            }
            if (transaction_amt % 500 != 0)
            {
                Utility.PrintMessage($"Enter deposit amount in multiples of 500 or 1000", false);
                return;
            }
            if (PreviewBankNotesCount(transaction_amt) == false)
            {
                Utility.PrintMessage($"You have cancelled your action", false);
                return;
            }

            
            InsertTransaction(selectedAccount.Id, TransactionType.Deposit, transaction_amt, "Deposit");
            selectedAccount.AccountBalance += transaction_amt; 
            Utility.PrintMessage($"Your deposit{Utility.FormatAmount(transaction_amt)}was successful!", true);
        }

        public void MakeWithDrawal()
        {
            var transaction_amt = 0;
            int selectedAmount = AppScreen.SelectAmount();
            if(selectedAmount == -1)
            {
                selectedAmount = AppScreen.SelectAmount();
            }
            else if (selectedAmount != 0)
            {
                transaction_amt = selectedAmount;
            }
            else
            {
                transaction_amt = Validator.Convert<int>($"amount {AppScreen.cur}");
            }

            if (transaction_amt <= 0)
            {
                Utility.PrintMessage("Amount need to be greater then zero");
                return;
            }
            if(transaction_amt % 500 !=  0)
            {
                Utility.PrintMessage("You can only Withdraw amount in 500s and 1000s");
                return ;
            }
            if (transaction_amt > selectedAccount.AccountBalance)
            {
                Utility.PrintMessage($"Withdrawal failed, your balance is too low to withdraw {Utility.FormatAmount(transaction_amt)}",false);
                return ;
            }
            if ((selectedAccount.AccountBalance -transaction_amt) < minimumKeptAmount)
            {
                Utility.PrintMessage($"WIthdrawl failed youraccount need to have to minimum {Utility.FormatAmount(minimumKeptAmount)}", false);
                return ;
            }

            InsertTransaction(selectedAccount.Id,TransactionType.Withdrawal, -transaction_amt,"");
            selectedAccount.AccountBalance -= transaction_amt;
            Utility.PrintMessage($"You have Successfuly Withdraw {Utility.FormatAmount(transaction_amt)}", true);
            
        }

        private bool PreviewBankNotesCount(int amount)
        {
            int thousandNotesCount = amount / 1000;
            int fiveHundredNotesCount = (amount / 1000) / 500;

            Console.WriteLine("\nSummary");
            Console.WriteLine("-------");
            Console.WriteLine($"{AppScreen.cur}1000 X {thousandNotesCount} = {1000 * thousandNotesCount}");
            Console.WriteLine($"{AppScreen.cur} 500 X {fiveHundredNotesCount} = {500 * fiveHundredNotesCount}");
            Console.WriteLine($"Total amount: {Utility.FormatAmount(amount)}\n\n");

            int opt = Validator.Convert<int>("1 to confirm");
            return opt.Equals(1);
        }

        public void InsertTransaction(long _UserBankAccountId, TransactionType _tranType, decimal _tranAmount, string _desc)
        {
            var transaction = new Transaction()
            {
                TransactinId = Utility.GetTransactionId(),
                UserBankAccountId = _UserBankAccountId,
                TransactionDate = DateTime.Now,
                TransactionType = _tranType,
                TransactionAmount = _tranAmount,
                Description = _desc
            };
            _listoftransactions.Add(transaction);
        }

        public void ViewTransaction()
        {
            //var filteredTransactionList = _listOfTransactions.Where(t => t.UserBankAccountId == selectedAccount.Id).ToList();
            var filteredTransactionList = _listoftransactions.Where(t => t.UserBankAccountId == selectedAccount.Id).ToList();
            //check if there's a transaction
            if (filteredTransactionList.Count <= 0)
            {
                Utility.PrintMessage("You have no transaction yet.", true);
            }
            else
            {
                var table = new ConsoleTable("Id", "Transaction Date", "Type", "Descriptions", "Amount " + AppScreen.cur);
                foreach (var tran in filteredTransactionList)
                {
                    table.AddRow(tran.TransactionId, tran.TransactionDate, tran.TransactionType, tran.Descriprion, tran.TransactionAmount);
                }
                table.Options.EnableCount = false;
                table.Write();
                Utility.PrintMessage($"You have {filteredTransactionList.Count} transaction(s)", true);
            }
        }

        private void ProcessInternalTransfer(InternalTransfer internalTransfer)
        {
            if(internalTransfer.TransferAmount <= 0)
            {
                Utility.PrintMessage($"Amount need to be more then zero", false);
                return;

                if (internalTransfer.TransferAmount > selectedAccount.AccountBalance)
                {
                    Utility.PrintMessage($"Transfer failed you do not have enough balance to transfer {Utility.FormatAmount(internalTransfer.TransferAmount)}");
                    return;
                }    

                if((selectedAccount.AccountBalance - minimumKeptAmount) < minimumKeptAmount)
                {
                    Utility.PrintMessage($"Transefer faile you account needs to have minimum {Utility.FormatAmount(minimumKeptAmount)}");
                    return;
                    var selectedBankAccountReciever = (from userAcc in userAccountList
                                                       where userAcc.AccountNumber == internalTransfer.RecipeintBankAccountNumber
                                                       select userAcc).FirstOrDefault();

                    if(selectedBankAccountReciever != null)
                    {
                        Utility.PrintMessage("Transfer failed. Reciber bank account number is invalied", false);
                        return;
                    }

                    if (selectedBankAccountReciever.FullName != internalTransfer.RecipeintBankAccountName)
                    {
                        Utility.PrintMessage("Transfer failed Recipient's bank account name dose not match", false);
                        return;
                    }

                    InsertTransaction(selectedAccount.Id, TransactionType.Transfer, internalTransfer.TransferAmount, "Transfered " + $"to {selectedBankAccountReciever.AccountNumber} ({selectedBankAccountReciever.FullName})");

                    selectedAccount.AccountBalance -= internalTransfer.TransferAmount;

                    InsertTransaction(selectedBankAccountReciever.Id, TransactionType.Transfer, internalTransfer.TransferAmount, "Transfered from" + $"{selectedAccount.AccountNumber}({selectedAccount.FullName})");

                    selectedBankAccountReciever.AccountBalance += internalTransfer.TransferAmount;

                    Utility.PrintMessage($"You have successfully transfered {Utility.FormatAmount(internalTransfer.TransferAmount)} to {internalTransfer.RecipeintBankAccountName}",true);

                }
            }
        }
    }
}
