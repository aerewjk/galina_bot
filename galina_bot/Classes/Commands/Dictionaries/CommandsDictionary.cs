using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using galina_bot.Classes.Commands.Dictionaries;
using System.Threading.Tasks;

namespace galina_bot.Classes.Commands.Dictionaries
{
    public class CommandsDictionary
    {
        public static readonly Dictionary<string, Action<string[]>> uniqueKeyActions = new() // Список с уникальными нетиповыми задачами
        {
            { "привет", (args) => SystemSounds.Beep.Play() }, //Реакция в виде звука
            { "галя", (args) => SystemSounds.Hand.Play() }, //Реакция в виде звука
            {"найди", CommandActions.searchInBrowser}, //Забивает запрос пользователя в браузер
            {"таймер", CommandActions.setTimer} //Ставит таймер на указанное время
        };
    }
}
