using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BD2 RID: 3026
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPListInfoUsageDefinition : SPUsageProvider
	{
		// Token: 0x06008103 RID: 33027 RVA: 0x003A2DD9 File Offset: 0x003A0FD9
		public SPListInfoUsageDefinition()
		{
		}

		// Token: 0x06008104 RID: 33028 RVA: 0x003A2DE1 File Offset: 0x003A0FE1
		public SPListInfoUsageDefinition(SPFarm farm)
			: base(farm)
		{
			this.UsageDatabaseEnabled = false;
		}

		// Token: 0x170025F2 RID: 9714
		// (get) Token: 0x06008105 RID: 33029 RVA: 0x003A2DF1 File Offset: 0x003A0FF1
		public override string TableName
		{
			get
			{
				return "ListInfoUsage";
			}
		}

		// Token: 0x170025F3 RID: 9715
		// (get) Token: 0x06008106 RID: 33030 RVA: 0x003A2DF8 File Offset: 0x003A0FF8
		public override bool ProvisionSchema
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170025F4 RID: 9716
		// (get) Token: 0x06008107 RID: 33031 RVA: 0x003A2DFC File Offset: 0x003A0FFC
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
						new SPColumnDefinition("ListId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("BaseType", SqlDbType.Int),
						new SPColumnDefinition("ServerTemplate", SqlDbType.Int),
						new SPColumnDefinition("Created", SqlDbType.DateTime),
						new SPColumnDefinition("ScopeId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("Modified", SqlDbType.DateTime),
						new SPColumnDefinition("Version", SqlDbType.Int),
						new SPColumnDefinition("Template", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("ItemCount", SqlDbType.Int),
						new SPColumnDefinition("Followable", SqlDbType.Bit),
						new SPColumnDefinition("SampleType", SqlDbType.Int),
						new SPColumnDefinition("SamplePercentage", SqlDbType.Float),
						new SPColumnDefinition("Flags", SqlDbType.BigInt),
						new SPColumnDefinition("IrmEnabled", SqlDbType.Bit),
						new SPColumnDefinition("IrmExpire", SqlDbType.Bit),
						new SPColumnDefinition("IrmReject", SqlDbType.Bit),
						new SPColumnDefinition("ContentDBId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("ContentTypeCount", SqlDbType.Int),
						new SPColumnDefinition("CustomFieldsCount", SqlDbType.Int),
						new SPColumnDefinition("RequiredFieldsCount", SqlDbType.Int),
						new SPColumnDefinition("ViewsCount", SqlDbType.Int),
						new SPColumnDefinition("DefaultItemOpenSetting", SqlDbType.Int),
						new SPColumnDefinition("VersioningSetting", SqlDbType.Int),
						new SPColumnDefinition("DefaultViewCustomized", SqlDbType.Bit),
						new SPColumnDefinition("HasCustomDocumentTemplate", SqlDbType.Bit),
						new SPColumnDefinition("HasCustomSortField", SqlDbType.Bit),
						new SPColumnDefinition("HasGroupByView", SqlDbType.Bit),
						new SPColumnDefinition("HasCustomSortFilter", SqlDbType.Bit),
						new SPColumnDefinition("CheckInCheckOutRequired", SqlDbType.Bit),
						new SPColumnDefinition("HasValidationFormulas", SqlDbType.Bit),
						new SPColumnDefinition("HasWorkflows", SqlDbType.Bit),
						new SPColumnDefinition("FieldTypesString", SqlDbType.NVarChar, 3800),
						new SPColumnDefinition("SystemList", SqlDbType.Bit),
						new SPColumnDefinition("CustomFilterCount", SqlDbType.Int),
						new SPColumnDefinition("CustomSortCount", SqlDbType.Int),
						new SPColumnDefinition("GroupByCount", SqlDbType.Int)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x170025F5 RID: 9717
		// (get) Token: 0x06008108 RID: 33032 RVA: 0x003A30B9 File Offset: 0x003A12B9
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPListInfoUsageEntry);
			}
		}

		// Token: 0x170025F6 RID: 9718
		// (get) Token: 0x06008109 RID: 33033 RVA: 0x003A30C5 File Offset: 0x003A12C5
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPListInfoUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x170025F7 RID: 9719
		// (get) Token: 0x0600810A RID: 33034 RVA: 0x003A30D7 File Offset: 0x003A12D7
		public static SPListInfoUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPListInfoUsageDefinition>();
			}
		}

		// Token: 0x0600810B RID: 33035 RVA: 0x003A30DE File Offset: 0x003A12DE
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPListInfoUsageEntry(value);
		}

		// Token: 0x0600810C RID: 33036 RVA: 0x003A30E6 File Offset: 0x003A12E6
		public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
		{
		}

		// Token: 0x040048A5 RID: 18597
		private const string ProviderName = "ListInfoUsage";

		// Token: 0x040048A6 RID: 18598
		private List<SPColumnDefinition> m_Columns;
	}
}
