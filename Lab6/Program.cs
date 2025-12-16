using Lab6;
using System;
using System.Text;

namespace Lab6
{
    class Program
    {
        static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            var manager = new GameCharacterManager();

            manager.Add(new GameCharacter("Alex", CharacterClass.Warrior, 10, 100));
            manager.Add(new GameCharacter("Tom", CharacterClass.Mage, 5, 80));

            foreach (var c in manager.GetAll())
                Console.WriteLine(c);
        }
    }
}
