# Proposal Service

## Endpoints da API

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | /api/proposals | Listar todas as propostas |
| GET | /api/proposals/{id} | Obter proposta por ID |
| POST | /api/proposals | Criar nova proposta |
| PATCH | /api/proposals/{id}/status | Alterar status da proposta |

Para Executar

# 1. Subir infraestrutura (RabbitMQ + PostgreSQL)

```bash
docker compose up -d
```

# 2. Executar a API

```bash
dotnet run --project proposal-api
```

## Fluxo de Mensageria

Quando uma proposta é aprovada (status = 2), o sistema automaticamente publica na fila proposal-queue:

```json
{"id":1,"statusId":2,"contractDate":"2023-10-27T14:30:00Z"}
```

O ContractingService (outro repositório) irá consumir esta fila para processar a contratação.

