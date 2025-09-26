using System;

namespace Application
{
    public class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public int Height { get; set; }
        public char Gender { get; set; }
        public string Sound { get; set; }
        public bool Wild { get; set; } = false;
        public void Walk()
        {
            Console.WriteLine($"{Name} has begun walking");
        }
        public void Sleep()
        {
            Console.WriteLine($"{Name} is now sleeping");
        }
        public void MakeSound()
        {
            Console.WriteLine($"{Name} goes {Sound}");
        }
        public Animal(string name, int age, int height, char gender, string sound, bool wild = false)
        {
            Name = name;
            Age = age;
            Height = height;
            Gender = gender;
            Sound = sound;
            Wild = wild;
        }
    }
}