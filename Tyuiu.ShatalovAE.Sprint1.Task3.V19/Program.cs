using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Tyuiu.ShatalovAE.Sprint1.Task3.V19.Lib;

namespace Tyuiu.ShatalovAE.Sprint1.Task3.V19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #1 | Выполнил: Шаталов А. Е. | ПИНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                               *");
            Console.WriteLine("* Тема: Операторы составного присваивания                                 *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #19                                                             *");
            Console.WriteLine("* Выполнил: Шаталов Алексей Евгеньевич | ПИНб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, которая печатает true или false в зависимости от    *");
            Console.WriteLine("* того, может ли шахматная фигура «Слон» с одного заданного поля          *");
            Console.WriteLine("* шахматной доски перейти за один ход на другое (координаты от 1 до 8).   *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            double x1, y1, x2, y2;

            Console.WriteLine("Введите координату x1 (от 1 до 8):");
            x1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите координату y1 (от 1 до 8):");
            y1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите координату x2 (от 1 до 8):");
            x2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Введите координату y2 (от 1 до 8):");
            y2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.ElephCanMove(x1, x2, y1, y2));
            Console.ReadKey();
        }
    }
}
