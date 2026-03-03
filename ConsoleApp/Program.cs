using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PasswordStrength.Program;

namespace ConsoleApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите пароль: ");
            string password = Console.ReadLine();

            int mark = PsGetChecker.GetMark(password);
            bool isSimple = PsGetChecker.SimplePassword(password);

            Console.WriteLine($"Оценка сложности: {mark} из 5");

            if (isSimple)
                Console.WriteLine("Пароль простой!");
            else
                Console.WriteLine("Пароль сложный!");

            Console.ReadKey();
        }
    }
}