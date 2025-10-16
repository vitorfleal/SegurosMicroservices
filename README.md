# SegurosMicroservices - Sistema de Gerenciamento de Seguros

## Visão Geral

Sistema de gerenciamento de propostas e contratações de seguro implementado com **Arquitetura Hexagonal**, **DDD**, **SOLID** e **Clean Architecture**.

## Arquitetura

### Microserviços
- **PropostaService**: Gerencia propostas de seguro
- **ContratacaoService**: Gerencia contratações de propostas aprovadas

### Tecnologias
- **.NET 9.0**
- **Entity Framework Core**
- **SQL Server 2022**
- **Docker & Docker Compose**
- **xUnit + Moq** (Testes)
- **Swagger/OpenAPI**

## Como Executar

### Pré-requisitos
- .NET 9.0 SDK
- Docker e Docker Compose
- SQL Server (via Docker)

### Executar com Docker Compose
```bash
docker-compose up --build -d
```

### Executar Localmente

#### 1. Iniciar SQL Server
```bash
docker-compose up -d sqlserver
```

#### 2. Executar PropostaService
```bash
cd PropostaService-Hexagonal\src\adapters\primary\PropostaService.API
dotnet run
```

#### 3. Executar ContratacaoService
```bash
cd ContratacaoService-Hexagonal\src\adapters\primary\ContratacaoService.API
dotnet run
```

## Testes

### Executar Todos os Testes
```bash
dotnet test SegurosMicroservices.sln
```

### Resultados dos Testes
- **Total**: 98 testes
- **Sucessos**: 98 (100%)
- **Falhas**: 0
- **Cobertura**: Domain + Application layers

## APIs Disponíveis

### PropostaService (http://localhost:5246)
- `POST /api/propostas` - Criar proposta
- `GET /api/propostas` - Listar propostas
- `GET /api/propostas/{id}` - Obter proposta por ID
- `PUT /api/propostas/{id}/aprovar` - Aprovar proposta
- `PUT /api/propostas/{id}/rejeitar` - Rejeitar proposta
- `GET /swagger` - Documentação Swagger

### ContratacaoService (http://localhost:5247)
- `POST /api/contratacoes` - Contratar proposta
- `GET /api/contratacoes` - Listar contratações
- `GET /api/contratacoes/{id}` - Obter contratação por ID
- `PUT /api/contratacoes/{id}/cancelar` - Cancelar contratação
- `PUT /api/contratacoes/{id}/suspender` - Suspender contratação
- `PUT /api/contratacoes/{id}/reativar` - Reativar contratação
- `GET /swagger` - Documentação Swagger

## Estrutura do Projeto

```
SegurosMicroservices/
├── PropostaService-Hexagonal/          # Microserviço de Propostas
├── ContratacaoService-Hexagonal/       # Microserviço de Contratações
├── Shared.Domain/                      # Value Objects compartilhados
├── docker-compose.yml                  # Orquestração de containers
├── ARQUITETURA.md                      # Diagrama da arquitetura
└── SegurosMicroservices.sln           # Solution principal
```

## Entregáveis

- ✅ **Repositório GitHub** com instruções de build e execução
- ✅ **Dockerfile** para ambos os serviços
- ✅ **Banco de dados versionado** com EF Core Migrations
- ✅ **Testes automatizados** (98 testes unitários)
- ✅ **Diagrama da arquitetura** (ARQUITETURA.md)

## Conformidade com Requisitos

- ✅ **Arquitetura Hexagonal (Ports & Adapters)**
- ✅ **Microserviços** (PropostaService + ContratacaoService)
- ✅ **Banco de dados relacional** (SQL Server)
- ✅ **Clean Code, DDD, SOLID**
- ✅ **Testes unitários** (98 testes)
- ✅ **Docker** (Containerização completa)
- ✅ **APIs REST** (Swagger documentado)
- ✅ **Comunicação entre microserviços** (HTTP REST)
