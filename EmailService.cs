using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text.Json;
using System.Threading;

public class EmailService
{
    private readonly Config _config;
    private readonly Random _random = new();

    public EmailService()
    {
        _config = JsonSerializer.Deserialize<Config>(File.ReadAllText("config.json"))!;
    }

    public void SendAll()
    {
        var emails = File.ReadAllLines("emails.txt");
        int success = 0;

        for (int i = 0; i < emails.Length; i++)
        {
            var parts = emails[i].Split(';');
            if (SendWithRetry(parts[0], parts[1]))
                success++;

            DrawProgress(i + 1, emails.Length);
        }

        Console.WriteLine($"\n✓ {success}/{emails.Length} листів успішно!");
    }

    public void SendSingle(string email, string name)
    {
        SendWithRetry(email, name);
    }

    private bool SendWithRetry(string email, string name)
    {
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            try
            {
                SendEmail(email, name);
                Log(email);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка ({attempt}): {ex.Message}");
                Thread.Sleep(1000);
            }
        }
        return false;
    }

    private void SendEmail(string email, string name)
    {
        int key = _config.StudentNumber % 25;
        var messages = File.ReadAllLines("messages.txt");
        var message = messages[_random.Next(messages.Length)];

        string encrypted = CryptoHelper.Encrypt(message, key);

        var mail = new MailMessage
        {
            From = new MailAddress(_config.Smtp.Email),
            Subject = "🔐 Spy Message",
            IsBodyHtml = true,
            Body = $"""
            <h3>Привіт, {name}!</h3>
            <p><b>Зашифроване повідомлення:</b></p>
            <p>{encrypted}</p>
            <hr>
            <p>Ключ: {key}</p>
            """
        };

        mail.To.Add(email);
        AddRandomAttachment(mail);

        var client = new SmtpClient(_config.Smtp.Host, _config.Smtp.Port)
        {
            Credentials = new NetworkCredential(
                _config.Smtp.Email,
                _config.Smtp.Password),
            EnableSsl = true
        };

        client.Send(mail);
    }

    private void AddRandomAttachment(MailMessage mail)
    {
        if (!Directory.Exists("images")) return;

        var images = Directory.GetFiles("images");
        if (images.Length == 0) return;

        mail.Attachments.Add(new Attachment(
            images[_random.Next(images.Length)]));
    }

    private void DrawProgress(int current, int total)
    {
        int percent = current * 100 / total;
        Console.Write($"\rВідправлено: {percent}%");
    }

    private void Log(string email)
    {
        File.AppendAllText("sent_emails.log",
            $"{DateTime.Now}: {email}\n");
    }
}

public class Config
{
    public int StudentNumber { get; set; }
    public SmtpConfig Smtp { get; set; } = null!;
}

public class SmtpConfig
{
    public string Host { get; set; } = "";
    public int Port { get; set; }
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}
