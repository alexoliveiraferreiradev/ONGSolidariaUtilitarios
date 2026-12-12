using ONGSolidaria.Utilitarios.Contratos.Interfaces;

namespace ONGSolidaria.Utilitarios.Contratos.Contratos
{
    public interface IDoacaoProcessadaIntegrationEvent : IEvent
    {
        Guid UsuarioId { get; }
        Guid DoacaoId { get; }
        Guid CampanhaId { get; }
        decimal ValorDoacao { get; }
    }
}
