# Frontend Product API Application

This is a simple React application that serves as the frontend for the Product API. It allows users to create and list products using the backend API developed in .NET Core.

## Getting Started

To get started with the frontend application, follow these steps:

1. **Clone the repository**:
   ```
   git clone <repository-url>
   cd product-api-app/frontend
   ```

2. **Install dependencies**:
   Make sure you have Node.js installed. Then run:
   ```
   npm install
   ```

3. **Run the application**:
   Start the development server with:
   ```
   npm start
   ```
   The application will be available at `http://localhost:3000`.

## Features

- **Product Form**: A form to input product details (name, price, category) and submit them to the backend API.
- **Product List**: A component that fetches and displays the list of products from the backend API.

## API Integration

The frontend communicates with the backend API using the following endpoints:

- **POST /produto**: To create a new product.
- **GET /produto**: To retrieve the list of products.

Make sure the backend API is running before using the frontend application.

## Folder Structure

- `public/`: Contains the static files for the application.
- `src/`: Contains the source code for the React application.
  - `components/`: Contains React components for the product form and product list.
  - `api/`: Contains API call functions to interact with the backend.

## Contributing

Feel free to submit issues or pull requests for improvements or bug fixes.

## License

This project is licensed under the MIT License.