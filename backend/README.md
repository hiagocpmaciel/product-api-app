# Product API Application

## Overview

This project is a simple RESTful API for managing products, built using .NET Core (version 6 or higher) for the backend and React for the frontend. The API allows users to create and retrieve products, with data stored in an in-memory database using Entity Framework.

## Backend

### Technologies Used

- .NET Core 6
- Entity Framework Core
- SQLite (InMemory)
- Swagger for API documentation

### Endpoints

- **POST /produto**: Create a new product.
  - Request Body:
    ```json
    {
      "name": "Product Name",
      "price": 99.99,
      "category": "Category Name"
    }
    ```
- **GET /produto**: Retrieve a list of all products.

### Setup Instructions

1. Clone the repository:
   ```
   git clone <repository-url>
   ```
2. Navigate to the backend directory:
   ```
   cd product-api-app/backend/ProductApi
   ```
3. Restore the dependencies:
   ```
   dotnet restore
   ```
4. Run the application:
   ```
   dotnet run
   ```
5. Access the API documentation at `http://localhost:5000/swagger`.

## Frontend

### Technologies Used

- React
- TypeScript

### Setup Instructions

1. Navigate to the frontend directory:
   ```
   cd product-api-app/frontend
   ```
2. Install dependencies:
   ```
   npm install
   ```
3. Start the development server:
   ```
   npm start
   ```

## Project Structure

```
product-api-app
├── backend
│   ├── ProductApi.sln
│   ├── ProductApi
│   │   ├── Controllers
│   │   ├── Models
│   │   ├── DTOs
│   │   ├── Services
│   │   ├── Repositories
│   │   ├── Program.cs
│   │   ├── Startup.cs
│   │   └── appsettings.json
│   └── README.md
├── frontend
│   ├── package.json
│   ├── public
│   ├── src
│   └── README.md
└── README.md
```

## Conclusion

This project serves as a foundational example of building a RESTful API with .NET Core and a React frontend. It demonstrates best practices in code organization, API design, and the use of modern web technologies.
