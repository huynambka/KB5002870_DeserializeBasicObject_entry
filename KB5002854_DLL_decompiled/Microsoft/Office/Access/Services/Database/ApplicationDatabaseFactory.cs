namespace Microsoft.Office.Access.Services.Database;

internal class ApplicationDatabaseFactory
{
	internal static IApplicationDatabase Create(IDatabase database, DatabaseContext databaseContext)
	{
		switch (databaseContext.PackageType)
		{
		case "Access":
		case "AccessLocked":
			return new AccessDatabase(databaseContext, (SqlDatabase)database);
		case "Alchemy":
			return new AlchemyDatabase(databaseContext, (SqlDatabase)database);
		default:
			return new BlankDatabase(databaseContext, database);
		}
	}
}
