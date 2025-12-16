using Lab6;
using System;

namespace Lab6
{
    public class GameCharacter
    {
        private string name;
        private int level;
        private int health;
        private CharacterClass characterClass;

        private static int counter;
        private static int defaultMaxHealth = 100;

        public static int Counter => counter;

        public static int DefaultMaxHealth
        {
            get => defaultMaxHealth;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException();
                defaultMaxHealth = value;
            }
        }

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 3 || value.Length > 12)
                    throw new ArgumentException("Name must be 3–12 characters");
                name = value;
            }
        }

        public int Level
        {
            get => level;
            private set
            {
                if (value < 1 || value > 100)
                    throw new ArgumentOutOfRangeException();
                level = value;
            }
        }

        public int Health
        {
            get => health;
            set
            {
                if (value < 0 || value > DefaultMaxHealth)
                    throw new ArgumentOutOfRangeException();
                health = value;
            }
        }

        public CharacterClass CharacterClass
        {
            get => characterClass;
            set
            {
                if (!Enum.IsDefined(typeof(CharacterClass), value))
                    throw new ArgumentException();
                characterClass = value;
            }
        }

        public bool IsAlive => Health > 0;

        public GameCharacter(string name, CharacterClass cls, int level, int health)
        {
            Name = name;
            CharacterClass = cls;
            Level = level;
            Health = health;
            counter++;
        }

        public static bool IsStrongCharacter(int level) => level >= 10;

        public static GameCharacter Parse(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                throw new ArgumentNullException();

            string[] parts = s.Split(';');
            if (parts.Length != 4)
                throw new FormatException();

            return new GameCharacter(
                parts[0],
                Enum.Parse<CharacterClass>(parts[1]),
                int.Parse(parts[2]),
                int.Parse(parts[3])
            );
        }

        public static bool TryParse(string s, out GameCharacter character)
        {
            character = null;
            try
            {
                character = Parse(s);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public override string ToString()
        {
            return $"{Name};{CharacterClass};{Level};{Health}";
        }

        public void Attack() { }
    }
}
