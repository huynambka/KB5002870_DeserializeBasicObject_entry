using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C43 RID: 3139
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPSqlLatencyUsageDefinition : SPUsageProvider
	{
		// Token: 0x060086F2 RID: 34546 RVA: 0x003BF8F0 File Offset: 0x003BDAF0
		public SPSqlLatencyUsageDefinition()
		{
			int[] array = new int[5];
			this.LatencyThreshold = array;
			base..ctor();
		}

		// Token: 0x060086F3 RID: 34547 RVA: 0x003BF918 File Offset: 0x003BDB18
		public SPSqlLatencyUsageDefinition(SPFarm farm)
		{
			int[] array = new int[5];
			this.LatencyThreshold = array;
			base..ctor(farm);
		}

		// Token: 0x1700282D RID: 10285
		// (get) Token: 0x060086F4 RID: 34548 RVA: 0x003BF941 File Offset: 0x003BDB41
		public override string TableName
		{
			get
			{
				return "SqlLatencyData";
			}
		}

		// Token: 0x1700282E RID: 10286
		// (get) Token: 0x060086F5 RID: 34549 RVA: 0x003BF948 File Offset: 0x003BDB48
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("DataSource", SqlDbType.NVarChar, 100),
						new SPColumnDefinition("InitialCatalog", SqlDbType.NVarChar, 100),
						new SPColumnDefinition("UserID", SqlDbType.NVarChar, 100),
						new SPColumnDefinition("Count", SqlDbType.Int),
						new SPColumnDefinition("StartTime", SqlDbType.DateTime),
						new SPColumnDefinition("EndTime", SqlDbType.DateTime),
						new SPColumnDefinition("Exceptions", SqlDbType.Int),
						new SPColumnDefinition("Percentile50", SqlDbType.Int),
						new SPColumnDefinition("Percentile75", SqlDbType.Int),
						new SPColumnDefinition("Percentile90", SqlDbType.Int),
						new SPColumnDefinition("Percentile95", SqlDbType.Int),
						new SPColumnDefinition("Percentile99", SqlDbType.Int),
						new SPColumnDefinition("MaxLatency", SqlDbType.Int),
						new SPColumnDefinition("ConnectionExceptions", SqlDbType.Int),
						new SPColumnDefinition("ConnectionPercentile50", SqlDbType.Int),
						new SPColumnDefinition("ConnectionPercentile75", SqlDbType.Int),
						new SPColumnDefinition("ConnectionPercentile90", SqlDbType.Int),
						new SPColumnDefinition("ConnectionPercentile95", SqlDbType.Int),
						new SPColumnDefinition("ConnectionPercentile99", SqlDbType.Int),
						new SPColumnDefinition("ConnectionMaxLatency", SqlDbType.Int)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x1700282F RID: 10287
		// (get) Token: 0x060086F6 RID: 34550 RVA: 0x003BFAD0 File Offset: 0x003BDCD0
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPSqlLatencyUsageEntry);
			}
		}

		// Token: 0x17002830 RID: 10288
		// (get) Token: 0x060086F7 RID: 34551 RVA: 0x003BFADC File Offset: 0x003BDCDC
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSqlLatencyUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17002831 RID: 10289
		// (get) Token: 0x060086F8 RID: 34552 RVA: 0x003BFAEE File Offset: 0x003BDCEE
		public static SPSqlLatencyUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPSqlLatencyUsageDefinition>();
			}
		}

		// Token: 0x060086F9 RID: 34553 RVA: 0x003BFAF5 File Offset: 0x003BDCF5
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPSqlLatencyUsageEntry(value);
		}

		// Token: 0x04004BD5 RID: 19413
		private const string ProviderName = "SqlLatencyData";

		// Token: 0x04004BD6 RID: 19414
		private List<SPColumnDefinition> m_Columns;

		// Token: 0x04004BD7 RID: 19415
		[Persisted]
		public int PingInterval = 5;

		// Token: 0x04004BD8 RID: 19416
		[Persisted]
		public int FailureThreshold;

		// Token: 0x04004BD9 RID: 19417
		[Persisted]
		public int[] LatencyThreshold;
	}
}
