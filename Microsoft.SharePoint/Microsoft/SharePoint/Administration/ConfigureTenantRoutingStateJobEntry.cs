using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B95 RID: 2965
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class ConfigureTenantRoutingStateJobEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007DDA RID: 32218 RVA: 0x0039793D File Offset: 0x00395B3D
		internal ConfigureTenantRoutingStateJobEntry()
		{
		}

		// Token: 0x06007DDB RID: 32219 RVA: 0x00397948 File Offset: 0x00395B48
		internal ConfigureTenantRoutingStateJobEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<string>("DatabaseName", out this.m_dbName);
			info.TryGetValue<int>("GridDBId", out this.m_gridDBId);
			info.TryGetValue<int>("TenantType", out this.m_tenantType);
			info.TryGetValue<int>("BatchSize", out this.m_batchSize);
			info.TryGetValue<int>("BatchSizeForRoutingState", out this.m_batchSizeForRoutingState);
			info.TryGetValue<string>("ConfiguredRoutingState", out this.m_ConfiguredRoutingState);
			info.TryGetValue<int>("TotalTenantsCount", out this.m_totalTenantsCount);
			info.TryGetValue<int>("ProcessedTenantsCount", out this.m_processedTenantsCount);
			info.TryGetValue<int>("SuccessCount", out this.m_successCount);
			info.TryGetValue<int>("StartTenantIdCursor", out this.m_startTenantIdCursor);
			info.TryGetValue<int>("EndTenantIdCursor", out this.m_endTenantIdCursor);
			info.TryGetValue<long>("TimeTakenInMs", out this.m_timeTakenInMs);
		}

		// Token: 0x06007DDC RID: 32220 RVA: 0x00397A34 File Offset: 0x00395C34
		internal ConfigureTenantRoutingStateJobEntry(object[] value)
			: base(value)
		{
			this.m_dbName = (string)value[SPUsageEntry.CommonColumnCount];
			this.m_gridDBId = (int)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_tenantType = (int)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_batchSize = (int)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_batchSizeForRoutingState = (int)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_ConfiguredRoutingState = (string)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_totalTenantsCount = (int)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_processedTenantsCount = (int)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_successCount = (int)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_startTenantIdCursor = (int)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_endTenantIdCursor = (int)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_timeTakenInMs = (long)value[SPUsageEntry.CommonColumnCount + 11];
		}

		// Token: 0x170024A2 RID: 9378
		// (get) Token: 0x06007DDD RID: 32221 RVA: 0x00397B39 File Offset: 0x00395D39
		public override Type ParentType
		{
			get
			{
				return typeof(ConfigureTenantRoutingStateJobUsageProvider);
			}
		}

		// Token: 0x170024A3 RID: 9379
		// (get) Token: 0x06007DDE RID: 32222 RVA: 0x00397B45 File Offset: 0x00395D45
		// (set) Token: 0x06007DDF RID: 32223 RVA: 0x00397B4D File Offset: 0x00395D4D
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

		// Token: 0x170024A4 RID: 9380
		// (get) Token: 0x06007DE0 RID: 32224 RVA: 0x00397B56 File Offset: 0x00395D56
		// (set) Token: 0x06007DE1 RID: 32225 RVA: 0x00397B5E File Offset: 0x00395D5E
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

		// Token: 0x170024A5 RID: 9381
		// (get) Token: 0x06007DE2 RID: 32226 RVA: 0x00397B67 File Offset: 0x00395D67
		// (set) Token: 0x06007DE3 RID: 32227 RVA: 0x00397B6F File Offset: 0x00395D6F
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

		// Token: 0x170024A6 RID: 9382
		// (get) Token: 0x06007DE4 RID: 32228 RVA: 0x00397B78 File Offset: 0x00395D78
		// (set) Token: 0x06007DE5 RID: 32229 RVA: 0x00397B80 File Offset: 0x00395D80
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

		// Token: 0x170024A7 RID: 9383
		// (get) Token: 0x06007DE6 RID: 32230 RVA: 0x00397B89 File Offset: 0x00395D89
		// (set) Token: 0x06007DE7 RID: 32231 RVA: 0x00397B91 File Offset: 0x00395D91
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

		// Token: 0x170024A8 RID: 9384
		// (get) Token: 0x06007DE8 RID: 32232 RVA: 0x00397B9A File Offset: 0x00395D9A
		// (set) Token: 0x06007DE9 RID: 32233 RVA: 0x00397BA2 File Offset: 0x00395DA2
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

		// Token: 0x170024A9 RID: 9385
		// (get) Token: 0x06007DEA RID: 32234 RVA: 0x00397BAB File Offset: 0x00395DAB
		// (set) Token: 0x06007DEB RID: 32235 RVA: 0x00397BB3 File Offset: 0x00395DB3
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

		// Token: 0x170024AA RID: 9386
		// (get) Token: 0x06007DEC RID: 32236 RVA: 0x00397BBC File Offset: 0x00395DBC
		// (set) Token: 0x06007DED RID: 32237 RVA: 0x00397BC4 File Offset: 0x00395DC4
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

		// Token: 0x170024AB RID: 9387
		// (get) Token: 0x06007DEE RID: 32238 RVA: 0x00397BCD File Offset: 0x00395DCD
		// (set) Token: 0x06007DEF RID: 32239 RVA: 0x00397BD5 File Offset: 0x00395DD5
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

		// Token: 0x170024AC RID: 9388
		// (get) Token: 0x06007DF0 RID: 32240 RVA: 0x00397BDE File Offset: 0x00395DDE
		// (set) Token: 0x06007DF1 RID: 32241 RVA: 0x00397BE6 File Offset: 0x00395DE6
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

		// Token: 0x170024AD RID: 9389
		// (get) Token: 0x06007DF2 RID: 32242 RVA: 0x00397BEF File Offset: 0x00395DEF
		// (set) Token: 0x06007DF3 RID: 32243 RVA: 0x00397BF7 File Offset: 0x00395DF7
		internal string ConfiguredRoutingState
		{
			get
			{
				return this.m_ConfiguredRoutingState;
			}
			set
			{
				this.m_ConfiguredRoutingState = value;
			}
		}

		// Token: 0x170024AE RID: 9390
		// (get) Token: 0x06007DF4 RID: 32244 RVA: 0x00397C00 File Offset: 0x00395E00
		// (set) Token: 0x06007DF5 RID: 32245 RVA: 0x00397C08 File Offset: 0x00395E08
		internal int BatchSizeForRoutingState
		{
			get
			{
				return this.m_batchSizeForRoutingState;
			}
			set
			{
				this.m_batchSizeForRoutingState = value;
			}
		}

		// Token: 0x06007DF6 RID: 32246 RVA: 0x00397C14 File Offset: 0x00395E14
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("DatabaseName", this.m_dbName);
			info.AddValue("GridDBId", this.m_gridDBId);
			info.AddValue("TenantType", this.m_tenantType);
			info.AddValue("BatchSize", this.m_batchSize);
			info.AddValue("BatchSizeForRoutingState", this.m_batchSizeForRoutingState);
			info.AddValue("ConfiguredRoutingState", this.m_ConfiguredRoutingState);
			info.AddValue("TotalTenantsCount", this.m_totalTenantsCount);
			info.AddValue("ProcessedTenantsCount", this.m_processedTenantsCount);
			info.AddValue("SuccessCount", this.m_successCount);
			info.AddValue("StartTenantIdCursor", this.m_startTenantIdCursor);
			info.AddValue("EndTenantIdCursor", this.m_endTenantIdCursor);
			info.AddValue("TimeTakenInMs", this.m_timeTakenInMs);
		}

		// Token: 0x040046B3 RID: 18099
		private string m_dbName;

		// Token: 0x040046B4 RID: 18100
		private int m_gridDBId;

		// Token: 0x040046B5 RID: 18101
		private int m_tenantType;

		// Token: 0x040046B6 RID: 18102
		private int m_batchSize;

		// Token: 0x040046B7 RID: 18103
		private int m_batchSizeForRoutingState;

		// Token: 0x040046B8 RID: 18104
		private string m_ConfiguredRoutingState;

		// Token: 0x040046B9 RID: 18105
		private int m_totalTenantsCount;

		// Token: 0x040046BA RID: 18106
		private int m_processedTenantsCount;

		// Token: 0x040046BB RID: 18107
		private int m_successCount;

		// Token: 0x040046BC RID: 18108
		private int m_startTenantIdCursor;

		// Token: 0x040046BD RID: 18109
		private int m_endTenantIdCursor;

		// Token: 0x040046BE RID: 18110
		private long m_timeTakenInMs;
	}
}
