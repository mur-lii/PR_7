//*************************************************************************
//* Практичсекая работа № 7                                               *
//* Выполнила: Трухина Е.Д., группа 2ИСП                                  *
//* Задание: составить программу циклической структуры: цикл с параметром *
//*************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR_7
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                Console.BackgroundColor = ConsoleColor.DarkMagenta;
                Console.Title = "Практическая работа 7";
                Console.ForegroundColor = ConsoleColor.White;
                Console.Clear();

                Console.WriteLine("Ряд: a_n = (3^n * n!) / (2n)!");
                Console.WriteLine("Найти сумму членов, модуль которых >= ε\n");

                Console.Write("Введите n = ");
                int n = Convert.ToInt32(Console.ReadLine());

                Console.Write("Введите эпсилон = ");
                double epsilon = Convert.ToDouble(Console.ReadLine());

                double sum = 0;

                for (int i = 1; i <= n; i++)
                {
                    Console.WriteLine($"\n---Член a{i}---");

                    //считаем 3^i циклом
                    double pow = Math.Pow(3, i);
                    Console.WriteLine($"3^{i} = {pow}");

                    //считаем i! циклом
                    double factN = 1;
                    Console.Write($"{i}! = 1");
                    for (int k = 2; k <= i; k++)
                    {
                        factN *= k;
                        Console.Write($" * {k}");
                    }
                    Console.WriteLine($" = {factN}");

                    //считаем (2i)! циклом
                    int twoI = 2 * i;
                    double fact2N = 1;
                    Console.Write($"({twoI})! = 1");
                    for (int k = 2; k <= twoI; k++)
                    {
                        fact2N *= k;
                        Console.Write($" * {k}");
                    }
                    Console.WriteLine($" = {fact2N}");

                    //проверка на переполнение
                    if (double.IsInfinity(fact2N) || double.IsInfinity(pow * factN))
                    {
                        Console.WriteLine("Переполнение double — пропускаем член.");
                        continue;
                    }

                    //числитель
                    double numerator = pow * factN;
                    Console.WriteLine($"Числитель: {pow} * {factN} = {numerator}");

                    //a_i
                    double a = numerator / fact2N;
                    Console.WriteLine($"a_{i} = {numerator} / {fact2N} = {a}");

                    //проверка условия через Math.Abs
                    if (Math.Abs(a) >= epsilon)
                    {
                        sum += a;
                        Console.WriteLine($"|{a}| >= {epsilon}. Сумма = {sum}");
                    }
                    else
                    {
                        Console.WriteLine($"|{a}| < {epsilon}.");
                    }
                }

                Console.WriteLine($"\nИтоговая сумма: {sum}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введено не число!");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: число слишком большое.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Непредвиденная ошибка: " + ex.Message);
            }

            Console.ReadKey();

        }
    }
}
