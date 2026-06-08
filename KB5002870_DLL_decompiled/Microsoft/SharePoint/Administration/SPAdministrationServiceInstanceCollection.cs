namespace Microsoft.SharePoint.Administration;

internal class SPAdministrationServiceInstanceCollection : SPPersistedChildCollection<SPAdministrationServiceInstance>
{
	public SPAdministrationServiceInstanceCollection(SPServer server)
		: base((SPPersistedObject)server)
	{
	}
}
