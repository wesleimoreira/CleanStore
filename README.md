# CleanStore

Projeto de estudo de e-commerce em ASP.NET Core, criado para praticar Clean Architecture e bons padrões de repositório (Repository Pattern) em uma API .NET.

## Stack

- C# e .NET 10
- ASP.NET Core (API) e OpenAPI
- Entity Framework Core com SQL Server
- Clean Architecture e Repository Pattern

## Arquitetura

A solução (`CleanStore.slnx`) é dividida em camadas:

- `CleanStore.Api` — camada de apresentação: controllers, migrations e configuração da aplicação.
- `CleanStore.Application` — casos de uso e regras de aplicação.
- `CleanStore.Domain` — entidades e regras de domínio.
- `CleanStore.Infrastructure` — persistência com Entity Framework Core, contexto de dados e repositórios.

## Como rodar

Pré-requisitos: SDK do .NET 10 e uma instância do SQL Server acessível.

1. Clone o repositório e entre na pasta do projeto.
2. Ajuste a connection string do SQL Server nas configurações da `CleanStore.Api` (`appsettings`).
3. Aplique as migrations do Entity Framework Core, se necessário.
4. Execute a API:

```bash
dotnet restore
dotnet run --project CleanStore.Api
```

## Status

Projeto pessoal de estudo, em evolução. O objetivo é consolidar a separação em camadas e o padrão de repositório; ainda não há testes automatizados, Docker, CI nem demo pública.
