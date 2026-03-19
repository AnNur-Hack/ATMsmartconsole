//SMART ATM SIMULATION PROJECT

using System;

int attempts = 0;
int maxAttempts = 3;

int correctPin = 7071;
string correctAccount = "1234567890";

int balance = 5000;

// withdrawal attempts
int withdrawalAttempts = 0;
int maxWithdrawalAttempts = 3;

// arrays
int[] deposits = [1000, 2000, 5000, 10000];
int[] withdrawals = [1000, 2000, 5000, 10000];

while (attempts < maxAttempts)
{
    Console.Write("Enter Account Number: ");
    string accountEntry = Console.ReadLine();

    Console.Write("Enter PIN: ");
    int pinEntry = int.Parse(Console.ReadLine());

    if (pinEntry == correctPin && accountEntry == correctAccount)
    {
        Console.WriteLine("Access granted");

        while (true)
        {
            Console.WriteLine("\n1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Exit");
            Console.Write("Choose option: ");

            int option = int.Parse(Console.ReadLine());

            switch (option)
            {
                case 1:
                    foreach (int amount in deposits)
                    {
                        balance += amount;
                        Console.WriteLine("Deposited: " + amount);
                    }
                    Console.WriteLine("Balance: " + balance);
                    break;

                case 2:
                    foreach (int amount in withdrawals)
                    {
                        if (withdrawalAttempts >= maxWithdrawalAttempts)
                        {
                            Console.WriteLine("Max withdrawal attempts exceeded");
                            break;
                        }

                        if (amount > balance)
                        {
                            Console.WriteLine("Withdrawal of " + amount + " failed (Insufficient balance)");
                        }
                        else
                        {
                            balance -= amount;
                            Console.WriteLine("Withdrawn: " + amount);
                        }

                        withdrawalAttempts++;
                    }
                    Console.WriteLine("Balance: " + balance);
                    break;

                case 3:
                    Console.WriteLine("Your current balance is: " + balance);
                    break;

                case 4:
                    Console.WriteLine("Thank you for using the ATM");
                    break;

                default:
                    Console.WriteLine("Invalid option");
                    break;
            }

            if (option == 4)
            {
                break; // exit menu loop
            }
        }

        break; // exit login loop
    }
    else
    {
        attempts++;
        Console.WriteLine("Invalid account or PIN");
    }
}

if (attempts == maxAttempts)
{
    Console.WriteLine("Max attempts exceeded, remove your card");
}
