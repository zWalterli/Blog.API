# 📘 Estapar.Contratante API

---

## 🚀 Tecnologias Utilizadas

- **.NET 8**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **MySQL**
- **Swagger**
- **Docker & Docker Compose**

---

## 🧩 Funcionalidades

- ***

## ⚙️ Como executar o projeto

### Pré-requisitos

- Docker instalado
- Docker Compose instalado

---

### 🔧 Passo a passo para subir a aplicação

1. Clone este repositório:

   ```bash
   git clone https://github.com/zWalterli/Estapar.Contratante.API
   cd Estapar.Contratante.API
   ```

2. Suba a aplicação com Docker:

   ```bash
   docker-compose up -d
   ```

3. Acesse a documentação da API no navegador:
   ```
   http://localhost:9000/swagger
   ```

---

## 🔐 Endpoints protegidos

A autenticação é feita via **JWT Bearer Token**. Após o login, inclua o token no Swagger clicando em **Authorize**.

---

## 🧪 Migrations automáticas

As migrations do banco são aplicadas automaticamente na inicialização da API, com tentativas de conexão em loop até o MySQL estar disponível.

---

## 📄 Licença

Este projeto está licenciado sob a MIT License.
