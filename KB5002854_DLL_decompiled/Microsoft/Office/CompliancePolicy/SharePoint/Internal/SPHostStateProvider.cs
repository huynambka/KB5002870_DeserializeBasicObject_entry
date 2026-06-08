using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPHostStateProvider : HostStateProvider
{
	private SPJobState jobState;

	public SPHostStateProvider(SPJobState jobState)
	{
		if (jobState == null)
		{
			throw new ArgumentNullException("jobState");
		}
		this.jobState = jobState;
	}

	public override bool IsShuttingDown()
	{
		return jobState.ShouldStop;
	}
}
