using NUnit.Framework;

namespace EchoProtocol.Tests
{
    [TestFixture]
    public class GameStateTests
    {
        [Test]
        public void GameState_AllValues_Exist()
        {
            Assert.IsTrue(System.Enum.IsDefined(typeof(GameState), GameState.MainMenu));
            Assert.IsTrue(System.Enum.IsDefined(typeof(GameState), GameState.Loading));
            Assert.IsTrue(System.Enum.IsDefined(typeof(GameState), GameState.Gameplay));
            Assert.IsTrue(System.Enum.IsDefined(typeof(GameState), GameState.Paused));
            Assert.IsTrue(System.Enum.IsDefined(typeof(GameState), GameState.Resetting));
            Assert.IsTrue(System.Enum.IsDefined(typeof(GameState), GameState.LevelComplete));
            Assert.IsTrue(System.Enum.IsDefined(typeof(GameState), GameState.LevelTransition));
        }

        [Test]
        public void GameState_HasSevenValues()
        {
            var values = System.Enum.GetValues(typeof(GameState));
            Assert.AreEqual(7, values.Length);
        }

        [Test]
        public void InteractionType_AllValues_Exist()
        {
            Assert.IsTrue(System.Enum.IsDefined(typeof(InteractionType), InteractionType.PressurePlateEnter));
            Assert.IsTrue(System.Enum.IsDefined(typeof(InteractionType), InteractionType.PressurePlateExit));
            Assert.IsTrue(System.Enum.IsDefined(typeof(InteractionType), InteractionType.SwitchActivate));
            Assert.IsTrue(System.Enum.IsDefined(typeof(InteractionType), InteractionType.SwitchDeactivate));
            Assert.IsTrue(System.Enum.IsDefined(typeof(InteractionType), InteractionType.GenericInteract));
        }
    }
}
