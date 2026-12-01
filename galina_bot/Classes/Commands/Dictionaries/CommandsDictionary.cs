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
            { "привет", (args) => SystemSounds.Beep.Play() }, // Реакция в виде звука
            { "галя", (args) => SystemSounds.Hand.Play() }, // Реакция в виде звука
            {"найди", CommandActions.searchInBrowser}, // Забивает запрос пользователя в браузер
            {"таймер", CommandActions.setTimer}, // Ставит таймер на указанное время
        };

        public static readonly Dictionary<string, Dictionary<string, Action<string[]>>> complexCommands = new()
        {
            // Глагол 
            ["добавь"] = new Dictionary<string, Action<string[]>>
            {
                // Действия
                ["автозагрузку"] = (args) => 
                {
                    CommandActions.AddToStartup();
                },
                ["авто загрузку"] = (args) =>
                {
                    CommandActions.AddToStartup();
                },
                ["автозапуск"] = (args) =>
                {
                    CommandActions.AddToStartup();
                }
            },

            // Глагол "удали" (на будущее)
            ["удали"] = new Dictionary<string, Action<string[]>>
            {
                ["автозагрузку"] = (args) =>
                {
                    CommandActions.RemoveFromStartup();
                },
                ["авто загрузку"] = (args) =>
                {
                    CommandActions.AddToStartup();
                },
                ["автозагрузки"] = (args) =>
                {
                    CommandActions.RemoveFromStartup();
                },
                ["авто загрузки"] = (args) =>
                {
                    CommandActions.RemoveFromStartup();
                }
            }
        };
    }
}
