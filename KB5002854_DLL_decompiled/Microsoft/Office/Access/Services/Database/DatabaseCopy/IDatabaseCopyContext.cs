namespace Microsoft.Office.Access.Services.Database.DatabaseCopy;

internal interface IDatabaseCopyContext
{
	IDatabaseServerConfiguration SourceDatabaseServerConfiguration { get; }

	IDatabaseServerConfiguration TargetDatabaseServerConfiguration { get; }

	string DatabaseName { get; }

	string OperationGuid { get; set; }

	string SourceServerName { get; }

	string TargetServerName { get; }
}
