using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex02_checkers
{
    public class UIValidation
    {
        public static void SetName(out string o_PlayerName)
        {
            o_PlayerName = GetName();
        }

        public static string GetName()
        {
            string playerName = Console.ReadLine();

            while (!Player.IsValidName(playerName))
            {
                Console.Write("Invalid name! Please enter a name (less than 20 characters, no spaces, only letters): ");
                playerName = Console.ReadLine();
            }

            return playerName;
        }

        public static void SecondPlayerChoice(out string o_PlayerName, out ePlayerType o_PlayerType)
        {
            Console.WriteLine(@"What kind of game would you like to play?
1) vs. the computer
2) vs. another player");
            while (true)
            {
                string userInput = Console.ReadLine();

                if (int.TryParse(userInput, out int parsedInput))
                {
                    if (parsedInput == 1)
                    {
                        o_PlayerName = "Computer";
                        o_PlayerType = ePlayerType.ComputerPlayer;
                        break;
                    }
                    else if (parsedInput == 2)
                    {
                        Console.Write("Please enter the name of the second player: ");
                        SetName(out o_PlayerName);
                        o_PlayerType = ePlayerType.HumanPlayer;
                        break;
                    }
                }

                Console.WriteLine(@"Invalid input. Please enter a number.:
1) vs. the computer
2) vs. another player");
            }
        }

        public static void SetSize(out int o_Size)
        {
            int[] validSizes = { 6, 8, 10 };

            Console.WriteLine(@"Select the size of the board:
1) 6
2) 8
3) 10");
            while (true)
            {
                string userInput = Console.ReadLine();

                if (int.TryParse(userInput, out int parsedInput) &&
                    parsedInput >= 1 && parsedInput <= validSizes.Length)
                {
                    o_Size = validSizes[parsedInput - 1];
                    break;
                }
                else
                {
                    Console.WriteLine($@"Invalid input. Please enter a number between 1 and {validSizes.Length}:
1) 6
2) 8
3) 10");
                }
            }
        }

        public static bool TryParseCoordinates(string i_UserInput, int i_BoardSize, out Position i_StartPosition,
            out Position i_EndPosition, out bool i_IsExceed)
        {
            bool isValid = false;

            i_StartPosition = null;
            i_EndPosition = null;
            i_IsExceed = false;

            if (i_UserInput.Length == 5 && i_UserInput[2] == '>')
            {
                int startRow = i_UserInput[0] - 'A';
                int startCol = i_UserInput[1] - 'a';
                int endRow = i_UserInput[3] - 'A';
                int endCol = i_UserInput[4] - 'a';

                if (startRow >= 0 && startRow < i_BoardSize &&
                    startCol >= 0 && startCol < i_BoardSize &&
                    endRow >= 0 && endRow < i_BoardSize &&
                    endCol >= 0 && endCol < i_BoardSize)
                {
                    i_StartPosition = new Position(startRow, startCol);
                    i_EndPosition = new Position(endRow, endCol);
                    isValid = true;
                }
                else
                {
                    i_IsExceed = true;
                }
            }

            return isValid;
        }

        public static void ShowTurnMessage(Player i_CurrentPlayer)
        {
            if (i_CurrentPlayer.PlayerType == ePlayerType.ComputerPlayer)
            {
                Console.Write($"Computer's Turn ({i_CurrentPlayer.CoinType}) (press 'enter' to see its move): ");
            }
            else
            {
                Console.Write($"{i_CurrentPlayer.Name}'s Turn ({i_CurrentPlayer.CoinType}) (enter Q to quit the game): ");
            }
        }
    }
}
