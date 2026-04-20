# Enversoft Interview Exercises

A comprehensive collection of C# and web development exercises, featuring two standalone coding challenges and a full-stack supplier management application.

## 📁 Project Structure

```
Enversoft Interview Exercises/
├── Exercise 1/                    # First coding challenge - C# console app
├── Exercise 2/                    # Second coding challenge - C# with unit tests
├── Mini Project/                  # Full-stack supplier management application
│   ├── Code/
│   │   ├── API/                   # ASP.NET Core API backend
│   │   └── UI/                    # React frontend
│   └── DB Setup/                  # SQL database initialization
```

## 🛠 Prerequisites

Before running any part of this project, ensure you have the following installed:

- **.NET 10.0** or later
- **Node.js** v14.0.0 or later (for UI)
- **npm** (comes with Node.js)
- **SQL Server** (any recent version, or SQL Server Express for development)
- **Visual Studio Code** or Visual Studio (optional, for C# development)

## 💾 Database Setup (Mini Project)

The Mini Project requires a SQL Server database to be initialized before running the API.

### Steps:

1. Open **SQL Server Management Studio** or your preferred SQL Server client
2. Connect to your SQL Server instance
3. Open the script file: `Mini Project/DB Setup/Create and initialise database.sql`
4. Execute the script

This will:
- Create the `Enversoft_MiniProject` database
- Create the `Supplier` table with an index on the Name column
- Populate the table with 24 sample supplier records

**Connection String:** Update the API's `appsettings.json` if using a non-default server instance (default is `(localdb)\mssqllocaldb`)

---

## 🚀 Running Each Component

### Exercise 1: First C# Challenge

**Location:** `Exercise 1/Code/`

```bash
# Navigate to the project directory
cd "Exercise 1/Code"

# Build the project
dotnet build

# Run the application
dotnet run
```

---

### Exercise 2: C# with Unit Tests

**Location:** `Exercise 2/Code/`

```bash
# Navigate to the project directory
cd "Exercise 2/Code"

# Build the solution
dotnet build

# Run all unit tests
dotnet test

# Run the main application (if applicable)
cd Enversoft-Exercise2
dotnet run
```

**Test Projects:**
- `Enversoft-Exercise2-Tests/` — Unit tests for Exercise 2 logic
- Run tests with: `dotnet test Enversoft-Exercise2-Tests/Enversoft-Exercise2-Tests.csproj`

---

### Mini Project: Full-Stack Supplier Management

The Mini Project consists of a backend API and a frontend UI that must be run together.

#### Mini Project API

**Location:** `Mini Project/Code/API/Enversoft-MiniProject/`

```bash
# Navigate to the API directory
cd "Mini Project/Code/API/Enversoft-MiniProject"

# Restore dependencies
dotnet restore

# Run the API
dotnet run
```

**Important:**
- The API runs on `https://localhost:7157` by default
- Ensure the SQL Server database is initialized before starting the API
- The app uses Entity Framework Core migrations; initial migrations are applied on first run
- If needed, manually apply migrations: `dotnet ef database update`

**Available Endpoints:**
- `POST /api/Suppliers` — Add a new supplier
- `GET /api/Suppliers/search?name={value}` — Search suppliers by company name

---

#### Mini Project UI

**Location:** `Mini Project/Code/UI/`

```bash
# Navigate to the UI directory
cd "Mini Project/Code/UI"

# Install dependencies (only needed once)
npm install

# Start the development server
npm start
```

**Important:**
- The UI starts on `http://localhost:3000` by default
- It automatically opens in your browser
- The app expects the API to be running at `https://localhost:7157`
- If the API is on a different host/port, update the API endpoint in the code

**Available Scripts:**
- `npm start` — Start development server
- `npm build` — Create production build
- `npm test` — Run tests

---

## 🔗 Running Everything Together

To run the complete Mini Project locally:

1. **Start the API first:**
   ```bash
   cd "Mini Project/Code/API/Enversoft-MiniProject"
   dotnet run
   ```
   Wait for the message: `Application started. Press Ctrl+C to shut down.`

2. **In another terminal, start the UI:**
   ```bash
   cd "Mini Project/Code/UI"
   npm start
   ```
   The app will open at `http://localhost:3000`

3. **Test the application:**
   - Use the "Add Supplier" form to create new suppliers
   - Use the "Search Supplier" form to find suppliers by company name

---

## 🛑 Stopping the Applications

- **API:** Press `Ctrl+C` in the terminal running `dotnet run`
- **UI:** Press `Ctrl+C` in the terminal running `npm start`

---

## 📚 Technology Stack

| Component | Technology |
|-----------|-----------|
| Exercise 1 & 2 | C# / .NET 10 / Console |
| Mini Project API | C# / ASP.NET Core / Entity Framework Core |
| Mini Project UI | React 18 / React Router 6 |
| Database | SQL Server / T-SQL |

---

## 📝 Notes

- All C# projects use the `.csproj` format (modern SDK-style)
- The UI is a Create React App project with Axios for HTTP requests
- The API uses HTTPS by default (self-signed certificate for development)
- Ensure ports 3000 (UI) and 7157 (API) are not in use before starting

---

## ❓ Troubleshooting

**API won't start:**
- Verify SQL Server is running and the database was initialized
- Check that port 7157 is not in use: `netstat -ano | findstr :7157`
- Ensure the connection string in `appsettings.json` is correct

**UI won't connect to API:**
- Confirm the API is running at `https://localhost:7157`
- Check browser console for CORS errors
- Verify the API endpoint URL is correctly set in the UI code

**npm install fails:**
- Clear npm cache: `npm cache clean --force`
- Delete `node_modules` and `package-lock.json`, then run `npm install` again

---

## 📄 License

These exercises are part of the Enversoft interview process.
