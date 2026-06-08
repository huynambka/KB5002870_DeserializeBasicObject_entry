using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("D4BEAC61-D6CC-4BFA-B448-C59B0800CEC2")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPFirstAvailableServiceJobDefinition : SPPausableJobDefinition
{
	protected SPFirstAvailableServiceJobDefinition()
	{
	}

	protected SPFirstAvailableServiceJobDefinition(string name, SPService service)
		: base(name, service, null, SPJobLockType.Job)
	{
	}
}
