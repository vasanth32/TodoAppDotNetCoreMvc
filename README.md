# ASP.NET Core Notes Application

A complete Notes management application built with ASP.NET Core MVC following clean architecture principles.

## Features

- ✅ **Clean Architecture** - Domain, Data, Service, and Presentation layers
- ✅ **CRUD Operations** - Create, Read, Update, Delete notes
- ✅ **Priority System** - Low (Green), Medium (Amber), High (Red) color coding
- ✅ **Inline Editing** - Quick edit directly from notes list
- ✅ **Responsive Design** - Bootstrap-based UI
- ✅ **EF Core Code-First** - SQLite database with automatic creation
- ✅ **Form Validation** - Client and server-side validation

## Project Structure

```
├── Models/               # Domain layer
│   ├── Note.cs          # Note entity
│   └── Priority.cs      # Priority enum
├── Data/                # Data layer
│   └── NotesDbContext.cs # EF Core context
├── Services/            # Service layer
│   ├── INoteService.cs  # Service interface
│   └── NoteService.cs   # Service implementation
├── Controllers/         # Presentation layer
│   └── NotesController.cs # MVC controller
├── Views/Notes/         # Razor views
│   ├── Index.cshtml     # Notes list with inline editing
│   ├── Create.cshtml    # Create note form
│   ├── Edit.cshtml      # Full edit form
│   └── Delete.cshtml    # Delete confirmation
└── Program.cs           # Application startup
```

## How to Run

### Prerequisites
- .NET 8.0 SDK

### Steps

1. **Restore packages:**
   ```bash
   dotnet restore NotesApp.csproj
   ```

2. **Build the application:**
   ```bash
   dotnet build NotesApp.csproj
   ```

3. **Run the application:**
   ```bash
   dotnet run --project NotesApp.csproj
   ```

4. **Open your browser to:**
   ```
   http://localhost:5000
   ```

## Testing the Application

The application provides a full-featured Notes management system:

### Creating Notes
1. Click "Add New Note"
2. Enter title, content, and select priority
3. Click "Create Note"

### Viewing Notes
- Notes display in reverse chronological order (newest first)
- Color-coded by priority: Green (Low), Amber (Medium), Red (Red)
- Shows creation date and priority badge

### Inline Editing
1. Click the dropdown menu (⋯) on any note card
2. Select "Quick Edit"
3. Make changes and click "Save"
4. Or click "Cancel" to discard changes

### Full Editing
1. Click dropdown menu → "Full Edit"
2. Access expanded edit form
3. View creation and update timestamps

### Deleting Notes
1. Click dropdown menu → "Delete"
2. Confirm deletion on warning page

## Database

- Uses SQLite for development (no SQL Server required)
- Database file: `notes.db` (created automatically)
- Code-First approach with EF Core migrations

## Technical Details

- **Framework:** ASP.NET Core MVC 8.0
- **Database:** SQLite with EF Core
- **UI:** Bootstrap 5.3 + Font Awesome 6.4
- **Architecture:** Clean Architecture with DI
- **Validation:** Data Annotations + jQuery Validation