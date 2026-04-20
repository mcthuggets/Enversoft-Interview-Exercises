# Supplier Management POC - Frontend

A minimal React frontend for the Supplier Management POC.

## Features

- **Add Supplier**: Form to add new suppliers with Code, Company Name, and Telephone
- **Search Supplier**: Search suppliers by company name and display results in a table
- **Loading States**: Visual feedback while API requests are in progress
- **Error Handling**: Display error messages if API calls fail
- **Success Messages**: Confirmation messages after successful operations

## Setup

### Prerequisites
- Node.js (v14 or later)
- npm or yarn

### Installation

1. Navigate to this directory
2. Install dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   npm start
   ```

The app will open at `http://localhost:3000`

## API Configuration

The app is configured to connect to the API at:
```
https://localhost:7157/api/Suppliers
```

Endpoints used:
- `POST /api/Suppliers` - Add a new supplier
- `GET /api/Suppliers/search?name={value}` - Search suppliers by name

## Project Structure

```
src/
├── App.js       - Main component with all functionality
├── App.css      - Simple styling
├── index.js     - React entry point
public/
├── index.html   - HTML template
package.json     - Dependencies and scripts
```

## Build

To create a production build:
```bash
npm run build
```

## Notes

- Single-page application with all functionality in the App component
- Uses React Hooks (useState) for state management
- Fetch API for HTTP requests
- Simple CSS for styling (no frameworks)
- Minimal and focused on core requirements for coding assessment
