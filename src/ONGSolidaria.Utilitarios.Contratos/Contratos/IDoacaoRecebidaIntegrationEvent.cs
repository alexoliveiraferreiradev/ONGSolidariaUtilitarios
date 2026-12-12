using ONGSolidaria.Utilitarios.Contratos.Interfaces;

namespace ONGSolidaria.Utilitarios.Contratos.Contratos
{
    public interface IDoacaoRecebidaIntegrationEvent : IEvent
    {
        Guid UsuarioId { get; }
        Guid DoacaoId { get; }
        Guid CampanhaId { get; }
        decimal ValorDoacao { get; }
    }
}
