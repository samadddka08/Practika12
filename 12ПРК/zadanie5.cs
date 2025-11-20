using System;

namespace ZooManagement
{
    public class Animal
    {
        public string Species { get; set; }
        public int Age { get; set; }
        public string Habitat { get; set; }
        public string Diet { get; set; }

        public Animal(string species, int age, string habitat, string diet)
        {
            Species = species;
            Age = age;
            Habitat = habitat;
            Diet = diet;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Вид: {Species}");
            Console.WriteLine($"Возраст: {Age} лет");
            Console.WriteLine($"Среда обитания: {Habitat}");
            Console.WriteLine($"Рацион: {Diet}");
        }
    }
    public class Mammal : Animal
    {
        public string FurType { get; set; }
        public int GestationPeriod { get; set; }

        public Mammal(string species, int age, string habitat, string diet,
                     string furType, int gestationPeriod)
                     : base(species, age, habitat, diet)
        {
            FurType = furType;
            GestationPeriod = gestationPeriod;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Тип меха: {FurType}");
            Console.WriteLine($"Продолжительность беременности: {GestationPeriod} месяцев");
        }
    }
    public class Bird : Animal
    {
        public double Wingspan { get; set; }
        public string NestingType { get; set; }
        public Bird(string species, int age, string habitat, string diet,
                   double wingspan, string nestingType)
                   : base(species, age, habitat, diet)
        {
            Wingspan = wingspan;
            NestingType = nestingType;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Размах крыльев: {Wingspan} м");
            Console.WriteLine($"Тип гнездования: {NestingType}");
        }
    }
    public class Reptile : Animal
    {
        public string SkinType { get; set; }
        public double EnvironmentTemperature { get; set; }

        public Reptile(string species, int age, string habitat, string diet,
                      string skinType, double environmentTemperature)
                      : base(species, age, habitat, diet)
        {
            SkinType = skinType;
            EnvironmentTemperature = environmentTemperature;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Тип кожи: {SkinType}");
        }
    }
}