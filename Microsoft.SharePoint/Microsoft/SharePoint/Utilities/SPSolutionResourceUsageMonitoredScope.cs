using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200207B RID: 8315
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPSolutionResourceUsageMonitoredScope : SPMonitoredScope
	{
		// Token: 0x06014721 RID: 83745 RVA: 0x007EAF8C File Offset: 0x007E918C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPSolutionResourceUsageMonitoredScope(string name, uint maximumExecutionTime, Guid siteId, Guid solutionId, params ISPScopedPerformanceMonitor[] monitors)
			: base(false, ULSCat.msoulscat_WSS_UserCode, TraceSeverity.Medium, name, true, true, true, null, monitors)
		{
			this.m_ExecutionTime.MaximumValue = maximumExecutionTime;
			this.m_SiteId = siteId;
			this.m_SolutionId = solutionId;
		}

		// Token: 0x06014722 RID: 83746 RVA: 0x007EAFCC File Offset: 0x007E91CC
		public SPSolutionResourceUsageMonitoredScope(string name, uint maximumExecutionTime, Guid siteId, Guid solutionId)
			: this(name, maximumExecutionTime, siteId, solutionId, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryTimer()
			})
		{
			this.m_SiteId = siteId;
			this.m_SolutionId = solutionId;
		}

		// Token: 0x06014723 RID: 83747 RVA: 0x007EB003 File Offset: 0x007E9203
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected override void OnDisposing()
		{
			base.OnDisposing();
			this.LogResourceUsage();
		}

		// Token: 0x06014724 RID: 83748 RVA: 0x007EB014 File Offset: 0x007E9214
		private void LogResourceUsage()
		{
			SPUserCodeService local = SPUserCodeService.Local;
			if (local == null)
			{
				return;
			}
			SPResourceMeasureCollection resourceMeasures = local.ResourceMeasures;
			if (resourceMeasures == null)
			{
				return;
			}
			int num = 0;
			foreach (ISPPerformanceMonitor ispperformanceMonitor in base.Monitors)
			{
				ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = (ISPScopedPerformanceMonitor)ispperformanceMonitor;
				SPResourceMeasure spresourceMeasure = resourceMeasures[ispscopedPerformanceMonitor.Name];
				if (!(spresourceMeasure == null))
				{
					SPSolutionResourceUsageLog.LogResourceUsage(new SPSolutionResourceUsageRecord
					{
						SiteId = this.m_SiteId,
						SolutionId = this.m_SolutionId,
						ResourceId = spresourceMeasure.Id,
						StartTime = this.m_ExecutionTime.StartTime,
						EndTime = this.m_ExecutionTime.EndTime,
						SampleCount = 1,
						ResourceUsage = Convert.ToDouble(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture)
					});
					num++;
					if (spresourceMeasure.Name == SPResourceMeasureConstants.SharePointDatabaseQueryTime)
					{
						SPSqlQueryCounter spsqlQueryCounter = ispscopedPerformanceMonitor as SPSqlQueryCounter;
						SPResourceMeasure spresourceMeasure2 = resourceMeasures[SPResourceMeasureConstants.SharePointDatabaseQueryCount];
						if (spsqlQueryCounter != null && spresourceMeasure2 != null)
						{
							SPSolutionResourceUsageLog.LogResourceUsage(new SPSolutionResourceUsageRecord
							{
								SiteId = this.m_SiteId,
								SolutionId = this.m_SolutionId,
								ResourceId = spresourceMeasure2.Id,
								StartTime = this.m_ExecutionTime.StartTime,
								EndTime = this.m_ExecutionTime.EndTime,
								SampleCount = 1,
								ResourceUsage = Convert.ToDouble(spsqlQueryCounter.TotalQueryCount, CultureInfo.InvariantCulture)
							});
							num++;
						}
					}
				}
			}
			if (num > 0)
			{
				SPResourceMeasure spresourceMeasure3 = resourceMeasures[SPResourceMeasureConstants.InvocationCount];
				if (spresourceMeasure3 != null)
				{
					SPSolutionResourceUsageLog.LogResourceUsage(new SPSolutionResourceUsageRecord
					{
						SiteId = this.m_SiteId,
						SolutionId = this.m_SolutionId,
						ResourceId = spresourceMeasure3.Id,
						StartTime = this.m_ExecutionTime.StartTime,
						EndTime = this.m_ExecutionTime.EndTime,
						SampleCount = 1,
						ResourceUsage = 1.0
					}, true);
					return;
				}
				ULS.SendTraceTag(1986619497U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Required internal resource {0} missing from SPResourceMeasureCollection", new object[] { SPResourceMeasureConstants.InvocationCount });
			}
		}

		// Token: 0x0400D5C8 RID: 54728
		private Guid m_SiteId;

		// Token: 0x0400D5C9 RID: 54729
		private Guid m_SolutionId;
	}
}
