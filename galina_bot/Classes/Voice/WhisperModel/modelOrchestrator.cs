using galina_bot.Classes.Commands.Core;
using galina_bot.Classes.Voice;
using galina_bot.Classes.Voice.WhisperModel;
using galina_bot.Classes.Voice.WhisperModel.core;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Whisper.net;
namespace galina_bot.Classes.Voice.WhisperModel
{
    internal class ModelOrchestrator
    {
        //Заранее подготавливаем поля для создания объектов
        private CheckModelClass _modelCheck;
        private ChangeModelClass _modelChange;
        private ModelDownloading _modelDownloading;
        private TranscribeAudio _audioTranscribe;
        private SoundRecording _soundRecorder;
        private WhisperProcessor? _processor; //Объявляем поле для processor, который необходим для транскрибирования звука
        private WhisperFactory? _factory; //Объявляем поле factory. Оно хранит в оперативной памяти модель. Она автоматически отгружается при неактивности в 3 минуты

        //Константы для работы модуля
        static string[] models = ["Tiny", "Base", "Small", "Medium", "LargeV3Turbo"]; //Массив с названиями доступных моделей
        static string modelFileName = "";
        static string? choosed_model; //Переменная, в которой хранится имя выбранной пользователем модели, создается заранее.

        //Создание таймера для отсчета времени неактивности
        private static System.Timers.Timer? _InactiveTimer;
        

        public ModelOrchestrator() //Конструктор. Здесь создаются объекты классов
        {
            _modelCheck = new CheckModelClass();
            _modelChange = new ChangeModelClass();
            _modelDownloading = new ModelDownloading();
            _audioTranscribe = new TranscribeAudio();
            _soundRecorder = new SoundRecording();

            _InactiveTimer = new System.Timers.Timer(3 * 60 * 1000); //таймера сработает раз в 3 минуты
            _InactiveTimer.Elapsed += (sender, e) => //Событие при срабатывании
            {
                _InactiveTimer.Stop(); //Останавливает таймер

                _processor?.Dispose();
                _processor = null;

                _factory?.Dispose();
                _factory = null;
                Console.WriteLine("Модель выгружена");
            };

            // Получаем путь к папке AppData\Local (например, C:\Users\Имя\AppData\Local)
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            // Создаем там папку для нашего бота
            string botFolder = Path.Combine(appDataPath, "GalinaBot");
            Directory.CreateDirectory(botFolder); // Создаст папку, если ее нет (если есть - ничего не сделает)
            // Итоговый путь к файлу
            modelFileName = Path.Combine(botFolder, "whisperVoiceModel.bin");

        }
        public async Task ModelSetup() //Этот метод подготавливает модель к работе. Для начала он проверяет, существует ли уже файл модели, или еще нет. Если нет, то скачивает, а после - запускает Инициализацию и настройку, которая выплевывает в поля processor
        {
            if (modelFileName == null) { Console.WriteLine("Возникла непредвиденная ошибка с путем до файла модели"); }
            else
            {
                bool isModelExists = _modelCheck.CheckModel(modelFileName); // Запуск метода, ищущий файл модели (Возвращает true или false в зависимости от того, найдет ее или нет)
                if (isModelExists == false)
                {
                    choosed_model = _modelChange.ChangeModel(models); //Пользователь выбирает модель. Она возвращается в качестве строки с названием
                    Task<bool> task = _modelDownloading.ModelDownloadAsync(modelFileName, choosed_model); //Активируем скачивание, передавая в метод пользовательский выбор и название, которым хотим обозвать файл модели
                    bool result_downloading = await task;
                    if (result_downloading)
                    {
                        Console.WriteLine("Скачивание прошло успешно!");
                        await ModelInit();
                        _InactiveTimer?.Start();
                    }
                }
                else
                {
                    Console.WriteLine("Файл модели был найден");
                    await ModelInit();
                    _InactiveTimer?.Start(); //Запуск таймера сразу после обнаружения модели. Чтобы если пользователь ничего не говорил ей впринципе - она тоже уходила в сон
                }
            }
        }
        private async Task ModelInit() //Создает и выплевывает в поле объекты _processor и _factory
        {
            try
            {
                var processorAndFactory = await InitializeModelClass.InitializeModel(modelFileName); //Получаем кортеж
                _processor = processorAndFactory._processor; //Извлекаем процессор из кортежа
                _factory = processorAndFactory._factory; //Извлекаем фабрику из кортежа
            }
            catch (Exception) 
            { 
                Console.WriteLine("Файл модели поврежден");
                File.Delete(modelFileName);
                await ModelSetup();
            }
        }
        public async Task<string> ModelTranscrybe() //Транскрибирует переданный голосовой файл в формате .wav
        {
            if (_processor == null) //Если processor = null, значит таймер уже убивал его. Нужно инициировать его.
            {
                await ModelInit();
            }

            if (_processor != null)
            {
                _InactiveTimer?.Stop(); //После конца обработки команды мы перезапускаем таймер. Если проходит время - мы уничтожаем объект модели, занимающий оперативную память.
                _InactiveTimer?.Start();

                string filePath = _soundRecorder.GetTempFilePath(); //получение пути файла
                string recognizedText = await _audioTranscribe.TranscribeAudioAsync(_processor, filePath); //передача в метод расшифровки
                File.Delete(filePath); //Удаление файла после расшифровки

                return recognizedText;
            }
            return "Возникла ошибка при получении _processor";
        }
    }
}





