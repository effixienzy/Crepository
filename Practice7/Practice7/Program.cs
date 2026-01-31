using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] array = { 3, -1, 5, 0, 3, 8, -2, 5 };

        Task1(array);
        Task2(array);
        Task3(array);
        Task4(array);
        Task5(array);
        Task6();
        Task7(array);
        Task8(array);
        Task9(array);
        Task10();
        Task11(array);
        Task12();
        Task13(array);
        Task14(array);
        Task15(array);
        Task16();
        Task17();
        Task18(array);
    }

    static void Task1(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
            Console.Write(arr[i] + " ");
        Console.WriteLine();
    }

    
    static void Task2(int[] arr)
    {
        foreach (int x in arr)
            Console.Write(x + " ");
        Console.WriteLine();
    }

  
    static void Task3(int[] arr)
    {
        int sum = 0;
        foreach (int x in arr)
            sum += x;

        double avg = (double)sum / arr.Length;
        Console.WriteLine($"sum: {sum}, average: {avg}");
    }


    static void Task4(int[] arr)
    {
        int max = arr[0];
        foreach (int x in arr)
            if (x > max) max = x;

        Console.WriteLine("max: " + max);
    }


    static void Task5(int[] arr)
    {
        foreach (int x in arr)
            if (x % 2 == 0)
                Console.Write(x + " ");
        Console.WriteLine();
    }


    static void Task6()
    {
        int[] arr = new int[5];
        for (int i = 0; i < 5; i++)
            arr[i] = int.Parse(Console.ReadLine());
        Console.WriteLine(string.Join(", ", arr));
    }

    static void Task7(int[] arr)
    {
        int pos = 0, neg = 0, zero = 0;
        foreach (int x in arr)
        {
            if (x > 0) pos++;
            else if (x < 0) neg++;
            else zero++;
        }

        Console.WriteLine($"p: {pos}, n: {neg}, zero: {zero}");
    }

    static void Task8(int[] arr)
    {
        int min = arr[0], max = arr[0];
        int minIndex = 0, maxIndex = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] < min) { min = arr[i]; minIndex = i; }
            if (arr[i] > max) { max = arr[i]; maxIndex = i; }
        }

        Console.WriteLine($"min {min} at {minIndex}, max {max} at {maxIndex}");
    }


    static void Task9(int[] arr)
    {
        int[] rev = new int[arr.Length];
        for (int i = 0; i < arr.Length; i++)
            rev[i] = arr[arr.Length - 1 - i];

        Console.WriteLine(string.Join(", ", rev));
    }


    static void Task10()
    {
        int[] a = { 1, 2, 3 };
        int[] b = { 4, 5 };

        int[] c = new int[a.Length + b.Length];
        a.CopyTo(c, 0);
        b.CopyTo(c, a.Length);
        Console.WriteLine(string.Join(", ", c));
    }

    static void Task11(int[] arr)
    {
        int n = int.Parse(Console.ReadLine());
        bool found = false;

        foreach (int x in arr)
            if (x == n) found = true;

        Console.WriteLine(found);
    }
    static void Task12()
    {
        int[] a = { 1, 2, 3, 4 };
        int[] b = { 3, 4, 5 };

        foreach (int x in a)
            if (b.Contains(x))
                Console.Write(x + " ");
        Console.WriteLine();
    }
    static void Task13(int[] arr)
    {
        foreach (int x in arr)
            if (arr.Count(y => y == x) == 1)
            {
                Console.WriteLine("First unique: " + x);
                return;
            }
    }
    static void Task14(int[] arr)
    {
        int maxCount = 0, value = arr[0];

        foreach (int x in arr)
        {
            int count = arr.Count(y => y == x);
            if (count > maxCount)
            {
                maxCount = count;
                value = x;
            }
        }

        Console.WriteLine($"xshiri: {value}");
    }

    static void Task15(int[] arr)
    {
        foreach (int x in arr.Distinct())
        {
            int count = arr.Count(y => y == x);
            if (count > 1)
                Console.WriteLine($"{x} appears {count} times");
        }
    }

    static void Task16()
    {
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine());

        int[] arr = new int[size];
        Random rnd = new Random();

        for (int i = 0; i < size; i++)
            arr[i] = rnd.Next(1, 101);

        Console.WriteLine("Generated: " + string.Join(", ", arr));

        int n = int.Parse(Console.ReadLine());
        int index = Array.IndexOf(arr, n);

        if (index >= 0)
            Console.WriteLine($"Number {n} is at {index} index");
        else
            Console.WriteLine($"Number {n} not found!");
    }

    static void Task17()
    {
        int[] arr = { 1, 2, 3, 4, 5 };
        Random rnd = new Random();

        Console.WriteLine("Original: " + string.Join(", ", arr));

        while (true)
        {
            Console.ReadLine();
            for (int i = 0; i < arr.Length; i++)
            {
                int j = rnd.Next(arr.Length);
                int temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
            }
            Console.WriteLine("shuffled: " + string.Join(", ", arr));
        }
    }

    static void Task18(int[] arr)
    {
        int[] a = (int[])arr.Clone();

        for (int i = 0; i < a.Length - 1; i++)
            for (int j = 0; j < a.Length - i - 1; j++)
                if (a[j] > a[j + 1])
                {
                    int temp = a[j];
                    a[j] = a[j + 1];
                    a[j + 1] = temp;
                }

        Console.WriteLine("gasortili: " + string.Join(", ", a));
    }
}
