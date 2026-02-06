using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] numbers = { 1, 2, 3, 4, 5, 8, 13, 21, 22, 25, 29 };

        Func<int[], Predicate<int>, int[]> filterArray = (arr, condition) =>
        {
            List<int> result = new List<int>();
            foreach (int n in arr)
                if (condition(n))
                    result.Add(n);
            return result.ToArray();
        };

        Predicate<int> isEven = n => n % 2 == 0;
        Predicate<int> isOdd = n => n % 2 != 0;
        Predicate<int> isPrime = n =>
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        };
        Predicate<int> isFibonacci = n =>
        {
            int a = 0, b = 1;
            while (b < n)
            {
                int temp = a + b;
                a = b;
                b = temp;
            }
            return b == n || n == 0;
        };

        PrintArray("Even", filterArray(numbers, isEven));
        PrintArray("Odd", filterArray(numbers, isOdd));
        PrintArray("Prime", filterArray(numbers, isPrime));
        PrintArray("Fibonacci", filterArray(numbers, isFibonacci));

        Action showTime = () => Console.WriteLine($"Time: {DateTime.Now.ToLongTimeString()}");
        Action showDate = () => Console.WriteLine($"Date: {DateTime.Now.ToShortDateString()}");
        Action showDay = () => Console.WriteLine($"Day: {DateTime.Now.DayOfWeek}");

        Func<double, double, double> triangleArea = (b, h) => 0.5 * b * h;
        Func<double, double, double> rectangleArea = (a, b) => a * b;

        showTime();
        showDate();
        showDay();

        Console.WriteLine($"Triangle area: {triangleArea(5, 4)}");
        Console.WriteLine($"Rectangle area: {rectangleArea(6, 3)}");
    }

    static void PrintArray(string title, int[] arr)
    {
        Console.WriteLine($"{title}: {string.Join(", ", arr)}");
    }
}
