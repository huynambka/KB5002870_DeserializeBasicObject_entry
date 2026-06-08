using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BC7 RID: 3015
	[Guid("f79d4e4b-b527-48e1-8413-20d2c46d7a0a")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWebInfoUsageDefinition : SPUsageProvider
	{
		// Token: 0x06007FE7 RID: 32743 RVA: 0x003A0324 File Offset: 0x0039E524
		public SPWebInfoUsageDefinition()
		{
		}

		// Token: 0x06007FE8 RID: 32744 RVA: 0x003A032C File Offset: 0x0039E52C
		public SPWebInfoUsageDefinition(SPFarm farm)
			: base(farm)
		{
			this.UsageDatabaseEnabled = false;
		}

		// Token: 0x17002567 RID: 9575
		// (get) Token: 0x06007FE9 RID: 32745 RVA: 0x003A033C File Offset: 0x0039E53C
		public override string TableName
		{
			get
			{
				return "WebInfoUsage";
			}
		}

		// Token: 0x17002568 RID: 9576
		// (get) Token: 0x06007FEA RID: 32746 RVA: 0x003A0343 File Offset: 0x0039E543
		public override bool ProvisionSchema
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002569 RID: 9577
		// (get) Token: 0x06007FEB RID: 32747 RVA: 0x003A0348 File Offset: 0x0039E548
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("ContentDBId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("ParentWebId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("TimeCreated", SqlDbType.DateTime),
						new SPColumnDefinition("DayLastAccessed", SqlDbType.Date),
						new SPColumnDefinition("WebTemplate", SqlDbType.Int),
						new SPColumnDefinition("MasterUrl", SqlDbType.NVarChar, 260),
						new SPColumnDefinition("CustomMasterUrl", SqlDbType.NVarChar, 260),
						new SPColumnDefinition("Language", SqlDbType.Int),
						new SPColumnDefinition("AllowMUI", SqlDbType.Bit),
						new SPColumnDefinition("AlternateMUICultures", SqlDbType.NVarChar),
						new SPColumnDefinition("OverwriteMUICultures", SqlDbType.Bit),
						new SPColumnDefinition("ThemeDefinition", SqlDbType.NVarChar, 260),
						new SPColumnDefinition("AlternateCssUrl", SqlDbType.NVarChar, 260),
						new SPColumnDefinition("CustomizedCss", SqlDbType.NVarChar, 260),
						new SPColumnDefinition("CustomJavaScriptFileUrl", SqlDbType.NVarChar, 260),
						new SPColumnDefinition("AlternateHeaderUrl", SqlDbType.NVarChar, 260),
						new SPColumnDefinition("SiteLogoUrl", SqlDbType.NVarChar, 260)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x1700256A RID: 9578
		// (get) Token: 0x06007FEC RID: 32748 RVA: 0x003A04EC File Offset: 0x0039E6EC
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPWebInfoUsageEntry);
			}
		}

		// Token: 0x1700256B RID: 9579
		// (get) Token: 0x06007FED RID: 32749 RVA: 0x003A04F8 File Offset: 0x0039E6F8
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPWebInfoUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x1700256C RID: 9580
		// (get) Token: 0x06007FEE RID: 32750 RVA: 0x003A050A File Offset: 0x0039E70A
		public static SPWebInfoUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPWebInfoUsageDefinition>();
			}
		}

		// Token: 0x06007FEF RID: 32751 RVA: 0x003A0511 File Offset: 0x0039E711
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPWebInfoUsageEntry(value);
		}

		// Token: 0x06007FF0 RID: 32752 RVA: 0x003A0519 File Offset: 0x0039E719
		public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
		{
		}

		// Token: 0x04004838 RID: 18488
		private const string ProviderName = "WebInfoUsage";

		// Token: 0x04004839 RID: 18489
		private List<SPColumnDefinition> m_Columns;
	}
}
