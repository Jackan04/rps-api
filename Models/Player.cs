public class Player
{
    public string Name { get; init; }
    public PlayerMove? Move { get; private set; }

    public Player(string name)
    {
        Name = name;
        Move = null;
    }
    
    public void MakeMove(PlayerMove move) { Move = move; }
}