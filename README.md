# JwtJsonAuth

**JWT Authentication & Role-based Authorization in .NET Web API**
A simple, secure .NET Web API project demonstrating **JWT-based authentication**, **role-based access control**, and **refresh token support**, using a lightweight `data.json` file as the user store (no database required).

---

## **Table of Contents**

1. [Features](#features)
2. [Project Structure](#project-structure)
3. [Requirements](#requirements)
4. [Setup & Installation](#setup--installation)
5. [Generating a Secure Secret Key](#generating-a-secure-secret-key)
6. [Running the Project](#running-the-project)
7. [API Endpoints](#api-endpoints)
8. [Testing the API](#testing-the-api)
9. [Workflow](#workflow)
10. [Notes](#notes)

---

## **Features**

<img src="screenshots/Screenshot 2025-10-04 090826.png">

* JWT Authentication with **secure 256-bit secret key**
* Role-based access control:

  * `Admin` → Admin-only endpoints
  * `User` → User-only endpoints
  * General endpoints accessible by both roles
* Refresh token support to regenerate JWT without re-login
* Lightweight JSON-based user store (`data.json`)
* Fully structured .NET 9 Web API project

---

## **Project Structure**

```
JwtJsonAuth/
│
├─ Controllers/
│   ├─ AuthController.cs       # Login & Refresh token endpoints
│   └─ DataController.cs       # Role-based data endpoints
│
├─ Models/
│   └─ User.cs                 # User model
│
├─ Services/
│   ├─ IUserService.cs
│   ├─ UserService.cs          # JSON-based user management
│   └─ IJwtService.cs / JwtService.cs
│
├─ Utils/
│   └─ RefreshTokenStore.cs    # In-memory refresh token storage
│
├─ data.json                   # User storage (simulates DB)
├─ Program.cs
└─ appsettings.json            # Secret key & config
```

---

## **Requirements**

* [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
* Visual Studio 2022 / VS Code / Rider
* Optional: **REST Client** extension in VS Code for `.http` files

---

## **Setup & Installation**

1. Clone the repository (or create new Web API project):

```bash
git clone <your-repo-url>
cd JwtJsonAuth
```

2. Restore NuGet packages:

```bash
dotnet restore
```

3. Build the project:

```bash
dotnet build
```

---

## **Generating a Secure Secret Key**

Generate a **256-bit secure secret key** in C#:

```csharp
using System.Security.Cryptography;

byte[] keyBytes = RandomNumberGenerator.GetBytes(32); // 256-bit key
string secretKey = Convert.ToBase64String(keyBytes);

Console.WriteLine(secretKey);
```

* Copy the key and set it in `appsettings.json`:

```json
{
  "JwtSettings": {
    "SecretKey": "PASTE_YOUR_GENERATED_KEY_HERE"
  }
}
```

* **Important:** Never commit your secret key to GitHub.

---

## **Running the Project**

```bash
dotnet run
```
<img src="screenshots/Screenshot 2025-10-04 090014.png">

* Runs on: `https://localhost:5001` and `http://localhost:5000`
* Use **VS Code REST Client** or **Postman** to test endpoints.

---

## **API Endpoints**

### **Authentication**

| Endpoint        | Method | Description                                                 |
| --------------- | ------ | ----------------------------------------------------------- |
| `/auth/login`   | POST   | Login with username & password, returns JWT + refresh token |
| `/auth/refresh` | POST   | Refresh JWT using a refresh token                           |

### **Role-based Data**

| Endpoint            | Method | Roles      |
| ------------------- | ------ | ---------- |
| `/data/admindata`   | GET    | Admin only |
| `/data/userdata`    | GET    | User only  |
| `/data/generaldata` | GET    | Both roles |

---

## **Testing the API**

### 1. **Login**

```http
POST /auth/login
Content-Type: application/json

{
  "username": "yuvaraj",
  "password": "password_123"
}
```
#### Admin Login

<img src="screenshots/Screenshot 2025-10-04 090043.png">

#### User Login

<img src="screenshots/Screenshot 2025-10-04 090208.png">

### 2. **Copy `accessToken` & `refreshToken`**

### 3. **Access role-based endpoints**

* Set `Authorization: Bearer <accessToken>`

#### Admin - admin data

<img src="screenshots/Screenshot 2025-10-04 090317.png">

#### User - admin data

<img src="screenshots/Screenshot 2025-10-04 090332.png">


#### Admin - User data

<img src="screenshots/Screenshot 2025-10-04 090332.png">

#### User - User data

<img src="screenshots/Screenshot 2025-10-04 091216.png">

#### Adnin and User - general data

<img src="screenshots/Screenshot 2025-10-04 092616.png">

----

### 4. **Refresh JWT**

```http
POST /auth/refresh
Content-Type: application/json

{
  "refreshToken": "<refreshToken>"
}
```
<img src="screenshots/Screenshot 2025-10-04 090429.png">

---

## **Workflow**

1. **Login** → get JWT & refresh token
2. **Access endpoints** based on user role
3. **Refresh JWT** if expired without logging in again
4. **Secure key** ensures token integrity
5. **JSON file** serves as lightweight user database

---

## **Notes**

* JWT is stored on the client; server only validates.
* Passwords are stored in plain text in `data.json` for simplicity; **hash passwords** in production.
* Secret key should be **long, random, and kept safe**.
* Refresh tokens are stored in memory; in production, use a persistent storage.

---

**💡 Ready-to-go project for learning JWT authentication and role-based authorization in .NET!**

---

