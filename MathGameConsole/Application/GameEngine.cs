using MathGameConsole.Application.Interfaces;
using ITimer = MathGameConsole.Application.Interfaces.ITimer;

namespace MathGameConsole.Application
{
    public class GameEngine
    {
        private readonly IAnswerValidator _validator;
        private readonly ITimer _timer;
        private readonly IHistoryRepository _historyRepository;
        private readonly DifficultyService _difficultyService;
        private readonly Dictionary<string, IQuestionGenerator> _generators;

        public GameEngine(
            IAnswerValidator validator,
            ITimer timer,
            IHistoryRepository historyRepository,
            DifficultyService difficultyService,
            Dictionary<string, IQuestionGenerator> generators)
        {
            _validator = validator;
            _timer = timer;
            _historyRepository = historyRepository;
            _difficultyService = difficultyService;
            _generators = generators;
        }

        public void StartGame(string operationKey)
        {
            // Start the quiz workflow
        }
    }
}
