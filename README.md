3ESPV - CP02 - TO-DO APPLICATION
👥 Grupo
```bash
Guilherme Barreto Santos – rm97674 
Henrique Parra – RM551973
Nicolas Oliveira - RM98939
Roberto Oliveira - RM551460
Tony Willian - RM550667
```

# 📌 ToDoItemsProjectCp02

Aplicação **.NET 8 Web API** desenvolvida em **C#**, que implementa um sistema simples de gerenciamento de **Categorias** e **Tarefas (Todos)**, utilizando **Entity Framework Core** conectado a um **banco Oracle**.  

O projeto foi construído com foco educacional, para praticar os conceitos de:
- CRUD completo (Create, Read, Update, Delete)  
- Relacionamentos (1:N entre Categoria e Tarefas)  
- Uso do **Entity Framework Core** com Oracle  
- Publicação e execução dentro de **containers Docker**  
- Testes via **Swagger**, `curl` e ferramentas externas como Postman/Insomnia  

---

## 🚀 Funcionalidades

- **Categorias**
  - Criar categoria
  - Listar todas
  - Buscar por ID
  - Atualizar
  - Remover  

- **Tarefas (Todos)**
  - Criar tarefa vinculada a uma categoria
  - Listar todas
  - Buscar por ID
  - Atualizar
  - Remover  

---

## 🛠️ Tecnologias Utilizadas
- **.NET 8 (ASP.NET Core Web API – Minimal APIs)**
- **C#**
- **Entity Framework Core** + Oracle Provider
- **Oracle Database (XE / SQL Developer para administração)**
- **Swagger (Swashbuckle.AspNetCore)**
- **Docker** para execução em contêiner

---

## ⚙️ Como executar

### 1) Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/pt-br/download/dotnet/8.0)  
- [Oracle Database XE](https://www.oracle.com/database/technologies/appdev/xe.html) (ou outro Oracle disponível)  
- Docker Desktop (se quiser rodar via contêiner)

### 2) Configurar banco Oracle
Crie um usuário/schema no Oracle:
```sql
ALTER SESSION SET CONTAINER = XEPDB1;
CREATE USER EFCRUD IDENTIFIED BY "EFCRUD123";
GRANT CREATE SESSION TO EFCRUD;
GRANT CREATE TABLE, CREATE SEQUENCE, CREATE TRIGGER, CREATE PROCEDURE TO EFCRUD;
GRANT UNLIMITED TABLESPACE TO EFCRUD;

### 3) Configurar connection string
No arquivo appsetting.json
{
  "ConnectionStrings": {
    "OracleDb": "User Id=EFCRUD;Password=EFCRUD123;Data Source=host.docker.internal:1521/XEPDB1"
  }
}

### 4) Rodar o projeto
Localmente:
dotnet ef database update
dotnet run

Via Docker:
docker build -t todo-items-api .
docker run --rm -p 8081:8080 todo-items-api

### 5) Testar
Abra no navegador:
http://localhost:8081/swagger
Exemplos com curl:
# Criar categoria
curl -X POST http://localhost:8081/api/categories -H "Content-Type: application/json" -d "{\"name\":\"Trabalho\"}"

# Listar categorias
curl http://localhost:8081/api/categories

# Criar tarefa
curl -X POST http://localhost:8081/api/todos -H "Content-Type: application/json" -d "{\"title\":\"Preparar apresentação\",\"isDone\":false,\"categoryId\":1}"

# Atualizar tarefa
curl -X PUT http://localhost:8081/api/todos/1 -H "Content-Type: application/json" -d "{\"id\":1,\"title\":\"Preparar apresentação final\",\"isDone\":true,\"categoryId\":1}"

# Deletar categoria
curl -X DELETE http://localhost:8081/api/categories/1

📂 Estrutura do Projeto
EfOracleCrud.Api/
 ├── Models/
 │    ├── Category.cs
 │    └── TodoItem.cs
 ├── Data/
 │    └── AppDbContext.cs
 ├── Program.cs
 ├── appsettings.json
 ├── Dockerfile
 └── README.md
