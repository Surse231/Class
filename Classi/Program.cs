using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Classi
{
    class Phonebook
    {
        private string[] Numbers = new string[5];
        private string Owner;
        public string Date;


        public string owner
        {
            get { return Owner; }
            set
            {
                if (!string.IsNullOrEmpty(value)) { 
                    Owner = value;
            }
                else
                {
                    Console.WriteLine("Имя не модет быть пустым");
                }
            }
        }
        public Phonebook() { }

        public Phonebook(string owner)
        {
            Owner = owner;
        }

        public string this[int index]
        {
            get { return Numbers[index]; }
            set
            {
                if (value.Length > 6 && value.Length < 12)
                {
                    Numbers[index] = value;
                }
                else
                {
                    Console.WriteLine("Номер не может быть меньше 6 или больше 12 символов");
                    Numbers[index] = null;
                }
            }
        }

        public bool CheckDate(string date)
        {
            var regex = new Regex(@"^\d{2}\.\d{2}\.\d{4}$");
            if (regex.IsMatch(date))
            {
                Date = date;
                return true;
            }
            else
            {
                Console.WriteLine("Неверный формат даты (ожидается dd.MM.yyyy)");
                return false;
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Владелец {Owner}");
            Console.WriteLine("Номер телефона");
            for (int i = 0; i < Numbers.Length; i++)
            {
                if (!string.IsNullOrEmpty(Numbers[i]))
                {
                    Console.WriteLine(Numbers[i]);
                }
            }

            Console.WriteLine($"Дата {Date}");
        }


    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Phonebook phonebook = new Phonebook("Максим");
            Console.WriteLine("Введите номер телефона");
            string first=Console.ReadLine();
            Console.WriteLine(" ");
            phonebook[0]= first;
            phonebook[1]= "3123";
            phonebook[2] = "ffddf231313123221";
            phonebook[3] = "12345678\n";

            Console.WriteLine("Введите дату (dd.MM.yyyy):");
            string date = Console.ReadLine();
            phonebook.CheckDate(date);

            phonebook.PrintInfo(); 

        }
    }
}
