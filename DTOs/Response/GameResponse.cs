public class GameResponse
{
    public string Id { get; init; }
    public string Status { get; init; }
    public string Player1 { get; init; }
    public string? Player2 { get; init; }
    public string? Player1Move { get; init; }
    public string? Player2Move { get; init; }
    public string? Winner { get; init; }
    public bool IsFull { get; init; }

    // hide user moves until the game is completed
    // display the winner and status as strings
    public GameResponse(Game game)
    {
        var isCompleted = game.Status == GameStatus.Completed;

        Id = game.Id;
        Status = game.Status.ToString();
        Player1 = game.Player1.Name;
        Player2 = game.Player2?.Name ?? null;
        Player1Move = isCompleted ? game.Player1.Move?.ToString() : null;
        Player2Move = isCompleted ? game.Player2?.Move?.ToString() : null;
        Winner = game.Winner?.Name ?? null;
        IsFull = game.IsFull;
    }

}