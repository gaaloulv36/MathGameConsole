using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathGameConsole.Domain.Entites
{
    public class GameResult
    {
        public string Operation { get; set; }
        public int Score { get; set; }
        public string Difficulty { get; set; }
        public double DurationSeconds { get; set; }
        public DateTime PlayedAt { get; set; }
    }
}
