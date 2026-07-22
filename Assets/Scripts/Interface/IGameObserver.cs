
public interface IGameObserver
{
    void OnGemDestroyed(int points);
    void OnMovesChange(int moves);
    void OnGameOver(bool state);
}
