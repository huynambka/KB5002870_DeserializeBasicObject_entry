using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("b5266d43-2ac5-4994-944b-8cdfe8763663")]
internal sealed class SPMarketplaceWebServiceProxy : SPServiceProxy
{
	public override string TypeName => SPResource.GetString(CultureInfo.CurrentCulture, "MarketplaceWebServiceProxyTypeName");

	public SPMarketplaceWebServiceProxy()
	{
	}

	public SPMarketplaceWebServiceProxy(string name, SPFarm farm)
		: base(name, farm)
	{
	}
}
