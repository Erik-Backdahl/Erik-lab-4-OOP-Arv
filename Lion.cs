namespace Application
{
    public class Lion : Cat
    {
        public bool PackLeader { get; set; } = false;
        public void SeekShade()
        {
            Console.WriteLine($"{Name} is seeking shade");
        }
        public Lion(string name, int age, int height, char gender, string sound, bool wild = false) : base(name, age, height, gender, sound, wild)
        {
        }
    }
}