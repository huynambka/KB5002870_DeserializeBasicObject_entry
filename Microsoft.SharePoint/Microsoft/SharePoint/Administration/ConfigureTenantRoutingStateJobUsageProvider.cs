using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B96 RID: 2966
	[Guid("41069ca1-6bc1-4b6d-b9f5-642e430f78f9")]
	public sealed class ConfigureTenantRoutingStateJobUsageProvider : SPUsageProvider
	{
		// Token: 0x06007DF7 RID: 32247 RVA: 0x00397D1F File Offset: 0x00395F1F
		public ConfigureTenantRoutingStateJobUsageProvider()
		{
		}

		// Token: 0x06007DF8 RID: 32248 RVA: 0x00397D27 File Offset: 0x00395F27
		public ConfigureTenantRoutingStateJobUsageProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x170024AF RID: 9391
		// (get) Token: 0x06007DF9 RID: 32249 RVA: 0x00397D30 File Offset: 0x00395F30
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("DatabaseName", SqlDbType.NVarChar, 255),
						new SPColumnDefinition("GridDBId", SqlDbType.Int),
						new SPColumnDefinition("TenantType", SqlDbType.Int),
						new SPColumnDefinition("BatchSize", SqlDbType.Int),
						new SPColumnDefinition("BatchSizeForRoutingState", SqlDbType.Int),
						new SPColumnDefinition("ConfiguredRoutingState", SqlDbType.NVarChar, 255),
						new SPColumnDefinition("TotalTenantsCount", SqlDbType.Int),
						new SPColumnDefinition("ProcessedTenantsCount", SqlDbType.Int),
						new SPColumnDefinition("SuccessCount", SqlDbType.Int),
						new SPColumnDefinition("StartTenantIdCursor", SqlDbType.Int),
						new SPColumnDefinition("EndTenantIdCursor", SqlDbType.Int),
						new SPColumnDefinition("TimeTakenInMs", SqlDbType.BigInt)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x170024B0 RID: 9392
		// (get) Token: 0x06007DFA RID: 32250 RVA: 0x00397E33 File Offset: 0x00396033
		public override string TableName
		{
			get
			{
				return "ConfigureTenantRoutingStateJobUsage";
			}
		}

		// Token: 0x170024B1 RID: 9393
		// (get) Token: 0x06007DFB RID: 32251 RVA: 0x00397E3A File Offset: 0x0039603A
		public override bool ProvisionSchema
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170024B2 RID: 9394
		// (get) Token: 0x06007DFC RID: 32252 RVA: 0x00397E3D File Offset: 0x0039603D
		public override Type UsageEntryType
		{
			get
			{
				return typeof(ConfigureTenantRoutingStateJobEntry);
			}
		}

		// Token: 0x170024B3 RID: 9395
		// (get) Token: 0x06007DFD RID: 32253 RVA: 0x00397E49 File Offset: 0x00396049
		public override bool Hidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170024B4 RID: 9396
		// (get) Token: 0x06007DFE RID: 32254 RVA: 0x00397E4C File Offset: 0x0039604C
		public override string Description
		{
			get
			{
				return "Definition of usage fields for ConfigureTenantRoutingStateJob runs";
			}
		}

		// Token: 0x06007DFF RID: 32255 RVA: 0x00397E53 File Offset: 0x00396053
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new ConfigureTenantRoutingStateJobEntry(value);
		}

		// Token: 0x06007E00 RID: 32256 RVA: 0x00397E5C File Offset: 0x0039605C
		public static void EnsureUsageProvider()
		{
			ConfigureTenantRoutingStateJobUsageProvider local = SPUsageDefinition.GetLocal<ConfigureTenantRoutingStateJobUsageProvider>();
			if (null != local)
			{
				local.Enabled = true;
				local.Update();
			}
		}

		// Token: 0x040046BF RID: 18111
		internal const string s_TableName = "ConfigureTenantRoutingStateJobUsage";

		// Token: 0x040046C0 RID: 18112
		private List<SPColumnDefinition> m_Columns;
	}
}
