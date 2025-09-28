/*
 * Class name: Banking App
 * Version 1
 * Author: Nicole McFadden
 */
using System.Xml.Serialization;

void BuildBankingApp()
{
    int choice;
    double depositAmount;
    double accountBalance = 1000.00;
    
    // Display the main menu screen
    Console.WriteLine("Please choose an option");
    Console.WriteLine("=======================");
    Console.WriteLine("1 - Deposit or withdraw funds");
    Console.WriteLine("2 - View current account information");
    Console.WriteLine("Please choose an option (1-2)");

    //Read users menu choice 
    //Convert the string to an integer
    // using explicit

    choice = Convert.ToInt32(Console.ReadLine());

 
    // The || in the loop represents OR
    // Which means that a menu choice of 1 OR 2
    // is accepted for this logical operation
    if (choice == 1 || choice == 2)
    {
        //valid menu choice
        if (choice == 1)
        {
            // Deposit or withdraw funds
            Console.WriteLine("You have chosen to deposit or withdraw funds");
            Console.WriteLine("How much do you want to deposit?");
            Console.WriteLine("Enter amount including pence using a decimal point");

            depositAmount = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"Your original account balance was {accountBalance}");

            accountBalance += depositAmount;
            Console.WriteLine($"Your new account balance is {accountBalance}");
        }
        if (choice == 2) 
        {
            // View current account information 
            Console.WriteLine("You have chosen to view current account information");
            Console.WriteLine($"Your current account balance is {accountBalance}");
        }
        else
        {
            // View current account information
            accountBalance = 1000.00;
            Console.WriteLine($"Your current account balance is {accountBalance}");
        }
    }
    else 
    {
        //Invalid menu choice
        Console.WriteLine("Invalid choice, please choose 1 or 2");
   
    }
}

BuildBankingApp();