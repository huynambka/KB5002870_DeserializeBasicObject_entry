namespace Microsoft.Office.Access.Services.Database;

internal static class SqlServerFactory
{
	internal static IServer Create(IDatabaseServerConfiguration configuration, SecureSqlConnection connection = null)
	{
		using SqlServer sqlServer = new SqlServer(configuration, connection);
		if (DataHost.ServerIsSQLAzure(sqlServer.Connection))
		{
			if (DataHost.IsSterlingServer(sqlServer.Name))
			{
				return new SterlingServer(configuration, connection);
			}
			return new SqlAzureServer(configuration, connection);
		}
		return new SqlServer(configuration, connection);
	}
}
