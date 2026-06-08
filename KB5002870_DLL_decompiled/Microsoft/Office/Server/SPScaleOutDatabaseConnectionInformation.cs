namespace Microsoft.Office.Server;

internal class SPScaleOutDatabaseConnectionInformation
{
	public string ConnectionString { get; private set; }

	public bool IsSqlAzure { get; private set; }

	public SPScaleOutDatabaseConnectionInformation(string connectionString, bool isSqlAzure)
	{
		ConnectionString = connectionString;
		IsSqlAzure = isSqlAzure;
	}
}
