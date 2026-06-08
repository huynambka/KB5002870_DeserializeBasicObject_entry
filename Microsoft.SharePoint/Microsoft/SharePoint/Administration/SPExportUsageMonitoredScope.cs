using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200181E RID: 6174
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPExportUsageMonitoredScope : SPResourceBudget
	{
		// Token: 0x0600FF23 RID: 65315 RVA: 0x006468C8 File Offset: 0x00644AC8
		public SPExportUsageMonitoredScope(string name, Guid siteId, ExportObject obj)
			: base(name, TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(500),
				new SPExecutionTimeCounter(2147483647U)
			})
		{
			this.m_Obj = obj;
			this.m_SiteId = siteId;
			this.m_UsageEntry = new SPExportUsageEntry();
		}

		// Token: 0x0600FF24 RID: 65316 RVA: 0x0064691C File Offset: 0x00644B1C
		protected override void OnDisposing()
		{
			try
			{
				this.m_UsageEntry.SiteId = this.m_SiteId;
				this.m_UsageEntry.WebId = this.m_Obj.ParentWebId;
				this.m_UsageEntry.Id = this.m_Obj.Id;
				this.m_UsageEntry.Url = this.m_Obj.Url;
				this.m_UsageEntry.ObjectType = this.m_Obj.ObjectType.ToString();
				ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = base.GetMonitor<SPExecutionTimeCounter>();
				this.m_UsageEntry.Duration = Convert.ToInt64(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
				ispscopedPerformanceMonitor = base.GetMonitor<SPSqlQueryCounter>();
				this.m_UsageEntry.QueryCount = Convert.ToInt16(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
				this.m_UsageEntry.SqlDuration = ((SPSqlQueryCounter)ispscopedPerformanceMonitor).TotalDuration;
				SPUsageManager local = SPUsageManager.Local;
				if (local != null)
				{
					local.LogUsage(this.m_UsageEntry);
				}
				this.m_UsageEntry = null;
				base.OnDisposing();
			}
			catch
			{
			}
		}

		// Token: 0x04009D62 RID: 40290
		private Guid m_SiteId;

		// Token: 0x04009D63 RID: 40291
		private ExportObject m_Obj;

		// Token: 0x04009D64 RID: 40292
		private SPExportUsageEntry m_UsageEntry;
	}
}
