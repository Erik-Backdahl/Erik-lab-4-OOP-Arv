using System;
using System.Net.Http;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;

namespace Application
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            var john = new Lion("John", 6, 76, 'm', "ROAR!", true);
            john.PackLeader = true;
            john.Chonk = true;

            john.Stalk();
            john.SeekShade();
            john.Walk();
            john.MakeSound();

            var stefan = new HouseCat("Trevor", 3, 25, 'f', "meow :3", "pie");

            stefan.Stalk();
            stefan.Loaf();
            stefan.MakeSound();

            var anton = new Seagull("Anton", 1, 29, 'f', "REEEEE", true);

            anton.Fly();
            anton.TryFindFood();
            anton.TryFindFood();

            Console.WriteLine(anton.Name);
            anton.MakeSound();
            
        }
    }
}