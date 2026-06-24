# 🚗💦 Car Wash Management API

This repository hosts the backend API and frontend interface for a **Car Wash Management System**. It's built using a **Monorepo** structure, clearly separating the client and server applications. ✨

---

## 🎯 Project Purpose

This project was developed to streamline daily car wash operations. It efficiently handles:
* 📝 **Vehicle registration**
* 🚦 **Tracking of service queues**
* 💰 **Calculation of cumulative costs** (parts and labor)
* 🏷️ **Brand management**

The system is designed to provide a robust backend for managing complex relationships, using a NoSQL database approach while enforcing strict data integrity and efficient API communication.

---

## 🏗️ Architecture & Structure

This project utilizes a **Monorepo** structure. This means the frontend and backend are housed within the same repository, allowing for easier version control and a unified view of the application stack. 📦

*   ⚙️ **Backend:** The `Backend` folder contains the robust .NET 8 RESTful API.
*   🖥️ **Frontend:** The `Frontend` folder contains the user interface, built with HTML, Tailwind CSS, and JavaScript.

---

### ⚙️ Backend Technologies (.NET 8 & MongoDB)

The backend is engineered using **.NET 8** and **C#**, providing a high-performance and scalable RESTful API. Key features include:

*   🍃 **MongoDB Integration:** Instead of a traditional SQL database, this project leverages **MongoDB** as its NoSQL data store. The connection and collection configurations are managed via `appsettings.json`.
*   🏗️ **Entity Framework Concepts:** While MongoDB is a NoSQL database, the project utilizes Object-Document Mapping (ODM) concepts similar to Entity Framework Core for structured data modeling (e.g., mapping relationships between Cars, Users, and Brands).
*   🔗 **Aggregation Framework:** The API uses MongoDB's Aggregation Framework (specifically `$lookup`) to perform complex "joins" across collections, returning detailed vehicle records complete with brand and user information.
*   🛡️ **Data Transfer Objects (DTOs):** To ensure secure and optimized client-server communication, structured DTOs (like `CreateCarDto` and `UpdateCarDto`) are used. These objects control exactly what data is accepted and returned by the API.
*   🔄 **Transaction Management:** The API implements database transactions (e.g., `StartSessionAsync`, `CommitTransactionAsync`) to ensure data consistency, particularly when creating a new car and a new user simultaneously. If any step fails, the entire transaction is rolled back.
*   🌐 **CORS Configuration:** Cross-Origin Resource Sharing (CORS) is configured in `Program.cs` to allow seamless integration between the .NET API and the standalone JavaScript frontend.

---

### 🖥️ Frontend Architecture

The frontend is a lightweight, responsive web application designed for ease of use by car wash staff.

*   🎨 **HTML & Tailwind CSS:** The interface is constructed with semantic HTML and styled rapidly using Tailwind CSS via a CDN.
*   ⚡ **Vanilla JavaScript:** The dynamic functionality, including form submissions, API requests (using `fetch()`), and DOM manipulation, is handled by plain JavaScript without the overhead of a large framework.
*   🔌 **API Integration:** The frontend interacts directly with the backend API, utilizing endpoints like `/api/arabalar` and `/api/markalar` for full CRUD operations and specialized actions like `PATCH /api/arabalar/{id}/durum-degistir`.

---

## 🚀 Setup & Installation

### 📋 Prerequisites
*   💠 .NET 8 SDK
*   🍃 A MongoDB Cluster (e.g., MongoDB Atlas) or a local MongoDB instance.
*   🌐 A modern web browser.
*   💻 *(Optional)* Visual Studio or VS Code with the "Live Server" extension for frontend testing.

### 🔧 Backend Configuration
1.  Navigate to the `Backend/OtoYikamaApi` directory.
2.  Update the `appsettings.json` file with your MongoDB connection string and database details:
```json
    "OtoYikamaDatabase": {
      "ConnectionString": "YOUR_MONGODB_CONNECTION_STRING",
      "DatabaseName": "OtoYikamaDb",
      "MarkalarCollectionName": "Markalar",
      "UsersCollectionName": "Users",
      "CarsCollectionName": "Cars"
    }
    ```
3.  Run the API:
```bash
    dotnet run
    ```
4.  The API should now be accessible (usually at `https://localhost:7147` or similar, as defined in `launchSettings.json`).

### 🌐 Frontend Configuration
1.  Navigate to the `Frontend` directory.
2.  Ensure the `apiUrl` variables in the JavaScript sections of the HTML files (e.g., `araba-create.html`, `index.html`) match the port where your .NET API is running.
3.  Open the HTML files directly in a browser or use a tool like "Live Server" in VS Code to serve the frontend.
