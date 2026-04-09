using System;
using System.Collections.Generic;

namespace BankingAppv1;
class Program
{
    //I built a simple banking system that allows users to deposit, withdraw,
    //check balance, and view transaction history using lists and menu-driven logic.
    static void Main()
    {
        double balance = 0;
        List<string> history = new List<string>();

        while (true)
        {
            Console.WriteLine("=== Mini Banking App ===");
            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Transaction History");
            Console.WriteLine("5. Exit");

            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Balance: " + balance);
                    break;

                case "2":
                    Console.Write("Enter amount to deposit: ");
                    double deposit = Convert.ToDouble(Console.ReadLine());
                    balance += deposit;
                    history.Add("Deposited: " + deposit);
                    Console.WriteLine("Deposit successful.");
                    break;

                case "3":
                    Console.Write("Enter amount to withdraw: ");
                    double withdraw = Convert.ToDouble(Console.ReadLine());

                    if (withdraw > balance)
                    {
                        Console.WriteLine("Insufficient funds!");
                    }
                    else
                    {
                        balance -= withdraw;
                        history.Add("Withdrew: " + withdraw);
                        Console.WriteLine("Withdrawal successful.");
                    }
                    break;

                case "4":
                    Console.WriteLine("=== Transaction History ===");
                    foreach (string item in history)
                    {
                        Console.WriteLine(item);
                    }
                    break;

                case "5":
                    Console.WriteLine("Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid option!");
                    break;
            }

            Console.WriteLine();
        }
    }
}