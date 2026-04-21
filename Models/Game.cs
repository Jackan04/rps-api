public class Game
{
    public string Id { get; init; }
    public GameStatus Status { get; private set; }
    public Player Player1 { get; private set; }
    public Player? Player2 { get; private set; }
    public Player? Winner { get; private set; }
    public bool IsFull => Player2 != null;

    public Game(string id, string player1Name)
    {
        Id = id;
        Player1 = new(player1Name);
        Player2 = null;
        Status = GameStatus.Pending;
    }

    public void Join(string player2Name)
    {
        Player2 = new(player2Name);
        Status = GameStatus.Active;
    }

    public bool BothPlayersHaveMoved()
    {
        return Player1.Move != null && Player2?.Move != null;
    }

    public void SetWinner(Player? player) { Winner = player; }

    public void End() { Status = GameStatus.Completed; }
}