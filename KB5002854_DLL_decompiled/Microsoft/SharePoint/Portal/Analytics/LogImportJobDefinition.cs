using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Analytics;

[Guid("7BC36078-D891-4627-A948-4BA17E9A74E8")]
[Obsolete("LogImportJobDefinition is no longer supported.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class LogImportJobDefinition : SPJobDefinition
{
	public static SPSchedule PreferredSchedule => SPSchedule.FromString("daily between 00:15:00 and 02:15:00");

	public static string PreferredName => "PortalAnalyticsLogImportJob";

	public LogImportJobDefinition()
	{
	}

	public LogImportJobDefinition(SPService service)
		: this(PreferredName, service)
	{
	}

	public LogImportJobDefinition(string name, SPService service)
		: base(name, service, (SPServer)null, (SPJobLockType)0)
	{
	}
}
