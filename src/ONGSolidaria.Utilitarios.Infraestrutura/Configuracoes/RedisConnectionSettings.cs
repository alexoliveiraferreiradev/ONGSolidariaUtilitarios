using System.ComponentModel.DataAnnotations;

namespace ONGSolidaria.Utilitarios.Infraestrutura.Configuracoes
{
    public class RedisConnectionSettings
    {
        [Required(ErrorMessage = "Host do Redis é obrigatório.")]
        public string Host { get; set; } = string.Empty;
        [Range(1, 65535, ErrorMessage = "Porta do Redis deve estar entre 1 e 65535.")]
        public int Port { get; set; } = 6379;
        /// <summary>Senha do Redis. Opcional: vazia para um Redis local sem autenticação.</summary>
        public string Password { get; set; } = string.Empty;
        [Required(ErrorMessage = "Nome da instância do Redis é obrigatório.")]
        public string InstanceName { get; set; } = string.Empty;
        /// <summary>
        /// Tempo de expiração padrão do cache. Os três campos se somam (ex.: 1 dia + 2 horas);
        /// todos zerados significam que a chave não expira. Use <see cref="Expiration"/> para ler o total.
        /// </summary>
        [Range(0, int.MaxValue, ErrorMessage = "A expiração em segundos não pode ser negativa.")]
        public int ExpirationInSeconds { get; set; } = 0;
        [Range(0, int.MaxValue, ErrorMessage = "A expiração em dias não pode ser negativa.")]
        public int ExpirationInDays { get; set; } = 0;
        [Range(0, int.MaxValue, ErrorMessage = "A expiração em horas não pode ser negativa.")]
        public int ExpirationInHours { get; set; } = 0;

        /// <summary>Soma de dias, horas e segundos; null quando a chave não deve expirar.</summary>
        public TimeSpan? Expiration
        {
            get
            {
                var total = TimeSpan.FromDays(ExpirationInDays) + TimeSpan.FromHours(ExpirationInHours) + TimeSpan.FromSeconds(ExpirationInSeconds);
                return total > TimeSpan.Zero ? total : null;
            }
        }

        public const string RedisSectionName = "RedisSettings";
    }
}
