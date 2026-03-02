using System;

class Program
{
    static void Main()
    {
        int age;
        double income;
        int creditScore;

        Console.Write("Enter age: ");
        age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter monthly income: ");
        income = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter credit score: ");
        creditScore = Convert.ToInt32(Console.ReadLine());

        if (age >= 21)
        {
            if (income >= 25000)
            {
                if (creditScore >= 650)
                {
                    Console.WriteLine("Loan Approved");
                }
                else
                {
                    Console.WriteLine("Loan Rejected due to low credit score");
                }
            }
            else
            {
                Console.WriteLine("Loan Rejected due to insufficient income");
            }
        }
        else
        {
            Console.WriteLine("Loan Rejected due to age criteria");
        }

        Console.ReadLine();
    }
}