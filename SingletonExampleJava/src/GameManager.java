public class GameManager {
    private static volatile GameManager instance;

    private int playerScore;
    private GameState currentState;

    private GameManager() {
        this.playerScore = 0;
        this.currentState = GameState.MAIN_MENU;
        System.out.println("GameManager Initialized.");
    }

    public static GameManager getInstance() {
        if (instance == null) {
            synchronized (GameManager.class) {
                if (instance == null) {
                    instance = new GameManager();
                }
            }
        }
        return instance;
    }

    public void addScore(int points) {
        playerScore += points;
        System.out.println("Score added! Total Score: " + playerScore);
    }

    public int getPlayerScore() {
        return playerScore;
    }

    public void setGameState(GameState newState) {
        currentState = newState;
        System.out.println("Game state changed to: " + currentState);
    }

    public GameState getCurrentState() {
        return currentState;
    }
}