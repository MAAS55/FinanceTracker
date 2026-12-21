using FinanceTracker;
using FinanceTracker.Enums;



List<Transaction> transactions = new List<Transaction>();

Transaction transaction1 = new Transaction
{
    Id = 1,
    Name = "grocery",
    Amount = 450,
    Type = TransactionType.Expense,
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
    Type = TransactionType.Income,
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


Console.WriteLine("Enter your transaction name");
string? name = Console.ReadLine();

Console.WriteLine("Enter your number");
string? input = Console.ReadLine();

Console.WriteLine("Select your transaction type");
Console.WriteLine("1. Income");
Console.WriteLine("2. Expense");

string? typeInput = Console.ReadLine();

TransactionType type;

if (typeInput == "1")
{
    type = TransactionType.Income;
}
else if (typeInput == "2")
{
    type = TransactionType.Expense;
}
else
{
    Console.WriteLine("Invalid transaction type");
    return;
}



if (!string.IsNullOrWhiteSpace(name) && 
    decimal.TryParse(input, out decimal amount) && amount > 0)

{


    Transaction transaction3 = new Transaction
   
    {
        Id = 3,
        Name = name ?? "",
        Amount = amount,
        Type = type,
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



decimal totalIncome = transactions
    .Where(transaction => transaction.Type == TransactionType.Income)
    .Sum(transaction => transaction.Amount);

decimal totalExpense = transactions
    .Where(transaction => transaction.Type == TransactionType.Expense)
    .Sum(transaction => transaction.Amount);

decimal balance = totalIncome - totalExpense;

Console.WriteLine($"Total Income: {totalIncome} SEK");
Console.WriteLine($"Total Expenses: {totalExpense} SEK");
Console.WriteLine($"Balance: {balance} SEK");









