using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("A52D9C20-97D9-4267-BC4A-58E42FB3557D")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPServiceJobDefinition : SPPausableJobDefinition
{
	protected SPServiceJobDefinition()
	{
	}

	protected SPServiceJobDefinition(string name, SPService service)
		: base(name, service, null, SPJobLockType.None)
	{
	}
}
