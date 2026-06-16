## Run with Docker

Build and start all services:

```bash
docker compose up -d --build
```

Verify containers are running:

```bash
docker ps
```

### Swagger UI

```text
http://localhost:5000/swagger
```

### RabbitMQ Management

```text
http://localhost:15672
```

Default credentials:

```text
Username: guest
Password: guest
```

### Stop Containers

```bash
docker compose down
```

### Rebuild After Code Changes

```bash
docker compose up -d --build
```
