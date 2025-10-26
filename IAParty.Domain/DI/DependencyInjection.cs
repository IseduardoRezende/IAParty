using IAParty.Domain.Models;
using IAParty.Domain.Repositories;
using IAParty.Domain.Repositories.Interfaces;
using IAParty.Domain.Services;
using IAParty.Domain.Services.Interfaces;
using IAParty.Domain.Settings;
using IAParty.Domain.Workers;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OllamaSharp;
using System.Threading.Channels;

namespace IAParty.Domain.DI
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDependencies(this IServiceCollection services)
        {
            services
                .AddOptions<MongoConnection>()
                .Configure<IConfiguration>((opts, config) =>
                {
                    config.GetSection(nameof(MongoConnection)).Bind(opts);
                });

            services
               .AddOptions<OllamaSettings>()
               .Configure<IConfiguration>((opts, config) =>
               {
                   config.GetSection(nameof(OllamaSettings)).Bind(opts);
               });

            services.AddScoped<IIAService, IAService>();
            services.AddScoped<ISpeechService, SpeechService>();
            services.AddScoped<IPersonaService, PersonaService>();
            services.AddScoped<IProfileService, ProfileService>();
            services.AddScoped<ITranscriptionService, TranscriptionService>();
            services.AddScoped<IGetCurrentDataService, GetCurrentDataService>();
            services.AddScoped<IConversationMessageService, ConversationMessageService>();

            services.AddScoped<IPersonaRepository, PersonaRepository>();
            services.AddScoped<IProfileRepository, ProfileRepository>();
            services.AddScoped<IConversationMessageRepository, ConversationMessageRepository>();

            services.AddSingleton<ISystemStatus, SystemStatus>();
            services.AddSingleton<IAudioService, AudioService>();
            services.AddSingleton<IContextService, ContextService>();

            services.AddHostedService<RequestWorker>();
            services.AddHostedService<ResponseWorker>();
            services.AddHostedService<SynchronizationWorker>();

            BoundedChannelOptions options = new(capacity: 10)
            {
                FullMode = BoundedChannelFullMode.Wait
            };

            Channel<Request> channelIn = Channel.CreateBounded<Request>(options);
            services.AddSingleton(channelIn);

            Channel<Response> channelOut = Channel.CreateBounded<Response>(options);
            services.AddSingleton(channelOut);

            Channel<Synchronization> channelSync = Channel.CreateBounded<Synchronization>(options);
            services.AddSingleton(channelSync);

            using (var scope = services.BuildServiceProvider().CreateScope())
            {
                var ollamaSettings = scope.ServiceProvider.GetRequiredService<IOptions<OllamaSettings>>().Value;

                IChatClient chatClient = new
                    OllamaApiClient(new Uri(ollamaSettings.DefaultAddress), ollamaSettings.DefaultModel);

                services.AddSingleton(chatClient);
            }

            services.AddLogging((opt) =>
            {
                opt.AddConsole();
                opt.SetMinimumLevel(LogLevel.Information);
            });

            services.AddMemoryCache();
            return services;
        }
    }
}
