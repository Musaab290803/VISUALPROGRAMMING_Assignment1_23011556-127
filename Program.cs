using System;
using System.Linq; // Added for simplified array functions in the combined code

class CombinedPrograms
{
    static void Main()
    {
        bool keepRunning = true;
        while (keepRunning)
        {
            Console.Clear();
            Console.WriteLine("===================================");
            Console.WriteLine("           C# Program Menu         ");
            Console.WriteLine("===================================");
            Console.WriteLine(" 1. Simple Calculator (Calculator.cs)");
            Console.WriteLine(" 2. Factorial Calculator (Factorial.cs)");
            Console.WriteLine(" 3. Reverse a Number (ReverseNumber.cs)");
            Console.WriteLine(" 4. Find Max and Min in 10 Numbers (MinNdMaxNum.cs)");
            Console.WriteLine(" 5. Count Even/Odd in 10 Numbers (CountEvenOdd.cs)");
            Console.WriteLine(" 6. Check if Number is Even or Odd (Checker.cs)");
            Console.WriteLine(" 7. Calculate Sum of Natural Numbers (SumOfNaturalNumbers.cs)");
            Console.WriteLine(" 8. Display Multiplication Table (MultiplicationTable.cs)");
            Console.WriteLine(" 9. Evaluate Grade (GradeEvaluator.cs)");
            Console.WriteLine(" 10. Search Element in Array (ArraySearch.cs)");
            Console.WriteLine(" 0. Exit");
            Console.WriteLine("-----------------------------------");
            Console.Write("Enter your choice (0-10): ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        SimpleCalculator();
                        break;
                    case "2":
                        FactorialCalculator();
                        break;
                    case "3":
                        ReverseNumber();
                        break;
                    case "4":
                        FindMinMax();
                        break;
                    case "5":
                        CountEvenOdd();
                        break;
                    case "6":
                        CheckEvenOdd();
                        break;
                    case "7":
                        SumOfNaturalNumbers();
                        break;
                    case "8":
                        MultiplicationTable();
                        break;
                    case "9":
                        GradeEvaluator();
                        break;
                    case "10":
                        ArraySearch();
                        break;
                    case "0":
                        keepRunning = false;
                        Console.WriteLine("Exiting program. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter a number between 0 and 10.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\nError: Invalid input. Please ensure you are entering the correct type of data (e.g., numbers where expected).");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("\nError: You must enter exactly 10 numbers separated by spaces for array-based operations.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nAn unexpected error occurred: {ex.Message}");
            }

            if (keepRunning)
            {
                Console.WriteLine("\nPress any key to return to the menu...");
                Console.ReadKey();
            }
        }
    }

    // --- Program Methods ---

    // Based on Calculator.cs
    static void SimpleCalculator()
    {
        Console.WriteLine("--- Simple Calculator ---");
        double num1, num2, result;
        char operations;

        Console.Write("Enter first number: ");
        num1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Enter second number: ");
        num2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("\n + : Addition");
        Console.WriteLine(" - : Subtraction");
        Console.WriteLine(" * : Multiplication");
        Console.WriteLine(" / : Division");
        Console.Write("\nEnter Your choice (+, -, *, /): ");
        operations = Convert.ToChar(Console.ReadLine());

        switch (operations)
        {
            case '+':
                result = num1 + num2;
                Console.WriteLine($"Result: {num1} + {num2} = {result}");
                break;
            case '-':
                result = num1 - num2;
                Console.WriteLine($"Result: {num1} - {num2} = {result}");
                break;
            case '*':
                result = num1 * num2;
                Console.WriteLine($"Result: {num1} * {num2} = {result}");
                break;
            case '/':
                if (num2 == 0)
                {
                    Console.WriteLine("Error: Division by zero is not allowed.");
                }
                else
                {
                    result = num1 / num2;
                    Console.WriteLine($"Result: {num1} / {num2} = {result}");
                }
                break;
            default:
                Console.WriteLine("Error: Invalid operation choice.");
                break;
        }
    }

    // Based on Factorial.cs
    static void FactorialCalculator()
    {
        Console.WriteLine("--- Factorial Calculator ---");
        Console.Write("Enter a non-negative number to find its factorial: ");
        int num = Convert.ToInt32(Console.ReadLine());

        if (num < 0)
        {
            Console.WriteLine("Factorial is not defined for negative numbers.");
            return;
        }

        long factorial = 1; // Use long to handle larger factorials
        int i = 1;
        while (i <= num)
        {
            factorial *= i;
            i++;
        }
        Console.WriteLine($"The factorial of {num} is: {factorial}");
    }

    // Based on ReverseNumber.cs
    static void ReverseNumber()
    {
        Console.WriteLine("--- Reverse Number ---");
        Console.Write("Enter a number to be Reversed: ");
        int num = Convert.ToInt32(Console.ReadLine());
        int originalNum = num; // Save original number for output
        int reversed = 0;

        while (num != 0)
        {
            int digit = num % 10;
            reversed = (reversed * 10) + digit;
            num /= 10; // Use /= for division
        }
        Console.WriteLine($"The reversed number of {originalNum} is: {reversed}");
    }

