using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("09B7B58F-DA9D-401d-9887-2086F5B79A36")]
internal sealed class SPBECWebServiceProxy : SPServiceProxy
{
	public override string TypeName => SPResource.GetString(CultureInfo.CurrentCulture, "BECWebServiceProxyTypeName");

	public SPBECWebServiceProxy()
	{
	}

	public SPBECWebServiceProxy(string name, SPFarm farm)
		: base(name, farm)
	{
	}
}
