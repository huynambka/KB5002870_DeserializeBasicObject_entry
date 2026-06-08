using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C53 RID: 3155
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class VerifyTenantConfiguredRoutingStateJobEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06008807 RID: 34823 RVA: 0x003C259C File Offset: 0x003C079C
		internal VerifyTenantConfiguredRoutingStateJobEntry()
		{
		}

		// Token: 0x06008808 RID: 34824 RVA: 0x003C25A4 File Offset: 0x003C07A4
		internal VerifyTenantConfiguredRoutingStateJobEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<string>("DatabaseName", out this.m_dbName);
			info.TryGetValue<int>("GridDBId", out this.m_gridDBId);
			info.TryGetValue<int>("TenantType", out this.m_tenantType);
			info.TryGetValue<int>("BatchSize", out this.m_batchSize);
			info.TryGetValue<int>("TotalTenantsCount", out this.m_totalTenantsCount);
			info.TryGetValue<int>("ProcessedTenantsCount", out this.m_processedTenantsCount);
			info.TryGetValue<int>("SuccessCount", out this.m_successCount);
			info.TryGetValue<int>("NeedsRepairCount", out this.m_needsRepairCount);
			info.TryGetValue<int>("StartTenantIdCursor", out this.m_startTenantIdCursor);
			info.TryGetValue<int>("EndTenantIdCursor", out this.m_endTenantIdCursor);
			info.TryGetValue<long>("TimeTakenInMs", out this.m_timeTakenInMs);
		}

		// Token: 0x06008809 RID: 34825 RVA: 0x003C2680 File Offset: 0x003C0880
		internal VerifyTenantConfiguredRoutingStateJobEntry(object[] value)
			: base(value)
		{
			this.m_dbName = (string)value[SPUsageEntry.CommonColumnCount];
			this.m_gridDBId = (int)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_tenantType = (int)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_batchSize = (int)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_totalTenantsCount = (int)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_processedTenantsCount = (int)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_successCount = (int)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_needsRepairCount = (int)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_startTenantIdCursor = (int)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_endTenantIdCursor = (int)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_timeTakenInMs = (long)value[SPUsageEntry.CommonColumnCount + 10];
		}

		// Token: 0x170028AB RID: 10411
		// (get) Token: 0x0600880A RID: 34826 RVA: 0x003C2770 File Offset: 0x003C0970
		public override Type ParentType
		{
			get
			{
				return typeof(VerifyTenantConfiguredRoutingStateJobUsageProvider);
			}
		}

		// Token: 0x170028AC RID: 10412
		// (get) Token: 0x0600880B RID: 34827 RVA: 0x003C277C File Offset: 0x003C097C
		// (set) Token: 0x0600880C RID: 34828 RVA: 0x003C2784 File Offset: 0x003C0984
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

		// Token: 0x170028AD RID: 10413
		// (get) Token: 0x0600880D RID: 34829 RVA: 0x003C278D File Offset: 0x003C098D
		// (set) Token: 0x0600880E RID: 34830 RVA: 0x003C2795 File Offset: 0x003C0995
		internal int TenantType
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

		// Token: 0x170028AE RID: 10414
		// (get) Token: 0x0600880F RID: 34831 RVA: 0x003C279E File Offset: 0x003C099E
		// (set) Token: 0x06008810 RID: 34832 RVA: 0x003C27A6 File Offset: 0x003C09A6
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

		// Token: 0x170028AF RID: 10415
		// (get) Token: 0x06008811 RID: 34833 RVA: 0x003C27AF File Offset: 0x003C09AF
		// (set) Token: 0x06008812 RID: 34834 RVA: 0x003C27B7 File Offset: 0x003C09B7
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

		// Token: 0x170028B0 RID: 10416
		// (get) Token: 0x06008813 RID: 34835 RVA: 0x003C27C0 File Offset: 0x003C09C0
		// (set) Token: 0x06008814 RID: 34836 RVA: 0x003C27C8 File Offset: 0x003C09C8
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

		// Token: 0x170028B1 RID: 10417
		// (get) Token: 0x06008815 RID: 34837 RVA: 0x003C27D1 File Offset: 0x003C09D1
		// (set) Token: 0x06008816 RID: 34838 RVA: 0x003C27D9 File Offset: 0x003C09D9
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

		// Token: 0x170028B2 RID: 10418
		// (get) Token: 0x06008817 RID: 34839 RVA: 0x003C27E2 File Offset: 0x003C09E2
		// (set) Token: 0x06008818 RID: 34840 RVA: 0x003C27EA File Offset: 0x003C09EA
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

		// Token: 0x170028B3 RID: 10419
		// (get) Token: 0x06008819 RID: 34841 RVA: 0x003C27F3 File Offset: 0x003C09F3
		// (set) Token: 0x0600881A RID: 34842 RVA: 0x003C27FB File Offset: 0x003C09FB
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

		// Token: 0x170028B4 RID: 10420
		// (get) Token: 0x0600881B RID: 34843 RVA: 0x003C2804 File Offset: 0x003C0A04
		// (set) Token: 0x0600881C RID: 34844 RVA: 0x003C280C File Offset: 0x003C0A0C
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

		// Token: 0x170028B5 RID: 10421
		// (get) Token: 0x0600881D RID: 34845 RVA: 0x003C2815 File Offset: 0x003C0A15
		// (set) Token: 0x0600881E RID: 34846 RVA: 0x003C281D File Offset: 0x003C0A1D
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

		// Token: 0x170028B6 RID: 10422
		// (get) Token: 0x0600881F RID: 34847 RVA: 0x003C2826 File Offset: 0x003C0A26
		// (set) Token: 0x06008820 RID: 34848 RVA: 0x003C282E File Offset: 0x003C0A2E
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

		// Token: 0x06008821 RID: 34849 RVA: 0x003C2838 File Offset: 0x003C0A38
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("DatabaseName", this.m_dbName);
			info.AddValue("GridDBId", this.m_gridDBId);
			info.AddValue("TenantType", this.m_tenantType);
			info.AddValue("BatchSize", this.m_batchSize);
			info.AddValue("TotalTenantsCount", this.m_totalTenantsCount);
			info.AddValue("ProcessedTenantsCount", this.m_processedTenantsCount);
			info.AddValue("SuccessCount", this.m_successCount);
			info.AddValue("NeedsRepairCount", this.m_needsRepairCount);
			info.AddValue("StartTenantIdCursor", this.m_startTenantIdCursor);
			info.AddValue("EndTenantIdCursor", this.m_endTenantIdCursor);
			info.AddValue("TimeTakenInMs", this.m_timeTakenInMs);
		}

		// Token: 0x04004C50 RID: 19536
		private string m_dbName;

		// Token: 0x04004C51 RID: 19537
		private int m_gridDBId;

		// Token: 0x04004C52 RID: 19538
		private int m_tenantType;

		// Token: 0x04004C53 RID: 19539
		private int m_batchSize;

		// Token: 0x04004C54 RID: 19540
		private int m_totalTenantsCount;

		// Token: 0x04004C55 RID: 19541
		private int m_processedTenantsCount;

		// Token: 0x04004C56 RID: 19542
		private int m_successCount;

		// Token: 0x04004C57 RID: 19543
		private int m_needsRepairCount;

		// Token: 0x04004C58 RID: 19544
		private int m_startTenantIdCursor;

		// Token: 0x04004C59 RID: 19545
		private int m_endTenantIdCursor;

		// Token: 0x04004C5A RID: 19546
		private long m_timeTakenInMs;
	}
}
