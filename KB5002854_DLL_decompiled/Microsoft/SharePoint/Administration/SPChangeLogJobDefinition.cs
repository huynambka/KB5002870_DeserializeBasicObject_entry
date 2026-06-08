using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("FAAB7B01-10C6-4437-8D9C-9E44F993A6FD")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPChangeLogJobDefinition : SPNativeDatabaseJobDefinition
{
	internal const string DefaultName = "job-change-log-expiration";

	public override string DisplayName => SPResource.GetString("TimerJobTitleChangeLog");

	internal override SPJobTypeNative JobType => SPJobTypeNative.ChangeLog;

	public override bool EnableBackup => true;

	public override string Description => SPResource.GetString("ChangeLogJobDescription");

	public SPChangeLogJobDefinition()
	{
	}

	public SPChangeLogJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}
}
