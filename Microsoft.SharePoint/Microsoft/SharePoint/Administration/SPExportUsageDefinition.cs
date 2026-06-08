using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200181C RID: 6172
	[Guid("736bd5bf-58df-40df-9957-6782cc20a41f")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPExportUsageDefinition : SPUsageProvider
	{
		// Token: 0x0600FF05 RID: 65285 RVA: 0x0064650C File Offset: 0x0064470C
		public SPExportUsageDefinition()
		{
		}

		// Token: 0x0600FF06 RID: 65286 RVA: 0x00646514 File Offset: 0x00644714
		public SPExportUsageDefinition(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17004E30 RID: 20016
		// (get) Token: 0x0600FF07 RID: 65287 RVA: 0x0064651D File Offset: 0x0064471D
		public override string TableName
		{
			get
			{
				return "ExportUsage";
			}
		}

		// Token: 0x17004E31 RID: 20017
		// (get) Token: 0x0600FF08 RID: 65288 RVA: 0x00646524 File Offset: 0x00644724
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

		// Token: 0x17004E32 RID: 20018
		// (get) Token: 0x0600FF09 RID: 65289 RVA: 0x006465E4 File Offset: 0x006447E4
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPExportUsageEntry);
			}
		}

		// Token: 0x17004E33 RID: 20019
		// (get) Token: 0x0600FF0A RID: 65290 RVA: 0x006465F0 File Offset: 0x006447F0
		public override string Description
		{
			get
			{
				return SPResource.GetString("ExportUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x17004E34 RID: 20020
		// (get) Token: 0x0600FF0B RID: 65291 RVA: 0x00646602 File Offset: 0x00644802
		public static SPExportUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPExportUsageDefinition>();
			}
		}

		// Token: 0x0600FF0C RID: 65292 RVA: 0x00646609 File Offset: 0x00644809
		public override SPUsageEntry ParseLogFileEntry(object[] objArray)
		{
			return new SPExportUsageEntry(objArray);
		}

		// Token: 0x04009D58 RID: 40280
		private const string ProviderName = "ExportUsage";

		// Token: 0x04009D59 RID: 40281
		private List<SPColumnDefinition> m_Columns;
	}
}
