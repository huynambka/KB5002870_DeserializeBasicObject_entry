using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001828 RID: 6184
	[Guid("045a844d-8f07-4116-bd0e-25fff31e18da")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPImportUsageDefinition : SPUsageProvider
	{
		// Token: 0x0600FF99 RID: 65433 RVA: 0x006493F8 File Offset: 0x006475F8
		public SPImportUsageDefinition()
		{
		}

		// Token: 0x0600FF9A RID: 65434 RVA: 0x00649400 File Offset: 0x00647600
		public SPImportUsageDefinition(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17004E60 RID: 20064
		// (get) Token: 0x0600FF9B RID: 65435 RVA: 0x00649409 File Offset: 0x00647609
		public override string TableName
		{
			get
			{
				return "ImportUsage";
			}
		}

		// Token: 0x17004E61 RID: 20065
		// (get) Token: 0x0600FF9C RID: 65436 RVA: 0x00649410 File Offset: 0x00647610
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("Id", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("Url", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("ObjectType", SqlDbType.NVarChar, 64),
						new SPColumnDefinition("QueryCount", SqlDbType.SmallInt),
						new SPColumnDefinition("Duration", SqlDbType.BigInt),
						new SPColumnDefinition("SqlDuration", SqlDbType.BigInt)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x17004E62 RID: 20066
		// (get) Token: 0x0600FF9D RID: 65437 RVA: 0x006494D0 File Offset: 0x006476D0
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPImportUsageEntry);
			}
		}

		// Token: 0x17004E63 RID: 20067
		// (get) Token: 0x0600FF9E RID: 65438 RVA: 0x006494DC File Offset: 0x006476DC
		public override string Description
		{
			get
			{
				return SPResource.GetString("ImportUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17004E64 RID: 20068
		// (get) Token: 0x0600FF9F RID: 65439 RVA: 0x006494EE File Offset: 0x006476EE
		public static SPImportUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPImportUsageDefinition>();
			}
		}

		// Token: 0x0600FFA0 RID: 65440 RVA: 0x006494F5 File Offset: 0x006476F5
		public override SPUsageEntry ParseLogFileEntry(object[] objArray)
		{
			return new SPImportUsageEntry(objArray);
		}

		// Token: 0x04009D98 RID: 40344
		private const string ProviderName = "ImportUsage";

		// Token: 0x04009D99 RID: 40345
		private List<SPColumnDefinition> m_Columns;
	}
}
