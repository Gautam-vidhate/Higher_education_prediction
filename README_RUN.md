Run instructions for Higher Education Access Prediction web app

Goal: Run the ASP.NET Web Forms site locally in your browser using IIS Express (Visual Studio) and LocalDB for the database.

1) Prerequisites
- Windows with Visual Studio 2015+ (Community or higher) installed (for Web Forms/IIS Express support).
- .NET Framework 4.5.2 developer targeting pack (Visual Studio usually provides this).
- Optional: SQL Server Management Studio (SSMS) or sqlcmd for running SQL scripts.

2) Prepare the database using LocalDB (recommended)
- We updated `Web.config` to use LocalDB by default. The connection string `Password` points to `(localdb)\MSSQLLocalDB` and database `higher_edu`.
- To create the database and load schema/data, run the prepared PowerShell script (from project root):

  # Open PowerShell as Administrator if you need elevated privileges
  cd "<project-root>"
  .\scripts\setup-localdb.ps1

- If `sqlcmd` or `Invoke-Sqlcmd` is available, the script will use it to run `Database/data.sql` against LocalDB. Otherwise open `Database/data.sql` in SSMS and run it.

3) Run the site in Visual Studio
- Open `Project.sln` in Visual Studio.
- Set the website project as the startup project (right-click → Set as StartUp Project).
- Press F5 (Start Debugging) or Ctrl+F5 (Start Without Debugging).
- Visual Studio will start IIS Express and open the app in your browser.

4) Verify HealthCheck
- In the browser, visit http://localhost:PORT/HealthCheck.aspx (use the port Visual Studio shows). The page should display database connectivity and trainingdata row count.

5) Troubleshooting
- If the database connection fails, confirm LocalDB is installed: run `sqllocaldb i` in PowerShell.
- If `setup-localdb.ps1` fails because `sqlcmd`/`Invoke-Sqlcmd` is not available, install SQL Server tools or run `Database/data.sql` manually in SSMS.
- If the app fails to start due to missing assemblies, ensure .NET Framework developer packs are installed.

If you want, I can:
- Revert the `Web.config` change or make the LocalDB connection conditional.
- Create an SSMS-compatible .bak or direct instructions tuned to your SQL instance (e.g., .\SQLEXPRESS).
- Add a short batch file to launch Visual Studio with the solution (or run IIS Express manually).

Tell me which of the above you'd like me to automate next.
