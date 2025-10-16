# 🧪 Guia Completo de Testes - SegurosMicroservices

## 📋 Visão Geral

Este documento fornece um guia passo-a-passo para testar o sistema SegurosMicroservices do zero, incluindo todos os cenários de teste, payloads de exemplo e validações esperadas.

## 🚀 Pré-requisitos

### Software Necessário
- **Docker Desktop** (versão 4.0+)
- **Docker Compose** (versão 2.0+)
- **PowerShell** (Windows) ou **Terminal** (Linux/Mac)
- **Navegador web** (para acessar Swagger)

### Verificar Instalações
```bash
# Verificar Docker
docker --version
docker-compose --version

# Verificar se o Docker está rodando
docker ps
```

## 🔧 Configuração Inicial

### 1. Limpar Ambiente (Opcional)
```bash
# Parar e remover containers existentes
docker-compose down -v

# Limpar cache do Docker (cuidado: remove todas as imagens)
docker system prune -a -f
```

### 2. Executar Testes Unitários
```bash
# Executar todos os testes unitários
dotnet test

# Resultado esperado: 98 testes passando
```

### 3. Subir a Infraestrutura
```bash
# Subir todos os serviços
docker-compose up -d

# Aguardar inicialização (30-60 segundos)
Start-Sleep -Seconds 30
```

### 4. Verificar Status dos Serviços
```bash
# Verificar se todos os containers estão rodando
docker-compose ps

# Resultado esperado: todos os serviços com status "Up" e "healthy"
```

## 📊 Verificação da Infraestrutura

### 1. Verificar Logs dos Serviços
```bash
# Verificar logs do SQL Server
docker-compose logs sqlserver --tail=10

# Verificar logs do RabbitMQ
docker-compose logs rabbitmq --tail=10

# Verificar logs das aplicações
docker-compose logs proposta-service --tail=10
docker-compose logs contratacao-service --tail=10
```

### 2. Verificar Migrações do Banco
```bash
# Verificar logs das migrações
docker-compose logs migrations --tail=20

# Deve mostrar: "Migrations aplicadas com sucesso!"
```

### 3. Verificar APIs
```bash
# Testar health check do PropostaService
Invoke-RestMethod -Uri "http://localhost:5001/health" -Method GET

# Testar health check do ContratacaoService
Invoke-RestMethod -Uri "http://localhost:5002/health" -Method GET
```

## 🧪 Testes Funcionais

### Cenário 1: Criação de Proposta

#### 1.1 Criar Proposta
```bash
# Payload para criação de proposta
$propostaPayload = @{
    nomeCliente = "João Silva"
    cpfCliente = "57992343085"
    tipoSeguro = "Auto"
    valorPremio = 1500.00
} | ConvertTo-Json

# Enviar requisição
$response = Invoke-RestMethod -Uri "http://localhost:5001/api/propostas" -Method POST -ContentType "application/json" -Body $propostaPayload

# Exibir resultado
$response | ConvertTo-Json -Depth 3
```

#### 1.2 Validações Esperadas
- ✅ Status Code: 200 OK
- ✅ Proposta criada com ID único
- ✅ Número da proposta gerado (formato: PROP-YYYYMMDD-XXXXX)
- ✅ Status inicial: 0 (Em Análise)
- ✅ CPF formatado: 579.923.430-85
- ✅ Data de criação preenchida

#### 1.3 Exemplo de Resposta
```json
{
  "id": "6a83c029-334a-4cd1-b51c-92c1df21129d",
  "numeroProposta": "PROP-20251016-B88CDD0F",
  "nomeCliente": "João Silva",
  "cpfCliente": "579.923.430-85",
  "tipoSeguro": "Auto",
  "valorPremio": 1500.00,
  "status": 0,
  "dataCriacao": "2025-10-16T17:20:36.7728429Z",
  "dataAtualizacao": null
}
```

### Cenário 2: Aprovação de Proposta

#### 2.1 Aprovar Proposta
```bash
# Usar o ID da proposta criada anteriormente
$propostaId = "6a83c029-334a-4cd1-b51c-92c1df21129d"

# Aprovar proposta
$response = Invoke-RestMethod -Uri "http://localhost:5001/api/propostas/$propostaId/aprovar" -Method PUT

# Exibir resultado
$response | ConvertTo-Json -Depth 3
```

#### 2.2 Validações Esperadas
- ✅ Status Code: 200 OK
- ✅ Status alterado para: 1 (Aprovada)
- ✅ Data de atualização preenchida
- ✅ Evento RabbitMQ publicado (verificar logs)

#### 2.3 Verificar Evento RabbitMQ
```bash
# Verificar logs do PropostaService
docker-compose logs proposta-service --tail=5

# Deve mostrar: "Evento PropostaAprovada publicado para proposta {ID}"

# Verificar logs do ContratacaoService
docker-compose logs contratacao-service --tail=5

# Deve mostrar: "Proposta aprovada recebida: {ID} - {Numero} - {Nome}"
```

