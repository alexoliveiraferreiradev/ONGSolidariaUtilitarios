namespace ONGSolidaria.Utilitarios.Contratos.Enums
{
    /// <summary>
    /// Status de uma campanha da ONG. Os valores numéricos fazem parte do contrato entre os serviços:
    /// não reordene nem reaproveite números; acrescente novos status no fim.
    /// </summary>
    public enum StatusCampanha
    {
        Ativa = 1,
        Cancelada = 2,
        Concluida = 3
    }
}
