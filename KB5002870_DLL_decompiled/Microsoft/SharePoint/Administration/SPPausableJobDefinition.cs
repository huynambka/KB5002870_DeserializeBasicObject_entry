using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("6F71653C-737A-41F9-98AD-10958A2E412E")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPPausableJobDefinition : SPJobDefinition
{
	protected SPPausableJobDefinition()
	{
	}

	internal SPPausableJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
		: base(name, service, server, lockType)
	{
	}

	internal SPPausableJobDefinition(string name, SPWebApplication webApplication, SPServer server, SPJobLockType lockType)
		: base(name, webApplication, server, lockType)
	{
	}

	public abstract void Execute(SPJobState jobState);

	public sealed override void Execute(Guid targetInstanceId)
	{
		throw new NotImplementedException();
	}
}
