using System;
using System.Collections.Generic;

class Animal
{
    public string AnimalType { get; set; }
    public int Age { get; set; }
    public ZooKeeper Keeper { get; set; }

    public Animal(string animalType, int age, ZooKeeper keeper)
    {
        AnimalType = animalType;
        Age = age;
        Keeper = keeper;
    }

    public void Feed()
    {
        Console.WriteLine($"zwierzę: {AnimalType} zostało nakarmione.");
    }

    public override string ToString()
    {
        return $"gatunek: {AnimalType}, wiek: {Age}, opiekun: {Keeper}";
    }
}

class ZooKeeper
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }

    public ZooKeeper(string firstName, string lastName, int age)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
    }

    public override string ToString()
    {
        return $"{FirstName} {LastName}";
    }
}

class Enclosure
{
    public string Name { get; set; }
    public List<Animal> Animals { get; set; }

    public Enclosure(string name)
    {
        Name = name;
        Animals = new List<Animal>();
    }

    public void AddAnimal(Animal animal)
    {
        Animals.Add(animal);
    }

    public void ShowAnimals()
    {
        Console.WriteLine($"\n=== {Name} ===");

        if (Animals.Count == 0)
        {
            Console.WriteLine("Brak zwierząt.");
            return;
        }

        foreach (Animal animal in Animals)
        {
            Console.WriteLine(animal);
        }
    }
}

class Program
{
    static void Main()
    {
        List<ZooKeeper> keepers = new List<ZooKeeper>();
        List<Enclosure> enclosures = new List<Enclosure>();

        while (true)
        {
            Console.WriteLine("\n===== ZOO =====");
            Console.WriteLine("1. Dodaj opiekuna");
            Console.WriteLine("2. Dodaj wybieg");
            Console.WriteLine("3. Dodaj zwierzę");
            Console.WriteLine("4. Wyświetl wybiegi");
            Console.WriteLine("5. Nakarm wszystkie zwierzęta");
            Console.WriteLine("0. Wyjście");

            Console.Write("Wybierz opcję: ");
            string choice = Console.ReadLine()!;

            switch (choice)
            {
                case "1":
                    Console.Write("Imię: ");
                    string firstName = Console.ReadLine()!;

                    Console.Write("Nazwisko: ");
                    string lastName = Console.ReadLine()!;

                    Console.Write("Wiek: ");
                    int keeperAge = int.Parse(Console.ReadLine()!);

                    keepers.Add(new ZooKeeper(firstName, lastName, keeperAge));

                    Console.WriteLine("Dodano opiekuna.");
                    break;

                case "2":
                    Console.Write("Nazwa wybiegu: ");
                    string enclosureName = Console.ReadLine()!;

                    enclosures.Add(new Enclosure(enclosureName));

                    Console.WriteLine("Dodano wybieg.");
                    break;

                case "3":

                    if (keepers.Count == 0)
                    {
                        Console.WriteLine("Najpierw dodaj opiekuna.");
                        break;
                    }

                    if (enclosures.Count == 0)
                    {
                        Console.WriteLine("Najpierw dodaj wybieg.");
                        break;
                    }

                    Console.Write("Gatunek zwierzęcia: ");
                    string animalType = Console.ReadLine()!;

                    Console.Write("Wiek zwierzęcia: ");
                    int animalAge = int.Parse(Console.ReadLine()!);

                    Console.WriteLine("\nDostępni opiekunowie:");

                    for (int i = 0; i < keepers.Count; i++)
                    {
                        Console.WriteLine($"{i}. {keepers[i]}");
                    }

                    Console.Write("Wybierz opiekuna: ");
                    int keeperIndex = int.Parse(Console.ReadLine()!);

                    Console.WriteLine("\nDostępne wybiegi:");

                    for (int i = 0; i < enclosures.Count; i++)
                    {
                        Console.WriteLine($"{i}. {enclosures[i].Name}");
                    }

                    Console.Write("Wybierz wybieg: ");
                    int enclosureIndex = int.Parse(Console.ReadLine()!);

                    Animal animal = new Animal(
                        animalType,
                        animalAge,
                        keepers[keeperIndex]
                    );

                    enclosures[enclosureIndex].AddAnimal(animal);

                    Console.WriteLine("Dodano zwierzę.");
                    break;

                case "4":
                    foreach (Enclosure enclosure in enclosures)
                    {
                        enclosure.ShowAnimals();
                    }
                    break;

                case "5":
                    foreach (Enclosure enclosure in enclosures)
                    {
                        foreach (Animal animalItem in enclosure.Animals)
                        {
                            animalItem.Feed();
                        }
                    }
                    break;

                case "0":
                    Console.WriteLine("Koniec programu.");
                    return;

                default:
                    Console.WriteLine("Nieprawidłowa opcja.");
                    break;
            }
        }
    }
}