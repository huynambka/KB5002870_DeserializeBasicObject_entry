using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPImportUsageMonitoredScope : SPResourceBudget
{
	private Guid m_SiteId;

	private DeploymentObject m_Obj;

	private SPImportUsageEntry m_UsageEntry;

	public SPImportUsageMonitoredScope(string name, Guid siteId, DeploymentObject obj)
		: base(name, TraceSeverity.Medium, new SPSqlQueryCounter(500), new SPExecutionTimeCounter(2147483647u))
	{
		m_Obj = obj;
		m_SiteId = siteId;
		m_UsageEntry = new SPImportUsageEntry();
	}

	protected override void OnDisposing()
	{
		try
		{
			m_UsageEntry.SiteId = m_SiteId;
			m_UsageEntry.WebId = m_Obj.ParentWebId;
			m_UsageEntry.Id = m_Obj.Id;
			m_UsageEntry.Url = m_Obj.Url;
			m_UsageEntry.ObjectType = m_Obj.ObjectType.ToString();
			ISPScopedPerformanceMonitor iSPScopedPerformanceMonitor = null;
			iSPScopedPerformanceMonitor = GetMonitor<SPExecutionTimeCounter>();
			m_UsageEntry.Duration = Convert.ToInt64(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
			iSPScopedPerformanceMonitor = GetMonitor<SPSqlQueryCounter>();
			m_UsageEntry.QueryCount = Convert.ToInt16(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
			m_UsageEntry.SqlDuration = ((SPSqlQueryCounter)iSPScopedPerformanceMonitor).TotalDuration;
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				local.LogUsage(m_UsageEntry);
			}
			m_UsageEntry = null;
			base.OnDisposing();
		}
		catch
		{
		}
	}
}
