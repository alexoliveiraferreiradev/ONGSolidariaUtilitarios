using ONGSolidaria.Utilitarios.Contratos.Interfaces;

namespace ONGSolidaria.Utilitarios.Contratos.Contratos
{
    public interface ICampanhaAtualizadaIntegrationEvent : IEvent
    {
        Guid CampanhaId { get; }
        decimal MetaFinanceira { get; }
        DateTime DataFim { get; }
    }
}
