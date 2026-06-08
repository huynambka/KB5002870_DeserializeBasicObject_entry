namespace Microsoft.SharePoint.Administration;

internal sealed class SPAdminConfigDataCollection : SPPersistedChildCollection<SPAdminConfigData>
{
	public SPAdminConfigDataCollection(SPPersistedObject parent)
		: base(parent)
	{
	}
}
