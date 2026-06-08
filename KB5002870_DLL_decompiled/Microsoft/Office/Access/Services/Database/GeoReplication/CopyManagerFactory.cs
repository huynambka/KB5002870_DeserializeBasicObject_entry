namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal class CopyManagerFactory : ICopyManagerFactory
{
	public ICopyManager Create(IDatabaseServerConfiguration databaseServerConfiguration)
	{
		return new CopyManager(databaseServerConfiguration);
	}
}
