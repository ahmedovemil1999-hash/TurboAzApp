using System;
using System.Text.RegularExpressions;

namespace TurboAzApp.Helpers
{
    public static class ConsoleHelper
    {
        
        public static string ReadEmail(string message)
        {
            while (true)
            {
                Console.Write($"{message}: ");
                string email = Console.ReadLine()?.Trim();

               
                string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                if (!string.IsNullOrEmpty(email) && Regex.IsMatch(email, pattern))
                {
                    return email;
                }

                WriteError("Xəta: Email formatı yanlışdır! (Nümunə: eliyev@mail.com)");
            }
        }

      
        public static string ReadPhone(string message)
        {
            while (true)
            {
                Console.Write($"{message} (Məs: 0552223344): ");
                string phone = Console.ReadLine()?.Trim();

                
                if (!string.IsNullOrEmpty(phone) &&
                    phone.Length == 10 &&
                    long.TryParse(phone, out _) &&
                    phone.StartsWith("0"))
                {
                    return phone;
                }

                WriteError("Xəta: Nömrə 10 rəqəmli olmalı və 0 ilə başlamalıdır!");
            }
        }

        public static int ReadInt(string message)
        {
            int result;
            while (true)
            {
                Console.Write($"{message}: ");
                if (int.TryParse(Console.ReadLine(), out result))
                    return result;

                WriteError("Xəta: Zəhmət olmasa düzgün rəqəm daxil edin!");
            }
        }

       
        public static decimal ReadDecimal(string message)
        {
            decimal result;
            while (true)
            {
                Console.Write($"{message}: ");
                if (decimal.TryParse(Console.ReadLine(), out result))
                    return result;

                WriteError("Xəta: Məbləği düzgün rəqəmlərlə qeyd edin!");
            }
        }

        
        public static void WriteError(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
        }

        public static void WriteSuccess(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(msg);
            Console.ResetColor();
        }

        public static T SelectFromList<T>(string title, List<T> list, Func<T, string> propertySelector)
        {
            Console.WriteLine($"\n--- {title} ---");

           
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {propertySelector(list[i])}");
            }

            while (true)
            {
                int choice = ReadInt("Seciminiz (nomre daxil edin)");

             
                if (choice > 0 && choice <= list.Count)
                {
                    return list[choice - 1];
                }

                WriteError("Xeta: Siyahidaki nomrelerden birini secin!");
            }


        }
        public static string ReadString(string message, bool allowNumbers = true)
        {
            while (true)
            {
                Console.Write($"{message}: ");
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    WriteError("Xəta: Bu xana boş qala bilməz!");
                    continue;
                }

                
                if (!allowNumbers && Regex.IsMatch(input, @"\d"))
                {
                    WriteError("Xəta: Burada rəqəmlərdən istifadə etmək olmaz!");
                    continue;
                }

                return input;
            }
        }

        public static int ReadYear(string message, int? minLimit = null)
        {
            while (true)
            {
                int year = ReadInt(message);
                int currentYear = DateTime.Now.Year;

                
                if (year < 1950 || year > currentYear)
                {
                    WriteError($"Xəta: İl 1950 ilə {currentYear} arasında olmalıdır!");
                    continue;
                }

                
                if (minLimit.HasValue && year < minLimit.Value)
                {
                    WriteError($"Xəta: Maksimum il ({year}) minimum ildən ({minLimit.Value}) kiçik ola bilməz!");
                    continue;
                }

                return year;
            }
        }

        public static decimal ReadPriceRange(string label, decimal? minLimit = null)
        {
            while (true)
            {
                decimal value = ReadDecimal(label);

                if (value <= 0)
                {
                    WriteError("Xəta: Qiymət 0-dan böyük olmalıdır!");
                    continue;
                }

                if (minLimit.HasValue && value < minLimit.Value)
                {
                    WriteError($"Xəta: Maksimum qiymət ({value}) minimumdan ({minLimit.Value}) kiçik ola bilməz!");
                    continue;
                }

                return value;
            }
        }

        public static int ReadMileage(string message, int? minLimit = null)
        {
            while (true)
            {
                int mileage = ReadInt(message);

                if (mileage < 0)
                {
                    WriteError("Xəta: Yürüş mənfi ola bilməz!");
                    continue;
                }

                if (minLimit.HasValue && mileage < minLimit.Value)
                {
                    WriteError($"Xəta: Maksimum yürüş ({mileage}) minimumdan ({minLimit.Value}) kiçik ola bilməz!");
                    continue;
                }

                return mileage;
            }
        }
    }
}
