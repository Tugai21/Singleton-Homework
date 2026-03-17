using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonExample
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }
    public sealed class GameManager
    {
        private static readonly Lazy<GameManager> _instance = new Lazy<GameManager>(() => new GameManager());
        public int PlayerScore { get; private set; }
        public GameState CurrentState { get; private set; }
        private GameManager()
        {
            PlayerScore = 0;
            CurrentState = GameState.MainMenu;
            Console.WriteLine("GameManager Initialized.");
        }
        public static GameManager Instance => _instance.Value;
        public void AddScore(int points)
        {
            PlayerScore += points;
            Console.WriteLine($"Score added! Total Score: {PlayerScore}");
        }

        public void SetGameState(GameState newState)
        {
            CurrentState = newState;
            Console.WriteLine($"Game state changed to: {CurrentState}");
        }
    }
}
