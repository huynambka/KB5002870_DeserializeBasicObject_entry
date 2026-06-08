using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C54 RID: 3156
	[Guid("E23929D7-F4A2-46BF-A969-3385DD5D26DB")]
	public sealed class VerifyTenantConfiguredRoutingStateJobUsageProvider : SPUsageProvider
	{
		// Token: 0x06008822 RID: 34850 RVA: 0x003C2932 File Offset: 0x003C0B32
		public VerifyTenantConfiguredRoutingStateJobUsageProvider()
		{
		}

		// Token: 0x06008823 RID: 34851 RVA: 0x003C293A File Offset: 0x003C0B3A
		public VerifyTenantConfiguredRoutingStateJobUsageProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x170028B7 RID: 10423
		// (get) Token: 0x06008824 RID: 34852 RVA: 0x003C2944 File Offset: 0x003C0B44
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
						new SPColumnDefinition("TotalTenantsCount", SqlDbType.Int),
						new SPColumnDefinition("ProcessedTenantsCount", SqlDbType.Int),
						new SPColumnDefinition("SuccessCount", SqlDbType.Int),
						new SPColumnDefinition("NeedsRepairCount", SqlDbType.Int),
						new SPColumnDefinition("StartTenantIdCursor", SqlDbType.Int),
						new SPColumnDefinition("EndTenantIdCursor", SqlDbType.Int),
						new SPColumnDefinition("TimeTakenInMs", SqlDbType.BigInt)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x170028B8 RID: 10424
		// (get) Token: 0x06008825 RID: 34853 RVA: 0x003C2A30 File Offset: 0x003C0C30
		public override string TableName
		{
			get
			{
				return "VerifyTenantConfiguredRoutingStateJobUsage";
			}
		}

		// Token: 0x170028B9 RID: 10425
		// (get) Token: 0x06008826 RID: 34854 RVA: 0x003C2A37 File Offset: 0x003C0C37
		public override bool ProvisionSchema
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170028BA RID: 10426
		// (get) Token: 0x06008827 RID: 34855 RVA: 0x003C2A3A File Offset: 0x003C0C3A
		public override Type UsageEntryType
		{
			get
			{
				return typeof(VerifyTenantConfiguredRoutingStateJobEntry);
			}
		}

		// Token: 0x170028BB RID: 10427
		// (get) Token: 0x06008828 RID: 34856 RVA: 0x003C2A46 File Offset: 0x003C0C46
		public override bool Hidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170028BC RID: 10428
		// (get) Token: 0x06008829 RID: 34857 RVA: 0x003C2A49 File Offset: 0x003C0C49
		public override string Description
		{
			get
			{
				return "Definition of usage fields for VerifyTenantConfiguredRoutingStateJob runs";
			}
		}

		// Token: 0x0600882A RID: 34858 RVA: 0x003C2A50 File Offset: 0x003C0C50
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new VerifyTenantConfiguredRoutingStateJobEntry(value);
		}

		// Token: 0x0600882B RID: 34859 RVA: 0x003C2A58 File Offset: 0x003C0C58
		public static void EnsureUsageProvider()
		{
			VerifyTenantConfiguredRoutingStateJobUsageProvider local = SPUsageDefinition.GetLocal<VerifyTenantConfiguredRoutingStateJobUsageProvider>();
			if (null != local)
			{
				local.Enabled = true;
				local.Update();
			}
		}

		// Token: 0x04004C5B RID: 19547
		internal const string s_TableName = "VerifyTenantConfiguredRoutingStateJobUsage";

		// Token: 0x04004C5C RID: 19548
		private List<SPColumnDefinition> m_Columns;
	}
}
