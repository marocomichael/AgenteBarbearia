using AgenteBarbearia.Api.Models;
using AgenteBarbearia.Api.Repositories;

namespace AgenteBarbearia.Api.Services
{
    public class BarbeariaSeed : IHostedService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<BarbeariaSeed> _logger;

        public BarbeariaSeed(IServiceProvider services, ILogger<BarbeariaSeed> logger)
        {
            _services = services;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _services.CreateScope();
                var servicosRepo = scope.ServiceProvider.GetRequiredService<ServicoRepository>();
                var profissionaisRepo = scope.ServiceProvider.GetRequiredService<ProfissionalRepository>();

                if (await servicosRepo.ContarAsync(cancellationToken) > 0)
                    return;

                var corte = new Servico { Nome = "Corte masculino", DuracaoMinutos = 30, Preco = 45m, Ativo = true };
                var barba = new Servico { Nome = "Barba", DuracaoMinutos = 20, Preco = 35m, Ativo = true };
                var combo = new Servico { Nome = "Corte + Barba", DuracaoMinutos = 50, Preco = 70m, Ativo = true };
                var sobrancelha = new Servico { Nome = "Sobrancelha", DuracaoMinutos = 15, Preco = 20m, Ativo = true };

                await servicosRepo.InserirMuitosAsync([corte, barba, combo, sobrancelha], cancellationToken);

                var profissionais = new List<Profissional>
                {
                    new()
                    {
                        Nome = "Carlos",
                        Ativo = true,
                        ServicoIds = [corte.Id, barba.Id, combo.Id, sobrancelha.Id]
                    },
                    new()
                    {
                        Nome = "Rafael",
                        Ativo = true,
                        ServicoIds = [corte.Id, combo.Id]
                    },
                    new()
                    {
                        Nome = "Lucas",
                        Ativo = true,
                        ServicoIds = [barba.Id, sobrancelha.Id]
                    }
                };

                await profissionaisRepo.InserirMuitosAsync(profissionais, cancellationToken);
                _logger.LogInformation("Catálogo da barbearia criado: 4 serviços e 3 profissionais.");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Não foi possível popular o catálogo da barbearia. Verifique se o MongoDB está no ar.");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
