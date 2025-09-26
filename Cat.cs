namespace Application
{
    public class Cat : Animal
    {
        public bool Chonk { get; set; } = false;

        public void Stalk()
        {
            Console.WriteLine($"{Name} has started to stalk its prey");
        }
        public Cat(string name, int age, int height, char gender, string sound, bool wild = false) : base(name, age, height, gender, sound, wild)
        {
        }
    }
}