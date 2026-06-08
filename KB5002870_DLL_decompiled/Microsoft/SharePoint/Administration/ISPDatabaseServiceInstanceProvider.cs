namespace Microsoft.SharePoint.Administration;

public interface ISPDatabaseServiceInstanceProvider
{
	SPDatabaseServiceInstancePair GetServiceInstances(string databaseName, SPDatabaseServiceInstance databaseServiceInstance, SPDatabaseServiceInstance databaseFailoverServiceInstance);
}
