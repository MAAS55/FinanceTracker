using System;
using System.Collections.Generic;
using System.Text;
using FinanceTracker.Enums;

namespace FinanceTracker;

    internal class Transaction
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public DateTime Date { get; set; }

    }

