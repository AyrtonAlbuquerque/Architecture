using System.Net;
using System.Net.Mail;
using System.Reflection;
using Api.Abstractions;
using Api.Abstractions.Services;
using Api.Attributes;
using Api.Common;
using Api.Domain.Interfaces;
using Api.Infrastructure.Database;
using Api.Infrastructure.Database.Repositories;
using Api.Infrastructure.Services;
using Bogus;
using Hangfire;
using Hangfire.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scrutor;

namespace Api.Extensions
{
    public static class ServiceExtension
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<Context>((serviceProvider, options) =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
                options.UseLazyLoadingProxies();

                var environment = serviceProvider.GetRequiredService<IHostEnvironment>();

                if (environment.IsDevelopment())
                {
                    options.EnableSensitiveDataLogging();
                    options.EnableDetailedErrors();
                }
            });
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<ILogService, LogService>();
            services.Scan(scan => scan
                .FromAssemblyOf<UserRepository>()
                .AddClasses(classes => classes.InNamespaces("Api.Infrastructure")
                    .Where(type => type != typeof(Command)))
                .UsingRegistrationStrategy(RegistrationStrategy.Skip)
                .AsImplementedInterfaces()
                .WithScopedLifetime());
            services.Scan(scan => scan
                .FromAssemblyOf<LogService>()
                .AddClasses(classes => classes.InNamespaces("Api.Infrastructure.Services"))
                .UsingRegistrationStrategy(RegistrationStrategy.Skip)
                .AsImplementedInterfaces()
                .WithScopedLifetime());
            services.AddOptions<Settings>()
                .BindConfiguration(Settings.Section)
                .ValidateDataAnnotations()
                .ValidateOnStart();
            services.AddSingleton<Faker>(x => new Faker("pt_BR"));
            services.AddSingleton<Random>(x => new Random());
            services.AddSingleton(x => x.GetRequiredService<IOptions<Settings>>().Value);
            services.AddSingleton<IToken, Token>();
            services.AddTransient<SmtpClient>((serviceProvider) =>
            {
                return new SmtpClient
                {
                    Host = configuration["AppSettings:Mail:Smtp"] ?? string.Empty,
                    Port = int.Parse(configuration["AppSettings:Mail:Port"]),
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(configuration["AppSettings:Mail:User"], configuration["AppSettings:Mail:Password"])
                };
            });
            services.AddTransient<IEmailService, EmailService>();
            services.AddHttpClient<ISMSService, SMSService>((serviceProvider, client) =>
            {
                client.BaseAddress = new Uri(configuration["AppSettings:SMS:Server"]);
                client.DefaultRequestHeaders.Add("Authorization", configuration["AppSettings:SMS:Secret"]);
                client.Timeout = new TimeSpan(0, 1, 0);
            });

            return services;
        }

        public static IServiceCollection AddMappings(this IServiceCollection services)
        {
            Assembly.GetExecutingAssembly().GetTypes()
                .Where(x => !x.IsInterface && !x.IsAbstract && typeof(IMapping).IsAssignableFrom(x))
                .Select(x => (IMapping)Activator.CreateInstance(x)!).ToList()
                .ForEach(x => x?.AddMapping());

            return services;
        }

        public static IServiceCollection AddJobs(this IServiceCollection services)
        {
            services.Scan(scan => scan
                .FromAssemblyOf<IJob>()
                .AddClasses(x => x.AssignableTo<IJob>())
                .AsImplementedInterfaces()
                .WithScopedLifetime());

            services.AddHangfire(options =>
            {
                options.UseSimpleAssemblyNameTypeSerializer();
                options.UseRecommendedSerializerSettings();
                options.UseInMemoryStorage();
            });

            services.AddHangfireServer();

            return services;
        }

        public static IApplicationBuilder UseJobs(this IApplicationBuilder app)
        {
            var manager = app.ApplicationServices.GetRequiredService<IRecurringJobManager>();

            typeof(IJob).Assembly.GetTypes()
                .Where(x => !x.IsInterface && !x.IsAbstract && typeof(IJob).IsAssignableFrom(x))
                .ToList()
                .ForEach(type =>
                {
                    var schedule = type.GetCustomAttribute<JobScheduleAttribute>();

                    if (schedule != null)
                    {
                        var job = new Job(type, type.GetMethod(nameof(IJob.RunAsync)));

                        manager.AddOrUpdate(type.FullName, job, schedule.Cron);
                    }
                });

            return app;
        }

        public static IApplicationBuilder UseBuffering(this IApplicationBuilder app)
        {
            app.Use(async (context, next) =>
            {
                context.Request.EnableBuffering();
                await next();
            });

            return app;
        }
    }
}