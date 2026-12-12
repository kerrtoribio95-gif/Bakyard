# Backyard Mech

ASP.NET Core 8 and SQL Server application prepared for MonsterASP.NET Git deployment.

This deployment source has no startup database seeder. Restore a prepared Backyard Mech SQL Server database before starting the app; an empty database will not work. Set `ConnectionStrings__DefaultConnection` in the host's website environment settings, not in this repository.

On startup, `HostedSchemaUpgrade` adds the payment receipt and odometer correction columns when they are missing. It does not create demo users or data.

For MonsterASP.NET, select **Build .NET app** and the root `Backyard_Mech.csproj` in Git deploy. On the free plan, use **Pull latest** and **Build & publish** after pushing changes.

Keep database backups, connection strings, passwords, and local configuration files out of GitHub.
