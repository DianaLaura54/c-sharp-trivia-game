using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Windows.Forms;

namespace ModernQuizApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                Application.SetHighDpiMode(HighDpiMode.SystemAware);
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                var host = CreateHostBuilder().Build();

                
                using (var scope = host.Services.CreateScope())
                {
                    try
                    {
                        var dbInitializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
                        dbInitializer.Initialize();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Database initialization failed:\n\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return; 
                    }
                }

              
                var mainForm = host.Services.GetRequiredService<MainForm>();
                Application.Run(mainForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Application startup failed:\n\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                    "Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        static IHostBuilder CreateHostBuilder() =>
            Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.AddDbContext<QuizDbContext>(options =>
                        options.UseSqlite("Data Source=modernquiz.db"));

                    services.AddScoped<IQuizService, QuizService>();
                    services.AddScoped<IPlayerService, PlayerService>();
                    services.AddScoped<IStatisticsService, StatisticsService>();
                    services.AddSingleton<DatabaseInitializer>();

                    services.AddTransient<MainForm>();
                });
    }
}