### Cenário 3: Contratação de Proposta

#### 3.1 Contratar Proposta
```bash
# Payload para contratação
$contratacaoPayload = @{
    propostaId = "6a83c029-334a-4cd1-b51c-92c1df21129d"
} | ConvertTo-Json

# Enviar requisição
$response = Invoke-RestMethod -Uri "http://localhost:5002/api/contratacoes" -Method POST -ContentType "application/json" -Body $contratacaoPayload

# Exibir resultado
$response | ConvertTo-Json -Depth 3
```

#### 3.2 Validações Esperadas
- ✅ Status Code: 200 OK
- ✅ Contrato criado com ID único
- ✅ Número do contrato gerado (formato: CONT-YYYYMMDD-XXXXX)
- ✅ Status inicial: 0 (Ativo)
- ✅ Dados do cliente copiados da proposta
- ✅ Evento RabbitMQ publicado

#### 3.3 Exemplo de Resposta
```json
{
  "id": "9371f2bc-9d18-462d-a952-7cc7f9eb84e1",
  "propostaId": "6a83c029-334a-4cd1-b51c-92c1df21129d",
  "numeroContrato": "CONT-20251016-AF7E2DFE",
  "dataContratacao": "2025-10-16T17:21:33.3273165Z",
  "status": 0,
  "nomeCliente": "João Silva",
  "cpfCliente": "579.923.430-85",
  "tipoSeguro": "Auto",
  "valorPremio": 1500.00
}
```

## 🔍 Testes de Consulta

### 4.1 Listar Propostas
```bash
# Listar todas as propostas
$propostas = Invoke-RestMethod -Uri "http://localhost:5001/api/propostas" -Method GET

# Exibir resultado
$propostas | ConvertTo-Json -Depth 3
```

### 4.2 Listar Contratações
```bash
# Listar todas as contratações
$contratacoes = Invoke-RestMethod -Uri "http://localhost:5002/api/contratacoes" -Method GET

# Exibir resultado
$contratacoes | ConvertTo-Json -Depth 3
```

### 4.3 Obter Proposta por ID
```bash
# Obter proposta específica
$proposta = Invoke-RestMethod -Uri "http://localhost:5001/api/propostas/6a83c029-334a-4cd1-b51c-92c1df21129d" -Method GET

# Exibir resultado
$proposta | ConvertTo-Json -Depth 3
```

## 🚨 Testes de Cenários de Erro

### 5.1 Tentar Contratar Proposta Não Aprovada
```bash
# Criar nova proposta
$novaProposta = @{
    nomeCliente = "Maria Santos"
    cpfCliente = "12345678901"
    tipoSeguro = "Vida"
    valorPremio = 2000.00
} | ConvertTo-Json

$proposta = Invoke-RestMethod -Uri "http://localhost:5001/api/propostas" -Method POST -ContentType "application/json" -Body $novaProposta

# Tentar contratar sem aprovar (deve falhar)
try {
    $contratacao = @{
        propostaId = $proposta.id
    } | ConvertTo-Json
    
    Invoke-RestMethod -Uri "http://localhost:5002/api/contratacoes" -Method POST -ContentType "application/json" -Body $contratacao
} catch {
    Write-Host "Erro esperado: $($_.Exception.Message)"
}
```

### 5.2 Tentar Aprovar Proposta Inexistente
```bash
# Tentar aprovar proposta com ID inválido
try {
    Invoke-RestMethod -Uri "http://localhost:5001/api/propostas/00000000-0000-0000-0000-000000000000/aprovar" -Method PUT
} catch {
    Write-Host "Erro esperado: $($_.Exception.Message)"
}
```

## 📊 Validações de Persistência

### 6.1 Verificar Banco de Dados
```bash
# Conectar ao SQL Server via Docker
docker exec -it seguros-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -d "SegurosMicroservicesDb"

# Verificar tabela de propostas
SELECT * FROM Propostas;

# Verificar tabela de contratações
SELECT * FROM Contratacoes;

# Sair do SQL Server
exit
```

### 6.2 Verificar RabbitMQ Management
```bash
# Acessar RabbitMQ Management no navegador
# URL: http://localhost:15672
# Usuário: guest
# Senha: guest

# Verificar:
# - Exchange: seguros.exchange
# - Filas criadas e mensagens processadas
# - Bindings configurados
```

## 🔄 Teste de Comunicação Inter-Serviços

### 7.1 Verificar Logs de Comunicação
```bash
# Verificar logs do PropostaService para eventos publicados
docker-compose logs proposta-service | grep "Evento.*publicado"

# Verificar logs do ContratacaoService para eventos recebidos
docker-compose logs contratacao-service | grep "Mensagem recebida"

# Verificar logs de comandos request-response
docker-compose logs proposta-service | grep "Resposta enviada"
```

## 📝 Payloads de Exemplo

