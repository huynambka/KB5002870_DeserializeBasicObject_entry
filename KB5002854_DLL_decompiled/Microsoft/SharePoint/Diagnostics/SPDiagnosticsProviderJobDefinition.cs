using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[Guid("0EFBD5B3-2E49-4c35-9CB8-30B8FB3D6BA0")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDiagnosticsProviderJobDefinition : SPJobDefinition
{
	protected SPDiagnosticsProviderJobDefinition()
	{
	}

	protected SPDiagnosticsProviderJobDefinition(string name, SPService service, SPJobLockType lockType)
		: base(name, service, null, lockType)
	{
	}

	protected SPDiagnosticsProviderJobDefinition(string name, SPWebApplication webApplication, SPServer server, SPJobLockType lockType)
		: base(name, webApplication, server, lockType)
	{
	}
}
