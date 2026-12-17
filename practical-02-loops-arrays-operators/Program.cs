using System;

class Program
{
    static void Main()
    {
        // LOOPS

        // 1. For Loop
        for (int i = 1; i <= 5; i++)
            Console.Write(i + " ");

        Console.WriteLine();

        // 2. While Loop
        int j = 1;
        while (j <= 5)
            Console.Write(j++ + " ");

        Console.WriteLine();

        // 3. Do-While Loop
        int k = 1;
        do
            Console.Write(k++ + " ");
        while (k <= 5);

        Console.WriteLine();

        // 4. Foreach Loop
        int[] a = { 1, 2, 3, 4, 5 };
        foreach (int x in a)
            Console.Write(x + " ");

        Console.WriteLine();

        // 5. Nested Loop
        for (int m = 1; m <= 3; m++)
        {
            for (int n = 1; n <= 3; n++)
                Console.Write("* ");
            Console.WriteLine();
        }

        // ARRAYS

        int[] arr = { 10, 20, 30, 40, 50 };

        // 1. Display Array
        foreach (int x in arr)
            Console.Write(x + " ");

        Console.WriteLine();

        // 2. Access Array Element
        Console.WriteLine("First: " + arr[0]);

        // 3. Update Array Element
        arr[0] = 100;
        Console.WriteLine("Updated: " + arr[0]);

        // 4. Array Length
        Console.WriteLine("Length: " + arr.Length);

        // 5. Sum of Array Elements
        int sum = 0;
        foreach (int x in arr)
            sum += x;
        Console.WriteLine("Sum: " + sum);

        // OPERATORS

        int p = 10, q = 5;

        // 1. Arithmetic
        Console.WriteLine("Arithmetic: " + (p + q));

        // 2. Relational
        Console.WriteLine("Relational: " + (p > q));

        // 3. Logical
        Console.WriteLine("Logical: " + (p > q && q > 0));

        // 4. Assignment
        p += q;
        Console.WriteLine("Assignment: " + p);

        // 5. Conditional
        Console.WriteLine("Conditional: " + (p > q ? p : q));
    }
}
