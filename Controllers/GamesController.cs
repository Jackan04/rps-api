using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly IGameService _gameService;

    public GamesController(IGameService service)
    {
        _gameService = service;
    }

    [HttpPost]
    public ActionResult<GameResponse> Create([FromBody] CreateGameRequest request)
    {
        var result = _gameService.CreateGame(request.Name);

        if (result.Outcome == Outcome.InvalidName) return BadRequest("Player name must be between 1 and 50 characters");

        var game = result.Game;

        return CreatedAtAction("GetGameById", new { id = game?.Id }, new GameResponse(game!));
    }

    [HttpPost("{id}/join")]
    public ActionResult<GameResponse> Join([FromRoute] string id, [FromBody] JoinGameRequest request)
    {
        var result = _gameService.JoinGame(id, request.Name);

        if (result.Outcome == Outcome.GameNotFound) return NotFound($"Game {id} not found");
        if (result.Outcome == Outcome.InvalidName) return BadRequest("Player name must be between 1 and 50 characters");
        if (result.Outcome == Outcome.PlayerAlreadyExists) return BadRequest($"Player {request.Name} is already in this game");
        if (result.Outcome == Outcome.GameFull) return BadRequest($"Game {id} already has two players");

        return Ok(new GameResponse(result.Game!));
    }

    [HttpPost("{id}/move")]
    public ActionResult<GameResponse> MakeMove([FromRoute] string id, [FromBody] MakeMoveRequest request)
    {
        var success = Enum.TryParse(request.Move, ignoreCase: true, out PlayerMove move);
        if (!success) return BadRequest($"{request.Move} is not a valid move");

        var result = _gameService.MakeMove(id, request.Name, move);

        if (result.Outcome == Outcome.GameNotFound) return NotFound($"Game {id} not found");
        if (result.Outcome == Outcome.GameNotActive) return BadRequest($"Game {id} is not active");
        if (result.Outcome == Outcome.InvalidName) return BadRequest("Player name must be between 1 and 50 characters");
        if (result.Outcome == Outcome.InvalidPlayer) return BadRequest($"Player {request.Name} is not in this game");
        if (result.Outcome == Outcome.AlreadyMoved) return BadRequest($"Player {request.Name} has already played");

        return Ok(new GameResponse(result.Game!));
    }

    [HttpGet("{id}")]
    public ActionResult<GameResponse> GetGameById([FromRoute] string id)
    {
        var result = _gameService.GetGame(id);

        if (result.Outcome == Outcome.GameNotFound) return NotFound($"Game {id} not found");

        return Ok(new GameResponse(result.Game!));
    }
}

