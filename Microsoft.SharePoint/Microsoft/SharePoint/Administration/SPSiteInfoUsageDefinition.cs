using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BC5 RID: 3013
	[Guid("695b7b8d-7932-4c06-9920-34a95c79602b")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPSiteInfoUsageDefinition : SPUsageProvider
	{
		// Token: 0x06007FA0 RID: 32672 RVA: 0x0039F80D File Offset: 0x0039DA0D
		public SPSiteInfoUsageDefinition()
		{
		}

		// Token: 0x06007FA1 RID: 32673 RVA: 0x0039F815 File Offset: 0x0039DA15
		public SPSiteInfoUsageDefinition(SPFarm farm)
			: base(farm)
		{
			this.UsageDatabaseEnabled = false;
		}

		// Token: 0x17002544 RID: 9540
		// (get) Token: 0x06007FA2 RID: 32674 RVA: 0x0039F825 File Offset: 0x0039DA25
		public override string TableName
		{
			get
			{
				return "SiteInfoUsage";
			}
		}

		// Token: 0x17002545 RID: 9541
		// (get) Token: 0x06007FA3 RID: 32675 RVA: 0x0039F82C File Offset: 0x0039DA2C
		public override bool ProvisionSchema
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002546 RID: 9542
		// (get) Token: 0x06007FA4 RID: 32676 RVA: 0x0039F82F File Offset: 0x0039DA2F
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPSiteInfoUsageEntry);
			}
		}

		// Token: 0x17002547 RID: 9543
		// (get) Token: 0x06007FA5 RID: 32677 RVA: 0x0039F83B File Offset: 0x0039DA3B
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSiteInfoUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17002548 RID: 9544
		// (get) Token: 0x06007FA6 RID: 32678 RVA: 0x0039F84D File Offset: 0x0039DA4D
		public static SPSiteInfoUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPSiteInfoUsageDefinition>();
			}
		}

		// Token: 0x17002549 RID: 9545
		// (get) Token: 0x06007FA7 RID: 32679 RVA: 0x0039F854 File Offset: 0x0039DA54
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("ContentDBId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("TimeCreated", SqlDbType.DateTime),
						new SPColumnDefinition("DiskUsed", SqlDbType.BigInt),
						new SPColumnDefinition("DiskQuota", SqlDbType.BigInt),
						new SPColumnDefinition("LastContentChange", SqlDbType.DateTime),
						new SPColumnDefinition("SubscriptionId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("Deleted", SqlDbType.Bit),
						new SPColumnDefinition("PlatformVersion", SqlDbType.NVarChar, 64),
						new SPColumnDefinition("SiteOwnerUserLogin", SqlDbType.NVarChar),
						new SPColumnDefinition("SiteOwnerSystemUserKey", SqlDbType.NVarChar),
						new SPColumnDefinition("AuditFlags", SqlDbType.Int),
						new SPColumnDefinition("TrimAuditLog", SqlDbType.Bit),
						new SPColumnDefinition("SiteSecondaryOwnerLogin", SqlDbType.NVarChar),
						new SPColumnDefinition("ShareByEmailEnabled", SqlDbType.Bit),
						new SPColumnDefinition("ShareByLinkEnabled", SqlDbType.Bit),
						new SPColumnDefinition("DocumentCount", SqlDbType.Int),
						new SPColumnDefinition("SiteUrl", SqlDbType.NVarChar),
						new SPColumnDefinition("IsOneDrive", SqlDbType.Bit),
						new SPColumnDefinition("SiteOwnerName", SqlDbType.NVarChar),
						new SPColumnDefinition("SiteSecondaryOwnerName", SqlDbType.NVarChar),
						new SPColumnDefinition("StorageMetricsTotalSize", SqlDbType.BigInt),
						new SPColumnDefinition("GroupId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("GridFarmId", SqlDbType.Int),
						new SPColumnDefinition("SiteClassification", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("HubSiteId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("GeoLocation", SqlDbType.NVarChar, 128),
						new SPColumnDefinition("TenantInstanceId", SqlDbType.UniqueIdentifier)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x06007FA8 RID: 32680 RVA: 0x0039FA76 File Offset: 0x0039DC76
		public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
		{
		}

		// Token: 0x06007FA9 RID: 32681 RVA: 0x0039FA78 File Offset: 0x0039DC78
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPSiteInfoUsageEntry(value);
		}

		// Token: 0x0400481A RID: 18458
		private const string ProviderName = "SiteInfoUsage";

		// Token: 0x0400481B RID: 18459
		private List<SPColumnDefinition> m_Columns;
	}
}
