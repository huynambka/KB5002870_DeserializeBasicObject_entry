namespace Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;

internal class DbSessionConfig
{
	internal DbSessionType DbSessionType { get; private set; }

	internal string ConnectionString { get; private set; }

	internal DbSessionConfig(DbSessionType dbSessionType, string connectionString)
	{
		DbSessionType = dbSessionType;
		ConnectionString = connectionString;
	}
}
