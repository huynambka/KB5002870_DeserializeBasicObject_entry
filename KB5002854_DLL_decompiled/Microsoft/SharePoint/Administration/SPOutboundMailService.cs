using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("2F4307E2-69AC-4213-9C71-F12554DE7BC8")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPOutboundMailService : SPService
{
	public override string TypeName => SPResource.GetString("OutgoingEmailServiceInstanceTypeName");

	public override string Description => SPResource.GetString("OutgoingEmailServiceDescription");

	public override bool SystemService => true;

	public SPOutboundMailService()
	{
	}

	public SPOutboundMailService(string name, SPFarm farm)
		: base(name, farm)
	{
	}
}
