using System.Collections.Concurrent;

public class GameService : IGameService
{
    private readonly ConcurrentDictionary<string, Game> _games = new();
    public GameServiceResult CreateGame(string player1Name)
    {
        if (player1Name.Length < 1 || player1Name.Length > 50) return new GameServiceResult(null, Outcome.InvalidName);
        Game newGame = new(Guid.NewGuid().ToString(), player1Name);
        _games.TryAdd(newGame.Id, newGame);
        return new GameServiceResult(newGame, Outcome.Success);
    }
    public GameServiceResult GetGame(string id)
    {
        if (!_games.TryGetValue(id, out var game)) return new GameServiceResult(null, Outcome.GameNotFound);

        return new GameServiceResult(game, Outcome.Success);
    }

    public GameServiceResult JoinGame(string id, string player2Name)
    {
        if (!_games.TryGetValue(id, out var game)) return new GameServiceResult(null, Outcome.GameNotFound);
        if (game.IsFull) return new GameServiceResult(null, Outcome.GameFull);
        if (player2Name.Length < 1 || player2Name.Length > 50) return new GameServiceResult(null, Outcome.InvalidName);
        if (game.Player1.Name.Equals(player2Name, StringComparison.OrdinalIgnoreCase)) return new GameServiceResult(null, Outcome.PlayerAlreadyExists);

        game.Join(player2Name);
        return new GameServiceResult(game, Outcome.Success);
    }
    public GameServiceResult MakeMove(string id, string name, PlayerMove move)
    {
        if (!_games.TryGetValue(id, out var game)) return new GameServiceResult(null, Outcome.GameNotFound);
        if (game.Status != GameStatus.Active) return new GameServiceResult(null, Outcome.GameNotActive);
        if (name.Length < 1 || name.Length > 50) return new GameServiceResult(null, Outcome.InvalidName);

        List<Player> players = [game.Player1, game.Player2!];
        var player = players.FirstOrDefault(p => string.Equals(p.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));

        if (player == null) return new GameServiceResult(null, Outcome.InvalidPlayer);
        if (player.Move != null) return new GameServiceResult(null, Outcome.AlreadyMoved);

        player.MakeMove(move);

        if (game.BothPlayersHaveMoved) { DetermineWinner(id); }

        return new GameServiceResult(game, Outcome.Success);
    }

    public void DetermineWinner(string id)
    {
        if (!_games.TryGetValue(id, out var game)) return;
        if (!game.IsFull || !game.BothPlayersHaveMoved) return;

        var p1 = game.Player1;
        var p2 = game.Player2!; // player 2 is guaranteed to exist after check above

        // tie results in no winner
        if (p1.Move == p2.Move)
        {
            game.SetWinner(null);
            game.End();
            return;
        }

        // method "Beats" expects a value that is never null
        if (PlayerMoveExtension.Beats(p1.Move!.Value, p2.Move!.Value)) { game.SetWinner(p1); }
        else { game.SetWinner(p2); }

        game.End();
    }

}