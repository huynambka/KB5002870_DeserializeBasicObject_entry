using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C50 RID: 3152
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class TenantRoutingJobUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x060087DD RID: 34781 RVA: 0x003C1F78 File Offset: 0x003C0178
		internal TenantRoutingJobUsageEntry()
		{
		}

		// Token: 0x060087DE RID: 34782 RVA: 0x003C1F80 File Offset: 0x003C0180
		internal TenantRoutingJobUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<string>("JobName", out this.m_jobName);
			info.TryGetValue<string>("DatabaseName", out this.m_dbName);
			info.TryGetValue<byte>("TenantType", out this.m_tenantType);
			info.TryGetValue<int>("TotalTenantsCount", out this.m_totalTenantsCount);
			info.TryGetValue<int>("BatchSize", out this.m_batchSize);
			info.TryGetValue<int>("ProcessedTenantsCount", out this.m_processedTenantsCount);
			info.TryGetValue<int>("SuccessCount", out this.m_successCount);
			info.TryGetValue<int>("NeedsRepairCount", out this.m_needsRepairCount);
			info.TryGetValue<int>("StartTenantIdCursor", out this.m_startTenantIdCursor);
			info.TryGetValue<int>("EndTenantIdCursor", out this.m_endTenantIdCursor);
			info.TryGetValue<long>("TimeTakenInMs", out this.m_timeTakenInMs);
			info.TryGetValue<int>("TenantTypeEx", out this.m_tenantTypeEx);
			info.TryGetValue<int>("GridDBId", out this.m_gridDBId);
		}

		// Token: 0x060087DF RID: 34783 RVA: 0x003C2080 File Offset: 0x003C0280
		internal TenantRoutingJobUsageEntry(object[] value)
			: base(value)
		{
			this.m_jobName = (string)value[SPUsageEntry.CommonColumnCount];
			this.m_dbName = (string)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_tenantType = (byte)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_totalTenantsCount = (int)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_batchSize = (int)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_processedTenantsCount = (int)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_successCount = (int)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_needsRepairCount = (int)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_startTenantIdCursor = (int)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_endTenantIdCursor = (int)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_timeTakenInMs = (long)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_tenantTypeEx = (int)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_gridDBId = (int)value[SPUsageEntry.CommonColumnCount + 12];
		}

		// Token: 0x17002897 RID: 10391
		// (get) Token: 0x060087E0 RID: 34784 RVA: 0x003C219A File Offset: 0x003C039A
		public override Type ParentType
		{
			get
			{
				return typeof(TenantRoutingJobUsageProvider);
			}
		}

		// Token: 0x17002898 RID: 10392
		// (get) Token: 0x060087E1 RID: 34785 RVA: 0x003C21A6 File Offset: 0x003C03A6
		// (set) Token: 0x060087E2 RID: 34786 RVA: 0x003C21AE File Offset: 0x003C03AE
		internal string JobName
		{
			get
			{
				return this.m_jobName;
			}
			set
			{
				this.m_jobName = value;
			}
		}

		// Token: 0x17002899 RID: 10393
		// (get) Token: 0x060087E3 RID: 34787 RVA: 0x003C21B7 File Offset: 0x003C03B7
		// (set) Token: 0x060087E4 RID: 34788 RVA: 0x003C21BF File Offset: 0x003C03BF
		internal string DatabaseName
		{
			get
			{
				return this.m_dbName;
			}
			set
			{
				this.m_dbName = value;
			}
		}

		// Token: 0x1700289A RID: 10394
		// (get) Token: 0x060087E5 RID: 34789 RVA: 0x003C21C8 File Offset: 0x003C03C8
		// (set) Token: 0x060087E6 RID: 34790 RVA: 0x003C21D0 File Offset: 0x003C03D0
		internal byte TenantType
		{
			get
			{
				return this.m_tenantType;
			}
			set
			{
				this.m_tenantType = value;
			}
		}

		// Token: 0x1700289B RID: 10395
		// (get) Token: 0x060087E7 RID: 34791 RVA: 0x003C21D9 File Offset: 0x003C03D9
		// (set) Token: 0x060087E8 RID: 34792 RVA: 0x003C21E1 File Offset: 0x003C03E1
		internal int TotalTenantsCount
		{
			get
			{
				return this.m_totalTenantsCount;
			}
			set
			{
				this.m_totalTenantsCount = value;
			}
		}

		// Token: 0x1700289C RID: 10396
		// (get) Token: 0x060087E9 RID: 34793 RVA: 0x003C21EA File Offset: 0x003C03EA
		// (set) Token: 0x060087EA RID: 34794 RVA: 0x003C21F2 File Offset: 0x003C03F2
		internal int BatchSize
		{
			get
			{
				return this.m_batchSize;
			}
			set
			{
				this.m_batchSize = value;
			}
		}

		// Token: 0x1700289D RID: 10397
		// (get) Token: 0x060087EB RID: 34795 RVA: 0x003C21FB File Offset: 0x003C03FB
		// (set) Token: 0x060087EC RID: 34796 RVA: 0x003C2203 File Offset: 0x003C0403
		internal int ProcessedTenantsCount
		{
			get
			{
				return this.m_processedTenantsCount;
			}
			set
			{
				this.m_processedTenantsCount = value;
			}
		}

		// Token: 0x1700289E RID: 10398
		// (get) Token: 0x060087ED RID: 34797 RVA: 0x003C220C File Offset: 0x003C040C
		// (set) Token: 0x060087EE RID: 34798 RVA: 0x003C2214 File Offset: 0x003C0414
		internal int SuccessCount
		{
			get
			{
				return this.m_successCount;
			}
			set
			{
				this.m_successCount = value;
			}
		}

		// Token: 0x1700289F RID: 10399
		// (get) Token: 0x060087EF RID: 34799 RVA: 0x003C221D File Offset: 0x003C041D
		// (set) Token: 0x060087F0 RID: 34800 RVA: 0x003C2225 File Offset: 0x003C0425
		internal int NeedsRepairCount
		{
			get
			{
				return this.m_needsRepairCount;
			}
			set
			{
				this.m_needsRepairCount = value;
			}
		}

		// Token: 0x170028A0 RID: 10400
		// (get) Token: 0x060087F1 RID: 34801 RVA: 0x003C222E File Offset: 0x003C042E
		// (set) Token: 0x060087F2 RID: 34802 RVA: 0x003C2236 File Offset: 0x003C0436
		internal int StartTenantIdCursor
		{
			get
			{
				return this.m_startTenantIdCursor;
			}
			set
			{
				this.m_startTenantIdCursor = value;
			}
		}

		// Token: 0x170028A1 RID: 10401
		// (get) Token: 0x060087F3 RID: 34803 RVA: 0x003C223F File Offset: 0x003C043F
		// (set) Token: 0x060087F4 RID: 34804 RVA: 0x003C2247 File Offset: 0x003C0447
		internal int EndTenantIdCursor
		{
			get
			{
				return this.m_endTenantIdCursor;
			}
			set
			{
				this.m_endTenantIdCursor = value;
			}
		}

		// Token: 0x170028A2 RID: 10402
		// (get) Token: 0x060087F5 RID: 34805 RVA: 0x003C2250 File Offset: 0x003C0450
		// (set) Token: 0x060087F6 RID: 34806 RVA: 0x003C2258 File Offset: 0x003C0458
		internal long TimeTakenInMs
		{
			get
			{
				return this.m_timeTakenInMs;
			}
			set
			{
				this.m_timeTakenInMs = value;
			}
		}

		// Token: 0x170028A3 RID: 10403
		// (get) Token: 0x060087F7 RID: 34807 RVA: 0x003C2261 File Offset: 0x003C0461
		// (set) Token: 0x060087F8 RID: 34808 RVA: 0x003C2269 File Offset: 0x003C0469
		internal int TenantTypeEx
		{
			get
			{
				return this.m_tenantTypeEx;
			}
			set
			{
				this.m_tenantTypeEx = value;
			}
		}

		// Token: 0x170028A4 RID: 10404
		// (get) Token: 0x060087F9 RID: 34809 RVA: 0x003C2272 File Offset: 0x003C0472
		// (set) Token: 0x060087FA RID: 34810 RVA: 0x003C227A File Offset: 0x003C047A
		internal int GridDBId
		{
			get
			{
				return this.m_gridDBId;
			}
			set
			{
				this.m_gridDBId = value;
			}
		}

		// Token: 0x060087FB RID: 34811 RVA: 0x003C2284 File Offset: 0x003C0484
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("JobName", this.m_jobName);
			info.AddValue("DatabaseName", this.m_dbName);
			info.AddValue("TenantType", this.m_tenantType);
			info.AddValue("TotalTenantsCount", this.m_totalTenantsCount);
			info.AddValue("BatchSize", this.m_batchSize);
			info.AddValue("ProcessedTenantsCount", this.m_processedTenantsCount);
			info.AddValue("SuccessCount", this.m_successCount);
			info.AddValue("NeedsRepairCount", this.m_needsRepairCount);
			info.AddValue("StartTenantIdCursor", this.m_startTenantIdCursor);
			info.AddValue("EndTenantIdCursor", this.m_endTenantIdCursor);
			info.AddValue("TimeTakenInMs", this.m_timeTakenInMs);
			info.AddValue("TenantTypeEx", this.m_tenantTypeEx);
			info.AddValue("GridDBId", this.m_gridDBId);
		}

		// Token: 0x04004C41 RID: 19521
		private string m_jobName;

		// Token: 0x04004C42 RID: 19522
		private string m_dbName;

		// Token: 0x04004C43 RID: 19523
		private byte m_tenantType;

		// Token: 0x04004C44 RID: 19524
		private int m_totalTenantsCount;

		// Token: 0x04004C45 RID: 19525
		private int m_batchSize;

		// Token: 0x04004C46 RID: 19526
		private int m_processedTenantsCount;

		// Token: 0x04004C47 RID: 19527
		private int m_successCount;

		// Token: 0x04004C48 RID: 19528
		private int m_needsRepairCount;

		// Token: 0x04004C49 RID: 19529
		private int m_startTenantIdCursor;

		// Token: 0x04004C4A RID: 19530
		private int m_endTenantIdCursor;

		// Token: 0x04004C4B RID: 19531
		private long m_timeTakenInMs;

		// Token: 0x04004C4C RID: 19532
		private int m_tenantTypeEx;

		// Token: 0x04004C4D RID: 19533
		private int m_gridDBId;
	}
}
