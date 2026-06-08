using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000762 RID: 1890
	[Guid("f486753b-d115-4285-a390-60dab30a15e3")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPBandwidthUsageDefinition : SPUsageProvider
	{
		// Token: 0x06004963 RID: 18787 RVA: 0x0023F57E File Offset: 0x0023D77E
		public SPBandwidthUsageDefinition()
		{
		}

		// Token: 0x06004964 RID: 18788 RVA: 0x0023F586 File Offset: 0x0023D786
		public SPBandwidthUsageDefinition(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x06004965 RID: 18789 RVA: 0x0023F58F File Offset: 0x0023D78F
		public override string TableName
		{
			get
			{
				return "BandwidthUsage";
			}
		}

		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x06004966 RID: 18790 RVA: 0x0023F598 File Offset: 0x0023D798
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>();
					this.m_Columns.Add(new SPColumnDefinition("ComponentId", SqlDbType.Int));
					this.m_Columns.Add(new SPColumnDefinition("ProductId", SqlDbType.UniqueIdentifier));
					this.m_Columns.Add(new SPColumnDefinition("RequestUrl", SqlDbType.NVarChar, 260));
					this.m_Columns.Add(new SPColumnDefinition("AccessType", SqlDbType.Int));
					this.m_Columns.Add(new SPColumnDefinition("RequestContentLen", SqlDbType.Int));
					this.m_Columns.Add(new SPColumnDefinition("ResponseContentLen", SqlDbType.Int));
					this.m_Columns.Add(new SPColumnDefinition("Result", SqlDbType.Int));
					this.m_Columns.Add(new SPColumnDefinition("Latency", SqlDbType.BigInt));
				}
				return this.m_Columns;
			}
		}

		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x06004967 RID: 18791 RVA: 0x0023F678 File Offset: 0x0023D878
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPBandwidthUsageEntry);
			}
		}

		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x06004968 RID: 18792 RVA: 0x0023F684 File Offset: 0x0023D884
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPBandwidthUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x06004969 RID: 18793 RVA: 0x0023F696 File Offset: 0x0023D896
		public static SPBandwidthUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPBandwidthUsageDefinition>();
			}
		}

		// Token: 0x0600496A RID: 18794 RVA: 0x0023F6A0 File Offset: 0x0023D8A0
		public override void OnProvisioning()
		{
			base.OnProvisioning();
			base.CreateIndex("IX_BandwidthUsage_ProductId", new List<SPColumnDefinition>
			{
				new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("ProductId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, false)
			});
			base.CreateIndex("IX_BandwidthUsage_ComponentId", new List<SPColumnDefinition>
			{
				new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier),
				new SPColumnDefinition("ComponentId", SqlDbType.Int),
				new SPColumnDefinition("LogTime", SqlDbType.DateTime, 0, false)
			});
		}

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x0600496B RID: 18795 RVA: 0x0023F744 File Offset: 0x0023D944
		private SqlSession SqlSession
		{
			get
			{
				if (base.UsageApplication != null && base.UsageApplication.UsageDatabase != null)
				{
					return base.UsageApplication.UsageDatabase.SqlSession;
				}
				return null;
			}
		}

		// Token: 0x0600496C RID: 18796 RVA: 0x0023F779 File Offset: 0x0023D979
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPBandwidthUsageEntry(value);
		}

		// Token: 0x04002DE0 RID: 11744
		private List<SPColumnDefinition> m_Columns;
	}
}
