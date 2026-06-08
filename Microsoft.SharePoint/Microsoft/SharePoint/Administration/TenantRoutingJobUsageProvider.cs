using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C51 RID: 3153
	[Guid("43FA678B-D819-4B6B-8055-3FF98A1A2950")]
	public sealed class TenantRoutingJobUsageProvider : SPUsageProvider
	{
		// Token: 0x060087FC RID: 34812 RVA: 0x003C23A5 File Offset: 0x003C05A5
		public TenantRoutingJobUsageProvider()
		{
		}

		// Token: 0x060087FD RID: 34813 RVA: 0x003C23AD File Offset: 0x003C05AD
		public TenantRoutingJobUsageProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x170028A5 RID: 10405
		// (get) Token: 0x060087FE RID: 34814 RVA: 0x003C23B8 File Offset: 0x003C05B8
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("JobName", SqlDbType.NVarChar, 255),
						new SPColumnDefinition("DatabaseName", SqlDbType.NVarChar, 255),
						new SPColumnDefinition("TenantType", SqlDbType.TinyInt),
						new SPColumnDefinition("TotalTenantsCount", SqlDbType.Int),
						new SPColumnDefinition("BatchSize", SqlDbType.Int),
						new SPColumnDefinition("ProcessedTenantsCount", SqlDbType.Int),
						new SPColumnDefinition("SuccessCount", SqlDbType.Int),
						new SPColumnDefinition("NeedsRepairCount", SqlDbType.Int),
						new SPColumnDefinition("StartTenantIdCursor", SqlDbType.Int),
						new SPColumnDefinition("EndTenantIdCursor", SqlDbType.Int),
						new SPColumnDefinition("TimeTakenInMs", SqlDbType.BigInt),
						new SPColumnDefinition("TenantTypeEx", SqlDbType.Int),
						new SPColumnDefinition("GridDBId", SqlDbType.Int)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x170028A6 RID: 10406
		// (get) Token: 0x060087FF RID: 34815 RVA: 0x003C24CD File Offset: 0x003C06CD
		public override string TableName
		{
			get
			{
				return "TenantRoutingJobUsage";
			}
		}

		// Token: 0x170028A7 RID: 10407
		// (get) Token: 0x06008800 RID: 34816 RVA: 0x003C24D4 File Offset: 0x003C06D4
		public override bool ProvisionSchema
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170028A8 RID: 10408
		// (get) Token: 0x06008801 RID: 34817 RVA: 0x003C24D7 File Offset: 0x003C06D7
		public override Type UsageEntryType
		{
			get
			{
				return typeof(TenantRoutingJobUsageEntry);
			}
		}

		// Token: 0x170028A9 RID: 10409
		// (get) Token: 0x06008802 RID: 34818 RVA: 0x003C24E3 File Offset: 0x003C06E3
		public override bool Hidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170028AA RID: 10410
		// (get) Token: 0x06008803 RID: 34819 RVA: 0x003C24E6 File Offset: 0x003C06E6
		public override string Description
		{
			get
			{
				return "Definition of usage fields for TenantRoutingJobs runs";
			}
		}

		// Token: 0x06008804 RID: 34820 RVA: 0x003C24ED File Offset: 0x003C06ED
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new TenantRoutingJobUsageEntry(value);
		}

		// Token: 0x06008805 RID: 34821 RVA: 0x003C24F8 File Offset: 0x003C06F8
		public static void EnsureUsageProvider()
		{
			TenantRoutingJobUsageProvider local = SPUsageDefinition.GetLocal<TenantRoutingJobUsageProvider>();
			if (null != local)
			{
				local.Enabled = true;
				local.Update();
			}
		}

		// Token: 0x04004C4E RID: 19534
		internal const string s_TableName = "TenantRoutingJobUsage";

		// Token: 0x04004C4F RID: 19535
		private List<SPColumnDefinition> m_Columns;
	}
}
