// Одномерные массивы, вариант 11, высокий уровень
//try
//{
//    int[] arr = new int[12];
//    Random rnd = new Random();

//    // Заполнение массива случайными 0 и 1
//    for (int i = 0; i < arr.Length; i++)
//    {
//        arr[i] = rnd.Next(0, 2); // 0 или 1
//    }

//    Console.WriteLine("Случайный массив:");
//    for (int i = 0; i < arr.Length; i++)
//        Console.Write(arr[i] + " ");
//    Console.WriteLine();

//    int count0 = 0;
//    int count1 = 0;
//    int[] temp = new int[arr.Length];
//    int k = 0;

//    for (int i = 0; i < arr.Length; i++)
//    {
//        if (arr[i] == 0 && count0 < 2)
//        {
//            temp[k++] = arr[i];
//            count0++;
//        }
//        else if (arr[i] == 1 && count1 < 2)
//        {
//            temp[k++] = arr[i];
//            count1++;
//        }
//    }

//    int[] result = new int[k];
//    for (int i = 0; i < k; i++)
//        result[i] = temp[i];

//    Console.WriteLine("Результат:");
//    for (int i = 0; i < result.Length; i++)
//        Console.Write(result[i] + " ");
//}

//catch (Exception e)
//{
//    Console.WriteLine(e.Message);
//}

// Двумерные массивы, вариант 4, высокий уровень
//try
//{
//    int n = 4;
//    int[,] matrix = new int[n, n];
//    Random rnd = new Random();

//    Console.WriteLine("Матрица:");
//    for (int i = 0; i < n; i++)
//    {
//        for (int j = 0; j < n; j++)
//        {
//            matrix[i, j] = rnd.Next(-10, 10); // Заполнение случайными числами
//            Console.Write(matrix[i, j] + "\t");
//        }
//        Console.WriteLine();
//    }

//    // Формирование одномерного массива из элементов под главной диагональю
//    int length = (n * (n - 1)) / 2;
//    int[] arr = new int[length];
//    int idx = 0;

//    for (int i = 1; i < n; i++)
//    {
//        for (int j = 0; j < i; j++)
//        {
//            arr[idx++] = matrix[i, j];
//        }
//    }

//    // Вывод массива до сортировки
//    Console.WriteLine("\nМассив ниже главной диагонали до сортировки:");
//    foreach (int val in arr)
//    {
//        Console.Write(val + " ");
//    }
//    Console.WriteLine();

//    // Сортировка массива
//    Array.Sort(arr);

//    // Вывод массива после сортировки
//    Console.WriteLine("Массив ниже главной диагонали после сортировки:");
//    foreach (int val in arr)
//    {
//        Console.Write(val + " ");
//    }
//    Console.WriteLine();
//}

//catch (Exception e)
//{
//    Console.WriteLine(e.Message);
//}