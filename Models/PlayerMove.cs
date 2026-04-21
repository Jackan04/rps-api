public enum PlayerMove
{
    Rock, Paper, Scissors
}

public class PlayerMoveExtension
{
    // Assistance from AI (Claude Sonnet 4.6) in making this extension/ helper
    private static Dictionary<PlayerMove, PlayerMove> winConditions = new()
    {
        {PlayerMove.Rock, PlayerMove.Scissors},
        {PlayerMove.Paper, PlayerMove.Rock},
        {PlayerMove.Scissors, PlayerMove.Paper},
    };

    public static bool Beats(PlayerMove move, PlayerMove other)
    {
        // Lookup what argument "move" beats (example: rock > scissors)
        var whatMoveBeats = winConditions[move];
        // Check if the argument "other" is equal to whatMoveBeats
        return whatMoveBeats == other;
    }
}