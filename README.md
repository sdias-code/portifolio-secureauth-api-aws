# 🚀 SecureAuth API

![.NET](https://img.shields.io/badge/.NET-8-blue)
![Docker](https://img.shields.io/badge/Docker-Ready-blue)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-blue)
![AWS](https://img.shields.io/badge/AWS-Production-orange)
![CI/CD](https://img.shields.io/badge/CI/CD-Automated-success)
![License](https://img.shields.io/badge/License-MIT-green)

---

## 💼 Available for Freelance & Contract Roles

Mid-Level Backend Software Engineer specialized in:
- High-security RESTful APIs with .NET
- Cloud Deployment & Architecture (AWS)
- Automated DevOps & CI/CD Pipelines
- Scalable Enterprise Patterns

👉 **Note:** This project represents a **live, production-ready environment** hosted in the cloud, demonstrating real-world software engineering practices rather than just a local study guide.

---

## 🌐 Production Environment Access

The application is fully live and publicly accessible via AWS infrastructure:

- 🔗 **Base API URL**  
  https://auth.sdiascode.com.br/

- 📄 **Interactive Swagger UI (Endpoints Testing)**  
  https://auth.sdiascode.com.br/swagger

- 📚 **ReDoc Documentation (Developer-Friendly View)**  
  https://auth.sdiascode.com.br/docs

---

### 💡 Quick Tips

- Use the **Swagger UI** link to interactively execute and test API endpoints directly inside your browser.  
- Use the **ReDoc** interface for a cleaner, highly organized, and documentation-focused technical view.  

---

## 📌 Core Endpoints

| HTTP Method | Route              | Description                  |
|-------------|--------------------|------------------------------|
| POST        | `/api/auth/register` | User Registration            |
| POST        | `/api/auth/login`    | Authentication / Sign In     |
| POST        | `/api/auth/refresh`  | Token Lifecycle Renewal      |
| POST        | `/api/auth/logout`   | Session Invalidation         |
| GET         | `/api/auth/me`       | Authenticated User Profile   |

---

## 🔐 Authentication Lifecycle Flow

1. **Register:** Create user account.  
2. **Login:** Validate credentials → Returns short-lived JWT Access Token + secure Refresh Token.  
3. **Refresh:** Swap valid refresh token → Returns a new cryptographically signed JWT.  
4. **Logout:** Explicitly invalidate current user session tokens.  

---

### 🔑 Testing Protected Endpoints

To test authorized endpoints locally or via live Swagger:

1. Create a fresh user account using `POST /api/auth/register`.
2. Authenticate the account using `POST /api/auth/login`.
3. Copy the encrypted `AccessToken` string returned in the JSON payload.
4. Navigate to the live Swagger documentation: https://sdiascode.com.brswagger.
5. Click the top-right **Authorize** button.
6. Input the authentication value using the format: `Bearer {your_token_here}`.
7. Click authorized and you can now test protected operations, such as: `GET /api/auth/me`.

---

## 📌 Project Overview

Modern Identity and Access Management (IAM) Web API incorporating:
- Fully secure **JWT + Refresh Token** lifecycle featuring automated **Token Rotation**.
- Robust **Clean Architecture** combined with the **CQRS** pattern.
- Automated distribution via industry-grade CI/CD pipelines.
- Real production hardware and database provisioning in cloud infrastructure (AWS).

---

## 🎯 Project Goal

The primary goal of this repository is to demonstrate an end-to-end capability of engineering and delivering a complete software product:
- ✔ Comprehensive backend application architecture.
- ✔ Automated production deployment and remote cloud server configuration.
- ✔ Industrial security standards and data persistence best practices.
- ✔ Seamless continuous integration infrastructure.

## 🧠 Software Architecture

Built using **Clean Architecture** principles coupled with the **CQRS** pattern powered by **MediatR**.

Controller ──> IMediator ──> Command/Query ──> Handler ──> Repository ──> Database

### Key Architectural Benefits
- **Loose Coupling:** Minimal dependencies between core layers.  
- **High Testability:** Isolated business rules easy to run mocking abstractions on.  
- **Maintainability:** Clear code organization making future expansions painless.  
- **Scalability:** Optimized for high-throughput vertical and horizontal scaling.  

---

## 🛠 Technology Stack

- **Runtime & Language:** .NET 8 (LTS) & C# 12
- **Data Layer:** Entity Framework Core & PostgreSQL
- **Orchestration:** Docker & Docker Compose
- **Design Patterns:** MediatR (CQRS Wrapper)
- **Logging & Diagnostics:** Serilog (Structured Logging)
- **API Spec & Contracts:** Swagger / OpenAPI & ReDoc
- **Traffic Control:** Built-In Rate Limiting Middleware

---

## ☁️ Production Cloud Infrastructure

- **Compute:** AWS EC2 Virtual Machine instance hosting the container application.
- **Data Store:** AWS RDS PostgreSQL (Fully managed cloud instance).
- **Reverse Proxy:** NGINX Web Server routing encrypted network streams.
- **SSL Certificates:** Secured HTTPS managed via automated Let's Encrypt workflows.
- **Containerization:** Docker Engine for process and runtime environment isolation.
- **DevOps Engines:** GitHub Actions powering continuous integration workflows.

---

## 🔄 CI/CD Automated Pipelines

Fully automated multi-stage pipelines managed through GitHub Actions:

[Code Push to Main] ──> Build & Test ──> Build Docker Image ──> Push to Docker Hub ──> SSH Deploy to AWS EC2

👉 Every code commit merged directly into the `main` branch automatically triggers testing, builds the isolated artifact, and performs zero-downtime hotfixing live on production servers.

---

## 🔐 Advanced Security Measures

- Comprehensive JWT validation checks (Issuer, Audience, Lifetime, and Cryptographic Key).
- Secure Refresh Tokens implementing automatic rotation schemes and strict secure storage hashes.
- Integrated request Rate Limiting to mitigate brute force attacks and resource starvation.
- Mandatory system-wide transport encryption (Strict HTTPS redirection).
- Externalized environment runtime parameter configurations protecting sensitive variables.

---

## 🧪 Testing Strategies

- High-fidelity **Integration Tests** connected to real database backends.
- Ephemeral database instance lifecycle management powered by **Testcontainers**.
- Mandatory automated unit execution incorporated directly within the GitHub Actions gateway.

---

## 🐳 Local Execution Guide

### 🔹 Orchestrated Execution with Docker

Spin up the entire application stack by executing:

```bash
docker compose -f docker-compose.dev.yml up -d
```

Available Local Core Links:
- **Web API Entry:** http://localhost:5000
- **Swagger Documentation:** http://localhost:5000/swagger
- **PGAdmin Control Panel:** http://localhost:5050

---

### 🔹 Standard Local Native Execution (Development Mode)

Boot up the native .NET development server using:

```bash
dotnet run
```

Available Access Ports:
- **HTTP Entry Protocol:** http://localhost:5280
- **Secured HTTPS Entry Protocol:** https://localhost:7216

---

## 📦 Key Technical Differentiators

✔ **Live Production Cloud Deployment:** Provisioned and operational on live AWS architecture.  
✔ **End-to-End CI/CD System:** 100% automated lifecycle flow from developer station to production.  
✔ **Enterprise Data Management:** Uses highly available managed cloud infrastructure (AWS RDS).  
✔ **Professional Design Architecture:** Combines Clean Architecture and CQRS for standard patterns.  
✔ **Applied Product Security:** Enforces encrypted tokens, rotation, secure hashing, and rate mitigation.  

---

## 📬 Contact & Collaboration

- 📧 **Email:** silviodias.ms@gmail.com
- 💼 **LinkedIn:** [://linkedin.com](https://linkedin.com/in/sdias2026)
- 💻 **GitHub:** [://github.com](https://github.com/sdias-code)  

---

## 📚 License

This project is licensed under the terms of the MIT License © Silvio Dias 