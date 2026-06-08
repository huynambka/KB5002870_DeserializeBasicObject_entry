using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("BFADB733-764D-49e3-94C9-CC3BFE92B968")]
internal sealed class SPAzureAccessControlServiceProxy : SPServiceProxy
{
	public override string TypeName => SPResource.GetString(CultureInfo.CurrentCulture, "AzureAccessControlServiceProxyTypeName");

	public SPAzureAccessControlServiceProxy()
	{
	}

	public SPAzureAccessControlServiceProxy(string name, SPFarm farm)
		: base(name, farm)
	{
	}
}
