using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathGameConsole.Application
{
    public class DifficultyService
    {
        public (int min, int max) GetDifficultyRange()
        {
            // Return numeric range based on user choice
            return (0, 10);
        }
    }
}
