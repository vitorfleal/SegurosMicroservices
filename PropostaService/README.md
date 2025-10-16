# PropostaService - Sistema de Gerenciamento de Propostas de Seguro

## Arquitetura Hexagonal (Ports & Adapters)

Este projeto implementa um sistema completo de gerenciamento de propostas de seguro seguindo a **Arquitetura Hexagonal** com **Domain-Driven Design (DDD)** e princípios de **Clean Architecture**.

## 📁 Estrutura do Projeto

```
PropostaService-Hexagonal/
├── src/
│   ├── core/                           # Núcleo da aplicação (Domain + Application)
│   │   ├── PropostaService.Domain/     # Camada de Domínio
│   │   │   ├── Entities/              # Entidades de negócio
│   │   │   ├── ValueObjects/          # Objetos de valor
│   │   │   ├── Enums/                 # Enumerações
│   │   │   └── Ports/                 # Interfaces (Portas)
│   │   │       └── Repositories/      # Interfaces de repositórios
│   │   └── PropostaService.Application/ # Camada de Aplicação
│   │       ├── DTO/                   # Data Transfer Objects
│   │       ├── Interfaces/            # Interfaces de serviços
│   │       └── UseCases/              # Casos de uso
│   └── adapters/                       # Adaptadores (Primary + Secondary)
│       ├── primary/                    # Adaptadores de Entrada
│       │   └── PropostaService.API/    # API REST
│       │       └── Controllers/        # Controllers REST
│       └── secondary/                  # Adaptadores de Saída
│           ├── PropostaService.Infra.Data/  # Persistência de dados
│           │   ├── Contexts/          # DbContext (EF Core)
│           │   ├── Configurations/    # Configurações de entidades
│           │   └── Repositories/      # Implementação de repositórios
│           └── PropostaService.Infra.IOC/   # Injeção de Dependências
│               └── Extensions/         # Extensions para DI
└── tests/                              # Testes automatizados
```

## 🏗️ Arquitetura Hexagonal

### Core (Núcleo da Aplicação)

#### 1. Domain (Domínio)
- **Entities**: Entidades de negócio com lógica e regras de negócio
  - `Proposta`: Representa uma proposta de seguro
- **Value Objects**: Objetos imutáveis que representam conceitos do domínio
  - `Cliente`: Informações do cliente
  - `Cpf`: CPF validado
  - `TipoSeguro`: Tipo de seguro (Auto, Vida, Residencial, Saúde)
  - `ValorPremio`: Valor do prêmio com validações
  - `NumeroProposta`: Número único da proposta
- **Enums**: Enumerações
  - `StatusProposta`: EmAnalise, Aprovada, Rejeitada
- **Ports (Interfaces)**: Contratos que definem como o domínio interage com o exterior
  - `IPropostaRepository`: Interface para persistência

#### 2. Application (Aplicação)
- **UseCases**: Casos de uso que orquestram a lógica de negócio
  - `PropostaService`: Serviço de aplicação para gerenciar propostas
- **DTO**: Objetos de transferência de dados
  - `CriarPropostaRequest`: Request para criar proposta
  - `PropostaResponse`: Response com dados da proposta
- **Interfaces**: Contratos de serviços da aplicação
  - `IPropostaService`: Interface do serviço de propostas

### Adapters (Adaptadores)

#### 1. Primary Adapters (Adaptadores Primários - Entrada)
- **API REST**: Expõe endpoints HTTP
  - `PropostasController`: Controller para gerenciar propostas
  - Endpoints:
    - `POST /api/propostas` - Criar proposta
    - `GET /api/propostas` - Listar todas as propostas
    - `GET /api/propostas/{id}` - Obter proposta por ID
    - `PUT /api/propostas/{id}/aprovar` - Aprovar proposta
    - `PUT /api/propostas/{id}/rejeitar` - Rejeitar proposta

#### 2. Secondary Adapters (Adaptadores Secundários - Saída)
- **Infra.Data**: Implementação de persistência com Entity Framework Core
  - `PropostaDbContext`: Contexto do banco de dados
  - `PropostaRepository`: Implementação do repositório
  - `PropostaConfiguration`: Configuração da entidade para EF Core
- **Infra.IOC**: Injeção de dependências
  - `DependencyInjectionExtensions`: Configuração de DI

## 🎯 Princípios Aplicados

### SOLID
- **Single Responsibility**: Cada classe tem uma única responsabilidade
- **Open/Closed**: Aberto para extensão, fechado para modificação
- **Liskov Substitution**: Interfaces bem definidas
- **Interface Segregation**: Interfaces específicas
- **Dependency Inversion**: Dependências apontam para abstrações

### DDD (Domain-Driven Design)
- **Entities**: Objetos com identidade única
- **Value Objects**: Objetos imutáveis com validações
- **Aggregates**: Proposta como aggregate root
- **Repository Pattern**: Abstração de persistência
- **Domain Events**: (Preparado para implementação futura)

