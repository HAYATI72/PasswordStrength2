using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordStrength
{
    public class Program
    {
        //static void Main(string[] args)
        //{
        //}


        static public class PsGetChecker
        {
            static public int GetMark(string password)
            {
                int mark = 0; // начальная оценка пароля
                if (password == "")  // если пароль пустой
                    return mark;

                // самостоятельно реализовать проверку на длинну пароля
                if (password.Length >= 8)
                    mark++;


                //  проверка наличия в пароле маленьких латинских букв
                foreach (char sim in password)
                {
                    if (sim >= 'a' && sim <= 'z')
                    {
                        mark++;
                        break;
                    }
                }

                // самостоятельно реализовать проверку наличия в пароле
                // больших латинских букв
                foreach (char sim in password)
                {
                    if (sim >= 'A' && sim <= 'Z')
                    {
                        mark++;
                        break;
                    }
                }

                // проверка наличия в пароле служебных символов
                string s = "+-*/.,()@#$%^&!";
                foreach (char sim in password)
                {
                    if (s.IndexOf(sim) != -1)
                    {
                        mark++;
                        break;
                    }
                }

                // самостоятельно реализовать проверку наличия в пароле
                // цифр
                foreach (char sim in password)
                {
                    if (sim >= '0' && sim <= '9')
                    {
                        mark++;
                        break;
                    }
                }

                return mark;
            }

            // Метод определения простого пароля
            public static bool SimplePassword(string password)
            {
                return GetMark(password) < 4;
            }
        }

    }
}
