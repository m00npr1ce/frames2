using FrameworksPrac2.Core;
using FrameworksPrac2.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FrameworksPrac2.Modules;

/// <summary>
/// Модуль анекдотов для вывода анекдотов в зависимости от времени.
/// </summary>
public sealed class JokeModule : IAppModule
{
    public string Name => "Joke";

    public IReadOnlyCollection<string> Requires => new[] { "Core" };

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IJokeService, JokeService>();
        services.AddSingleton<IAppAction, JokeAction>();
    }

    public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        => Task.CompletedTask;

    private sealed class JokeAction : IAppAction
    {
        private readonly IJokeService _jokeService;

        public JokeAction(IJokeService jokeService)
        {
            _jokeService = jokeService;
        }

        public string Title => "Вывести анекдот по времени";

        public Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _jokeService.PrintJoke();
            return Task.CompletedTask;
        }
    }
}