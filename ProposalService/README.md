# Proposal Service

Microserviço responsável pelo gerenciamento de propostas de seguro.

## Arquitetura Hexagonal

```
├── Domain/                 # Entidades, Enums, Ports (interfaces)
├── Application/            # Casos de uso (ProposalServiceManager)
├── Infra.Data/             # Adapter: PostgreSQL (Repository)
├── Infra.RabbitMqProducer/ # Adapter: RabbitMQ (Producer)
├── proposal-api/           # Adapter: REST API (Controller)
└── ProposalService.Tests/  # Testes unitários
```

## Endpoints da API

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | /api/proposals | Listar todas as propostas |
| GET | /api/proposals/{id} | Obter proposta por ID |
| POST | /api/proposals | Criar nova proposta |
| PATCH | /api/proposals/{id}/status | Alterar status da proposta |

## Executar Individualmente

### 1. Subir Infraestrutura (RabbitMQ + PostgreSQL)

```bash
# RabbitMQ
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management

# PostgreSQL
docker run -d --name postgres-proposal -p 5432:5432 \
  -e POSTGRES_USER=proposal_user \
  -e POSTGRES_PASSWORD=proposal_pass \
  -e POSTGRES_DB=proposaldb \
  postgres:16
```

### 2. Aplicar Migrations

```bash
dotnet ef database update --project Infra.Data --startup-project proposal-api
```

### 3. Executar a API

```bash
dotnet run --project proposal-api
```

A API estará disponível em: http://localhost:5000/swagger

## Executar Testes

```bash
dotnet test
```

## Exemplos de Uso

### Criar Proposta

```bash
curl -X POST http://localhost:5000/api/proposals \
  -H "Content-Type: application/json" \
  -d '{
    "customerName": "João Silva",
    "customerCpf": "12345678901",
    "coverageValue": 100000.00
  }'
```

### Aprovar Proposta

```bash
curl -X PATCH http://localhost:5000/api/proposals/1/status \
  -H "Content-Type: application/json" \
  -d '{"status": 2}'
```

Status: 1=UnderAnalysis, 2=Approved, 3=Rejected

## Fluxo de Mensageria

Quando uma proposta é aprovada (status = 2), o sistema publica na fila `proposal-queue`:

```json
{"id":1,"statusId":2,"contractDate":"2023-10-27T14:30:00Z"}
```

O ContractService consome esta fila para criar o contrato automaticamente.

## Configuração

Arquivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=proposaldb;Username=proposal_user;Password=proposal_pass"
  },
  "amqp": {
    "url": "amqp://localhost:5672",
    "user": "guest",
    "password": "guest"
  }
}
```
