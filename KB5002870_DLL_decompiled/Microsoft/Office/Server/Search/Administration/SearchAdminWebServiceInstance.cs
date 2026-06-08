using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("971D598E-A535-4d91-AF38-28DA1247EA01")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchAdminWebServiceInstance : SPIisWebServiceInstance
{
	public SearchAdminWebServiceInstance()
	{
	}

	internal SearchAdminWebServiceInstance(string name, SPServer server, SearchAdminWebService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole)
		{
			return 6 == (int)serverRole;
		}
		return true;
	}
}
