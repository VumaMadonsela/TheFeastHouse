# thefeasthouse-master
# TheFeastHouse
The Feast House Recruitment Portal streamlines job applications, enabling candidates to apply, track progress, and complete interviews while admins manage vacancies and evaluate applicants

#🏠 The Feast House Recruitment Portal

The Feast House Recruitment Portal is a web-based recruitment management system that connects candidates with employers in an organized, efficient, and transparent way. It streamlines every step  from job posting to candidate interviews  into one intuitive platform.

#🚀 Features

User Registration & Authentication
Secure account creation and login for both candidates and administrators.

Job Applications
Candidates can browse open positions, apply, and upload required documents.

Application Tracking
Real-time status tracking with progress indicators for every stage of the recruitment process.

Video Interview Integration
Admins can request and view candidate interview videos directly from the dashboard.

Quiz & Interview Scheduling
Automatic quiz invitations, interview scheduling, and meeting link generation.

Admin Dashboard
Manage job posts, view applications, invite candidates to quizzes/interviews, and track all application progress.

#🧠 Technologies Used

Frontend: ASP.NET MVC 5, Razor Views, Bootstrap 5

Backend: C#, Entity Framework 6

Database: Azure SQL Database / Local SQL Server

Storage: Azure Blob Storage (for video uploads)

Authentication: Microsoft Entra ID / Forms Authentication

Version Control: Git & GitHub

#⚙️ Installation and Setup
1️⃣ Clone the Repository
git clone https://github.com/VumaMadonsela/TheFeastHouse.git
cd TheFeastHouse

2️⃣ Configure Database Connection

Edit your Web.config file:

<connectionStrings>
  <add name="_2025Grp005.Models.Db"
       connectionString="Server=tcp:your-server.database.windows.net,1433;
                         Initial Catalog=your-database;
                         Encrypt=True;
                         TrustServerCertificate=False;
                         Authentication=Active Directory Default;"
       providerName="System.Data.SqlClient" />
</connectionStrings>

3️⃣ Run the Application

Open the project in Visual Studio

Build the solution

Press Ctrl + F5 to run the project

👩‍💼 Admin Account (Default)
Role	Email	Password
Administrator	admin@gmail.com	Admin@123

Admins can post jobs, review applicants, and schedule interviews.

🧩 Common Errors & Fixes
Issue	Cause	Fix
“Login failed for user”	Incorrect SQL connection	Verify Azure or local SQL connection string
“Foreign key constraint error”	Missing roles	Ensure Roles table contains Admin/User roles
“Cannot connect to server”	Firewall or region policy	Allow Azure IP or enable public access to DB
📦 Deployment

The app can be deployed directly to Azure App Service:

Right-click the project → Publish

Choose Azure App Service

Select your resource group & database

Deploy 🚀

📜 License

This project is for educational and professional demonstration purposes under the MIT License.

Would you like me to tailor this README for academic submission (e.g. include group number, student ID, and brief project objective paragraph at the top)? That would make it perfect for WIL or EAPD module submissions.
