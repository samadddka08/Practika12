using System;
public class Course
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Author { get; set; }
    public decimal Price { get; set; }
    public Course(string title, string description, string author, decimal price)
    {
        Title = title;
        Description = description;
        Author = author;
        Price = price;
    }
    public virtual void DisplayCourseInfo()
    {
        Console.WriteLine($"Курс: {Title}");
        Console.WriteLine($"Описание: {Description}");
        Console.WriteLine($"Автор: {Author}");
        Console.WriteLine($"Цена: {Price:C}");
    }
}
public class VideoCourse : Course
{
    public int VideoCount { get; set; }
    public TimeSpan TotalDuration { get; set; }

    public VideoCourse(string title, string description, string author, decimal price,
                      int videoCount, TimeSpan totalDuration)
        : base(title, description, author, price)
    {
        VideoCount = videoCount;
        TotalDuration = totalDuration;
    }

    public override void DisplayCourseInfo()
    {
        base.DisplayCourseInfo();
        Console.WriteLine($"Тип: Видеокурс");
        Console.WriteLine($"Количество видео: {VideoCount}");
        Console.WriteLine($"Общая длительность: {TotalDuration:hh\\:mm\\:ss}");
        Console.WriteLine($"Средняя длина видео: {TotalDuration.TotalMinutes / VideoCount:F1} мин");
    }
}
public class TextCourse : Course
{
    public int ChapterCount { get; set; }
    public int TotalTextVolume { get; set; }

    public TextCourse(string title, string description, string author, decimal price,
                     int chapterCount, int totalTextVolume)
        : base(title, description, author, price)
    {
        ChapterCount = chapterCount;
        TotalTextVolume = totalTextVolume;
    }
    public override void DisplayCourseInfo()
    {
        base.DisplayCourseInfo();
        Console.WriteLine($"Тип: Текстовый курс");
        Console.WriteLine($"Количество глав: {ChapterCount}");
        Console.WriteLine($"Объем текста: {TotalTextVolume:N0} символов");
        Console.WriteLine($"Средний объем главы: {TotalTextVolume / ChapterCount:N0} символов");
    }
}
public class InteractiveCourse : Course
{
    public int ExerciseCount { get; set; }
    public string CheckingSystem { get; set; }

    public InteractiveCourse(string title, string description, string author, decimal price,
                           int exerciseCount, string checkingSystem)
        : base(title, description, author, price)
    {
        ExerciseCount = exerciseCount;
        CheckingSystem = checkingSystem;
    }
    public override void DisplayCourseInfo()
    {
        base.DisplayCourseInfo();
        Console.WriteLine($"Тип: Интерактивный курс");
        Console.WriteLine($"Количество упражнений: {ExerciseCount}");
        Console.WriteLine($"Система проверки: {CheckingSystem}");
    }
}
class Program
{
    static void Main()
    {
        var videoCourse = new VideoCourse(
            "C# для начинающих",
            "Полный курс по основам C#",
            "Иван Петров",
            2999.99m,
            45,
            new TimeSpan(15, 30, 0)
        );
        var textCourse = new TextCourse(
            "Алгоритмы и структуры данных",
            "Теоретический курс по алгоритмам",
            "Анна Сидорова",
            1999.50m,
            12,
            150000
        );
        var interactiveCourse = new InteractiveCourse(
            "Практика Python",
            "Интерактивный курс с заданиями",
            "Михаил Козлов",
            3999.00m,
            75,
            "Автоматическая система проверки"
        );
        Console.WriteLine("видеокурс:");
        videoCourse.DisplayCourseInfo();

        Console.WriteLine("\nтекстовый курс:");
        textCourse.DisplayCourseInfo();

        Console.WriteLine("\nинтерактивный курс:");
        interactiveCourse.DisplayCourseInfo();
        Console.WriteLine("\nполиморфизм:");
        Course[] courses = { videoCourse, textCourse, interactiveCourse };
        foreach (var course in courses)
        {
            course.DisplayCourseInfo();
        }
    }
}
