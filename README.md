# Document Manager Web App

A simple and secure ASP.NET Core MVC application for managing personal documents.

## Features

- **User Authentication**: Built-in registration and login using ASP.NET Core Identity.
- **SQL Server Integration**: Uses Microsoft SQL Server for storing user data and document metadata.
- **Secure File Upload**: 
  - Uploads documents to a configurable server-side folder.
  - Restricted file types (blocks harmful extensions like `.exe`, `.bat`, `.dll`).
  - Files are renamed with unique IDs on the server to prevent naming collisions and path traversal.
- **Document Management**:
  - View a list of your uploaded documents.
  - **Inline Viewing**: Open common formats (PDF, JPEG, PNG, TXT) directly in the browser safely.
  - **Download**: Download any of your files with their original filenames.
- **Privacy**: Users can only see and manage their own uploaded files.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [MS SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (LocalDB comes standard with Visual Studio)

## Configuration

Settings are managed in `appsettings.json`:

- **ConnectionStrings:DefaultConnection**: Update this if you are using a specific SQL Server instance instead of LocalDB.
- **UploadSettings:UploadPath**: The relative or absolute path where files will be stored on the server. Default is `Uploads`.

## Getting Started

1. **Clone the repository** (if applicable) or navigate to the project directory.
2. **Restore Dependencies**:
   ```bash
   dotnet restore
   ```
3. **Apply Database Migrations**:
   Run the following commands to set up the SQL Server database schema:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
4. **Run the Application**:
   ```bash
   dotnet run
   ```
5. **Access the App**:
   Open your browser and navigate to the URL shown in the terminal (usually `https://localhost:5001` or `http://localhost:5000`).
6. **Register**: 
   Create a new account to start uploading your documents.

## Project Structure

- `Controllers/DocumentsController.cs`: Main logic for file handling and security.
- `Models/Document.cs`: Database entity for document metadata.
- `Views/Documents/Index.cshtml`: The main user interface for document management.
- `Uploads/`: The default folder where files are physically stored (auto-created).
