# Insurance Proposals & Contracts System

Sistema de gerenciamento de propostas de seguro e contratação utilizando arquitetura hexagonal e microserviços.

## Arquitetura

```
                    ┌─────────────────┐
                    │    RabbitMQ     │
                    │  proposal-queue │
                    └────────┬────────┘
                             │
       ┌─────────────────────┼─────────────────────┐
       │                     │                     │
       ▼                     │                     ▼
┌──────────────┐             │            ┌──────────────┐
│ProposalService│ ──────────►│            │ContractService│
│   (Producer) │             │            │  (Consumer)  │
│   Port: 5000 │             │            │  Port: 5001  │
└──────┬───────┘                          └──────┬───────┘
       │                                         │
       ▼                                         ▼
┌──────────────┐                          ┌──────────────┐
│  PostgreSQL  │                          │  PostgreSQL  │
│  proposaldb  │                          │  contractdb  │
│  Port: 5432  │                          │  Port: 5433  │
└──────────────┘                          └──────────────┘
```

## Microserviços

### ProposalService (porta 5000)
Responsável por:
- Criar proposta de seguro
- Listar propostas
- Alterar status da proposta (UnderAnalysis, Approved, Rejected)
- Publicar na fila `proposal-queue` quando uma proposta é aprovada

### ContractService (porta 5001)
Responsável por:
- Consumir mensagens da fila `proposal-queue`
- Criar contrato automaticamente quando uma proposta é aprovada
- Listar contratos
- Cancelar contratos

## Executar com Docker Compose

```bash
# Subir todo o sistema (infraestrutura + serviços)
docker-compose up --build

# Ou em background
docker-compose up --build -d
```

## Endpoints

### ProposalService (http://localhost:5000)

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | /api/proposals | Listar todas as propostas |
| GET | /api/proposals/{id} | Obter proposta por ID |
| POST | /api/proposals | Criar nova proposta |
| PATCH | /api/proposals/{id}/status | Alterar status da proposta |

**Criar Proposta:**
```json
POST /api/proposals
{
  "customerName": "João Silva",
  "customerCpf": "12345678901",
  "coverageValue": 100000.00
}
```

**Alterar Status:**
```json
PATCH /api/proposals/1/status
{
  "status": 2
}
```
Status: 1=UnderAnalysis, 2=Approved, 3=Rejected

### ContractService (http://localhost:5001)

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | /api/contracts | Listar todos os contratos |
| GET | /api/contracts/{id} | Obter contrato por ID |
| GET | /api/contracts/proposal/{proposalId} | Obter contrato por ID da proposta |
| PATCH | /api/contracts/{id}/cancel | Cancelar contrato |

## Fluxo de Mensageria

Quando uma proposta é aprovada (status = 2), o ProposalService publica na fila `proposal-queue`:

```json
{
  "id": 1,
  "statusId": 2,
  "contractDate": "2023-10-27T14:30:00Z"
}
```

O ContractService consome esta mensagem e cria automaticamente um contrato.

## Acessos

- **ProposalService API:** http://localhost:5000/swagger
- **ContractService API:** http://localhost:5001/swagger
- **RabbitMQ Management:** http://localhost:15672 (guest/guest)

# ProposalService
dotnet test ProposalService/ProposalService.sln

# ContractService
dotnet test ContractService/ContractService.sln

# Ambos
dotnet test ProposalService/ProposalService.sln && dotnet test ContractService/ContractService.sln


## Tecnologias

- .NET 8
- PostgreSQL 16
- RabbitMQ 3 (MassTransit)
- Entity Framework Core
- Docker & Docker Compose
- Arquitetura Hexagonal (Ports & Adapters)
