using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHealthAnalysisRuleAutomaticExecutionParameters
{
	public SPHealthCheckSchedule Schedule { get; set; }

	public Type ServiceType { get; set; }

	public SPHealthCheckScope Scope { get; set; }

	public bool RepairAutomatically { get; set; }

	public SPHealthAnalysisRuleAutomaticExecutionParameters()
	{
		RepairAutomatically = false;
	}
}
