# InterviewAssignment4

ASP.NET Core (.NET 10) Web API with a React + TypeScript front-end (Vite).

## Demo accounts

| User name | Password     |
|-----------|--------------|
| alice     | Password123! |
| bob       | Password123! |

## Prerequisites

- Visual Studio 2026 with the **ASP.NET and web development** workload
- .NET 10 SDK
- Node.js 22.12 or later

## Run in Visual Studio

1. Open `InterviewAssignment4.slnx`.
2. Make sure `InterviewAssignment4.Server` is the startup project.
3. Press F5. The React dev server starts automatically and the app opens at http://localhost:5173.

## Run from a terminal

```
cd interviewassignment4.client
npm install
npm run dev
```

In a second terminal:

```
dotnet run --project InterviewAssignment4.Server
```

Then open http://localhost:5173.
