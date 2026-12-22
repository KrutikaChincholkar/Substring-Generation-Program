using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a string: ");
        string str = Console.ReadLine();

        int len = str.Length;

        Console.WriteLine("All substrings are:");

        for (int i = 0; i < len; i++)
        {
            for (int j = i; j < len; j++)
            {
                for (int k = i; k <= j; k++)
                {
                    Console.Write(str[k]);
                }

                Console.WriteLine();
            }
        }
    }
}
