using ONGSolidaria.Utilitarios.Contratos.Interfaces;

namespace ONGSolidaria.Utilitarios.Contratos.Contratos
{
    public interface IDoacaoRejeitadaIntegrationEvent : IEvent
    {
        Guid UsuarioId { get; }
        Guid DoacaoId { get; }
        Guid CampanhaId { get; }
        decimal ValorDoacao { get; }
        string RazaoRejeicao { get; }
    }
}
