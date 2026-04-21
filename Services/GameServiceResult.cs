public enum Outcome
{
    Success, GameNotFound, GameFull, GameNotActive, InvalidPlayer, AlreadyMoved
}

public record GameServiceResult(Game? Game, Outcome Outcome);