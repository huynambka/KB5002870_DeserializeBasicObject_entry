using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("59E41309-1934-4258-85D7-D7D6F3B1788B")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPServerJobDefinition : SPPausableJobDefinition
{
	protected SPServerJobDefinition()
	{
	}

	protected SPServerJobDefinition(string name, SPServer server)
		: base(name, server.Farm.TimerService, server, SPJobLockType.None)
	{
	}
}
