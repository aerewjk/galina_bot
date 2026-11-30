using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
namespace galina_bot.Classes.Commands.TimerUtils
{
    internal class TimerClass
    {
        private static System.Timers.Timer? _activeTimer;
        public static void setTimer(int seconds) //Метод принимает количество секунд и ставит таймер
        {
            _activeTimer = new System.Timers.Timer(seconds*1000); //Создание таймера. сработает раз в указанное число секунд 

            _activeTimer.Elapsed += (sender, e) => //Событие при срабатывании
            {
                _activeTimer.Stop(); //Останавливает таймер
                _activeTimer.Dispose(); //Очищает мусор
                SystemSounds.Beep.Play(); //Проигрывает звук

                MessageBox.Show("Таймер истек!", "GalinaBot", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
            };
            
            _activeTimer.Start(); //Запускаем таймер
        }
    }
}
