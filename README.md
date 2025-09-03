# AsyncRabbitPostgres

## **Descrição**
Projeto de exemplo de **API em C# 8** com **serviços assíncronos usando RabbitMQ** e persistência em **PostgreSQL**.

O projeto contém:
- API REST para envio de mensagens
- Producer para enviar mensagens ao RabbitMQ
- Consumer rodando em background que consome mensagens do RabbitMQ e grava no PostgreSQL
- Docker Compose para subir **PostgreSQL**, **RabbitMQ** e a **API** facilmente

---

## **Pré-requisitos**
- [Docker](https://www.docker.com/) e [Docker Compose](https://docs.docker.com/compose/)
- .NET SDK 8.0 (opcional, se quiser rodar local sem Docker)

---

## **Estrutura do projeto**
```
AsyncRabbitPostgres/
│
├─ src/AsyncRabbitApi/
│  ├─ Controllers/
│  │   └─ MessagesController.cs
│  ├─ Data/
│  │   └─ AppDbContext.cs
│  ├─ Services/
│  │   ├─ RabbitMQProducer.cs
│  │   └─ RabbitMQConsumer.cs
│  ├─ Program.cs
│  ├─ AsyncRabbitApi.csproj
│  ├─ appsettings.json
│  └─ Dockerfile
├─ docker-compose.yml
└─ README.md
```

---

## **Configuração Docker**
O Docker Compose sobe três serviços:
- **postgres**: banco de dados PostgreSQL
- **rabbitmq**: broker RabbitMQ com painel de gerenciamento
- **api**: a API em C# 8

### Comandos
Subir todos os serviços:
```bash
docker-compose up --build
```
Parar os serviços:
```bash
docker-compose down
```

---

## **Endpoints da API**
### **Enviar mensagem**
```
POST /api/messages
Content-Type: application/json
Body: "Sua mensagem aqui"
```
Exemplo usando `curl`:
```bash
curl -X POST http://localhost:5000/api/messages -H "Content-Type: application/json" -d "\"Olá, RabbitMQ!\""
```
O Consumer consumirá a mensagem do RabbitMQ e salvará no PostgreSQL.

---

## **RabbitMQ Management**
Acesse o painel de gerenciamento do RabbitMQ:
```
http://localhost:15672
Usuário: guest
Senha: guest
```

---

## **Banco de Dados**
PostgreSQL disponível em:
```
Host: localhost
Port: 5432
Database: asyncdb
User: postgres
Password: senha
```
A tabela `Messages` será criada automaticamente via EF Core.

---

## **Observações**
- A propriedade `Content` no `MessageEntity` está inicializada com `string.Empty` para evitar warnings do C# 8 sobre tipos não anuláveis.
- O Consumer roda como **BackgroundService**, consumindo mensagens continuamente do RabbitMQ.
- Você pode alterar `QueueName` e configurações do RabbitMQ no `appsettings.json`.

