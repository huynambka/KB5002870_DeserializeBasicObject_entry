using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("c65eb3e9-c40d-4442-a9d3-b77f1f5e4d06")]
internal sealed class SPOnlineApplicationPrincipalManagementServiceProxy : SPServiceProxy
{
	public override string TypeName => SPResource.GetString(CultureInfo.CurrentCulture, "SPOnlineApplicationPrincipalManagementServiceProxyTypeName");

	public SPOnlineApplicationPrincipalManagementServiceProxy()
	{
	}

	public SPOnlineApplicationPrincipalManagementServiceProxy(string name, SPFarm farm)
		: base(name, farm)
	{
	}
}
