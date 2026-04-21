public enum Outcome
{
    Success, Created, GameNotFound, GameFull, GameNotActive, InvalidPlayer, AlreadyMoved
}

public record GameServiceResult(Game? Game, Outcome Outcome);