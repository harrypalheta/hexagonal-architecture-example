# Contract Service

Microserviço responsável pelo gerenciamento de contratos de seguro.

## Arquitetura Hexagonal

```
├── Domain/                  # Entidades, Enums, Ports (interfaces)
├── Application/             # Casos de uso (ContractServiceManager)
├── Infra.Data/              # Adapter: PostgreSQL (Repository)
├── Infra.RabbitMqConsumer/  # Adapter: RabbitMQ (Consumer)
├── contract-api/            # Adapter: REST API (Controller)
└── ContractService.Tests/   # Testes unitários
```

## Endpoints da API

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | /api/contracts | Listar todos os contratos |
| GET | /api/contracts/{id} | Obter contrato por ID |
| GET | /api/contracts/proposal/{proposalId} | Obter contrato por ID da proposta |
| PATCH | /api/contracts/{id}/cancel | Cancelar contrato |

## Executar Individualmente

### 1. Subir Infraestrutura (RabbitMQ + PostgreSQL)

```bash
# RabbitMQ (se ainda não estiver rodando)
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management

# PostgreSQL (porta 5433 para não conflitar com ProposalService)
docker run -d --name postgres-contract -p 5433:5432 \
  -e POSTGRES_USER=contract_user \
  -e POSTGRES_PASSWORD=contract_pass \
  -e POSTGRES_DB=contractdb \
  postgres:16
```

### 2. Aplicar Migrations

```bash
dotnet ef database update --project Infra.Data --startup-project contract-api
```

### 3. Executar a API

```bash
dotnet run --project contract-api
```

A API estará disponível em: http://localhost:5001/swagger

## Executar Testes

```bash
dotnet test
```

## Exemplos de Uso

### Listar Contratos

```bash
curl http://localhost:5001/api/contracts
```

### Buscar Contrato por Proposta

```bash
curl http://localhost:5001/api/contracts/proposal/1
```

### Cancelar Contrato

```bash
curl -X PATCH http://localhost:5001/api/contracts/1/cancel
```

## Fluxo de Mensageria

O serviço consome mensagens da fila `proposal-queue`. Quando uma proposta é aprovada (statusId = 2), o contrato é criado automaticamente:

```json
// Mensagem recebida
{"id":1,"statusId":2,"contractDate":"2023-10-27T14:30:00Z"}

// Contrato criado
{
  "id": 1,
  "proposalId": 1,
  "contractDate": "2023-10-27T14:30:00Z",
  "status": 1,
  "createdAt": "2023-10-27T14:30:05Z"
}
```

Status do Contrato: 1=Active, 2=Cancelled

## Configuração

Arquivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5433;Database=contractdb;Username=contract_user;Password=contract_pass"
  },
  "amqp": {
    "url": "amqp://localhost:5672",
    "user": "guest",
    "password": "guest"
  }
}
```

**Nota:** O ContractService usa a porta 5433 do PostgreSQL para não conflitar com o ProposalService (porta 5432).
