using FinanceTracker;
using System;
using System.Xml.Linq;

List<Transaction> transactions = new List<Transaction>();

Transaction transaction1 = new Transaction
{
    Id = 1,
    Name = "grocery",
    Amount = 450,
    Type = "expense",
    Date = DateTime.Now
};

Console.WriteLine("=== FinanceTracker ===");

Console.WriteLine($"ID: {transaction1.Id}");
Console.WriteLine($"Name: {transaction1.Name}");
Console.WriteLine($"Amount: {transaction1.Amount} SEK");
Console.WriteLine($"Type: {transaction1.Type}");
Console.WriteLine($"Date: {transaction1.Date}");

Transaction transaction2 = new Transaction ()
{
    Id =2,
    Name = "Salary",
    Amount = 3000,
    Type = "income",
    Date = DateTime.Now
};

Console.WriteLine($"ID: {transaction2.Id}");
Console.WriteLine($"Name: {transaction2.Name}");
Console.WriteLine($"Amount: {transaction2.Amount} SEK");
Console.WriteLine($"Type: {transaction2.Type}");
Console.WriteLine($"Date: {transaction2.Date}");


transactions.Add(transaction1);
transactions.Add(transaction2);


foreach (Transaction transaction in transactions)
{
    Console.WriteLine($"Name: {transaction.Name}");
    Console.WriteLine($"Amount: {transaction.Amount} SEK");
    Console.WriteLine($"Type: {transaction.Type}");
    Console.WriteLine("-------------");
}


decimal totalIncome = transactions
    .Where(transaction => transaction.Type == "income")
    .Sum(transaction => transaction.Amount);


decimal totalExpense = transactions
    .Where(transaction => transaction.Type == "expense")
    .Sum(transaction => transaction.Amount);
decimal balance = totalIncome - totalExpense;

var ExpenseTrasactions = transactions
    .Where(transaction => transaction.Amount > 1000)
    .ToList();

Console.WriteLine($"Total Income: {totalIncome} SEK");
Console.WriteLine($"Total Expenses: {totalExpense} SEK");
Console.WriteLine($"Balance: {balance} SEK");


//Console.WriteLine("whats is your name?");
//string? Name = Console.ReadLine();
//Console.WriteLine($"Hello {Name}!");
//Console.WriteLine("enter your age");
//string? Age = Console.ReadLine();

//Console.WriteLine("Enter Number");
//string? input = Console.ReadLine();
//if (decimal.TryParse(input, out decimal Amount))
//{
//    Console.WriteLine($"you entered {Amount}SEK");
//}
//else
//{
//    Console.WriteLine("Invalid text");
//}




Console.WriteLine("Enter your transaction name");
string? name = Console.ReadLine();

Console.WriteLine("Enter your number");
string? input = Console.ReadLine();

if (decimal.TryParse(input, out decimal amount))

{


    Transaction transaction3 = new Transaction
   
    {
        Id = 3,
        Name = name ?? "",
        Amount = amount,
        Type = "Expense",
        Date = DateTime.Now,
    };

    transactions.Add(transaction3);

    Console.WriteLine($"Transaction: {name}");
    Console.WriteLine($"Amount {amount} SEK");
}
else
{
    Console.WriteLine("Invalid Text");
}


