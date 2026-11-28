using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NCalc;
namespace galina_bot.Classes.Commands.TimeCommands
{
    internal class timeComputer
    {
        public static int timeCompute(string timeExpression) //Метод принимает уравнение в виде строки, и возвращает результат
        { 
            try
            {
                var expression = new Expression(timeExpression); //Создание нового объекта
                object? result = expression.Evaluate(); //Сохраняем результат вычисления
                int intResult = Convert.ToInt32(result); //Превращаем в Int
                return intResult;
            }
            catch { return 0; } //Если происходит любая непредвиденная ситуация - таймер просто не запускается
        }
    }
}
