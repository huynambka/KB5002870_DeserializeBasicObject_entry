using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

[Guid("B2C62D5D-6005-40d9-B7D5-548CE49C909A")]
[SupportedServiceApplication("34E1ED51-EE5B-4d0c-ADAC-7391B7D82C43", "1.0.0.0", typeof(SPSubscriptionSettingsServiceProxy))]
internal sealed class SPSubscriptionSettingsServiceProxy : SPIisWebServiceProxy
{
	public override string TypeName => SPResource.GetString("SubscriptionSettingsServiceProxyTypeName");

	public SPSubscriptionSettingsServiceProxy()
	{
	}

	public SPSubscriptionSettingsServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
	}

	internal SPSubscriptionSettingsServiceProxy(SPFarm farm)
		: base(farm)
	{
	}
}
