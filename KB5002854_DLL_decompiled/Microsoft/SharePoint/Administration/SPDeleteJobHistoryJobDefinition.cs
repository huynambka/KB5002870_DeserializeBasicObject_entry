using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("508C28DD-D6A7-4883-B7F7-2BAC2655338A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDeleteJobHistoryJobDefinition : SPFirstAvailableServiceJobDefinition
{
	internal const string DefaultName = "job-delete-job-history";

	[Persisted]
	private double m_daysToKeepHistory = 3.0;

	[Persisted]
	private long m_tableRowCountThreshold = 2000000L;

	public override string DisplayName => SPResource.GetString("DeleteJobHistoryJobTitle");

	public double DaysToKeepHistory
	{
		get
		{
			return m_daysToKeepHistory;
		}
		set
		{
			m_daysToKeepHistory = value;
		}
	}

	public long TableRowCountThreshold
	{
		get
		{
			return m_tableRowCountThreshold;
		}
		set
		{
			m_tableRowCountThreshold = value;
		}
	}

	public override string Description => SPResource.GetString("DeleteJobHistoryDescription");

	public SPDeleteJobHistoryJobDefinition()
	{
	}

	internal SPDeleteJobHistoryJobDefinition(string name, SPService service)
		: base(name, service)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		if (!SPGlobal.IsSPO)
		{
			DateTime deleteBeforeDate = DateTime.UtcNow.AddDays(DaysToKeepHistory * -1.0);
			SPTimerStore.DeleteOldJobHistory(deleteBeforeDate);
		}
		else
		{
			SPTimerStore.DeleteOldJobHistoryByRows(TableRowCountThreshold);
		}
	}
}
