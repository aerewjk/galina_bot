using galina_bot.Classes.Commands.Dictionaries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static galina_bot.Classes.Commands.Dictionaries.CommandsDictionary;

namespace galina_bot.Classes.Commands.Core
{
    internal class CommandProcessor
    {
        public List<Action<string[]>>? CommandProcess(string[] words) //Главный метод. Обнаружает команду и загружает на выполнение
        {
            List<Action<string[]>> foundActions = new List<Action<string[]>>();

            if (words == null || words.Length == 0) return foundActions;

            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i];

                if (uniqueKeyActions.TryGetValue(word, out Action<string[]>? simpleMeaning))//Проверяет на совпадение словарь с уникальными командами
                {
                    foundActions.Add(simpleMeaning);
                }

                if (complexCommands.TryGetValue(word, out var objectDictionary)) //Проверяет на совпадение словарь с комплексными командами
                {
                    for (int j = i + 1; j < words.Length; j++)
                    {
                        string nextWord = words[j];

                        if (objectDictionary.TryGetValue(nextWord, out Action<string[]>? complexAction))
                        {
                            foundActions.Add(complexAction);
                            break;
                        }
                    }
                }
            }
            return foundActions;
        }
    }
}