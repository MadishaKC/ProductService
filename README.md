# ProductCatalogService

ProductCatalogService is a .NET microservice for managing a product catalog. It provides RESTful API endpoints for CRUD operations on products and uses MongoDB as its backend database.

## Features
- Add, update, delete, and retrieve products
- MongoDB integration for persistent storage
- ASP.NET Core Web API architecture

## Project Structure
- `Controllers/ProductsController.cs`: API endpoints for product operations
- `Models/Product.cs`: Product data model
- `Models/MongoDBSettings.cs`: MongoDB configuration
- `Services/ProductService.cs`: Business logic for product management
- `appsettings.json`: Application configuration
- `.vscode/mcp.json`: Configuration for DuckDuckGo search service via Docker

## Getting Started
1. Clone the repository
2. Configure MongoDB connection in `appsettings.json`
3. Build and run the service:
   ```powershell
   dotnet build
   dotnet run
   ```
4. Access API endpoints at `https://localhost:<port Number>/swagger/index.html`

## Requirements
- .NET 9.0 SDK
- MongoDB instance

## License
MIT
