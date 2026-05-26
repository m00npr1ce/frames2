using FrameworksPrac2.Core;
using FrameworksPrac2.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FrameworksPrac2.Modules;

/// <summary>
/// Модуль гороскопа для вывода астрологического прогноза.
/// </summary>
public sealed class HoroscopeModule : IAppModule
{
    public string Name => "Horoscope";

    public IReadOnlyCollection<string> Requires => new[] { "Core" };

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IHoroscopeService, HoroscopeService>();
        services.AddSingleton<IAppAction, HoroscopeAction>();
    }

    public Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
        => Task.CompletedTask;

    private sealed class HoroscopeAction : IAppAction
    {
        private readonly IHoroscopeService _horoscopeService;

        public HoroscopeAction(IHoroscopeService horoscopeService)
        {
            _horoscopeService = horoscopeService;
        }

        public string Title => "Показать гороскоп на сегодня";

        public Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _horoscopeService.PrintHoroscope();
            return Task.CompletedTask;
        }
    }
}