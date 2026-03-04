namespace ChessBrowser.Components
{
    /// <summary>
    /// The ChessGame class holds all of the necessary information
    /// for a chess games such as players, site, etc.
    /// </summary>
    public class ChessGame
    {
        public string EventName = "";
        public string Site = "";
        public string Round = "";
        public string WhitePlayer = "";
        public string BlackPlayer = "";
        public char Result = 'D';
        public int WhiteElo = 0;
        public int BlackElo = 0;
        public string EventDate = "0000-00-00";
        public string Moves = "";
    }
}
