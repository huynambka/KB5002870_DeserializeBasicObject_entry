namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal interface ICopyManagerFactory
{
	ICopyManager Create(IDatabaseServerConfiguration databaseServerConfiguration);
}
