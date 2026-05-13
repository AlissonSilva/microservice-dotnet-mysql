# Microservices - .NET 8 + MySQL + Redis + RabbitMQ

Projeto de estudo de **arquitetura de microserviços** utilizando **.NET 8** (C#), **MySQL**, **Redis**, **RabbitMQ** e **Ocelot API Gateway**.

## Arquitetura

```
                    ┌──────────────┐
   Clientes ──────► │ API Gateway  │ (Ocelot - porta 5000)
                    │   (Ocelot)   │
                    └──────┬───────┘
                           │
          ┌────────────────┼────────────────┐
          │                │                │                │
    ┌─────▼─────┐   ┌─────▼─────┐   ┌─────▼─────┐   ┌─────▼──────┐
    │   Auth    │   │  Carrinho │   │   Pedido  │   │ Fornecedor │
    │  (5001)   │   │  (5002)   │   │  (5003)   │   │  (5004)    │
    └─────┬─────┘   └─────┬─────┘   └─────┬─────┘   └─────┬──────┘
          │               │               │                │
     ┌────▼────┐     ┌────▼────┐     ┌────▼────┐     ┌────▼────┐
     │  MySQL  │     │  Redis  │     │  MySQL  │     │  MySQL  │
     │ auth_db │     │  Cache  │     │order_db │     │supplier │
     └─────────┘     └─────────┘     └────┬────┘     └────┬────┘
                                          │               │
                                     ┌────▼───────────────▼────┐
                                     │       RabbitMQ          │
                                     │   (Publish/Subscribe)   │
                                     └─────────────────────────┘
```

## Estrutura do Projeto

```
├── src/
│   ├── ApiGateway/                          # API Gateway (Ocelot)
│   ├── BuildingBlocks/
│   │   ├── EventBus/                        # Abstrações do Event Bus
│   │   └── EventBus.RabbitMQ/               # Implementação com RabbitMQ
│   └── Services/
│       ├── Auth/                            # Microserviço de Autenticação
│       │   ├── Auth.API/
│       │   ├── Auth.Application/
│       │   ├── Auth.Domain/
│       │   └── Auth.Infrastructure/
│       ├── Cart/                            # Microserviço de Carrinho
│       │   └── Cart.API/
│       ├── Order/                           # Microserviço de Pedidos
│       │   ├── Order.API/
│       │   ├── Order.Application/
│       │   ├── Order.Domain/
│       │   └── Order.Infrastructure/
│       └── Supplier/                        # Microserviço de Fornecedores
│           ├── Supplier.API/
│           ├── Supplier.Application/
│           ├── Supplier.Domain/
│           └── Supplier.Infrastructure/
├── scripts/
│   └── init.sql                             # Script de inicialização do MySQL
├── docker-compose.yml                       # Orquestração de todos os containers
└── Microservices.sln                        # Solution file
```

## Tecnologias

| Componente | Tecnologia |
|-----------|-----------|
| API Gateway | **Ocelot** |
| Microserviços | **ASP.NET Core 8** |
| Autenticação | **ASP.NET Identity + JWT** |
| ORM | **Entity Framework Core 8** |
| Banco de Dados | **MySQL 8.0** (Pomelo) |
| Cache | **Redis 7** |
| Mensageria | **RabbitMQ 3** |
| Containerização | **Docker + Docker Compose** |
| Documentação | **Swagger / OpenAPI** |

## Pré-requisitos

- [Docker](https://docs.docker.com/get-docker/) e [Docker Compose](https://docs.docker.com/compose/install/)
- (Opcional) [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Como Executar

```bash
# Subir toda a infraestrutura + microserviços
docker compose up -d --build

# Verificar logs de um serviço específico
docker compose logs -f auth-api
docker compose logs -f order-api

# Parar tudo
docker compose down
```

## Portas dos Serviços

| Serviço | Porta | Swagger |
|---------|-------|---------|
| API Gateway | `5000` | - |
| Auth API | `5001` | http://localhost:5001/swagger |
| Cart API | `5002` | http://localhost:5002/swagger |
| Order API | `5003` | http://localhost:5003/swagger |
| Supplier API | `5004` | http://localhost:5004/swagger |
| MySQL | `3306` | - |
| Redis | `6379` | - |
| RabbitMQ | `5672` | - |
| RabbitMQ Management | `15672` | http://localhost:15672 (guest/guest) |

## Endpoints

### Autenticação (Auth)
| Método | Rota | Descrição |
|--------|------|-----------|
| POST | `/api/auth/register` | Registrar novo usuário |
| POST | `/api/auth/login` | Fazer login e obter JWT |

### Carrinho (Cart)
| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/cart/{customerId}` | Obter carrinho do cliente |
| POST | `/api/cart` | Atualizar carrinho |
| DELETE | `/api/cart/{customerId}` | Limpar carrinho |

### Pedidos (Order)
| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/orders` | Listar todos os pedidos |
| GET | `/api/orders/{id}` | Buscar pedido por ID |
| GET | `/api/orders/customer/{customerId}` | Pedidos por cliente |
| POST | `/api/orders` | Criar novo pedido |
| PATCH | `/api/orders/{id}/status/{status}` | Atualizar status |

### Fornecedores (Supplier)
| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/suppliers` | Listar fornecedores |
| GET | `/api/suppliers/{id}` | Buscar por ID |
| POST | `/api/suppliers` | Criar fornecedor |
| PUT | `/api/suppliers/{id}` | Atualizar fornecedor |
| DELETE | `/api/suppliers/{id}` | Remover fornecedor |

## Exemplos de Uso

### 1. Registrar usuário
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"fullName":"João Silva","email":"joao@email.com","password":"Senha123"}'
```

### 2. Fazer login
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"joao@email.com","password":"Senha123"}'
```

### 3. Criar pedido (via Gateway com JWT)
```bash
TOKEN="<token_do_login>"
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "customerId": "joao@email.com",
    "items": [{
      "productId": "550e8400-e29b-41d4-a716-446655440000",
      "productName": "Notebook",
      "unitPrice": 3499.90,
      "quantity": 1
    }]
  }'
```

## Padrões de Microserviços Aplicados

- **API Gateway Pattern** — Ocelot como ponto de entrada único
- **Database per Service** — cada microserviço com seu próprio banco
- **Event-Driven Architecture** — comunicação assíncrona via RabbitMQ
- **Publish/Subscribe** — EventBus para integração entre serviços
- **Clean Architecture** — separação em camadas (Domain, Application, Infrastructure, API)
- **Repository Pattern** — abstração do acesso a dados
- **Dependency Injection** — container de DI do ASP.NET Core
- **JWT Authentication** — token compartilhado entre microserviços
- **Health Check** — monitoramento individual dos serviços
- **Containerização** — cada serviço em seu próprio container Docker

## Fluxo de Eventos (RabbitMQ)

```
Order API ──► [OrderCreatedEvent] ──► RabbitMQ ──► Supplier API
                                                    (recebe e processa)
```

Quando um pedido é criado, o microserviço de Pedidos publica um `OrderCreatedEvent`.
O microserviço de Fornecedores está inscrito nesse evento e o processa automaticamente.

## Próximos Passos (sugestões de estudo)

- [ ] Implementar frontends Angular (Loja e Admin)
- [ ] Adicionar Circuit Breaker com Polly
- [ ] Implementar CQRS (Command Query Responsibility Segregation)
- [ ] Adicionar testes unitários e de integração
- [ ] Configurar CI/CD com GitHub Actions
- [ ] Implementar logging centralizado (Serilog + Seq/ELK)
- [ ] Service Discovery (Consul)
- [ ] Implementar Saga Pattern para transações distribuídas
- [ ] Adicionar rate limiting no API Gateway
- [ ] Monitoramento com Prometheus + Grafana

## Licença

Este projeto é apenas para fins de estudo.
