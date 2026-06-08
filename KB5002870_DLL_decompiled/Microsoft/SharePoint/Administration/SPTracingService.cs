using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("1D5BAFE6-12C0-4100-8641-494EEAB64F20")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTracingService : SPWindowsService
{
	public override string TypeName => SPResource.GetString("TracingServiceInstanceTypeName");

	public override string Description => SPResource.GetString("TracingServiceDescription");

	public override string DisplayName => SPResource.GetString("TracingServiceDisplayName");

	public override bool Hidden => true;

	public SPTracingService()
	{
	}

	public SPTracingService(SPFarm farm)
		: base(SPConstants.TraceServiceName, farm)
	{
		base.ProcessIdentity.IsCredentialUpdateEnabled = false;
		AutoProvision = true;
	}
}
