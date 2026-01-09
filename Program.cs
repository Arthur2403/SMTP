using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var emailService = new EmailService();

        while (true)
        {
            Console.WriteLine("\n=== SpyMailer ===");
            Console.WriteLine("[1] Send All Emails");
            Console.WriteLine("[2] Test Single");
            Console.WriteLine("[3] Encrypt Text");
            Console.WriteLine("[0] Exit");
            Console.Write("Виберіть: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    emailService.SendAll();
                    break;

                case "2":
                    Console.Write("Email отримувача: ");
                    var email = Console.ReadLine();
                    Console.Write("Ім'я: ");
                    var name = Console.ReadLine();
                    emailService.SendSingle(email!, name!);
                    break;

                case "3":
                    Console.Write("Текст: ");
                    var text = Console.ReadLine();
                    Console.Write("Ключ (0-24): ");
                    int key = int.Parse(Console.ReadLine()!);
                    Console.WriteLine("Зашифровано:");
                    Console.WriteLine(CryptoHelper.Encrypt(text!, key));
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Невірний вибір");
                    break;
            }
        }
    }
}
