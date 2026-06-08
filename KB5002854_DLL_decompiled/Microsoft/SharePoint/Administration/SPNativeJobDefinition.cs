using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class SPNativeJobDefinition : SPJobDefinition
{
	internal abstract SPJobTypeNative JobType { get; }

	public SPNativeJobDefinition()
	{
	}

	public SPNativeJobDefinition(string name, SPWebApplication webApplication, SPServer server, SPJobLockType lockType)
		: base(name, webApplication, server, lockType)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		using SPRequest sPRequest = SPFarm.Request;
		sPRequest.DispatchTimerJob((int)JobType, base.WebApplication.Id, (int)base.LockType, Guid.Empty, null, null, null, null);
	}
}
