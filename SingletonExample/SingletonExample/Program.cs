using SingletonExample;

GameManager.Instance.AddScore(100);

GameManager.Instance.SetGameState(GameState.Paused);

Console.WriteLine($"UI Script reads score: {GameManager.Instance.PlayerScore}");

GameManager anotherReference = GameManager.Instance;
anotherReference.AddScore(50);

Console.WriteLine($"Final Score: {GameManager.Instance.PlayerScore}");