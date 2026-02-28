📊 MonitoringTool
A simple Task Monitoring Tool to help track daily development tasks, progress status, and team productivity. Built with ASP.NET Core MVC, Entity Framework Core, and ASP.NET Identity for authentication.

🔍Features
User Authentication (Login/Register)
Task creation and progress tracking
Role-based access control (Admin/User)
Database storage using SQL Server
Clean MVC architecture

🧰Tech Stack
C# & ASP.NET Core MVC
Entity Framework Core (Code First)
ASP.NET Identity
Microsoft SQL Server
Razor Views

📥Requirements
Before running the project, make sure you have:
✔ .NET 7 SDK (or compatible)
✔ SQL Server (LocalDB or full instance)
✔ Visual Studio or VS Code



🚀Installation steps to follow:

Clone the repository:
git clone https://github.com/Anitesh-Saha2001/MonitoringTool.git

Open in IDE
Open the solution MonitoringTool.sln in Visual Studio.

Configure Connection String:
In appsettings.json, set your SQL Server connection:

"ConnectionStrings": {
  "DevConn": "Server=YOUR_SERVER;Database=MonitoringDB;Trusted_Connection=True;"
}

Run Migrations:
dotnet ef database update

Run the app:
dotnet run


🗂 Project Structure
📦MonitoringTool
 ┣ 📂Controllers
 ┣ 📂Models
 ┣ 📂Views
 ┣ 📂Data
 ┣ 📁Program.cs
 ┣ 📁appsettings.json
 ┗ 📁MonitoringTool.sln
