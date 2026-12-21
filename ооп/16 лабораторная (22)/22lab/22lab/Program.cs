using System;
using System.Collections.Generic;
public class Sender
{
    private string _name;
    public Sender(string name)
    {
        _name = name;
    }
    public string GetName()
    {
        return _name;
    }
    public int SendMail(PostOffice postOffice, Recipient recipient)
    {
        Console.WriteLine($"Отправитель {_name} передаёт письмо в почтовое отделение.");
        Mail mail = new Mail(this, recipient);
        return postOffice.AcceptMail(mail);
    }
}
public class Recipient
{
    private string _name;
    private string _address;

    public Recipient(string name, string address)
    {
        _name = name;
        _address = address;
    }
    public string GetName()
    {
        return _name;
    }
    public string GetAddress()
    {
        return _address;
    }
    public void ReceiveMail(Mail mail)
    {
        Console.WriteLine($"Получатель {_name} принимает письмо. Отправитель: {mail.GetSender().GetName()}.");
    }
}
public class Mail
{
    private Sender _sender;
    private Recipient _recipient;
    public Mail(Sender sender, Recipient recipient)
    {
        _sender = sender;
        _recipient = recipient;
    }
    public Sender GetSender()
    {
        return _sender;
    }
    public Recipient GetRecipient()
    {
        return _recipient;
    }
    public string GetInfo()
    {
        return $"Отправитель: {_sender.GetName()}\n" + $"Получатель: {_recipient.GetName()}\n" + $"Адрес: {_recipient.GetAddress()}";
    }
}
public class Delivery
{
    private Mail _mail;
    private int _trackingNumber;
    private bool _isDelivered;
    public Delivery(Mail mail, int trackingNumber)
    {
        _mail = mail;
        _trackingNumber = trackingNumber;
        _isDelivered = false;
    }
    public int GetTrackingNumber()
    {
        return _trackingNumber;
    }
    public string GetStatus()
    {
        return _isDelivered ? "Доставлено" : "В пути";
    }
    public void Deliver()
    {
        if (_isDelivered)
        {
            Console.WriteLine($"Письмо №{_trackingNumber} уже доставлено.");
            return;
        }
        Recipient recipient = _mail.GetRecipient();
        recipient.ReceiveMail(_mail);
        _isDelivered = true;
    }
}
public class PostOffice
{
    private List<Delivery> _deliveries = new List<Delivery>();
    private int _nextNumber = 1001;
    public int AcceptMail(Mail mail)
    {
        int number = _nextNumber++;
        Delivery delivery = new Delivery(mail, number);
        _deliveries.Add(delivery);
        Console.WriteLine(mail.GetInfo());
        Console.WriteLine($"Письмо отправлено. Трек-номер: {number}");
        return number;
    }
    private Delivery? FindDelivery(int number)
    {
        foreach (Delivery delivery in _deliveries)
        {
            if (delivery.GetTrackingNumber() == number)
            {
                return delivery;
            }
        }
        return null;
    }
    public void TrackMail(int number)
    {
        Delivery? delivery = FindDelivery(number);
        if (delivery == null)
        {
            Console.WriteLine($"Письмо №{number} не найдено.");
            return;
        }
        Console.WriteLine($"Письмо №{number}. Статус: {delivery.GetStatus()}");
    }
    public void DeliverMail(int number)
    {
        Delivery? delivery = FindDelivery(number);
        if (delivery == null)
        {
            Console.WriteLine($"Письмо №{number} не найдено.");
            return;
        }
        delivery.Deliver();
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Система «Почта»");
        PostOffice postOffice = new PostOffice();
        Sender sender = new Sender("Иван Петров");
        Recipient recipient = new Recipient("Анна Смирнова", "г. Минск, ул. Белорусская, д. 21");
        //успешная отправка письма
        Console.WriteLine("\nОтправка письма");
        int number = sender.SendMail(postOffice, recipient);
        postOffice.TrackMail(number);
        //доставка письма получателю
        Console.WriteLine("\nВручение письма");
        postOffice.DeliverMail(number);
        postOffice.TrackMail(number);
        //попытка повторной доставки
        Console.WriteLine("\nПовторное вручение");
        postOffice.DeliverMail(number);
        //поиск несуществующего письма
        Console.WriteLine("\nПоиск по неизвестному номеру");
        postOffice.TrackMail(9999);
    }
}