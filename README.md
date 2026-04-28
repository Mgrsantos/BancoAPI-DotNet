# BancoAPI 🏦

API REST bancária desenvolvida com .NET 10, C#, Entity Framework Core e SQLite.

## Tecnologias
- ASP.NET Core (Minimal API)
- Entity Framework Core
- SQLite
- Swagger / OpenAPI

## Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| POST | /contas | Criar conta |
| GET | /contas/{id} | Consultar conta |
| POST | /contas/{id}/deposito | Depositar |
| POST | /contas/{id}/saque | Sacar |
| POST | /transferencias | Transferir entre contas |

## Como rodar

```bash
dotnet run
```

Acesse a documentação em: `http://localhost:5238/swagger`
