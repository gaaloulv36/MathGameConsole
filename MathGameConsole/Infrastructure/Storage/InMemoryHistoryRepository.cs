using MathGameConsole.Application.Interfaces;
using MathGameConsole.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathGameConsole.Infrastructure.Storage
{
    public class InMemoryHistoryRepository : IHistoryRepository
    {
        private readonly List<GameResult> _history = new List<GameResult>();

        public void Save(GameResult result)
        {
        }

        public List<GameResult> GetAll()
        {
            return new List<GameResult>();
        }
    }
}
