using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BFA RID: 3066
	[Guid("B3B83AED-F915-4377-A06E-10107C6F9E01")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPFileUsageDefinition : SPUsageProvider
	{
		// Token: 0x06008428 RID: 33832 RVA: 0x003B0681 File Offset: 0x003AE881
		public SPFileUsageDefinition()
		{
		}

		// Token: 0x06008429 RID: 33833 RVA: 0x003B0689 File Offset: 0x003AE889
		public SPFileUsageDefinition(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17002743 RID: 10051
		// (get) Token: 0x0600842A RID: 33834 RVA: 0x003B0692 File Offset: 0x003AE892
		// (set) Token: 0x0600842B RID: 33835 RVA: 0x003B0695 File Offset: 0x003AE895
		public override bool UsageDatabaseEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17002744 RID: 10052
		// (get) Token: 0x0600842C RID: 33836 RVA: 0x003B0697 File Offset: 0x003AE897
		public override string TableName
		{
			get
			{
				return "FileUsage";
			}
		}

		// Token: 0x17002745 RID: 10053
		// (get) Token: 0x0600842D RID: 33837 RVA: 0x003B06A0 File Offset: 0x003AE8A0
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("Url", SqlDbType.NVarChar, 260),
						new SPColumnDefinition("Partition", SqlDbType.TinyInt),
						new SPColumnDefinition("OperationType", SqlDbType.NVarChar, 2000),
						new SPColumnDefinition("SiteUrl", SqlDbType.NVarChar, 260),
						new SPColumnDefinition("WebApplicationId", SqlDbType.UniqueIdentifier),
						new SPColumnDefinition("PreviousFileSize", SqlDbType.BigInt),
						new SPColumnDefinition("NewFileSize", SqlDbType.BigInt),
						new SPColumnDefinition("ExistingDataMaintained", SqlDbType.BigInt),
						new SPColumnDefinition("NewDataCopied", SqlDbType.BigInt),
						new SPColumnDefinition("ExistingSubgraphsMaintained", SqlDbType.Int),
						new SPColumnDefinition("NewNodesAdded", SqlDbType.Int),
						new SPColumnDefinition("FirstLevelUnitsOfChange", SqlDbType.Int),
						new SPColumnDefinition("TotalUnitsOfChangeCount", SqlDbType.Int),
						new SPColumnDefinition("Roundtrips", SqlDbType.Int),
						new SPColumnDefinition("Queries", SqlDbType.Int),
						new SPColumnDefinition("ReadBlobsFounds", SqlDbType.Int),
						new SPColumnDefinition("ReadBlobsNotFound", SqlDbType.Int),
						new SPColumnDefinition("ReadBlobBytes", SqlDbType.BigInt),
						new SPColumnDefinition("EffectiveReadBlobBytes", SqlDbType.BigInt),
						new SPColumnDefinition("ChangeQueriedBlobs", SqlDbType.Int),
						new SPColumnDefinition("ChangeQueriedBlobBytes", SqlDbType.BigInt),
						new SPColumnDefinition("Updates", SqlDbType.Int),
						new SPColumnDefinition("WrittenBlobs", SqlDbType.Int),
						new SPColumnDefinition("WrittenBlobBytes", SqlDbType.BigInt),
						new SPColumnDefinition("EffectiveWrittenBlobBytes", SqlDbType.BigInt)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x17002746 RID: 10054
		// (get) Token: 0x0600842E RID: 33838 RVA: 0x003B0888 File Offset: 0x003AEA88
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPFileUsageDefinition);
			}
		}

		// Token: 0x17002747 RID: 10055
		// (get) Token: 0x0600842F RID: 33839 RVA: 0x003B0894 File Offset: 0x003AEA94
		public static SPFileUsageDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<SPFileUsageDefinition>();
			}
		}

		// Token: 0x17002748 RID: 10056
		// (get) Token: 0x06008430 RID: 33840 RVA: 0x003B089B File Offset: 0x003AEA9B
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPFileUsageDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x06008431 RID: 33841 RVA: 0x003B08AD File Offset: 0x003AEAAD
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPFileUsageEntry(value);
		}

		// Token: 0x04004A34 RID: 18996
		private const string ProviderName = "FileUsage";

		// Token: 0x04004A35 RID: 18997
		private List<SPColumnDefinition> m_Columns;
	}
}
