using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITimer = MathGameConsole.Application.Interfaces.ITimer;

namespace MathGameConsole.Infrastructure.Timer
{
    public class StopwatchTimer : ITimer
    {
        private Stopwatch _stopwatch = new Stopwatch();

        public void Start() { }
        public void Stop() { }
        public double GetDurationSeconds() { return 0; }
    }
}
