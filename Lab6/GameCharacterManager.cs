using Lab6;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab6
{
    public class GameCharacterManager
    {
        private readonly List<GameCharacter> characters;

        public GameCharacterManager()
        {
            characters = new List<GameCharacter>();
        }

        public int Count => characters.Count;

        public void Add(GameCharacter character)
        {
            if (character == null)
                throw new ArgumentNullException(nameof(character));

            characters.Add(character);
        }

        public GameCharacter FindByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty");

            return characters.FirstOrDefault(c => c.Name == name);
        }

        public bool RemoveByName(string name)
        {
            var character = FindByName(name);
            if (character == null)
                return false;

            return characters.Remove(character);
        }

        public List<GameCharacter> GetAll()
        {
            return new List<GameCharacter>(characters);
        }
    }
}
