using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace ArrayAnalysis
{
    public class ArrayProcessor
    {
        private double[] array;
        private Random random = new Random();

        public ArrayProcessor(int size)
        {
            array = new double[size];
            GenerateArray();
        }

        public void GenerateArray()
        {
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = Math.Round(random.NextDouble() * 20 - 10, 2);
            }
        }

        public List<double> FindMinPositiveElements()
        {
            var positiveElements = array.Where(x => x > 0).ToArray();

            if (positiveElements.Length == 0)
                return new List<double>();

            double minPositive = positiveElements.Min();
            return array.Where(x => x == minPositive && x > 0).ToList();
        }

        public void PrintArray()
        {
            Console.WriteLine("Массив: [" + string.Join(", ", array) + "]");
        }

        public double[] Array => array;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Анализ массива вещественных чисел ===");

            try
            {
                Console.Write("Введите размер массива: ");
                int size = int.Parse(Console.ReadLine());

                if (size <= 0)
                {
                    Console.WriteLine("Размер массива должен быть положительным числом!");
                    return;
                }

                var stopwatch = Stopwatch.StartNew();

                ArrayProcessor processor = new ArrayProcessor(size);
                processor.PrintArray();

                var minPositiveElements = processor.FindMinPositiveElements();
                stopwatch.Stop();

                if (minPositiveElements.Count > 0)
                {
                    Console.WriteLine($"Минимальные положительные элементы: [{string.Join(", ", minPositiveElements)}]");
                    Console.WriteLine($"Количество: {minPositiveElements.Count}");
                }
                else
                {
                    Console.WriteLine("В массиве нет положительных элементов");
                }

                Console.WriteLine($"Время выполнения: {stopwatch.ElapsedMilliseconds} мс");
                Console.WriteLine($"Память процесса: {Process.GetCurrentProcess().WorkingSet64 / 1024 / 1024} МБ");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введите корректное число!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}