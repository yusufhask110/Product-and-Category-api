# ProductCategoryAPI
# Product & Category Management System

## 📌 Project Overview

This project is a **role-based Product and Category Management System** built using **Angular (Frontend)** and **ASP.NET Core Web API (Backend)** with **SQL Server** as the database.

The application is designed with **secure authentication and authorization**, ensuring that users can access features based on their assigned roles.

---

## 🔐 Authentication & Authorization

* Users must **log in** to access the application.
* The system follows **Role-Based Access Control (RBAC)**.
* After successful login, users are redirected to the dashboard based on their role.

---

## 👥 User Roles & Permissions

### 👤 User

* Can **view product list only**
* Can **filter products** using search and filter options
* Cannot add, edit, or delete products or categories

### 🧑‍💼 Admin

* Can **view products and categories**
* Can **add and edit products**
* Can **add and edit categories**
* Cannot delete users

### 👑 Super Admin

* Has **full access** to the system
* Can **add, edit, and delete products**
* Can **add, edit, and delete categories**
* Can **manage users (add, edit, delete)**
* Can perform **all administrative operations**

---

## 🧩 Key Features

* Secure **Login & JWT-based Authentication**
* Role-based authorization (User, Admin, Super Admin)
* Product Management (Add / Edit / View / Delete)
* Category Management (Add / Edit / View / Delete)
* Product filtering and search functionality
* Clean and responsive UI
* RESTful API integration

---

## 🛠️ Technologies Used

### Frontend

* Angular
* TypeScript
* HTML5 / CSS3
* Bootstrap

### Backend

* ASP.NET Core Web API
* C#
* Entity Framework / ADO.NET
* JWT Authentication

### Database

* SQL Server

### Tools

* Git & GitHub
* Visual Studio / VS Code
* Angular CLI

---

## 🚀 Angular CLI & Environment Setup (Version Compatible)

This project is configured and tested with the following versions. Please ensure your system matches these versions to avoid compatibility issues.

### ✅ Verified Environment Versions

| Package        | Version |
| -------------- | ------- |
| @angular/cli   | 20.3.2  |
| @angular/core  | 20.3.2  |
| @angular/build | 20.3.2  |
| @angular/cdk   | 20.2.4  |
| rxjs           | 7.8.2   |
| typescript     | 5.8.2   |
| zone.js        | 0.15.1  |

---

### 🔹 Prerequisites

* **Node.js (LTS recommended – Node 18 or 20)**
* **npm (comes with Node.js)**

Check installed versions:

```bash
node -v
npm -v
```

---

### 🔹 Install Angular CLI (Exact Version)

```bash
npm install -g @angular/cli@20.3.2
```

Verify installation:

```bash
ng version
```

---

### 🔹 Project Dependency Installation

After cloning the repository, navigate to the Angular project folder and run:

```bash
npm install
```

This will install all required packages based on `package.json` with compatible versions.

---

### 🔹 Run Angular Application

```bash
ng serve -o
```

```

---

## 📂 Project Setup (Basic Steps)
1. Clone the repository
2. Configure database connection in backend
3. Run database migrations / scripts
4. Start ASP.NET Core Web API
5. Start Angular frontend using Angular CLI

---

## 📌 Future Enhancements
- Pagination for product listing
- Advanced role management
- Audit logs for admin activities
- Improved UI/UX

---

## 🤝 Contribution
Contributions are welcome! Feel free to fork the repository and submit a pull request.

---

## 📄 License
This project is licensed for learning and educational purposes.

---

⭐ If you like this project, don’t forget to give it a star on GitHub!

```

