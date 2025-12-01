using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathGameConsole.Domain.Entites;

namespace MathGameConsole.Application.Interfaces
{
    public interface IAnswerValidator
    {
        bool Validate(Question question, int userAnswer);
    }
}
