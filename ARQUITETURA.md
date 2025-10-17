# 🏗️ Arquitetura do Sistema - SegurosMicroservices

## 📊 Diagrama da Arquitetura

```
┌─────────────────────────────────────────────────────────────────┐
│                    SEGUROS MICROSERVICES                        │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────┐                    ┌─────────────────────┐
│   PropostaService   │                    │ ContratacaoService  │
│                     │                    │                     │
│ ┌─────────────────┐ │                    │ ┌─────────────────┐ │
│ │   API REST      │ │                    │ │   API REST      │ │
│ │ (Controllers)   │ │                    │ │ (Controllers)   │ │
│ └─────────────────┘ │                    │ └─────────────────┘ │
│          │           │                    │          │           │
│ ┌─────────────────┐ │                    │ ┌─────────────────┐ │
│ │  Application    │ │                    │ │  Application    │ │
│ │   (Use Cases)   │ │                    │ │   (Use Cases)   │ │
│ └─────────────────┘ │                    │ └─────────────────┘ │
│          │           │                    │          │           │
│ ┌─────────────────┐ │                    │ ┌─────────────────┐ │
│ │    Domain       │ │                    │ │    Domain       │ │
│ │ (Entities/VOs)  │ │                    │ │ (Entities/VOs)  │ │
│ └─────────────────┘ │                    │ └─────────────────┘ │
│          │           │                    │          │           │
│ ┌─────────────────┐ │                    │ ┌─────────────────┐ │
│ │   Repository    │ │                    │ │   Repository    │ │
│ │   (EF Core)     │ │                    │ │   (EF Core)     │ │
│ └─────────────────┘ │                    │ └─────────────────┘ │
│          │           │                    │          │           │
│ ┌─────────────────┐ │                    │ ┌─────────────────┐ │
│ │   Messaging     │ │                    │ │   Messaging     │ │
│ │ (Contracts)     │ │                    │ │ (Contracts)     │ │
│ └─────────────────┘ │                    │ └─────────────────┘ │
│          │           │                    │          │           │
│ ┌─────────────────┐ │                    │ ┌─────────────────┐ │
│ │   RabbitMQ      │ │                    │ │   RabbitMQ      │ │
│ │ (Publisher/     │ │                    │ │ (Publisher/     │ │
│ │  Consumer)      │ │                    │ │  Consumer)      │ │
│ └─────────────────┘ │                    │ └─────────────────┘ │
└─────────────────────┘                    └─────────────────────┘
          │                                           │
          │                                           │
          ▼                                           ▼
┌─────────────────────────────────────────────────────────────────┐
│                    SQL Server Database                          │
│  ┌─────────────────────────────────────────────────────────────┐ │
│  │              SegurosMicroservicesDb                        │ │
│  │                                                             │ │
│  │  ┌─────────────────────┐    ┌─────────────────────┐        │ │
│  │  │     Propostas       │    │    Contratacoes     │        │ │
│  │  │                     │    │                     │        │ │
│  │  │  • Id               │    │  • Id               │        │ │
│  │  │  • NumeroProposta   │    │  • PropostaId       │        │ │
│  │  │  • ClienteNome      │    │  • NumeroContrato   │        │ │
│  │  │  • ClienteCpf       │    │  • DataContratacao  │        │ │
│  │  │  • TipoSeguro       │    │  • Status           │        │ │
│  │  │  • ValorPremio      │    │  • ClienteNome      │        │ │
│  │  │  • Status           │    │  • ClienteCpf       │        │ │
│  │  │  • DataCriacao      │    │  • TipoSeguro       │        │ │
│  │  │  • DataAtualizacao  │    │  • ValorPremio      │        │ │
│  │  └─────────────────────┘    └─────────────────────┘        │ │
│  └─────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                    RabbitMQ Message Broker                      │
│                                                                 │
│  ┌─────────────────────────────────────────────────────────────┐ │
│  │                seguros.exchange                            │ │
│  │                                                             │ │
│  │  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────┐ │ │
│  │  │proposta.aprovada│  │proposta.rejeitada│  │contratacao. │ │ │
│  │  │                 │  │                 │  │realizada    │ │ │
│  │  └─────────────────┘  └─────────────────┘  └─────────────┘ │ │
│  │                                                             │ │
│  │  ┌─────────────────┐  ┌─────────────────┐                  │ │
│  │  │status.proposta. │  │proposta.verificar│                  │ │
│  │  │response         │  │.status          │                  │ │
│  │  └─────────────────┘  └─────────────────┘                  │ │
│  └─────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────┘
```

## 🔄 Fluxo de Funcionamento

### 1. Criação de Proposta
```
Cliente → PropostaService API → Application → Domain → Repository → Database
```

### 2. Aprovação de Proposta
```
Cliente → PropostaService API → Application → Domain → Repository → Database
                                      ↓
                              RabbitMQ Publisher
                                      ↓
                              PropostaAprovadaEvent
```

### 3. Contratação de Proposta (Via Mensageria)
```
Cliente → PropostaService API → RabbitMQ Publisher → ContratacaoService Consumer
                                      ↓                        ↓
                              ContratarPropostaCommand    Application → Domain → Repository → Database
                                      ↓                        ↓
                              ContratacaoResponse ← RabbitMQ Publisher ← ContratacaoRealizadaEvent
```

