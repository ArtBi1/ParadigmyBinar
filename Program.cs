using System;

class Program
{
    static int BinarySearch(int[] arr, int target)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left <= right)
        {
            int mid = (left + right) / 2;

            if (arr[mid] == target)
                return mid;
            else if (arr[mid] < target)
                left = mid + 1; // ищем справа
            else
                right = mid - 1; // ищем слева
        }

        return -1; // элемент не найден
    }

    static void Main()
    {
        int[] arr = { 1, 3, 5, 7, 9, 11, 15, 20 };
        int target = 7;

        int result = BinarySearch(arr, target);
        Console.WriteLine("Индекс элемента: " + result); // Ожидается 3
    }
}