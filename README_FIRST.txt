PRACTICAL 11 - SMART CAMPUS SERVICE PORTAL
==========================================

Visual Studio 2022 | ASP.NET Core MVC + REST API | .NET 8 | SQL Server LocalDB

FEATURES
--------
1. MVC portal with dashboard and service-request management.
2. Create, view, edit and delete service requests.
3. Update request status: Pending, In Progress, Completed.
4. Search and filter by service type, priority and status.
5. Dashboard summary cards and high-priority open count.
6. REST API endpoints under /api/ServiceApi.
7. Dashboard uses JavaScript fetch (AJAX) to load API data.
8. SQL Server LocalDB database and sample records.

OPEN IN VISUAL STUDIO 2022
--------------------------
1. Extract the ZIP completely. Do not open the ZIP directly.
2. Make sure Visual Studio 2022 has the "ASP.NET and web development"
   workload installed.
3. Make sure the .NET 8 SDK is installed.
4. Open SmartCampusPortal.sln using File > Open > Project/Solution.
5. Wait for NuGet restore to complete.
6. Open SQL Server Object Explorer and connect to:
      (localdb)\\MSSQLLocalDB
7. Open Database_Setup.sql and execute it. It creates SmartCampusDB and
   the ServiceRequests table with sample data.
8. Right-click SmartCampusPortal in Solution Explorer > Set as Startup Project.
9. Press Ctrl+F5. The Smart Campus dashboard should open.

IF SWAGGER IS NOT AVAILABLE
---------------------------
This practical's PDF demonstrates a Web API and MVC portal. The MVC app
does not require Swagger. Test the API directly using these URLs or
Postman/browser:
  GET    https://localhost:7141/api/ServiceApi
  GET    https://localhost:7141/api/ServiceApi/1
  GET    https://localhost:7141/api/ServiceApi/Summary
  POST   https://localhost:7141/api/ServiceApi
  PUT    https://localhost:7141/api/ServiceApi/1
  PUT    https://localhost:7141/api/ServiceApi/UpdateStatus/1

For UpdateStatus, send a JSON string in the request body, for example:
  "Completed"
  DELETE https://localhost:7141/api/ServiceApi/1

POST JSON example:
{
  "studentName": "Muni Somesh",
  "department": "CSE",
  "serviceType": "IT Support",
  "description": "Wi-Fi is not working in the lab",
  "priority": "High"
}

Allowed ServiceType values:
IT Support, Maintenance, Library, Transport, Hostel, Other

Allowed Priority values:
Low, Medium, High

Allowed Status values:
Pending, In Progress, Completed

DATABASE
--------
Server: (localdb)\\MSSQLLocalDB
Database: SmartCampusDB
Table: dbo.ServiceRequests

TROUBLESHOOTING
---------------
- .NET 8 SDK error: Install .NET 8 SDK and restart Visual Studio.
- Project not loading: Install the "ASP.NET and web development" workload.
- NuGet restore issue: Right-click solution > Restore NuGet Packages.
- LocalDB error: Install SQL Server Express LocalDB from Visual Studio Installer.
- "Invalid object name ServiceRequests": Execute Database_Setup.sql.
- Browser certificate warning: Trust the ASP.NET Core HTTPS development
  certificate when prompted, or use the HTTP URL shown in the Output window.

IMPORTANT
---------
This is a clean ASP.NET Core .NET 8 implementation of the features shown
in Experiment 11: MVC + SQL database + Web API + AJAX dashboard.
The supplied PDF contains legacy ASP.NET MVC 5/Web API 2-style snippets
alongside the feature description. This project uses the supported
ASP.NET Core MVC architecture so it opens as a single modern VS2022 solution.

BUILD NOTE
----------
The solution file and project references have been cleaned up. This
environment does not have the .NET SDK installed, so a local dotnet build
could not be executed here. Visual Studio will restore Microsoft.Data.SqlClient
and compile the project when opened with the .NET 8 SDK installed.
