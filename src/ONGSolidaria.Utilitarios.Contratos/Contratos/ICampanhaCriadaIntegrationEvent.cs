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
        /// <summary>
        /// Nome do status da campanha (ex.: "Ativa"). Texto, e não enum, para o contrato não depender
        /// de um tipo do serviço de campanhas e continuar desserializável por qualquer consumidor.
        /// </summary>
        string Status { get; }
    }
}
