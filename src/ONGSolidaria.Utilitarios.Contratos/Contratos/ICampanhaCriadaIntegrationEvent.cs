using ONGSolidaria.Utilitarios.Contratos.Enums;
using ONGSolidaria.Utilitarios.Contratos.Interfaces;

namespace ONGSolidaria.Utilitarios.Contratos.Contratos
{
    public interface ICampanhaCriadaIntegrationEvent : IEvent
    {
        Guid CampanhaId { get; }
        string Titulo { get; }
        decimal MetaFinanceira { get; }
        DateTime DataInicio { get; }
        DateTime DataFim { get; }
        StatusCampanha Status { get; }
    }
}
