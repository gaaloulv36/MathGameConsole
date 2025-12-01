using MathGameConsole.Application.Interfaces;
using MathGameConsole.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathGameConsole.Domain.Validators
{
    public class AnswerValidator : IAnswerValidator
    {
        public bool Validate(Question question, int userAnswer)
        {
            return false;
        }
    }
}
