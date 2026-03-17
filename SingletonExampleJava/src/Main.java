public class Main {
    public static void main(String[] args) {
        GameManager.getInstance().addScore(100);
        GameManager.getInstance().setGameState(GameState.PAUSED);
        System.out.println("UI Script reads score: " + GameManager.getInstance().getPlayerScore());

        GameManager anotherReference = GameManager.getInstance();
        anotherReference.addScore(50);

        System.out.println("Final Score: " + GameManager.getInstance().getPlayerScore());
    }
}