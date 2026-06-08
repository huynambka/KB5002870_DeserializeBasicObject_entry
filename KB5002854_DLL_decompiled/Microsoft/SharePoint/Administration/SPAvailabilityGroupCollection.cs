namespace Microsoft.SharePoint.Administration;

public sealed class SPAvailabilityGroupCollection : SPPersistedChildCollection<SPAvailabilityGroup>
{
	public SPAvailabilityGroupCollection(SPFarm farm)
		: base((SPPersistedObject)farm)
	{
	}
}
