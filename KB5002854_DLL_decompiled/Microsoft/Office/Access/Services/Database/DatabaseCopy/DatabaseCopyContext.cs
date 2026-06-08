using System;

namespace Microsoft.Office.Access.Services.Database.DatabaseCopy;

internal class DatabaseCopyContext : IDatabaseCopyContext
{
	public IDatabaseServerConfiguration SourceDatabaseServerConfiguration { get; private set; }

	public IDatabaseServerConfiguration TargetDatabaseServerConfiguration { get; private set; }

	public string DatabaseName { get; private set; }

	public string OperationGuid { get; set; }

	public string SourceServerName => SourceDatabaseServerConfiguration.ServerName.Split('.')[0];

	public string TargetServerName => TargetDatabaseServerConfiguration.ServerName.Split('.')[0];

	public DatabaseCopyContext(Guid sourceServerReferenceId, Guid targetServerReferenceId, string databaseName)
	{
		SourceDatabaseServerConfiguration = new DatabaseServerConfiguration(sourceServerReferenceId);
		TargetDatabaseServerConfiguration = new DatabaseServerConfiguration(targetServerReferenceId);
		DatabaseName = databaseName;
	}

	public DatabaseCopyContext(IDatabaseServerConfiguration sourceDatabaseServerConfiguration, IDatabaseServerConfiguration targetDatabaseServerConfiguration, string databaseName)
	{
		SourceDatabaseServerConfiguration = sourceDatabaseServerConfiguration;
		TargetDatabaseServerConfiguration = targetDatabaseServerConfiguration;
		DatabaseName = databaseName;
	}
}
