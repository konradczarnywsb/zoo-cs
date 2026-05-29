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