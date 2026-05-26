namespace FrameworksPrac2.Services;

/// <summary>
/// Сервис для получения анекдотов в зависимости от времени.
/// </summary>
public interface IJokeService
{
    string GetJokeByTime();
    void PrintJoke();
}
