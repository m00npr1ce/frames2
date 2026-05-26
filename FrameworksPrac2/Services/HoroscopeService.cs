namespace FrameworksPrac2.Services;

/// <summary>
/// Отчёт с гороскопом.
/// </summary>
public sealed class HoroscopeReport
{
    public string ZodiacSign { get; init; } = string.Empty;
    public string Prediction { get; init; } = string.Empty;
    public string LuckyNumber { get; init; } = string.Empty;
    public string LuckyColor { get; init; } = string.Empty;
    public string Mood { get; init; } = string.Empty;
    public DateTimeOffset Date { get; init; }
}

/// <summary>
/// Реализация сервиса гороскопа.
/// </summary>
public sealed class HoroscopeService : IHoroscopeService
{
    private readonly IClock _clock;
    private readonly Random _random;
    private readonly string[] _zodiacSigns;
    private readonly Dictionary<string, string[]> _predictionsBySign;
    private readonly Dictionary<string, string[]> _colorsBySign;
    private readonly string[] _moods;
    private readonly int[] _luckyNumbers;

    public HoroscopeService(IClock clock)
    {
        _clock = clock;
        _random = new Random(_clock.Now.DayOfYear + _clock.Now.Year);
        
        _zodiacSigns = new[]
        {
            "Овен", "Телец", "Близнецы", "Рак",
            "Лев", "Дева", "Весы", "Скорпион",
            "Стрелец", "Козерог", "Водолей", "Рыбы"
        };
        
        _moods = new[]
        {
            "Воодушевлённое", "Хорошее", "Задумчивое",
            "Отличное", "Спокойное", "Боевое",
            "Вдохновляющее", "Сонное", "Энергичное"
        };
        
        _luckyNumbers = Enumerable.Range(1, 49).ToArray();
        
        _predictionsBySign = InitializePredictions();
        _colorsBySign = InitializeColors();
    }

    private Dictionary<string, string[]> InitializePredictions()
    {
        return new Dictionary<string, string[]>
        {
            ["Овен"] = new[]
            {
                "Сегодня звёзды благоволят вашим начинаниям в программировании! Баги будут исправляться сами собой.",
                "Ваша энергичность поможет завершить все задачи. Но не переусердствуйте с кофеином!",
                "Отличный день для запуска нового проекта. Успех гарантирован!",
                "Возможен неожиданный карьерный рост. Будьте готовы к новым вызовам."
            },
            ["Телец"] = new[]
            {
                "Финансовые вопросы решатся сами собой. Возможно повышение зарплаты!",
                "День подходит для завершения долгостроя. Терпение будет вознаграждено.",
                "Ваша надёжность сегодня особенно ценится коллегами. Принимайте похвалу.",
                "Хороший день для обучения новым технологиям."
            },
            ["Близнецы"] = new[]
            {
                "Ваша коммуникабельность поможет найти общий язык с любым коллегой. День переговоров!",
                "Идеальное время для code review. Ваши замечания будут особенно ценными.",
                "Сегодня вы легко освоите новый фреймворк. Знания придут сами собой.",
                "Возможно два интересных предложения. Выбирайте то, что ближе к душе."
            },
            ["Рак"] = new[]
            {
                "Интуиция сегодня на высоте. Доверяйте своим чувствам при отладке кода.",
                "День подходит для работы в команде. Поддержите коллег - они это оценят.",
                "Ваша заботливость поможет создать уютную атмосферу в проекте.",
                "Хороший день для документирования кода. Будущие разработчики скажут спасибо."
            },
            ["Лев"] = new[]
            {
                "Ваше время сиять! Покажите результат своей работы руководству.",
                "Сегодня вы - звезда команды. Не стесняйтесь предлагать смелые идеи.",
                "Отличный день для презентации проекта. Ваша харизма покорит всех.",
                "Возможно повышение или премия. Ваши таланты не останутся незамеченными."
            },
            ["Дева"] = new[]
            {
                "Ваша внимательность к деталям поможет найти самый хитрый баг. Ищите!",
                "Идеальный день для рефакторинга. Код станет кристально чистым.",
                "Аналитические способности на пике. Решайте сложные задачи.",
                "Хороший день для написания тестов. Покрытие кода вырастет само собой."
            },
            ["Весы"] = new[]
            {
                "День гармонии в команде. Конфликты уладятся сами собой.",
                "Ваше чувство прекрасного поможет улучшить UI/UX. Доверяйте вкусу!",
                "Отличное время для поиска баланса между работой и отдыхом.",
                "Возможно интересное предложение о сотрудничестве."
            },
            ["Скорпион"] = new[]
            {
                "Ваша проницательность поможет раскрыть тайны легаси-кода. Будьте решительны!",
                "Мощная энергия для решения сложных задач. Вам всё по плечу.",
                "День подходит для внедрения новых идей. Никто не устоит перед вашим напором.",
                "Возможна неожиданная встреча с ментором или наставником."
            },
            ["Стрелец"] = new[]
            {
                "Время для путешествий! Хотя бы в новую библиотеку или фреймворк.",
                "Ваш оптимизм заразителен. Заряжайте коллег позитивом!",
                "Отличный день для изучения новых языков программирования.",
                "Ждите приятных сюрпризов от заказчика или начальства."
            },
            ["Козерог"] = new[]
            {
                "Ваша дисциплина поможет достичь любых целей. День продуктивной работы!",
                "Карьерные перспективы выглядят радужно. Двигайтесь к цели.",
                "Хороший день для планирования и постановки долгосрочных задач.",
                "Ваши организаторские способности сегодня особенно ценны."
            },
            ["Водолей"] = new[]
            {
                "Нестандартные решения сегодня в почёте. Удивляйте коллег креативом!",
                "Идеальный день для экспериментов с новыми технологиями.",
                "Ваша оригинальность поможет найти неожиданный выход из ситуации.",
                "Возможно знакомство с единомышленниками. Делитесь идеями!"
            },
            ["Рыбы"] = new[]
            {
                "Творческий подход к коду сегодня приведёт к открытиям. Мечтайте смелее!",
                "Интуиция поможет выбрать правильное архитектурное решение.",
                "День подходит для работы над pet-проектами. Вдохновение на высоте.",
                "Ваша эмпатия поможет уладить конфликты в команде."
            }
        };
    }

