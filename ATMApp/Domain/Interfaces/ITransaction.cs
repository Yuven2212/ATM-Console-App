using System;
using System.Collections.Generic;
using System.Text;
using ATMApp.Domain.Enums; 


namespace ATMApp.Domain.Interfaces
{
    internal interface ITransaction
    {
        void InsertTransaction(long _UserBankAccountId, TransactionType _tranType, decimal _tranAmount, string _desc); // ✅ Use enum
        void ViewTransaction();
    }
}
