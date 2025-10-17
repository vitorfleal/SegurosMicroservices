# 🧪 Guia Completo de Testes - SegurosMicroservices

## 📋 Visão Geral

Este documento fornece um guia passo-a-passo para testar o sistema SegurosMicroservices do zero, incluindo todos os cenários de teste, payloads de exemplo e validações esperadas.

## 🚀 Pré-requisitos

### Software Necessário
- **Docker Desktop** (versão 4.0+)
- **Docker Compose** (versão 2.0+)
- **Postman** (para testes via interface gráfica)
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
curl --location 'http://localhost:5001/api/health'

# Testar health check do ContratacaoService
curl --location 'http://localhost:5002/api/health'
```

## 📱 Como Usar os Comandos curl no Postman

### Importando Requisições curl para o Postman

1. **Copie o comando curl** de qualquer seção abaixo
2. **Abra o Postman**
3. **Clique em "Import"** (canto superior esquerdo)
4. **Selecione "Raw text"**
5. **Cole o comando curl** na caixa de texto
6. **Clique em "Continue"** e depois em "Import"

### Exemplo de Importação
```bash
# Comando curl que será importado
curl --location 'http://localhost:5001/api/propostas' \
--header 'Content-Type: application/json' \
--data '{
    "nomeCliente": "João Silva",
    "cpfCliente": "57992343085",
    "tipoSeguro": "Auto",
    "valorPremio": 1500.00
}'
```

### Dicas para Postman
- **Substitua o ID da proposta** nos comandos pelos IDs reais retornados
- **Use a aba "Tests"** para adicionar validações automáticas
- **Salve as requisições** em uma collection para reutilização
- **Configure variáveis** para URLs e IDs dinâmicos
- **Use a aba "Pre-request Script"** para automatizar a substituição de IDs

### ⚠️ Importante: IDs Dinâmicos
Os comandos curl abaixo contêm IDs de exemplo. **Sempre substitua pelos IDs reais** retornados pelas operações anteriores:

- **Criar Proposta** → Copie o `id` da resposta
- **Aprovar Proposta** → Use o `id` da proposta criada
- **Contratar Proposta** → Use o `id` da proposta aprovada
- **Consultas** → Use os `id`s das entidades existentes

## 🧪 Testes Funcionais

### Cenário 1: Criação de Proposta

#### 1.1 Criar Proposta

**Comando curl (Postman):**
```bash
curl --location 'http://localhost:5001/api/propostas' \
--header 'Content-Type: application/json' \
--data '{
    "nomeCliente": "João Silva",
    "cpfCliente": "57992343085",
    "tipoSeguro": "Auto",
    "valorPremio": 1500.00
}'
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

**Comando curl (Postman):**
```bash
curl --location --request PUT 'http://localhost:5001/api/propostas/6a83c029-334a-4cd1-b51c-92c1df21129d/aprovar'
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

### Cenário 3: Contratação de Proposta (Via Mensageria)

#### 3.1 Contratar Proposta

**Comando curl (Postman):**
```bash
curl --location 'http://localhost:5001/api/propostas/6a83c029-334a-4cd1-b51c-92c1df21129d/contratar' \
--request POST
```


#### 3.2 Validações Esperadas
- ✅ Status Code: 200 OK
- ✅ Contrato criado com ID único
- ✅ Número do contrato gerado (formato: CONT-YYYYMMDD-XXXXX)
- ✅ Status inicial: 0 (Ativo)
- ✅ Dados do cliente copiados da proposta
- ✅ Comunicação via RabbitMQ (Request-Response)
- ✅ CorrelationId para rastreamento

#### 3.3 Exemplo de Resposta
```json
{
  "contratacaoId": "9371f2bc-9d18-462d-a952-7cc7f9eb84e1",
  "propostaId": "6a83c029-334a-4cd1-b51c-92c1df21129d",
  "numeroContrato": "CONT-20251016-AF7E2DFE",
  "dataContratacao": "2025-10-16T17:21:33.3273165Z",
  "sucesso": true,
  "erro": null,
  "correlationId": "15ace54a-9747-4b5f-a627-b162be7c0619"
}
```

#### 3.4 Verificar Comunicação RabbitMQ
```bash
# Verificar logs do PropostaService
docker-compose logs proposta-service --tail=5

# Deve mostrar: "Comando de contratação enviado para proposta {ID}"

# Verificar logs do ContratacaoService
docker-compose logs contratacao-service --tail=5

# Deve mostrar: "Resposta de contratação enviada para proposta {ID}"
```

## 🔍 Testes de Consulta

### 4.1 Listar Propostas

**Comando curl (Postman):**
```bash
curl --location 'http://localhost:5001/api/propostas'
```


### 4.2 Listar Contratações

**Comando curl (Postman):**
```bash
curl --location 'http://localhost:5002/api/contratacoes'
```


### 4.3 Obter Proposta por ID

**Comando curl (Postman):**
```bash
curl --location 'http://localhost:5001/api/propostas/6a83c029-334a-4cd1-b51c-92c1df21129d'
```


## 🚨 Testes de Cenários de Erro

### 5.1 Tentar Contratar Proposta Não Aprovada

**Comando curl (Postman):**
```bash
# Primeiro, criar uma nova proposta
curl --location 'http://localhost:5001/api/propostas' \
--header 'Content-Type: application/json' \
--data '{
    "nomeCliente": "Maria Santos",
    "cpfCliente": "12345678901",
    "tipoSeguro": "Vida",
    "valorPremio": 2000.00
}'

# Depois, tentar contratar sem aprovar (deve retornar erro 400)
curl --location 'http://localhost:5001/api/propostas/ID_DA_PROPOSTA_CRIADA_ACIMA/contratar' \
--request POST
```


### 5.2 Tentar Aprovar Proposta Inexistente

**Comando curl (Postman):**
```bash
# Tentar aprovar proposta com ID inválido (deve retornar erro 404)
curl --location --request PUT 'http://localhost:5001/api/propostas/00000000-0000-0000-0000-000000000000/aprovar'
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
# Usuário: admin
# Senha: admin123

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

### Contratações (Via Mensageria)
```json
// Contratação via endpoint do PropostaService
// POST /api/propostas/{id}/contratar
// Não requer body - o ID da proposta é passado na URL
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

## 🚀 Teste Automatizado com Postman

### Collection do Postman
Para facilitar os testes, você pode criar uma collection no Postman com as seguintes requisições:

1. **Criar Proposta** - POST `/api/propostas`
2. **Aprovar Proposta** - PUT `/api/propostas/{id}/aprovar`
3. **Contratar Proposta** - POST `/api/propostas/{id}/contratar`
4. **Listar Propostas** - GET `/api/propostas`
5. **Listar Contratações** - GET `/api/contratacoes`

### Configuração de Variáveis
Configure as seguintes variáveis na collection:
- `base_url_proposta`: `http://localhost:5001`
- `base_url_contratacao`: `http://localhost:5002`
- `proposta_id`: (será preenchido automaticamente)

### Scripts de Teste
Use a aba "Tests" para adicionar validações automáticas:
```javascript
// Salvar ID da proposta criada
if (pm.response.code === 200) {
    const response = pm.response.json();
    pm.collectionVariables.set("proposta_id", response.id);
}
```

## 📚 Recursos Adicionais

### URLs Importantes
- **PropostaService Swagger**: http://localhost:5001/api/swagger
- **ContratacaoService Swagger**: http://localhost:5002/api/swagger
- **RabbitMQ Management**: http://localhost:15672 (admin/admin123)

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
