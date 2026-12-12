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

Os pacotes estão publicados no [nuget.org](https://www.nuget.org/profiles/alex.ferreira.dev). Instale no microsserviço só os que ele usar:

| Pacote | Instalação |
| :--- | :--- |
| [`ONGSolidaria.Utilitarios.Dominios`](https://www.nuget.org/packages/ONGSolidaria.Utilitarios.Dominios) | `dotnet add package ONGSolidaria.Utilitarios.Dominios` |
| [`ONGSolidaria.Utilitarios.Contratos`](https://www.nuget.org/packages/ONGSolidaria.Utilitarios.Contratos) | `dotnet add package ONGSolidaria.Utilitarios.Contratos` |
| [`ONGSolidaria.Utilitarios.Infraestrutura`](https://www.nuget.org/packages/ONGSolidaria.Utilitarios.Infraestrutura) | `dotnet add package ONGSolidaria.Utilitarios.Infraestrutura` |
| [`ONGSolidaria.Utilitarios.API`](https://www.nuget.org/packages/ONGSolidaria.Utilitarios.API) | `dotnet add package ONGSolidaria.Utilitarios.API` |

Ou direto no `.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="ONGSolidaria.Utilitarios.Dominios" Version="1.0.1" />
  <PackageReference Include="ONGSolidaria.Utilitarios.Contratos" Version="1.0.1" />
</ItemGroup>
```

O `ONGSolidaria.Utilitarios.API` já traz o `ONGSolidaria.Utilitarios.Dominios` como dependência.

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

## Publicação

Cada pacote tem a própria versão na tag `<Version>` do seu `.csproj`. A cada push na `main` que mexa no código, o pipeline `.github/workflows/nuget.yml` empacota tudo e publica no nuget.org só as versões que ainda não existem lá (login por Trusted Publishing, sem API key).

Para lançar uma versão, suba a `<Version>` do pacote que mudou seguindo SemVer:

- **correção** (`1.0.1`): conserto que não muda o uso;
- **funcionalidade** (`1.1.0`): algo novo, sem quebrar quem já usa;
- **quebra** (`2.0.0`): mudança que exige alteração em quem consome, como renomear um campo de um evento de integração.

Se o código de um pacote mudar sem subir a `<Version>`, nada é publicado. Ao subir o `Dominios` por uma mudança usada pela `API`, suba as duas.

## Requisitos

- .NET 10 SDK

```bash
dotnet build ONGSolidaria.Utilitarios.slnx
```
