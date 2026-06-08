namespace Microsoft.SharePoint.Administration;

internal sealed class SPFarmProcessIdentityCollection : SPPersistedTypeCollection<SPProcessIdentity>
{
	internal SPFarmProcessIdentityCollection(SPFarm farm)
		: base(farm)
	{
	}
}
