using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C4D RID: 3149
	[Guid("06664795-369D-4730-80FD-E267D1187AD0")]
	[Obsolete("Use SPUsageSolutionSandboxResourceMeasureProvider instead.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUsageUserCodeRequestsMonitoredData : SPUsageProvider
	{
		// Token: 0x060087AC RID: 34732 RVA: 0x003C1767 File Offset: 0x003BF967
		public SPUsageUserCodeRequestsMonitoredData()
		{
		}

		// Token: 0x060087AD RID: 34733 RVA: 0x003C176F File Offset: 0x003BF96F
		public SPUsageUserCodeRequestsMonitoredData(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17002880 RID: 10368
		// (get) Token: 0x060087AE RID: 34734 RVA: 0x003C1778 File Offset: 0x003BF978
		public override string TableName
		{
			get
			{
				return "SandboxedRequestsMonitoredData";
			}
		}

		// Token: 0x17002881 RID: 10369
		// (get) Token: 0x060087AF RID: 34735 RVA: 0x003C1780 File Offset: 0x003BF980
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("UsagePID", SqlDbType.Int),
						new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("SolutionId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("SolutionHash", SqlDbType.NVarChar, 44),
						new SPColumnDefinition("RequestId", SqlDbType.Int),
						new SPColumnDefinition("WorkerPID", SqlDbType.Int),
						new SPColumnDefinition("ProxyPID", SqlDbType.Int),
						new SPColumnDefinition("PercentProcessorTime", SqlDbType.Float),
						new SPColumnDefinition("ProcessVirtualBytes", SqlDbType.Float),
						new SPColumnDefinition("ProcessHandleCount", SqlDbType.Float),
						new SPColumnDefinition("ProcessThreadCount", SqlDbType.Float),
						new SPColumnDefinition("ProcessIOBytes", SqlDbType.Float),
						new SPColumnDefinition("CPUExecutionTime", SqlDbType.Float),
						new SPColumnDefinition("ProcessCPUCycles", SqlDbType.Float),
						new SPColumnDefinition("AbnormalProcessTerminationCount", SqlDbType.Float),
						new SPColumnDefinition("CriticalExceptionCount", SqlDbType.Float),
						new SPColumnDefinition("UnhandledExceptionCount", SqlDbType.Float),
						new SPColumnDefinition("UnresponsiveprocessCount", SqlDbType.Float)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x17002882 RID: 10370
		// (get) Token: 0x060087B0 RID: 34736 RVA: 0x003C18E2 File Offset: 0x003BFAE2
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPUsageUserCodeRequestsMonitoredDataEntry);
			}
		}

		// Token: 0x17002883 RID: 10371
		// (get) Token: 0x060087B1 RID: 34737 RVA: 0x003C18EE File Offset: 0x003BFAEE
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPUsageUserCodeRequestsMonitoredDataDescription", new object[0]);
			}
		}

		// Token: 0x060087B2 RID: 34738 RVA: 0x003C1900 File Offset: 0x003BFB00
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPUsageUserCodeRequestsMonitoredDataEntry(value);
		}

		// Token: 0x04004C22 RID: 19490
		private List<SPColumnDefinition> m_Columns;
	}
}
