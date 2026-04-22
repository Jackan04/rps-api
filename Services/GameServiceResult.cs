public enum Outcome
{
    Success, GameNotFound, GameFull, GameNotActive, InvalidName, PlayerAlreadyExists, InvalidPlayer, AlreadyMoved
}

public record GameServiceResult(Game? Game, Outcome Outcome);