using System;
public class LibraryItem
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public bool IsAvailable { get; set; } = true;

    public LibraryItem(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Название: {Title}");
        Console.WriteLine($"Автор: {Author}");
        Console.WriteLine($"Год: {Year}");
        Console.WriteLine($"Доступен: {(IsAvailable ? "Да" : "Нет")}");
    }
}
public class Book : LibraryItem
{
    public int PageCount { get; set; }
    public string ISBN { get; set; }

    public Book(string title, string author, int year, int pageCount, string isbn)
        : base(title, author, year)
    {
        PageCount = pageCount;
        ISBN = isbn;
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Страниц: {PageCount}");
        Console.WriteLine($"ISBN: {ISBN}");
        Console.WriteLine("Тип: Книга");
    }
}
public class Magazine : LibraryItem
{
    public int IssueNumber { get; set; }
    public string Frequency { get; set; }

    public Magazine(string title, string author, int year, int issueNumber, string frequency)
        : base(title, author, year)
    {
        IssueNumber = issueNumber;
        Frequency = frequency;
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Номер выпуска: {IssueNumber}");
        Console.WriteLine($"Периодичность: {Frequency}");
        Console.WriteLine("Тип: Журнал");
    }
}
public class DVD : LibraryItem
{
    public int Duration { get; set; }
    public string Rating { get; set; }

    public DVD(string title, string author, int year, int duration, string rating)
        : base(title, author, year)
    {
        Duration = duration;
        Rating = rating;
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Продолжительность: {Duration} мин.");
        Console.WriteLine($"Рейтинг: {Rating}");
        Console.WriteLine("Тип: DVD");
    }
}
public class Audiobook : LibraryItem
{
    public int Duration { get; set; }
    public string Narrator { get; set; }
    public Audiobook(string title, string author, int year, int duration, string narrator)
        : base(title, author, year)
    {
        Duration = duration;
        Narrator = narrator;
    }
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Длительность: {Duration} мин.");
        Console.WriteLine($"Диктор: {Narrator}");
        Console.WriteLine("Тип: Аудиокнига");
    }
}
class Program
{
    static void Main()
    {
        Book book = new Book("Война и мир", "Лев Толстой", 1869, 1225, "978-5-389-07464-1");
        Magazine magazine = new Magazine("National Geographic", "National Geographic Society", 2024, 3, "Ежемесячный");
        DVD dvd = new DVD("Интерстеллар", "Кристофер Нолан", 2014, 169, "PG-13");
        Audiobook audiobook = new Audiobook("1984", "Джордж Оруэлл", 1949, 421, "Иван Иванов");
        book.DisplayInfo();
        magazine.DisplayInfo();
        dvd.DisplayInfo();
        audiobook.DisplayInfo();
        book.IsAvailable = false;
        Console.WriteLine("После изменения статуса книги:");
        book.DisplayInfo();
    }
}
