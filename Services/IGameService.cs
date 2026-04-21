public interface IGameService
{
    GameServiceResult CreateGame(string player1Name);
    GameServiceResult JoinGame(string id, string player2Name);
    GameServiceResult MakeMove(string id, string name, PlayerMove move);
    GameServiceResult GetGame(string id);
}