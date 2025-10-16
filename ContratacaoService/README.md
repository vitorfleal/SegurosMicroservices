# ContratacaoService - Sistema de Gerenciamento de Contratações de Seguro

## Arquitetura Hexagonal (Ports & Adapters)

Este projeto implementa um sistema completo de gerenciamento de contratações de seguro seguindo a **Arquitetura Hexagonal** com **Domain-Driven Design (DDD)** e princípios de **Clean Architecture**.

## 📁 Estrutura do Projeto

```
ContratacaoService-Hexagonal/
├── src/
│   ├── core/                           # Núcleo da aplicação (Domain + Application)
│   │   ├── ContratacaoService.Domain/  # Camada de Domínio
│   │   │   ├── Entities/              # Entidades de negócio
│   │   │   ├── ValueObjects/          # Objetos de valor
│   │   │   ├── Enums/                 # Enumerações
│   │   │   └── Ports/                 # Interfaces (Portas)
│   │   │       ├── Repositories/      # Interfaces de repositórios
│   │   │       └── Services/          # Interfaces de serviços externos
│   │   └── ContratacaoService.Application/ # Camada de Aplicação
│   │       ├── DTO/                   # Data Transfer Objects
│   │       ├── Interfaces/            # Interfaces de serviços
│   │       └── UseCases/              # Casos de uso
│   └── adapters/                       # Adaptadores (Primary + Secondary)
│       ├── primary/                    # Adaptadores de Entrada
│       │   └── ContratacaoService.API/ # API REST
│       │       └── Controllers/        # Controllers REST
│       └── secondary/                  # Adaptadores de Saída
│           ├── ContratacaoService.Infra.Data/  # Persistência de dados
│           │   ├── Contexts/          # DbContext (EF Core)
│           │   ├── Configurations/    # Configurações de entidades
│           │   ├── Repositories/      # Implementação de repositórios
│           │   └── Services/          # Cliente HTTP para PropostaService
│           └── ContratacaoService.Infra.IOC/   # Injeção de Dependências
│               └── Extensions/         # Extensions para DI
└── tests/                              # Testes automatizados
```

## 🏗️ Arquitetura Hexagonal

### Core (Núcleo da Aplicação)

#### 1. Domain (Domínio)
- **Entities**: Entidades de negócio com lógica e regras de negócio
  - `Contratacao`: Representa uma contratação de seguro
- **Value Objects**: Objetos imutáveis que representam conceitos do domínio
  - `Cliente`: Informações do cliente
  - `Cpf`: CPF validado
  - `TipoSeguro`: Tipo de seguro (Auto, Vida, Residencial, Saúde)
  - `ValorPremio`: Valor do prêmio com validações
  - `NumeroContrato`: Número único do contrato
- **Enums**: Enumerações
  - `StatusContratacao`: Ativa, Suspensa, Cancelada
- **Ports (Interfaces)**: Contratos que definem como o domínio interage com o exterior
  - `IContratacaoRepository`: Interface para persistência
  - `IPropostaServiceClient`: Interface para comunicação com PropostaService

#### 2. Application (Aplicação)
- **UseCases**: Casos de uso que orquestram a lógica de negócio
  - `ContratacaoService`: Serviço de aplicação para gerenciar contratações
- **DTO**: Objetos de transferência de dados
  - `ContratarPropostaRequest`: Request para contratar proposta
  - `ContratacaoResponse`: Response com dados da contratação
- **Interfaces**: Contratos de serviços da aplicação
  - `IContratacaoService`: Interface do serviço de contratações

### Adapters (Adaptadores)

#### 1. Primary Adapters (Adaptadores Primários - Entrada)
- **API REST**: Expõe endpoints HTTP
  - `ContratacoesController`: Controller para gerenciar contratações
  - Endpoints:
    - `POST /api/contratacoes` - Contratar proposta
    - `GET /api/contratacoes` - Listar todas as contratações
    - `GET /api/contratacoes/{id}` - Obter contratação por ID
    - `PUT /api/contratacoes/{id}/cancelar` - Cancelar contratação
    - `PUT /api/contratacoes/{id}/suspender` - Suspender contratação
    - `PUT /api/contratacoes/{id}/reativar` - Reativar contratação

#### 2. Secondary Adapters (Adaptadores Secundários - Saída)
- **Infra.Data**: Implementação de persistência com Entity Framework Core
  - `ContratacaoDbContext`: Contexto do banco de dados
  - `ContratacaoRepository`: Implementação do repositório
  - `ContratacaoConfiguration`: Configuração da entidade para EF Core
  - `PropostaServiceClient`: Cliente HTTP para comunicação com PropostaService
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
- **Aggregates**: Contratacao como aggregate root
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
- **HttpClient**: Comunicação com PropostaService
- **xUnit**: Testes unitários (a implementar)
- **Moq**: Mocking para testes (a implementar)

