namespace Application
{
    class Seagull : Animal
    {
        public bool Hungry { get; set; } = true;
        public void TryFindFood()
        {
            if (Hungry)
            {
                Console.WriteLine($"{Name} ate and is no longer hungry");
                Hungry = false;
            }
            else
            {
                Console.WriteLine($"{Name} tried to eat but is not currently hungry");
            }
        }
        public void Fly()
        {
            Console.WriteLine($"{Name} Has started to fly");
        }
        public Seagull(string name, int age, int height, char gender, string sound, bool wild = false, bool hungry = true) : base(name, age, height, gender, sound, wild)
        {
            Hungry = hungry;
        }
    }
}