// what  is the exception handling mechanism in C# and how does it work?


// An exception is an error that occurs during the execution of a program.
// In C#, the exception handling mechanism allows developers to gracefully
// handle these errors and prevent the program from crashing.
// it means it allowes the deveoper to  write code and handle the exception.
// it maintains the normal flow of the application even when an error occurs.


// in exception  handling we have 4 keywords:


// 1. try: The code that may throw an exception is placed inside a try block.

// 2. catch: If an exception occurs in the try block, the control is transferred to the catch block where you can handle the exception.

// 3. finally: The code inside the finally block will always execute,
// regardless of whether an exception was thrown or caught.
// It is typically used for cleanup operations.
// 4. throw: This keyword is used to signal the occurrence of an exception.
// it is used to manually throw an exception when a certain condition is met.



using System;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("Exception Handling in C#");

        try
        {
            Console.WriteLine("Enter  a Number: ");

            int num1= Convert.ToInt32(Console.ReadLine());



            Console.WriteLine("Enter  another Number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());




            //mannuall throwing an exception if num2 is zero to avoid division by zero error


            if (num2 == 0)
            {
                throw new DivideByZeroException("Second number can not be Zero.");
            }

            int result = num1 / num2;

            Console.WriteLine($"Result of {num1} / {num2} = {result}");
        }

        catch (FormatException ex)
        {
            Console.WriteLine("Input was not in a correct format. Please enter a valid number.");
            Console.WriteLine($"Error Details: {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Cannot divide by zero. Please enter a non-zero number.");
            Console.WriteLine($"Error Details: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An unexpected error occurred.");
            Console.WriteLine($"Error Details: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("This block will always execute, regardless of exceptions.");
        }

    }
}