### 4. Comunicação Inter-Serviços
```
ContratacaoService → RabbitMQ → PropostaService
(Verificar Status)    (Command)   (Response)

PropostaService → RabbitMQ → ContratacaoService
(Contratar)         (Command)   (Response)
```

## 🏛️ Arquitetura Hexagonal

### PropostaService
- **Primary Adapters**: API REST (Controllers)
- **Core**: Domain (Entities, Value Objects) + Application (Use Cases)
- **Secondary Adapters**: Repository (EF Core), Database, RabbitMQ (Publisher/Consumer), Messaging (Contracts)

### ContratacaoService
- **Primary Adapters**: API REST (Controllers)
- **Core**: Domain (Entities, Value Objects) + Application (Use Cases)
- **Secondary Adapters**: Repository (EF Core), Database, RabbitMQ (Publisher/Consumer), Messaging (Contracts)

## 🔧 Organização dos Projetos RabbitMQ

### Separação de Responsabilidades
Para melhor organização e manutenibilidade, os componentes RabbitMQ foram separados em projetos dedicados:

#### PropostaService.Infra.RabbitMQ
- **RabbitMQMessagePublisher**: Publica eventos de proposta aprovada/rejeitada
- **RabbitMQCommandConsumer**: Consome comandos de verificação de status

#### ContratacaoService.Infra.RabbitMQ
- **RabbitMQMessageConsumer**: Consome eventos de proposta aprovada/rejeitada
- **RabbitMQPropostaStatusService**: Envia comandos de verificação de status

#### PropostaService.Infra.Messaging & ContratacaoService.Infra.Messaging
- **Contracts**: DTOs para mensagens (PropostaAprovadaEvent, StatusPropostaResponse, etc.)
- **Constants**: Nomes de filas e exchanges (QueueNames)

### Benefícios da Separação
- **Responsabilidade única**: Cada projeto tem uma responsabilidade específica
- **Manutenibilidade**: Facilita manutenção e evolução dos componentes
- **Testabilidade**: Permite testes isolados dos componentes RabbitMQ
- **Reutilização**: Contratos podem ser reutilizados entre diferentes implementações

## 📨 Tipos de Mensagens RabbitMQ

### Eventos (Event-Driven)
- **PropostaAprovadaEvent**: Publicado quando uma proposta é aprovada
- **PropostaRejeitadaEvent**: Publicado quando uma proposta é rejeitada
- **ContratacaoRealizadaEvent**: Publicado quando uma contratação é realizada

### Comandos (Request-Response)
- **VerificarStatusPropostaCommand**: Comando para verificar status de uma proposta
- **StatusPropostaResponse**: Resposta com o status da proposta
- **ContratarPropostaCommand**: Comando para contratar uma proposta
- **ContratacaoResponse**: Resposta com o resultado da contratação

### Filas e Exchanges
- **Exchange**: `seguros.exchange` (Topic Exchange)
- **Filas**: 
  - `proposta.aprovada`
  - `proposta.rejeitada`
  - `contratacao.realizada`
  - `proposta.verificar.status`
  - `proposta.status.response`
  - `proposta.contratar.command`
  - `contratacao.response`

## 🎯 Princípios Aplicados

- **SOLID**: Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation, Dependency Inversion
- **DDD**: Entities, Value Objects, Repository Pattern, Domain Services
- **Clean Architecture**: Independência de frameworks, testabilidade, separação de responsabilidades
- **Hexagonal Architecture**: Ports & Adapters, isolamento do core
- **Event-Driven Architecture**: Comunicação assíncrona via eventos e mensagens

## 📁 Estrutura do Projeto

### Organização por Microserviço
```
SegurosMicroservices/
├── PropostaService/
│   ├── src/
│   │   ├── core/
│   │   │   ├── PropostaService.Domain/
│   │   │   └── PropostaService.Application/
│   │   └── adapters/
│   │       ├── primary/
│   │       │   └── PropostaService.API/
│   │       └── secondary/
│   │           ├── PropostaService.Infra.Data/
│   │           ├── PropostaService.Infra.IOC/
│   │           ├── PropostaService.Infra.Messaging/
│   │           └── PropostaService.Infra.RabbitMQ/
│   └── tests/
│       ├── PropostaService.Domain.Tests/
│       └── PropostaService.Application.Tests/
├── ContratacaoService/
│   ├── src/
│   │   ├── core/
│   │   │   ├── ContratacaoService.Domain/
│   │   │   └── ContratacaoService.Application/
│   │   └── adapters/
│   │       ├── primary/
│   │       │   └── ContratacaoService.API/
│   │       └── secondary/
│   │           ├── ContratacaoService.Infra.Data/
│   │           ├── ContratacaoService.Infra.IOC/
│   │           ├── ContratacaoService.Infra.Messaging/
│   │           └── ContratacaoService.Infra.RabbitMQ/
│   └── tests/
│       ├── ContratacaoService.Domain.Tests/
│       └── ContratacaoService.Application.Tests/
└── docker-compose.yml
```

### Camadas da Arquitetura Hexagonal
- **Domain**: Entidades, Value Objects, Interfaces (Ports)
- **Application**: Use Cases, Services, DTOs
- **Infrastructure**: Implementações concretas (Adapters)
  - **Data**: Repositórios, Contextos EF Core
  - **Messaging**: Publishers, Consumers, Contratos
  - **IOC**: Configuração de injeção de dependência
- **API**: Controllers, Middlewares, Configurações
