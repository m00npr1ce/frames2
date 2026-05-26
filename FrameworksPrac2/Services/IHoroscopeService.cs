namespace FrameworksPrac2.Services;

/// <summary>
/// Сервис для получения гороскопа.
/// </summary>
public interface IHoroscopeService
{
    HoroscopeReport GetTodayHoroscope();
    void PrintHoroscope();
}