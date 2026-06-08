using System;
using System.Security.Permissions;

namespace Microsoft.Office.Project.PWA;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class MyQueueJobsWebPartPage : PJBaseWebPartPage
{
	public override Guid PageUID => PageGuid.MyJobs;
}
