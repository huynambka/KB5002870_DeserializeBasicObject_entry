using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200182A RID: 6186
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPImportUsageMonitoredScope : SPResourceBudget
	{
		// Token: 0x0600FFB7 RID: 65463 RVA: 0x006497B4 File Offset: 0x006479B4
		public SPImportUsageMonitoredScope(string name, Guid siteId, DeploymentObject obj)
			: base(name, TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(500),
				new SPExecutionTimeCounter(2147483647U)
			})
		{
			this.m_Obj = obj;
			this.m_SiteId = siteId;
			this.m_UsageEntry = new SPImportUsageEntry();
		}

		// Token: 0x0600FFB8 RID: 65464 RVA: 0x00649808 File Offset: 0x00647A08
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

		// Token: 0x04009DA2 RID: 40354
		private Guid m_SiteId;

		// Token: 0x04009DA3 RID: 40355
		private DeploymentObject m_Obj;

		// Token: 0x04009DA4 RID: 40356
		private SPImportUsageEntry m_UsageEntry;
	}
}
