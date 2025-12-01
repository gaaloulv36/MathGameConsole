using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathGameConsole.Application;

namespace MathGameConsole.Presentation
{
    public class MainMenu
    {
        private readonly GameEngine _gameEngine;
        private readonly HistoryService _historyService;

        public MainMenu(GameEngine gameEngine, HistoryService historyService)
        {
            _gameEngine = gameEngine;
            _historyService = historyService;
        }

        public void Show()
        {
            // Display menu and handle user choices
        }
    }
}
