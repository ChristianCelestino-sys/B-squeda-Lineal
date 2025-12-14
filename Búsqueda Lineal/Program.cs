using System;

class LinearSearchDemo
{
    static int LinearSearch(int[] array, int target)
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == target)
                return i;
        }
        return -1;
    }

    static void Main()
    {
        int[] numbers = { 5, 8, 2, 9, 1 };
        int target = 9;

        int result = LinearSearch(numbers, target);

        if (result != -1)
            Console.WriteLine("Element found at index: " + result);
        else
            Console.WriteLine("Element not found");

        Console.ReadKey();
    }
}
