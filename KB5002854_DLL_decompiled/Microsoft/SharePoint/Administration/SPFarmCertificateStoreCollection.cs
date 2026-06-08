namespace Microsoft.SharePoint.Administration;

internal sealed class SPFarmCertificateStoreCollection : SPPersistedTypeCollection<SPCertificateStore>
{
	internal SPFarmCertificateStoreCollection(SPFarm farm)
		: base(farm)
	{
	}
}
