# ONG Solidária — Utilitários (Shared Kernel)

Shared kernel dos microsserviços da **ONG Solidária**: o código-base comum que os serviços (Usuários, Campanhas, Doações e os que vierem) compartilham, para que todos falem a mesma língua no domínio, nas mensagens e no tratamento de erros, sem cada um reescrever o mesmo código.

> Este repositório não é um serviço e não sobe sozinho: ele é referenciado pelos microsserviços.

## Projetos

| Projeto | O que oferece |
| :--- | :--- |
| `ONGSolidaria.Utilitarios.Dominios` | Base do domínio: `EntidadeBase`, `AggregateRoot`, `IAggregateRoot`, `IUnitOfWork`, `DomainException`, validações do `AssertionConcern` (texto, e-mail, senha, valores), `ResultadoPaginado<T>` e as tags de health check (`live`/`ready`). |
| `ONGSolidaria.Utilitarios.Contratos` | Contratos dos eventos de integração trocados entre os serviços (`IEvent`, `IIntegrationEventPublisher`) e os eventos de campanha, doação e usuário. |
| `ONGSolidaria.Utilitarios.Infraestrutura` | Configurações tipadas e validadas de SQL Server (com `ToConnectionString()`), RabbitMQ e Redis, para ligar em `IOptions<T>`. |
| `ONGSolidaria.Utilitarios.API` | `ExceptionMiddleware`, que padroniza as respostas de erro em ProblemDetails (400 para validação e regra de negócio, 404, 499 para requisição cancelada e 500 com o traceId). |

## Eventos de integração

| Contexto | Eventos |
| :--- | :--- |
| Campanha | `ICampanhaCriadaIntegrationEvent`, `ICampanhaAtualizadaIntegrationEvent`, `ICampanhaConcluidaIntegrationEvent`, `ICampanhaCanceladaIntegrationEvent` |
| Doação | `IDoacaoRecebidaIntegrationEvent`, `IDoacaoProcessadaIntegrationEvent`, `IDoacaoRejeitadaIntegrationEvent` |
| Usuário | `IUsuarioCriadoIntegrationEvent`, `IUsuarioDesativadoIntegrationEvent` |

Todo evento herda de `IEvent`, com `EventId` e `CreatedAt`. O status da campanha usa o enum `StatusCampanha` (`Ativa`, `Cancelada`, `Concluida`), também definido em `ONGSolidaria.Utilitarios.Contratos`. Mudar um contrato muda a mensagem de quem publica e de quem consome: trate qualquer alteração aqui como mudança de contrato entre serviços.

## Como usar

Referencie o projeto que precisar no microsserviço:

```xml
<ProjectReference Include="..\..\..\ONGSolidaria.Utilitarios\src\ONGSolidaria.Utilitarios.Dominios\ONGSolidaria.Utilitarios.Dominios.csproj" />
```

Exemplos:

```csharp
// Configuração validada na subida
services.AddOptions<DatabaseConnectionSettings>()
    .BindConfiguration(DatabaseConnectionSettings.DatabaseSettingsSection)
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Erros padronizados em ProblemDetails
app.UseMiddleware<ExceptionMiddleware>();

// Regra de domínio
AssertionConcern.AssertArgumentEmpty(nome, "O nome é obrigatório.");
```

## Requisitos

- .NET 10 SDK

```bash
dotnet build ONGSolidaria.Utilitarios.slnx
```
