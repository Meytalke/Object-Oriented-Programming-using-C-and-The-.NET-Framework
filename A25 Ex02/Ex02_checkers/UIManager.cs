using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ex02_checkers
{
    public class UIManager
    {
        private Game m_Game;

        public void StartNewGame()
        {
            initializeGame();
            while (m_Game.GameStatus != eGameStatus.End)
            {
                gameRound();
                gameSummary();
                if (anotherGameRound())
                {
                    m_Game.Board.InitializeBoard();

                }
            }

            displayFinalSummary();
        }

        private void initializeGame()
        {
            gameDetails(out string firstPlayerName, out string secondPlayerName, out ePlayerType playerType, out int size);
            Player playerOne = new Player(firstPlayerName, eCoinType.X, ePlayerType.HumanPlayer);
            Player playerTwo = new Player(secondPlayerName, eCoinType.O, playerType);

            m_Game = new Game(size, playerOne, playerTwo);
        }

        private void gameDetails(out string o_FirstPlayerName, out string o_SecondPlayerName, out ePlayerType o_PlayerType,
            out int o_Size)
        {
            Console.WriteLine("Welcome to the checkers game!");
            Console.Write("Please enter the first player name: ");
            setName(out o_FirstPlayerName);
            UIValidation.SecondPlayerChoice(out o_SecondPlayerName, out o_PlayerType);
            UIValidation.SetSize(out o_Size);
        }

        private void setName(out string o_PlayerName)
        {
            o_PlayerName = UIValidation.GetName();
        }

        private void gameSummary()
        {
            Console.Clear();
            printBoard();
            switch (m_Game.GameStatus)
            {
                case eGameStatus.Draw:
                    drawMessage();
                    break;
                case eGameStatus.VictoryPlayerOne:
                    victoryMessage(m_Game.PlayerOne);
                    break;
                case eGameStatus.VictoryPlayerTwo:
                    victoryMessage(m_Game.PlayerTwo);
                    break;
                default:
                    quitMessage();
                    break;
            }
        }

        private void victoryMessage(Player i_WinningPlayer)
        {
            int winnerScore = m_Game.UpadateScoreForWinner(i_WinningPlayer);
            StringBuilder victoryMessage = new StringBuilder();

            victoryMessage.AppendLine($"Congratulations, {i_WinningPlayer.Name} ({i_WinningPlayer.CoinType})! You've won this round!");
            victoryMessage.AppendLine();
            victoryMessage.AppendLine($"As the winner, {i_WinningPlayer.Name} earns {winnerScore} points this round.");
            victoryMessage.AppendLine();
            victoryMessage.AppendLine("Updated Scores:");
            victoryMessage.AppendLine($"- {m_Game.PlayerOne.Name} ({m_Game.PlayerOne.CoinType}): {m_Game.PlayerOne.Score} total points");
            victoryMessage.AppendLine($"- {m_Game.PlayerTwo.Name} ({m_Game.PlayerTwo.CoinType}): {m_Game.PlayerTwo.Score} total points");
            Console.WriteLine(victoryMessage.ToString());
        }

        private static void drawMessage()
        {
            Console.WriteLine("The game ended in a draw.");
        }

        private void quitMessage()
        {
            Console.WriteLine("The game has been quit.");
            if (m_Game.CurrentPlayer == m_Game.PlayerOne)
            {
                victoryMessage(m_Game.PlayerTwo);
            }
            else
            {
                victoryMessage(m_Game.PlayerOne);
            }
        }

        private void displayFinalSummary()
        {
            StringBuilder summary = new StringBuilder();

            Console.Clear();
            summary.AppendLine("Game Summary:");
            summary.AppendLine($"Player {m_Game.PlayerOne.Name} (X): {m_Game.PlayerOne.Score} points");
            summary.AppendLine($"Player {m_Game.PlayerTwo.Name} (O): {m_Game.PlayerTwo.Score} points");
            summary.AppendLine("Thank you for playing! Goodbye!");
            Console.Write(summary.ToString());
        }

        private string buildRow(int i_Row)
        {
            StringBuilder rowOutput = new StringBuilder();

            rowOutput.Append((char)('A' + i_Row) + "|");
            for (int col = 0; col < m_Game.Board.Size; col++)
            {
                string coinType = " ";

                switch (m_Game.Board.CoinBoard[i_Row, col].CoinType)
                {
                    case eCoinType.O:
                        coinType = "  O ";
                        break;
                    case eCoinType.X:
                        coinType = "  X ";
                        break;
                    case eCoinType.K:
                        coinType = "  K ";
                        break;
                    case eCoinType.U:
                        coinType = "  U ";
                        break;
                    default:
                        coinType = "    ";
                        break;
                }

                rowOutput.Append(coinType + "|");
            }

            return rowOutput.ToString();
        }

        private void printBoard()
        {
            StringBuilder boardOutput = new StringBuilder();
            string stringOfEqual = string.Empty;

            boardOutput.Append("    ");
            for (int col = 0; col < m_Game.Board.Size; col++)
            {
                boardOutput.Append((char)('a' + col) + "    ");
            }

            boardOutput.AppendLine();
            stringOfEqual = new string('=', 5 * m_Game.Board.Size + 2);
            boardOutput.AppendLine(stringOfEqual);
            for (int row = 0; row < m_Game.Board.Size; row++)
            {
                boardOutput.AppendLine(buildRow(row));
                boardOutput.AppendLine(stringOfEqual);
            }

            Console.Write(boardOutput.ToString());
        }

        private void gameRound()
        {
            int targetForQuit = 0;

            Console.Clear();
            printBoard();

            while (m_Game.GameStatus == eGameStatus.InProgress)
            {
                handlePlayerTurn(m_Game.CurrentPlayer, ref targetForQuit);
                if (targetForQuit == 1)
                {
                    break;
                }

                m_Game.UpdateGameState();
                if (m_Game.GameStatus != eGameStatus.InProgress)
                {
                    break;
                }

                m_Game.SwitchPlayer();
            }
        }

        private void showMoveOnBoard(string i_UserInput)
        {
            Console.Clear();
            Thread.Sleep(200);
            printBoard();
            Console.WriteLine($"{m_Game.CurrentPlayer.Name}'s move was ({m_Game.CurrentPlayer.CoinType}): {i_UserInput}");
        }

        private void handlePlayerTurn(Player i_CurrentPlayer, ref int i_TargetForQuit)
        {
            Position startPosition = null;
            Position endPosition = null;

            UIValidation.ShowTurnMessage(i_CurrentPlayer);
            if (i_CurrentPlayer.PlayerType == ePlayerType.ComputerPlayer)
            {
                handleComputerTurn(i_CurrentPlayer, ref startPosition, ref endPosition);
            }
            else
            {
                handleHumanPlayerTurn(i_CurrentPlayer, ref startPosition, ref endPosition, ref i_TargetForQuit);
            }
        }

        private bool processMove(string i_UserInput, Player i_CurrentPlayer, ref Move i_Move, ref bool i_IsCapture,
            bool i_IsHuman, ref Position i_StartPosition, ref Position i_EndPosition)
        {
            bool resultProcess = false;

            if (i_Move != null)
            {
                m_Game.ExecuteMoveWithResult(m_Game.Board, i_CurrentPlayer, i_Move.StartPosition, i_Move.EndPosition,
                    out i_IsCapture, out bool validMove, out bool mustCapture, i_IsHuman);
                if (validMove)
                {
                    if (!i_IsHuman)
                    {
                        i_UserInput = formatMove(i_Move);
                    }

                    showMoveOnBoard(i_UserInput);
                    i_StartPosition = i_Move.StartPosition;
                    i_EndPosition = i_Move.EndPosition;

                    if (i_IsCapture)
                    {
                        Position endPosition = i_Move.EndPosition;

                        while (m_Game.HasAdditionalCapture(endPosition))
                        {
                            if (i_CurrentPlayer.PlayerType == ePlayerType.ComputerPlayer)
                            {
                                handleComputerCapture(i_CurrentPlayer, ref endPosition);
                            }
                            else
                            {
                                handleHumanCapture(i_CurrentPlayer, ref endPosition);
                            }
                        }

                        i_EndPosition = endPosition;
                    }

                    resultProcess = true;
                }
                else
                {
                    if (i_IsHuman)
                    {
                        if (mustCapture)
                        {
                            Console.Write("Invalid move. You must capture when a jump is available. Please enter a valid move: ");
                        }
                        else
                        {
                            Console.Write("Invalid move. Please try again: ");
                        }
                    }
                }
            }

            return resultProcess;
        }

        private void handleComputerTurn(Player i_CurrentPlayer, ref Position i_StartPosition, ref Position i_EndPosition)
        {
            while (true)
            {
                string userInput = Console.ReadLine();

                if (string.IsNullOrEmpty(userInput))
                {
                    Move computerMove = m_Game.GetBestMoveForAI(i_CurrentPlayer, i_EndPosition, true);

                    if (computerMove != null)
                    {
                        bool isCapture = false;
                        bool processMoveSucceeded = processMove(userInput, i_CurrentPlayer, ref computerMove, ref isCapture, false,
                            ref i_StartPosition, ref i_EndPosition);

                        if (processMoveSucceeded)
                        {
                            break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("No valid moves available for the computer.");
                        break;
                    }
                }
                else
                {
                    Console.Write("Invalid input, please press 'Enter' to see the computer's move: ");
                }
            }
        }

        private void handleHumanPlayerTurn(Player i_CurrentPlayer, ref Position i_StartPosition, ref Position i_EndPosition,
            ref int i_TargetForQuit)
        {
            string userInput;

            while (true)
            {
                userInput = Console.ReadLine();

                if (userInput.ToUpper() == "Q")
                {
                    i_TargetForQuit = 1;
                    break;
                }

                if (UIValidation.TryParseCoordinates(userInput, m_Game.Board.Size, out Position parsedStart, out Position parsedEnd,
                    out bool isExceed))
                {
                    Move humanMove = new Move(parsedStart, parsedEnd);
                    bool isCapture = false;
                    bool processMoveSucceeded = processMove(userInput, i_CurrentPlayer, ref humanMove, ref isCapture, true,
                        ref i_StartPosition, ref i_EndPosition);

                    if (processMoveSucceeded)
                    {
                        break;
                    }
                }
                else
                {
                    if (isExceed)
                    {
                        Console.Write("Invalid input. Please enter a move within the allowed board limits: ");
                    }
                    else
                    {
                        Console.Write("Invalid format. Please enter the move in the format ROWcol>ROWcol: ");
                    }
                }
            }
        }

        private bool processMoveCapture(ref Position i_EndPosition, Move i_Move, bool i_IsHuman)
        {
            bool successfulCapture = m_Game.ExecuteCaptureMove(m_Game.Board, i_Move.StartPosition, i_Move.EndPosition,
                out bool isCapture, out Position newEndPosition);

            if (successfulCapture)
            {
                string formattedMove = i_IsHuman ? $"{(char)(i_Move.StartPosition.RowPosition + 'A')}{(char)(i_Move.StartPosition.ColPosition + 'a')}>{(char)(i_Move.EndPosition.RowPosition + 'A')}{(char)(i_Move.EndPosition.ColPosition + 'a')}" : formatMove(i_Move);

                showMoveOnBoard(formattedMove);
                i_EndPosition = newEndPosition;
            }

            return successfulCapture;
        }


        private void handleHumanCapture(Player i_CurrentPlayer, ref Position i_EndPosition)
        {
            Console.WriteLine($"{i_CurrentPlayer.Name} ({i_CurrentPlayer.CoinType}), you have an additional capture! You must continue with the same piece.");
            while (true)
            {
                string userInput = Console.ReadLine();

                if (userInput.ToUpper() == "Q")
                {
                    m_Game.GameStatus = eGameStatus.Quit;
                    Console.WriteLine($"{i_CurrentPlayer.Name} has quit the game.");
                    break;
                }

                if (UIValidation.TryParseCoordinates(userInput, m_Game.Board.Size, out Position parsedStart, out Position parsedEnd,
                    out bool isExceed))
                {
                    if (parsedStart.RowPosition != i_EndPosition.RowPosition || parsedStart.ColPosition != i_EndPosition.ColPosition)
                    {
                        Console.WriteLine($"Invalid move! You must continue with the same piece at position ({(char)(i_EndPosition.RowPosition + 'A')},{(char)(i_EndPosition.ColPosition + 'a')}). Please try again.");
                        continue;
                    }

                    Move humanMove = new Move(parsedStart, parsedEnd);

                    if (processMoveCapture(ref i_EndPosition, humanMove, true))
                    {
                        break;
                    }
                    else
                    {
                        Console.Write($"Invalid move, {i_CurrentPlayer.Name} ({i_CurrentPlayer.CoinType}), you must continue with the same piece: ");
                    }
                }
                else
                {
                    if (isExceed)
                    {
                        Console.Write("Invalid input. Please enter a move within the allowed board limits: ");
                    }
                    else
                    {
                        Console.Write("Invalid format. Please enter the move in the format ROWcol>ROWcol: ");
                    }
                }
            }
        }

        private void handleComputerCapture(Player i_CurrentPlayer, ref Position i_EndPosition)
        {
            Console.Write("The computer has additional captures! Press 'Enter' to continue.");
            string userInput = Console.ReadLine();

            while (true)
            {
                while (userInput != "")
                {
                    Console.Write("Invalid input, please press 'enter' to see the additional captures of computer: ");
                    userInput = Console.ReadLine();
                }

                Move computerMove = m_Game.GetBestMoveForAI(i_CurrentPlayer);

                if (computerMove.StartPosition.RowPosition != i_EndPosition.RowPosition ||
                    computerMove.StartPosition.ColPosition != i_EndPosition.ColPosition)
                {
                    userInput = "";
                    continue;
                }

                if (processMoveCapture(ref i_EndPosition, computerMove, false))
                {
                    break;
                }
            }
        }

        private bool anotherGameRound()
        {
            Console.Write("Do you want another game? Type Yes to continue or No to end the game: ");
            string userInput = Console.ReadLine().ToUpper();

            while (userInput != "YES" && userInput != "NO")
            {
                Console.Write("Invalid input. Please enter Yes or No: ");
                userInput = Console.ReadLine().ToUpper();
            }

            m_Game.GameStatus = (userInput == "YES") ? eGameStatus.InProgress : eGameStatus.End;

            return userInput == "YES";
        }

        private static string formatMove(Move i_Move)
        {
            StringBuilder result = new StringBuilder();

            result.Append((char)('A' + i_Move.StartPosition.RowPosition));
            result.Append((char)('a' + i_Move.StartPosition.ColPosition));
            result.Append('>');
            result.Append((char)('A' + i_Move.EndPosition.RowPosition));
            result.Append((char)('a' + i_Move.EndPosition.ColPosition));

            return result.ToString();
        }
    }
}
