using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

[Guid("BE5FC429-DEE2-488a-BF6F-BA808FDC2C3B")]
internal sealed class SPSubscriptionSettingsServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => SPResource.GetString("SubscriptionSettingsServiceTypeName");

	public SPSubscriptionSettingsServiceInstance()
	{
	}

	internal SPSubscriptionSettingsServiceInstance(string name, SPServer server, SPSubscriptionSettingsService service)
		: base(server, service)
	{
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole && SPServerRole.Application != serverRole)
		{
			return SPServerRole.WebFrontEnd == serverRole;
		}
		return true;
	}
}
