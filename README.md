# 🚀 Portfolio API

This is my personal **Portfolio Application** built with **.NET 8 Web API**.  
It provides endpoints to manage and showcase my **projects, skills, and profile**.

---

## 📌 Features
- Manage **Projects** (with GitHub & Demo links).
- Manage **Skills** (technical & personal).
- Manage **Profile** (personal information).
- Built with **Clean Architecture** (API, Core, Infrastructure layers).
- Using **Unit of Work + Generic Repository pattern**.
- Fully tested with Swagger/OpenAPI.

---

## 🛠️ Tech Stack
- **.NET 8 Web API**
- **Entity Framework Core**
- **SQL Server**
- **AutoMapper**
- **Unit of Work + Repository Pattern**
- **Swagger UI**

---

## 🔗 API Endpoints

### Projects
- `GET /api/Projects` → Get all projects  
- `GET /api/Projects/{id}` → Get project by Id  
- `POST /api/Projects` → Create new project  
- `PUT /api/Projects/{id}` → Update project  
- `DELETE /api/Projects/{id}` → Delete project  

### Skills
- `GET /api/Skills`  
- `POST /api/Skills`  
- `PUT /api/Skills/{id}`  
- `DELETE /api/Skills/{id}`  

### Profile
- `GET /api/Profile`  
- `PUT /api/Profile`  

---

## ⚙️ Setup & Run Locally

1. Clone the repo:
   ```bash
   git clone https://github.com/dotsy12/Portfolio-API-Management.git