    // Based on MinNdMaxNum.cs
    static void FindMinMax()
    {
        Console.WriteLine("--- Find Max and Min in 10 Numbers ---");
        Console.WriteLine("Enter 10 numbers separated by spaces:");
        string input = Console.ReadLine();

        // Use Split and Select to convert directly to an array of integers
        int[] numbers = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                             .Select(int.Parse)
                             .ToArray();

        if (numbers.Length != 10)
        {
            Console.WriteLine("Error: You must enter exactly 10 numbers.");
            return;
        }

        // Simpler way to find max/min using LINQ (System.Linq)
        int max = numbers.Max();
        int min = numbers.Min();

        // Alternatively, the original loop-based approach (kept for reference):
        /*
        int max = numbers[0];
        int min = numbers[0];
        for (int i = 1; i < 10; i++)
        {
            if (numbers[i] > max)
                max = numbers[i];
            if (numbers[i] < min)
                min = numbers[i];
        }
        */

        Console.WriteLine($"\nMaximum number: {max}");
        Console.WriteLine($"Minimum number: {min}");
    }

    // Based on CountEvenOdd.cs
    static void CountEvenOdd()
    {
        Console.WriteLine("--- Count Even/Odd in 10 Numbers ---");
        Console.WriteLine("Enter 10 numbers separated by spaces:");
        string input = Console.ReadLine();

        string[] parts = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 10)
        {
            Console.WriteLine("Error: You must enter exactly 10 numbers.");
            return;
        }

        int evenCount = 0, oddCount = 0;

        foreach (string part in parts)
        {
            int num = Convert.ToInt32(part);

            if (num % 2 == 0)
                evenCount++;
            else
                oddCount++;
        }

        Console.WriteLine($"\nTotal Even numbers: {evenCount}");
        Console.WriteLine($"Total Odd numbers: {oddCount}");
    }

    // Based on Checker.cs
    static void CheckEvenOdd()
    {
        Console.WriteLine("--- Check Even or Odd ---");
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number % 2 == 0)
            Console.WriteLine($"{number} is Even");
        else
            Console.WriteLine($"{number} is Odd");
    }

    // Based on SumOfNaturalNumbers.cs
    static void SumOfNaturalNumbers()
    {
        Console.WriteLine("--- Sum of Natural Numbers ---");
        Console.Write("Enter the maximum number (n): ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (n < 1)
        {
            Console.WriteLine("Please enter a number greater than or equal to 1.");
            return;
        }

        // Using the mathematical formula for faster calculation: sum = n * (n + 1) / 2
        // int sum = n * (n + 1) / 2;

        // Using the original loop for consistency with the file:
        int sum = 0;
        for (int i = 1; i <= n; i++) // Start loop from 1
        {
            sum += i;
        }

        Console.WriteLine($"The sum of numbers from 1 to {n} is: {sum}");
    }

    // Based on MultiplicationTable.cs
    static void MultiplicationTable()
    {
        Console.WriteLine("--- Multiplication Table ---");
        Console.Write("Enter the Number of the Table: ");
        int num = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"\nMultiplication Table for {num}:");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{num} x {i} = {num * i}");
        }
    }

    // Based on GradeEvaluator.cs
    static void GradeEvaluator()
    {
        Console.WriteLine("--- Grade Evaluator ---");
        Console.Write("Enter the Marks: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number < 0 || number > 100)
        {
            Console.WriteLine("Invalid input. Please enter marks between 0 and 100.");
        }
        else if (number >= 85)
        {
            Console.WriteLine("The Grade is A");
        }
        else if (number >= 70) // since it's already less than 85 from the previous condition, no need for `&& number <= 84`
        {
            Console.WriteLine("The Grade is B");
        }
        else if (number >= 55) // since it's already less than 70
        {
            Console.WriteLine("The Grade is C");
        }
        else if (number >= 40) // since it's already less than 55
        {
            Console.WriteLine("The Grade is D");
        }
        else
        {
            Console.WriteLine("The Grade is F");
        }
    }

    // Based on ArraySearch.cs
    static void ArraySearch()
    {
        Console.WriteLine("--- Search Element in Array ---");
        int[] numbers = new int[10];

        Console.WriteLine("Enter 10 numbers one by one:");
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Enter number {i + 1}: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.Write("\nEnter the number you want to search: ");
        int searchNum = Convert.ToInt32(Console.ReadLine());

        bool found = false;
        int position = -1;

        // Linear Search
        for (int i = 0; i < 10; i++)
        {
            if (numbers[i] == searchNum)
            {
                found = true;
                position = i + 1; // 1-based index for user
                break; // stop searching once found
            }
        }

        if (found)
            Console.WriteLine($"\n{searchNum} exists in the array at position {position}!");
        else
            Console.WriteLine($"\n{searchNum} does NOT exist in the array.");
    }
}