### Propostas de Diferentes Tipos
```json
// Proposta de Auto
{
  "nomeCliente": "João Silva",
  "cpfCliente": "57992343085",
  "tipoSeguro": "Auto",
  "valorPremio": 1500.00
}

// Proposta de Vida
{
  "nomeCliente": "Maria Santos",
  "cpfCliente": "12345678901",
  "tipoSeguro": "Vida",
  "valorPremio": 2000.00
}

// Proposta de Residencial
{
  "nomeCliente": "Pedro Costa",
  "cpfCliente": "98765432100",
  "tipoSeguro": "Residencial",
  "valorPremio": 800.00
}
```

### Contratações
```json
// Contratação básica
{
  "propostaId": "6a83c029-334a-4cd1-b51c-92c1df21129d"
}
```

## 🎯 Checklist de Validação

### ✅ Infraestrutura
- [ ] Docker containers rodando
- [ ] SQL Server acessível
- [ ] RabbitMQ funcionando
- [ ] Migrações aplicadas
- [ ] Health checks passando

### ✅ Funcionalidades
- [ ] Criação de proposta
- [ ] Aprovação de proposta
- [ ] Contratação de proposta
- [ ] Listagem de dados
- [ ] Consulta por ID

### ✅ Comunicação
- [ ] Eventos RabbitMQ publicados
- [ ] Eventos RabbitMQ recebidos
- [ ] Request-response funcionando
- [ ] Logs de comunicação

### ✅ Persistência
- [ ] Dados salvos no banco
- [ ] Relacionamentos corretos
- [ ] Timestamps preenchidos
- [ ] Status atualizados

## 🚀 Script de Teste Automatizado

### PowerShell Script Completo
```powershell
# Script de teste automatizado
Write-Host "🧪 Iniciando testes do SegurosMicroservices..." -ForegroundColor Green

# 1. Verificar infraestrutura
Write-Host "1. Verificando infraestrutura..." -ForegroundColor Yellow
docker-compose ps

# 2. Criar proposta
Write-Host "2. Criando proposta..." -ForegroundColor Yellow
$proposta = @{
    nomeCliente = "João Silva"
    cpfCliente = "57992343085"
    tipoSeguro = "Auto"
    valorPremio = 1500.00
} | ConvertTo-Json

$propostaResponse = Invoke-RestMethod -Uri "http://localhost:5001/api/propostas" -Method POST -ContentType "application/json" -Body $proposta
Write-Host "✅ Proposta criada: $($propostaResponse.id)" -ForegroundColor Green

# 3. Aprovar proposta
Write-Host "3. Aprovando proposta..." -ForegroundColor Yellow
$aprovarResponse = Invoke-RestMethod -Uri "http://localhost:5001/api/propostas/$($propostaResponse.id)/aprovar" -Method PUT
Write-Host "✅ Proposta aprovada: Status $($aprovarResponse.status)" -ForegroundColor Green

# 4. Contratar proposta
Write-Host "4. Contratando proposta..." -ForegroundColor Yellow
$contratacao = @{
    propostaId = $propostaResponse.id
} | ConvertTo-Json

$contratacaoResponse = Invoke-RestMethod -Uri "http://localhost:5002/api/contratacoes" -Method POST -ContentType "application/json" -Body $contratacao
Write-Host "✅ Contrato criado: $($contratacaoResponse.id)" -ForegroundColor Green

# 5. Verificar dados
Write-Host "5. Verificando dados..." -ForegroundColor Yellow
$propostas = Invoke-RestMethod -Uri "http://localhost:5001/api/propostas" -Method GET
$contratacoes = Invoke-RestMethod -Uri "http://localhost:5002/api/contratacoes" -Method GET

Write-Host "📊 Propostas: $($propostas.Count)" -ForegroundColor Cyan
Write-Host "📊 Contratos: $($contratacoes.Count)" -ForegroundColor Cyan

Write-Host "🎉 Todos os testes concluídos com sucesso!" -ForegroundColor Green
```

## 📚 Recursos Adicionais

### URLs Importantes
- **PropostaService Swagger**: http://localhost:5001/swagger
- **ContratacaoService Swagger**: http://localhost:5002/swagger
- **RabbitMQ Management**: http://localhost:15672 (guest/guest)

### Comandos Úteis
```bash
# Parar todos os serviços
docker-compose down

# Ver logs em tempo real
docker-compose logs -f

# Reiniciar um serviço específico
docker-compose restart proposta-service

# Limpar volumes (cuidado: remove dados)
docker-compose down -v
```

---

## 🎯 Conclusão

Este guia fornece todos os passos necessários para testar o sistema SegurosMicroservices do zero. Siga os cenários na ordem apresentada para validar todas as funcionalidades implementadas.

**Resultado esperado**: Sistema funcionando completamente com comunicação assíncrona via RabbitMQ, persistência no banco de dados e APIs REST operacionais.
