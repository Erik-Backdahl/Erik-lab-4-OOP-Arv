namespace Application
{
    public class HouseCat : Cat
    {
        public string NickName { get; set; }
        public void Loaf()
        {
            Console.WriteLine($"{Name} has started to loaf");
        }
        public HouseCat(string name, int age, int height, char gender, string sound, string nickName, bool wild = false) : base(name, age, height, gender, sound, wild)
        {
            NickName = nickName;
        }
    }
}