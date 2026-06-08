using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

[Guid("8C6CA55C-C577-4c56-B5FC-9B7873B0D7DF")]
internal sealed class SPSubscriptionSettingsService : SPIisWebService
{
	public override string TypeName => SPResource.GetString("SubscriptionSettingsServiceTypeName");

	public override string Description => SPResource.GetString("SubscriptionSettingsServiceDescription");

	public SPSubscriptionSettingsService()
	{
	}

	internal SPSubscriptionSettingsService(string name, SPFarm farm)
		: base(farm)
	{
	}
}
