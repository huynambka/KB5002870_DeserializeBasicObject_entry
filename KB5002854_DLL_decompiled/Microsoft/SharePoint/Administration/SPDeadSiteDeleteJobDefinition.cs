using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("FD47A09D-3F2F-4ec3-AD2B-A295F521F737")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPDeadSiteDeleteJobDefinition : SPNativeDatabaseJobDefinition
{
	internal const string DefaultName = "job-dead-site-delete";

	public override string DisplayName => SPResource.GetString("TimerJobTitleDeadSiteDelete");

	internal override SPJobTypeNative JobType => SPJobTypeNative.DeadSiteDelete;

	public override bool EnableBackup => true;

	public SPDeadSiteDeleteJobDefinition()
	{
	}

	public SPDeadSiteDeleteJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}
}
