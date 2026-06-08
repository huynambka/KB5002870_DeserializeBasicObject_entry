using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Analytics;

[Guid("0E6FDD64-91E3-4972-A1B8-34552269F839")]
[Obsolete("UsageProcessingJobDefinition is no longer supported.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UsageProcessingJobDefinition : SPJobDefinition
{
	public static SPSchedule PreferredSchedule => SPSchedule.FromString("every 15 minutes between 0 and 59");

	public static string PreferredName => "PortalAnalyticsDataProcessingJob";

	public UsageProcessingJobDefinition()
	{
	}

	public UsageProcessingJobDefinition(SPService portalService)
		: this(PreferredName, portalService)
	{
	}

	public UsageProcessingJobDefinition(string name, SPService portalService)
		: base(name, portalService, (SPServer)null, (SPJobLockType)0)
	{
	}
}
