# Product API Application

This project is a simple RESTful API for managing products, built using .NET Core and React. It includes a backend API for product management and a frontend application for user interaction.

## Project Structure

```
product-api-app
├── backend                # Contains the .NET Core API
│   ├── ProductApi.sln    # Solution file for the .NET Core application
│   ├── ProductApi        # Main API project
│   │   ├── Controllers    # Contains API controllers
│   │   ├── Models         # Contains data models
│   │   ├── DTOs           # Contains Data Transfer Objects
│   │   ├── Services        # Contains business logic
│   │   ├── Repositories    # Contains data access logic
│   │   ├── Program.cs      # Entry point of the application
│   │   ├── Startup.cs      # Configures services and middleware
│   │   └── appsettings.json # Configuration settings
│   └── README.md          # Documentation for the backend API
└── frontend               # Contains the React application
    ├── package.json       # Configuration for the React app
    ├── public             # Public assets
    │   └── index.html     # Main HTML file
    ├── src                # Source files for the React app
    │   ├── App.tsx        # Main application component
    │   ├── components      # React components
    │   └── api            # API call functions
    └── README.md          # Documentation for the frontend application
```

## Backend Setup

1. Navigate to the `backend/ProductApi` directory.
2. Restore the dependencies using the command:
   ```
   dotnet restore
   ```
3. Run the application using:
   ```
   dotnet run
   ```
4. The API will be available at `http://localhost:5000`.

### API Endpoints

- **POST /produto**: Create a new product.
- **GET /produto**: Retrieve the list of products.

### Swagger Documentation

The API documentation is available via Swagger. Once the application is running, navigate to `http://localhost:5000/swagger` to view the API documentation and test the endpoints.

## Frontend Setup

1. Navigate to the `frontend` directory.
2. Install the dependencies using:
   ```
   npm install
   ```
3. Start the React application using:
   ```
   npm start
   ```
4. The application will be available at `http://localhost:3000`.

## Contributing

Feel free to fork the repository and submit pull requests for any improvements or features.

## License

This project is licensed under the MIT License.
