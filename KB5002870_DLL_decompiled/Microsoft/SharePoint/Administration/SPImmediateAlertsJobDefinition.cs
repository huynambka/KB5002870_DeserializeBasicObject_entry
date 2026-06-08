using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("2CEB49D6-9C62-4357-BD1A-B0F7B860D354")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPImmediateAlertsJobDefinition : SPNativeDatabaseJobDefinition
{
	internal const string DefaultName = "job-immediate-alerts";

	public override string DisplayName => SPResource.GetString("TimerJobTitleImmediateAlerts");

	internal override SPJobTypeNative JobType => SPJobTypeNative.Min;

	public override bool EnableBackup => true;

	public override string Description => SPResource.GetString("TimerJobTitleImmediateDescription");

	public SPImmediateAlertsJobDefinition()
	{
	}

	public SPImmediateAlertsJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}
}
