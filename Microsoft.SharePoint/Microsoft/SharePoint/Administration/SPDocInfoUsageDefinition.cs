using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BD0 RID: 3024
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPDocInfoUsageDefinition : SPUsageProvider
	{
		// Token: 0x060080CE RID: 32974 RVA: 0x003A2604 File Offset: 0x003A0804
		public SPDocInfoUsageDefinition()
		{
		}

		// Token: 0x060080CF RID: 32975 RVA: 0x003A260C File Offset: 0x003A080C
		public SPDocInfoUsageDefinition(SPFarm farm)
			: base(farm)
		{
			this.UsageDatabaseEnabled = false;
		}

		// Token: 0x170025D8 RID: 9688
		// (get) Token: 0x060080D0 RID: 32976 RVA: 0x003A261C File Offset: 0x003A081C
		public override string TableName
		{
			get
			{
				return "DocInfoUsage";
			}
		}

		// Token: 0x170025D9 RID: 9689
		// (get) Token: 0x060080D1 RID: 32977 RVA: 0x003A2623 File Offset: 0x003A0823
		public override bool ProvisionSchema
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170025DA RID: 9690
		// (get) Token: 0x060080D2 RID: 32978 RVA: 0x003A2628 File Offset: 0x003A0828
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("DocumentId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("ListId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("Type", SqlDbType.TinyInt),
						new SPColumnDefinition("Size", SqlDbType.Int),
						new SPColumnDefinition("DirName", SqlDbType.NVarChar, 256),
						new SPColumnDefinition("Extension", SqlDbType.NVarChar, 128),
						new SPColumnDefinition("TimeCreated", SqlDbType.DateTime),
						new SPColumnDefinition("TimeLastModified", SqlDbType.DateTime),
						new SPColumnDefinition("ScopeId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("IsCurrentVersion", SqlDbType.Bit),
						new SPColumnDefinition("IsCheckedoutToLocal", SqlDbType.Int),
						new SPColumnDefinition("SampleType", SqlDbType.Int),
						new SPColumnDefinition("SamplePercentage", SqlDbType.Float),
						new SPColumnDefinition("SharedPrincipalCount", SqlDbType.Int),
						new SPColumnDefinition("ContentDBId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("MajorVersion", SqlDbType.Int),
						new SPColumnDefinition("MinorVersion", SqlDbType.Int)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x170025DB RID: 9691
		// (get) Token: 0x060080D3 RID: 32979 RVA: 0x003A27A9 File Offset: 0x003A09A9
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPDocInfoUsageEntry);
			}
		}

		// Token: 0x170025DC RID: 9692
		// (get) Token: 0x060080D4 RID: 32980 RVA: 0x003A27B5 File Offset: 0x003A09B5
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPDocInfoUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x170025DD RID: 9693
		// (get) Token: 0x060080D5 RID: 32981 RVA: 0x003A27C7 File Offset: 0x003A09C7
		public static SPDocInfoUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPDocInfoUsageDefinition>();
			}
		}

		// Token: 0x060080D6 RID: 32982 RVA: 0x003A27CE File Offset: 0x003A09CE
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPDocInfoUsageEntry(value);
		}

		// Token: 0x060080D7 RID: 32983 RVA: 0x003A27D6 File Offset: 0x003A09D6
		public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
		{
		}

		// Token: 0x04004890 RID: 18576
		private const string ProviderName = "DocInfoUsage";

		// Token: 0x04004891 RID: 18577
		private List<SPColumnDefinition> m_Columns;
	}
}
