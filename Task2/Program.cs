using System;
using System.Collections.Generic;
namespace Task2;
class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        char choice;

        do
        {
            Console.WriteLine("P - Print numbers");
            Console.WriteLine("A - Add a number");
            Console.WriteLine("M - Display mean");
            Console.WriteLine("S - Display smallest number");
            Console.WriteLine("L - Display largest number");
            Console.WriteLine("F - Search for a number");
            Console.WriteLine("C - Clear the list");
            Console.WriteLine("Q - Quit");

            Console.Write("Enter your choice: ");
            choice = char.ToUpper(Console.ReadKey().KeyChar);
            Console.WriteLine();

            switch (choice)
            {
                case 'P':
                    if (numbers.Count == 0)
                        Console.WriteLine("[] - the list is empty");
                    else
                    {
                        Console.WriteLine("[");
                        for (int i = 0; i < numbers.Count; i++)
                            Console.Write(numbers[i] + " ");
                        Console.WriteLine("]");
                    }
                    break;

                case 'A':
                    Console.Write("Enter a number: ");
                    int num = int.Parse(Console.ReadLine());

                    if (numbers.Contains(num))
                        Console.WriteLine("Duplicate numbers are not allowed");
                    else
                    {
                        numbers.Add(num);
                        Console.WriteLine(num + " added.");
                    }
                    break;

                case 'M':
                    if (numbers.Count == 0)
                        Console.WriteLine("Unable to calculate the mean _ no data");
                    else
                    {
                        double mean = 0;
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            mean += numbers[i];
                        }

                        mean /= numbers.Count;
                        Console.WriteLine("Mean: " + mean);
                    }
                    break;

                case 'S':
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("Unable to determine the smallest number - list is empty");
                    }
                    else
                    {
                        int smallest = numbers[0];
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            if (numbers[i] < smallest)
                                smallest = numbers[i];
                        }
                        Console.WriteLine("The smallest number is " + smallest);
                    }
                    break;

                case 'L':
                    if (numbers.Count == 0)
                        Console.WriteLine("Unable to determine the largest number - list is empty");
                    else
                    {
                        int largest = numbers[0];
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            if (numbers[i] > largest)
                            {
                                largest = numbers[i];
                            }
                        }

                        Console.WriteLine("The largest number is " + largest);
                    }
                    break;

                case 'F':
                    Console.Write("Enter number to search: ");
                    int search = int.Parse(Console.ReadLine());

                    int index = numbers.IndexOf(search);

                    if (index != -1)
                        Console.WriteLine("Found at index: " + index);
                    else
                        Console.WriteLine("Number not found.");
                    break;

                case 'C':
                    numbers.Clear();
                    Console.WriteLine("List cleared.");
                    break;

                case 'Q':
                    Console.WriteLine("Goodbye");
                    break;

                default:
                    Console.WriteLine("Unknown selection, please try again");
                    break;
            }

        } while (choice != 'Q');
    }
}