using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab6;
using System;

namespace Lab6.Tests
{
    [TestClass]
    public class GameCharacterManagerTests
    {
        private GameCharacterManager manager;

        [TestInitialize]
        public void Setup()
        {
            manager = new GameCharacterManager();
        }

        [TestMethod]
        public void Add_Increases_Count()
        {
            manager.Add(new GameCharacter("Alex", CharacterClass.Warrior, 10, 100));

            Assert.AreEqual(1, manager.Count);
        }

        [TestMethod]
        public void FindByName_Returns_Object_When_Exists()
        {
            manager.Add(new GameCharacter("Tom", CharacterClass.Mage, 5, 80));

            var result = manager.FindByName("Tom");

            Assert.IsNotNull(result);
            Assert.AreEqual("Tom", result.Name);
        }

        [TestMethod]
        public void FindByName_Returns_Null_When_Not_Exists()
        {
            var result = manager.FindByName("Unknown");

            Assert.IsNull(result);
        }

        [TestMethod]
        public void RemoveByName_Removes_Object()
        {
            manager.Add(new GameCharacter("Bob", CharacterClass.Archer, 7, 90));

            bool removed = manager.RemoveByName("Bob");

            Assert.IsTrue(removed);
            Assert.AreEqual(0, manager.Count);
        }

        [TestMethod]
        public void RemoveByName_Returns_False_When_Not_Found()
        {
            bool removed = manager.RemoveByName("Nobody");

            Assert.IsFalse(removed);
        }

        [TestMethod]
        public void GetAll_Returns_Copy_Of_List()
        {
            manager.Add(new GameCharacter("A", CharacterClass.Warrior, 1, 50));
            manager.Add(new GameCharacter("B", CharacterClass.Mage, 2, 60));

            var list = manager.GetAll();

            Assert.AreEqual(2, list.Count);
        }
    }
}
