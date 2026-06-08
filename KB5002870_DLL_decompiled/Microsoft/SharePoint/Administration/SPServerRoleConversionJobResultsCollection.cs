namespace Microsoft.SharePoint.Administration;

internal sealed class SPServerRoleConversionJobResultsCollection : SPPersistedChildCollection<SPServerRoleConversionJobResults>
{
	public SPServerRoleConversionJobResultsCollection(SPPersistedObject parent)
		: base(parent)
	{
	}
}
