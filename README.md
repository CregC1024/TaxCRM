# Tax CRM

A comprehensive Blazor-based Customer Relationship Management system specifically designed for tax professionals to manage their clients and tax returns efficiently.

## Features

### Client Management
- Complete client profiles with contact information
- Address management
- SSN/EIN tracking
- Client search and filtering
- Notes and communication tracking

### Tax Return Tracking
- Support for multiple tax return types (1040, 1120, 1065, etc.)
- Complete workflow status tracking
- Deadline management
- Financial data tracking (income, tax, refunds)
- Document management

### Dashboard
- Overview statistics
- Recent activity tracking
- Upcoming deadlines
- Return status overview

## Technology Stack

- **Frontend**: Blazor Web App (.NET 9.0)
- **Backend**: ASP.NET Core
- **Database**: SQLite with Entity Framework Core
- **UI**: Bootstrap 5
- **Architecture**: Service layer with dependency injection

## Getting Started

### Prerequisites
- .NET 9.0 SDK
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository
2. Navigate to the project directory
3. Restore dependencies:
   ```bash
   dotnet restore
   ```
4. Update the database:
   ```bash
   dotnet ef database update
   ```
5. Run the application:
   ```bash
   dotnet run
   ```

### Database Setup

The application uses SQLite for data storage. The database is automatically created and seeded with sample data when you run the application for the first time.

## Project Structure

```
TaxCRM/
|-- Components/
|   |-- Layout/
|   |   |-- MainLayout.razor
|   |   |-- NavMenu.razor
|   |-- Pages/
|       |-- Dashboard.razor
|       |-- Clients.razor
|       |-- ClientDetail.razor
|       |-- ClientEdit.razor
|       |-- TaxReturns.razor
|       |-- TaxReturnDetail.razor
|       |-- TaxReturnEdit.razor
|-- Data/
|   |-- TaxCRMDbContext.cs
|-- Models/
|   |-- Client.cs
|   |-- TaxReturn.cs
|   |-- Document.cs
|   |-- Note.cs
|-- Services/
|   |-- ClientService.cs
|   |-- TaxReturnService.cs
|-- Program.cs
|-- TaxCRM.csproj
```

## Data Models

### Client
- Personal information (name, email, phone)
- Address details
- Tax identification numbers (SSN/EIN)
- Related tax returns and notes

### TaxReturn
- Tax year and return type
- Status tracking (Not Started, In Progress, Filed, etc.)
- Financial information
- Expected completion dates
- Document attachments

### Document
- File management for tax documents
- Support for various document types (W2, 1099, K1, etc.)
- File metadata tracking

### Note
- Client communication tracking
- Important note flagging
- Timestamp and author tracking

## API Services

### ClientService
- CRUD operations for clients
- Search functionality
- Relationship management

### TaxReturnService
- Tax return lifecycle management
- Status filtering
- Deadline tracking
- Client association

## Future Enhancements

- Authentication and authorization
- File upload functionality
- Advanced reporting
- Email notifications
- Multi-user support
- Data export capabilities

## License

This project is open source and available under the MIT License.
