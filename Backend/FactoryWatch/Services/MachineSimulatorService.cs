using FactoryWatch.Data;
using FactoryWatch.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace FactoryWatch.Services
{
    // BackgroundService, uygulama çalıştığı sürece arka planda çalışan yapıdır. (Singleton)
    public class MachineSimulatorService : BackgroundService
    {
        // Veritabanına erişmek için Scope Factory kullanıyoruz
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHubContext<DashboardHub> _hubContext; //Yayın aracı
        private readonly Random _random = new Random();

        public MachineSimulatorService(IServiceScopeFactory scopeFactory, IHubContext<DashboardHub> hubContext)
        {
            _scopeFactory = scopeFactory;
            _hubContext = hubContext;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Simüle edilecek makinelerin listesi
            var machineList = Enumerable.Range(1, 5).Select(i => $"Makine-{i}").ToList();

            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    // LİSTEDEKİ HER MAKİNE İÇİN TEK TEK İŞLEM YAP
                    foreach (var machineName in machineList)
                    {
                        var temperature = _random.Next(20, 130);
                        var status = temperature > 90 ? "Danger" : "Running";

                        var newLog = new MachineLog
                        {
                            MachineName = machineName,
                            Temperature = temperature,
                            Status = status,
                            CreatedAt = DateTime.Now
                        };

                        // Veritabanına "eklenecekler" listesine al
                        context.MachineLogs.Add(newLog);

                        // Frontend'e hemen yolla (Kutucuk güncellensin)
                        await _hubContext.Clients.All.SendAsync("ReceiveMetrics", newLog); //React'ta ReceiveMetrics kelimesiyle yakala 
                    }

                    // Hepsini tek seferde veritabanına kaydet (Performans için daha iyidir)
                    await context.SaveChangesAsync();

                    Console.WriteLine($"[Simülasyon] {DateTime.Now}: Tüm makineler ({machineList.Count} adet) güncellendi.");
                }

                // Tüm makineler güncellendikten sonra 3 saniye bekle
                await Task.Delay(3000, stoppingToken);
            }
        }
    }
}