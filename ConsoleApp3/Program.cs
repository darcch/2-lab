using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
   public class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Animal(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public virtual void Show()
        {
            Console.WriteLine($"Животное:{Name}, Возраст: {Age}");
        }
        
        public virtual void Voice()
        {
            Console.WriteLine("Голос: Мууу(Мычание)");
        }
    }
    public class Dog : Animal
    {
        public string Breed { get; set; }

        public Dog(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
        }

        public override void Show()
        {
            Console.WriteLine($"Собака.Кличка:{Name}, Возраст:{Age}, Порода:{Breed}");
        }
        public override void Voice()
        {
            Console.WriteLine("Голос: Гав-Гав!");
        }
    }
    public class Cat : Animal
    {
        public string Color { get; set; }

        public Cat(string name, int age, string color) : base(name, age)
        {
            Color = color;
        }

        public override void Show()
        {
            Console.WriteLine($"Кошка.Имя: {Name}, Возраст:{Age}, Окрас:{Color}");
        }

        public override void Voice()
        {
            Console.WriteLine("Голос: Мяу-Мяу!");
        }
    }

    class Program
    {
        static void Main(String[] args)
        {
            Animal genericAnimal = new Animal("Неизвестное существо", 5);
            Dog myDog = new Dog("Шарик", 3, "Овчарка");
            Cat myCat = new Cat("Мурка", 2, "Трехцветная");

            List<Animal> animals = new List<Animal>
            {
                genericAnimal,
                myDog,
                myCat
            };

            Console.WriteLine("--- Список всех животных ---");
            foreach (var animal in animals)
            {
                animal.Show();
                animal.Voice();
                Console.WriteLine();
            }

            Console.ReadKey();
        
        }
    }
         
}
