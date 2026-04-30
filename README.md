# Microservice - .NET Core + MySQL

Projeto de estudo de **arquitetura de microserviços** utilizando **.NET 8** (C#) e **MySQL**.

## Arquitetura

O projeto segue os princípios de **Clean Architecture**, dividido em 4 camadas:

```
├── Microservice.API              # Camada de apresentação (Controllers, Swagger)
├── Microservice.Application      # Camada de aplicação (Services, DTOs, Interfaces)
├── Microservice.Domain           # Camada de domínio (Entidades, Interfaces de repositório)
├── Microservice.Infrastructure   # Camada de infraestrutura (EF Core, MySQL, Repositórios)
├── docker-compose.yml            # Orquestração dos containers
└── Microservice.sln              # Solution file
```

### Fluxo de dependências

```
API → Application → Domain
API → Infrastructure → Application → Domain
```

> A camada **Domain** não depende de nenhuma outra — é o núcleo do sistema.

## Tecnologias

- **.NET 8** (ASP.NET Core Web API)
- **Entity Framework Core 8** (ORM)
- **Pomelo.EntityFrameworkCore.MySql** (Provider MySQL)
- **MySQL 8.0** (Banco de dados)
- **Docker & Docker Compose** (Containerização)
- **Swagger / OpenAPI** (Documentação da API)

## Pré-requisitos

- [Docker](https://docs.docker.com/get-docker/) e [Docker Compose](https://docs.docker.com/compose/install/)
- (Opcional) [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) para desenvolvimento local

## Como Executar

### Com Docker Compose (recomendado)

```bash
# Subir todos os containers (API + MySQL)
docker compose up -d --build

# Verificar os logs
docker compose logs -f api

# Parar os containers
docker compose down
```

A API estará disponível em: **http://localhost:8080**

Swagger UI: **http://localhost:8080**

### Desenvolvimento local (sem Docker para a API)

```bash
# Subir apenas o MySQL
docker compose up -d mysql

# Restaurar dependências e rodar a API
dotnet restore
dotnet run --project Microservice.API
```

## Endpoints da API

### Health Check
| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/health` | Verifica se o serviço está ativo |

### Produtos (CRUD)
| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/products` | Lista todos os produtos |
| GET | `/api/products/{id}` | Busca um produto pelo ID |
| POST | `/api/products` | Cria um novo produto |
| PUT | `/api/products/{id}` | Atualiza um produto existente |
| DELETE | `/api/products/{id}` | Remove um produto |

### Exemplo de requisição - Criar produto

```bash
curl -X POST http://localhost:8080/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Notebook",
    "description": "Notebook Dell Inspiron 15",
    "price": 3499.90,
    "stock": 50
  }'
```

## Estrutura do Banco de Dados

### Tabela: Products

| Coluna | Tipo | Descrição |
|--------|------|-----------|
| Id | GUID | Chave primária |
| Name | VARCHAR(200) | Nome do produto |
| Description | VARCHAR(1000) | Descrição do produto |
| Price | DECIMAL(18,2) | Preço |
| Stock | INT | Quantidade em estoque |
| IsActive | BOOLEAN | Produto ativo/inativo |
| CreatedAt | DATETIME | Data de criação |
| UpdatedAt | DATETIME | Data de atualização |

## Conceitos de Microserviços Aplicados

- **Single Responsibility**: cada serviço tem uma responsabilidade única
- **Database per Service**: banco de dados isolado por microserviço
- **API Gateway Pattern**: cada serviço expõe sua própria API REST
- **Health Check**: endpoint para monitoramento da saúde do serviço
- **Containerização**: empacotamento com Docker para deploy independente
- **Clean Architecture**: separação clara de responsabilidades entre camadas
- **Dependency Injection**: inversão de dependência via container de DI do ASP.NET Core
- **Repository Pattern**: abstração do acesso a dados

## Próximos Passos (sugestões de estudo)

- [ ] Adicionar autenticação (JWT)
- [ ] Implementar um API Gateway (Ocelot)
- [ ] Adicionar mensageria (RabbitMQ / Kafka)
- [ ] Implementar Circuit Breaker (Polly)
- [ ] Adicionar testes unitários e de integração
- [ ] Configurar CI/CD (GitHub Actions)
- [ ] Implementar logging centralizado (Serilog + Seq/ELK)
- [ ] Adicionar cache distribuído (Redis)
- [ ] Service Discovery (Consul)

## Licença

Este projeto é apenas para fins de estudo.
