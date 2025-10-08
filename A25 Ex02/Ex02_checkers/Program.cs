using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex02_checkers
{
    /// AI BONUS: Refer to the <see cref="Game.GetBestMoveForAI"/> method in the Game class for AI move logic.
    class Program
    {
        public static void Main()
        {
            UIManager uiManager = new UIManager();
            uiManager.StartNewGame();
        }
    }
}