## 🚀 Como Executar

### Pré-requisitos

- .NET SDK 9.0
- SQL Server (LocalDB ou instância)
- PropostaService em execução

### Passos

1. **Clonar o repositório**
```bash
git clone <URL_DO_REPOSITORIO>
cd ContratacaoService
```

2. **Restaurar dependências**
```bash
dotnet restore
```

3. **Aplicar migrations**
```bash
dotnet ef migrations add InitialCreate --project src/adapters/secondary/ContratacaoService.Infra.Data --startup-project src/adapters/primary/ContratacaoService.API
dotnet ef database update --project src/adapters/secondary/ContratacaoService.Infra.Data --startup-project src/adapters/primary/ContratacaoService.API
```

4. **Executar a aplicação**
```bash
dotnet run --project src/adapters/primary/ContratacaoService.API
```

5. **Acessar o Swagger**
```
https://localhost:5001/swagger
```

## 📊 Diagramas

### Fluxo de Contratação

```
1. Cliente HTTP → ContratacaoService API
2. Controller → Application Service (Use Case)
3. Application Service → PropostaServiceClient (HTTP)
4. PropostaServiceClient → PropostaService API
5. PropostaService API → Response (Proposta aprovada)
6. Application Service → Domain Entity (Criar Contratacao)
7. Application Service → Repository Interface (Port)
8. Repository Implementation → Database (EF Core)
9. Response ← DTO ← Application Service ← Controller
```

### Comunicação entre Microserviços

```
┌─────────────────────┐    HTTP REST    ┌─────────────────────┐
│  ContratacaoService │ ──────────────► │   PropostaService   │
│                     │                 │                     │
│  • Contratar        │                 │  • Validar Status   │
│  • Gerenciar        │                 │  • Obter Dados      │
│  • Cancelar         │                 │  • Verificar Aprovação│
└─────────────────────┘                 └─────────────────────┘
```

## 📝 Exemplos de Uso

### Contratar uma Proposta

```bash
POST /api/contratacoes
Content-Type: application/json

{
  "propostaId": "123e4567-e89b-12d3-a456-426614174000"
}
```

### Listar Contratações

```bash
GET /api/contratacoes
```

### Cancelar Contratação

```bash
PUT /api/contratacoes/{id}/cancelar
```

## 🔄 Regras de Negócio

### Contratação
- ✅ Apenas propostas **aprovadas** podem ser contratadas
- ✅ Não é possível contratar a mesma proposta duas vezes
- ✅ Contratação é criada com status **Ativa**

### Gerenciamento de Status
- ✅ **Ativa** → **Suspensa** (suspender)
- ✅ **Ativa** → **Cancelada** (cancelar)
- ✅ **Suspensa** → **Ativa** (reativar)
- ❌ **Cancelada** → não pode ser alterada

## 🧪 Testes

### Testes Unitários
- Domain: Validação de Value Objects
- Domain: Regras de negócio em Entities
- Application: Use Cases

### Testes de Integração
- API: Endpoints REST
- Repository: Persistência de dados
- HTTP Client: Comunicação com PropostaService

```bash
dotnet test
```

## 📦 Dependências

- Microsoft.EntityFrameworkCore.SqlServer: 9.0.10
- Microsoft.EntityFrameworkCore.Tools: 9.0.10
- Microsoft.Extensions.Http: 9.0.10
- Microsoft.Extensions.Configuration.Abstractions: 9.0.10
- Swashbuckle.AspNetCore: 9.0.6
- Microsoft.Extensions.DependencyInjection.Abstractions: 9.0.10

## 🔄 Próximos Passos

- [ ] Implementar testes unitários e de integração
- [ ] Adicionar Docker e Docker Compose
- [ ] Implementar mensageria (RabbitMQ/Azure Service Bus)
- [ ] Adicionar logs estruturados (Serilog)
- [ ] Adicionar métricas e observabilidade
- [ ] Implementar CI/CD
- [ ] Adicionar Domain Events
- [ ] Implementar retry policies para HTTP calls
- [ ] Adicionar circuit breaker pattern

## 📄 Licença

Este projeto é parte de um desafio técnico.

## 👤 Autor

Desenvolvido seguindo as melhores práticas de Arquitetura Hexagonal, DDD e Clean Architecture.
