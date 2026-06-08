using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("7A8F700B-5D72-4478-AC34-1A9B5337BE7B")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRequestManagementService : SPService
{
	public override string DisplayName => SPResource.GetString("RequestManagementServiceDisplayName");

	public override string TypeName => SPResource.GetString("RequestManagementServiceTypeName");

	public override string Description => SPResource.GetString("RequestManagementServiceDescription");

	public override bool Hidden => false;

	public SPRequestManagementService()
	{
	}

	public SPRequestManagementService(string name, SPFarm farm)
		: base(name, farm)
	{
	}

	public override void Provision()
	{
		ULS.SendTraceTag(1120156u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Request Management Service is being provisioned");
		base.Provision();
	}

	public override void Unprovision()
	{
		ULS.SendTraceTag(1120157u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Request Management Service is being unprovisioned");
		base.Unprovision();
	}
}
