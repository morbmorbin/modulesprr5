using System;
using prr5.Models;
using ClassLibrary1;

namespace prr5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Создание новой учетной записи: ");

            Console.Write("Введите имя: ");
            string firstName = Console.ReadLine();

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine();

            Console.Write("Введите логин: ");
            string login = Console.ReadLine();

            Console.Write("Введите пароль: ");
            string password = Console.ReadLine();

            Lib lib = new Lib();
            string hashPassword = lib.Hash(password);

            Console.WriteLine("Хэшированный пароль: " + hashPassword);

            var db = Helper.GetContext();

            User newUser = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Login = login,
                PasswordHash = hashPassword
            };

            db.User.Add(newUser);
            db.SaveChanges();

            Console.WriteLine("Учётная запись добавлена");
            Console.ReadLine();
        }
    }
}
