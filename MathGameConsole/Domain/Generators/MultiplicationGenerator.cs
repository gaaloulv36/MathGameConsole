using MathGameConsole.Application.Interfaces;
using MathGameConsole.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathGameConsole.Domain.Generators
{
    public class MultiplicationGenerator : IQuestionGenerator
    {
        public Question GenerateQuestion(int min, int max)
        {
            return new Question();
        }
    }
}
