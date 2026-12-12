using ONGSolidaria.Utilitarios.Contratos.Interfaces;

namespace ONGSolidaria.Utilitarios.Contratos.Contratos
{
    public interface ICampanhaConcluidaIntegrationEvent : IEvent
    {
        Guid CampanhaId { get; }
        decimal TotalArrecadado { get; }
    }
}
