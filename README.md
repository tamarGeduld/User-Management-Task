# User Management System

A full-stack web application designed to manage and display user data, featuring a decoupled architecture with a C# Web API backend and an Angular frontend.

## Key Features
- **User Dashboard:** A modern, responsive interface for viewing and searching users.
- **Server Integration:** Real-time data fetching using Angular services and HttpClient.
- **Data Entry:** Interactive modal interface for adding new users with comprehensive client and server-side validation.
- **Modern UI/UX:** Clean, intuitive design with dynamic loading states and user feedback banners.
- **API Standards:** RESTful endpoints, CORS configuration, and CamelCase JSON serialization.

## Tech Stack
- **Frontend:** Angular 18 (Standalone Components).
- **Backend:** C# Web API 2 (.NET Framework 4.8).
- **Data Handling:** In-memory Mock Data for consistent testing.

## Setup Instructions

### Backend (API)
1. Open the solution file in the `API` folder using Visual Studio.
2. Restore NuGet packages and run the project (IIS Express).

### Frontend (ANGULAR)
1. Navigate to the `ANGULAR` directory.
2. Install dependencies: `npm install`.
3. Start the application: `ng serve`.
4. View the app at `http://localhost:4200`.