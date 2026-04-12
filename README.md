# 🚀 SecureAuth API

![.NET](https://img.shields.io/badge/.NET-8-blue)
![Docker](https://img.shields.io/badge/Docker-Ready-blue)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-blue)
![AWS](https://img.shields.io/badge/AWS-Production-orange)
![CI/CD](https://img.shields.io/badge/CI/CD-Automated-success)
![License](https://img.shields.io/badge/License-MIT-green)

---

## 💼 Disponível para Freelance & Contratação

Desenvolvedor backend especializado em:

- APIs seguras com .NET
- Deploy em cloud (AWS)
- CI/CD automatizado
- Arquitetura escalável

👉 Este projeto representa um ambiente **real de produção**, não apenas estudo.

---

## 🌐 Acessos em Produção

A aplicação está disponível publicamente na AWS:

- 🔗 **API Base**  
  https://auth.sdiascode.com.br/

- 📄 **Swagger (testes interativos)**  
  https://auth.sdiascode.com.br/swagger

- 📚 **Documentação (ReDoc - versão amigável)**  
  https://auth.sdiascode.com.br/docs

---

### 💡 Dica

- Utilize o Swagger para testar os endpoints diretamente no navegador  
- Utilize o ReDoc para uma visualização mais organizada e amigável da documentação  

---

## 📌 Endpoints principais

| Método | Rota               | Descrição           |
|--------|--------------------|--------------------|
| POST   | /api/auth/register | Cadastro            |
| POST   | /api/auth/login    | Login               |
| POST   | /api/auth/refresh  | Refresh Token       |
| POST   | /api/auth/logout   | Logout              |
| GET    | /api/auth/me       | Usuário autenticado |

---

## 🔐 Fluxo de autenticação

1. Register  
2. Login → JWT + Refresh Token  
3. Refresh → novo JWT  
4. Logout  

---

### 🔐 Autenticação

Para acessar endpoints protegidos:

1. Crie um usuário em `/api/auth/register`
2. Realize o login em `/api/auth/login`
3. Copie o token JWT retornado
4. Acesse o Swagger: https://auth.sdiascode.com.br/swagger
5. Clique em **Authorize**
6. Informe: Bearer {seu_token}
7. Agora você pode testar endpoints protegidos como:
- `GET /api/auth/me`

---

## 📌 Sobre o Projeto

API de autenticação moderna com:

- JWT + Refresh Token (com rotação segura)
- Clean Architecture + CQRS
- Deploy automatizado com CI/CD
- Infraestrutura real na AWS

---

## 🎯 Objetivo

Demonstrar capacidade de desenvolver e entregar uma API completa:

- ✔ Do desenvolvimento ao deploy
- ✔ Infraestrutura em nuvem
- ✔ Segurança e boas práticas
- ✔ Pipeline automatizado

---

## 🧠 Arquitetura

Clean Architecture + CQRS com MediatR:

Controller → IMediator → Command/Query → Handler → Repository

### Benefícios

- Baixo acoplamento  
- Alta testabilidade  
- Manutenção facilitada  
- Escalabilidade  

---

## 🛠 Tecnologias

- .NET 8 (LTS)
- C# 12
- Entity Framework Core
- PostgreSQL
- Docker / Docker Compose
- MediatR (CQRS)
- Serilog
- Swagger / OpenAPI
- Rate Limiting

---

## ☁️ Infraestrutura (Produção Real)

- AWS EC2 (host da aplicação)
- AWS RDS PostgreSQL (banco gerenciado)
- NGINX (reverse proxy)
- HTTPS com Let's Encrypt
- Docker para isolamento
- GitHub Actions (CI/CD)

---

## 🔄 CI/CD (Automatizado)

Pipeline completo com GitHub Actions:

- Build da aplicação
- Execução de testes
- Build de imagem Docker
- Push para Docker Hub
- Deploy automático na EC2 via SSH

👉 Cada push na branch `main` gera deploy automático em produção

---

## 🔐 Segurança

- JWT com validação completa
- Refresh Token com rotação e hash
- Rate limiting
- HTTPS obrigatório
- Variáveis sensíveis via environment

---

## 🧪 Testes

- Testes de integração com PostgreSQL real
- Testcontainers (ambiente isolado)
- Execução automática via CI

---

## 🐳 Rodando localmente

### 🔹 Com Docker

Execute:

    docker compose -f docker-compose.dev.yml up -d

Acessos:

- API: http://localhost:5000
- Swagger: http://localhost:5000
- PGAdmin: http://localhost:5050

---

### 🔹 Sem Docker (modo desenvolvimento)

Execute:

    dotnet run

Acessos:

- HTTP: http://localhost:5280
- HTTPS: https://localhost:7216

---

## 📦 Diferenciais deste projeto

✔ Deploy real em produção (AWS)  
✔ CI/CD completo automatizado  
✔ Uso de banco gerenciado (RDS)  
✔ Arquitetura profissional (Clean + CQRS)  
✔ Segurança aplicada (JWT + Rate Limit)  

---

## 📬 Contato

📧 silviodias.ms@gmail.com
💼 LinkedIn: https://linkedin.com/in/sdias2026
💻 GitHub: https://github.com/sdias-code  

---

## 📚 Licença

MIT © Silvio Dias Ferreira