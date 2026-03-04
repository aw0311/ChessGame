using System.Runtime.InteropServices;
using System.Text;

namespace ChessBrowser.Components
{
    /// <summary>
    /// The PgnParser class holds a method for Parsing a PGN file
    /// into a list of ChessGames.
    /// </summary>
    public class PgnParser
    {
        /// <summary>
        /// This method returns a list of chess games after being
        /// parsed from a PGN file.
        /// </summary>
        /// <param name="lines">The lines in the PGN file.</param>
        /// <returns>A list of ChessGames.</returns>
        public static List<ChessGame> Parse(string[] lines)
        {
            List<ChessGame> games = [];
            ChessGame currentGame = null;
            StringBuilder moves = new();
            bool readingMoves = false;

            foreach (string line in lines)
            {
                if (line.StartsWith("["))
                {
                    if (currentGame == null)
                    {
                        currentGame = new ChessGame();
                    }

                    int spaceIndex = line.IndexOf(' ');
                    string tag = line.Substring(1, spaceIndex - 1);
                    string value = line.Substring(spaceIndex + 2, line.Length - spaceIndex - 4);

                    if (tag == "Event") currentGame.EventName = value;
                    else if (tag == "Site") currentGame.Site = value;
                    else if (tag == "Round") currentGame.Round = value;
                    else if (tag == "White") currentGame.WhitePlayer = value;
                    else if (tag == "Black") currentGame.BlackPlayer = value;
                    else if (tag == "White") currentGame.WhitePlayer = value;
                    else if (tag == "WhiteElo" && int.TryParse(value, out int wElo)) currentGame.WhiteElo = wElo;
                    else if (tag == "BlackElo" && int.TryParse(value, out int bElo)) currentGame.BlackElo = bElo;
                    else if (tag == "Result")
                    {
                        if (value == "1-0") currentGame.Result = 'W';
                        else if (value == "0-1") currentGame.Result = 'B';
                        else currentGame.Result = 'D';
                    }
                    else if (tag == "EventDate")
                    {
                        char[] chars = value.ToCharArray();
                        for (int i = 0; i < chars.Length; i++)
                        {
                            if (chars[i] == '?') chars[i] = '0';
                        }
                        currentGame.EventDate = new string(chars);
                    }

                }

                else
                {
                    if (line == "")
                    {
                        if (readingMoves)
                        {
                            currentGame.Moves = moves.ToString();
                            games.Add(currentGame);
                            currentGame = null;
                            readingMoves = false;
                            moves.Clear();
                        }
                        continue;
                    }

                    if (moves.Length > 0) moves.Append(" ");
                    moves.Append(line);
                    readingMoves = true;
                }
            }

            return games;
        }
    }
}