### Clean Architecture
- **Independência de Frameworks**: Core não depende de frameworks
- **Testabilidade**: Lógica de negócio isolada e testável
- **Independência de UI**: Core não conhece a API
- **Independência de Banco de Dados**: Core não conhece EF Core

## 🛠️ Tecnologias

- **.NET 9.0**: Framework principal
- **C#**: Linguagem de programação
- **Entity Framework Core 9.0.10**: ORM
- **SQL Server**: Banco de dados
- **Swashbuckle (Swagger)**: Documentação da API
- **xUnit**: Testes unitários (a implementar)

## 🚀 Como Executar

### Pré-requisitos

- .NET SDK 9.0
- SQL Server (LocalDB ou instância)

### Passos

1. **Clonar o repositório**
```bash
git clone <URL_DO_REPOSITORIO>
cd PropostaService
```

2. **Restaurar dependências**
```bash
dotnet restore
```

3. **Aplicar migrations**
```bash
dotnet ef migrations add InitialCreate --project src/adapters/secondary/PropostaService.Infra.Data --startup-project src/adapters/primary/PropostaService.API
dotnet ef database update --project src/adapters/secondary/PropostaService.Infra.Data --startup-project src/adapters/primary/PropostaService.API
```

4. **Executar a aplicação**
```bash
dotnet run --project src/adapters/primary/PropostaService.API
```

5. **Acessar o Swagger**
```
https://localhost:5001/swagger
```

## 📊 Diagramas

### Diagrama de Arquitetura Hexagonal

```
┌─────────────────────────────────────────────────────────────────┐
│                      Primary Adapters                           │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐         │
│  │   REST API   │  │  Background  │  │   Console    │         │
│  │ (Controllers)│  │    Jobs      │  │     CLI      │         │
│  └──────────────┘  └──────────────┘  └──────────────┘         │
└─────────────────────────────────────────────────────────────────┘
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                      Application Layer                          │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │         Use Cases / Application Services                 │  │
│  │  - Criar Proposta                                        │  │
│  │  - Aprovar/Rejeitar Proposta                            │  │
│  │  - Listar Propostas                                     │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                        Domain Layer                             │
│  ┌───────────────┐  ┌───────────────┐  ┌──────────────────┐   │
│  │   Entities    │  │ Value Objects │  │   Domain Events  │   │
│  │  - Proposta   │  │  - Cliente    │  │  - (Futuro)      │   │
│  │               │  │  - Cpf        │  │                  │   │
│  │               │  │  - TipoSeguro │  │                  │   │
│  │               │  │  - ValorPremio│  │                  │   │
│  └───────────────┘  └───────────────┘  └──────────────────┘   │
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │              Ports (Interfaces)                          │  │
│  │  - IPropostaRepository                                   │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                     Secondary Adapters                          │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐         │
│  │   Database   │  │   External   │  │   Message    │         │
│  │  (EF Core)   │  │   Gateway    │  │   Publisher  │         │
│  │ Repositories │  │   (Futuro)   │  │   (Futuro)   │         │
│  └──────────────┘  └──────────────┘  └──────────────┘         │
└─────────────────────────────────────────────────────────────────┘
```

### Fluxo de Requisição

```
1. Cliente HTTP → REST API (Controller)
2. Controller → Application Service (Use Case)
3. Application Service → Domain Entity (Validação + Regras de Negócio)
4. Application Service → Repository Interface (Port)
5. Repository Implementation → Database (EF Core)
6. Response ← DTO ← Application Service ← Controller
```

## 📝 Exemplos de Uso

### Criar uma Proposta

```bash
POST /api/propostas
Content-Type: application/json

{
  "nomeCliente": "João Silva",
  "cpfCliente": "03460533072",
  "tipoSeguro": "Auto",
  "valorPremio": 1500.00
}
```

### Listar Propostas

```bash
GET /api/propostas
```

### Aprovar Proposta

```bash
PUT /api/propostas/{id}/aprovar
```

## 🧪 Testes

### Testes Unitários
- Domain: Validação de Value Objects
- Domain: Regras de negócio em Entities
- Application: Use Cases

### Testes de Integração
- API: Endpoints REST
- Repository: Persistência de dados

```bash
dotnet test
```

## 📦 Dependências

- Microsoft.EntityFrameworkCore.SqlServer: 9.0.10
- Microsoft.EntityFrameworkCore.Tools: 9.0.10
- Swashbuckle.AspNetCore: 9.0.6
- Microsoft.Extensions.DependencyInjection.Abstractions: 9.0.10

## 🔄 Próximos Passos

- [ ] Implementar testes unitários e de integração
- [ ] Adicionar Docker e Docker Compose
- [ ] Implementar ContratacaoService
- [ ] Adicionar mensageria (RabbitMQ/Azure Service Bus)
- [ ] Adicionar logs estruturados (Serilog)
- [ ] Adicionar métricas e observabilidade
- [ ] Implementar CI/CD

## 📄 Licença

Este projeto é parte de um desafio técnico.

## 👤 Autor

Desenvolvido seguindo as melhores práticas de Arquitetura Hexagonal, DDD e Clean Architecture.

