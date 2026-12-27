# User Management App

A web application with user registration, login, e-mail confirmation and an admin table for managing users.

## Features

- Registration with any non-empty password
- E-mail confirmation, sent in the background
- Cookie-based login and logout
- User table sorted by last login time
- Multiple selection with checkboxes
- Block, unblock, delete and delete unverified users
- Blocked or deleted users are sent to the login page on their next request
- E-mail uniqueness enforced by a unique database index
- Filter by name, e-mail or status
- Responsive layout for desktop and mobile

## Technologies

- C# and ASP.NET Core MVC (.NET 10)
- Entity Framework Core
- SQL Server
- Bootstrap and Bootstrap Icons
- MailKit

## Run locally

You need the .NET 10 SDK and SQL Server.

1. Clone the repository:

   ```bash
   git clone https://github.com/likhon7801/user-management-app.git
   cd user-management-app/UserManagementApp
   ```

2. Check the `DefaultConnection` string in `appsettings.json`.

3. Create the database:

   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```

4. Add the e-mail settings to User Secrets (use a Gmail App Password):

   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "Email:Address" "your-address@gmail.com"
   dotnet user-secrets set "Email:AppPassword" "your-app-password"
   ```

5. Start the app:

   ```bash
   dotnet run
   ```

## Live demo

https://likhon-usermanagement.tryasp.net/