    private Dictionary<string, string[]> InitializeColors()
    {
        return new Dictionary<string, string[]>
        {
            ["Овен"] = new[] { "Красный", "Оранжевый", "Чёрный" },
            ["Телец"] = new[] { "Зелёный", "Коричневый", "Розовый" },
            ["Близнецы"] = new[] { "Жёлтый", "Фиолетовый", "Серебристый" },
            ["Рак"] = new[] { "Белый", "Синий", "Перламутровый" },
            ["Лев"] = new[] { "Золотой", "Оранжевый", "Красный" },
            ["Дева"] = new[] { "Коричневый", "Тёмно-зелёный", "Бежевый" },
            ["Весы"] = new[] { "Голубой", "Розовый", "Салатовый" },
            ["Скорпион"] = new[] { "Чёрный", "Бордовый", "Тёмно-фиолетовый" },
            ["Стрелец"] = new[] { "Фиолетовый", "Синий", "Бирюзовый" },
            ["Козерог"] = new[] { "Тёмно-синий", "Коричневый", "Серый" },
            ["Водолей"] = new[] { "Голубой", "Серебристый", "Сиреневый" },
            ["Рыбы"] = new[] { "Морской волны", "Лиловый", "Жемчужный" }
        };
    }

    public HoroscopeReport GetTodayHoroscope()
    {
        var currentDate = _clock.Now;
        
        // Определяем знак зодиака по дате
        var signIndex = GetZodiacIndexByDate(currentDate.DateTime);
        var sign = _zodiacSigns[signIndex];
        
        // Получаем предсказание для знака
        var predictions = _predictionsBySign[sign];
        var prediction = predictions[_random.Next(predictions.Length)];
        
        // Получаем счастливый цвет
        var colors = _colorsBySign[sign];
        var luckyColor = colors[_random.Next(colors.Length)];
        
        // Счастливое число
        var luckyNumber = _luckyNumbers[_random.Next(_luckyNumbers.Length)].ToString();
        
        // Настроение дня
        var mood = _moods[_random.Next(_moods.Length)];
        
        return new HoroscopeReport
        {
            ZodiacSign = sign,
            Prediction = prediction,
            LuckyNumber = luckyNumber,
            LuckyColor = luckyColor,
            Mood = mood,
            Date = currentDate
        };
    }

    private int GetZodiacIndexByDate(DateTime date)
    {
        var day = date.Day;
        var month = date.Month;
        
        // Границы знаков зодиака
        if ((month == 3 && day >= 21) || (month == 4 && day <= 19)) return 0;  // Овен
        if ((month == 4 && day >= 20) || (month == 5 && day <= 20)) return 1;  // Телец
        if ((month == 5 && day >= 21) || (month == 6 && day <= 20)) return 2;  // Близнецы
        if ((month == 6 && day >= 21) || (month == 7 && day <= 22)) return 3;  // Рак
        if ((month == 7 && day >= 23) || (month == 8 && day <= 22)) return 4;  // Лев
        if ((month == 8 && day >= 23) || (month == 9 && day <= 22)) return 5;  // Дева
        if ((month == 9 && day >= 23) || (month == 10 && day <= 22)) return 6; // Весы
        if ((month == 10 && day >= 23) || (month == 11 && day <= 21)) return 7; // Скорпион
        if ((month == 11 && day >= 22) || (month == 12 && day <= 21)) return 8; // Стрелец
        if ((month == 12 && day >= 22) || (month == 1 && day <= 19)) return 9;  // Козерог
        if ((month == 1 && day >= 20) || (month == 2 && day <= 18)) return 10; // Водолей
        return 11; // Рыбы
    }

    public void PrintHoroscope()
    {
        var horoscope = GetTodayHoroscope();
        
        Console.WriteLine();
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("        ГОРОСКОП НА СЕГОДНЯ       ");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine($"Дата: {horoscope.Date:dd.MM.yyyy}");
        Console.WriteLine($"Время: {horoscope.Date:HH:mm:ss}");
        Console.WriteLine("───────────────────────────────────────");
        Console.WriteLine($"Знак: {horoscope.ZodiacSign}");
        Console.WriteLine($"Настроение: {horoscope.Mood}");
        Console.WriteLine($"Счастливое число: {horoscope.LuckyNumber}");
        Console.WriteLine($"Счастливый цвет: {horoscope.LuckyColor}");
        Console.WriteLine("───────────────────────────────────────");
        Console.WriteLine($"Предсказание:");
        Console.WriteLine($"   {horoscope.Prediction}");
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine();
    }
}