using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034A2 RID: 13474
	internal static class SPConfigDBSqlSchemaUpgradeActions
	{
		// Token: 0x0601F6A4 RID: 128676 RVA: 0x00ACCC60 File Offset: 0x00ACAE60
		public static AddColumnsToTableUpgradeAction AddVersionColumn()
		{
			Column[] array = new Column[]
			{
				new Column("Version", SqlDbType.Timestamp, true)
			};
			return new AddColumnsToTableUpgradeAction("ExtensionMap", array);
		}

		// Token: 0x0601F6A5 RID: 128677 RVA: 0x00ACCC94 File Offset: 0x00ACAE94
		public static AddIndexToTableUpgradeAction AddDependenciesDependantIdIndex()
		{
			return new AddIndexToTableUpgradeAction("Dependencies", "Dependencies_DependantId", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "DependantId" }, null, null, null);
		}

		// Token: 0x0601F6A6 RID: 128678 RVA: 0x00ACCCC8 File Offset: 0x00ACAEC8
		public static AddTVFUpgradeAction AddDependenciesDependantIdTVF()
		{
			return new AddTVFUpgradeAction("Dependencies", "Dependencies_DependantId", "TVF_Dependencies_DependantId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("DependantId")
			});
		}

		// Token: 0x0601F6A7 RID: 128679 RVA: 0x00ACCD00 File Offset: 0x00ACAF00
		public static AddIndexToTableUpgradeAction AddIndexOnVersionColumnSiteMapTable()
		{
			string text = "SiteMap";
			string text2 = "IX_SiteMap_Version";
			IndexType indexType = IndexType.NonClusteredNonUnique;
			FillFactor fillFactor = FillFactor.Full;
			string[] array = new string[] { "Version" };
			bool[] array2 = new bool[1];
			return new AddIndexToTableUpgradeAction(text, text2, indexType, fillFactor, array, array2, null, null);
		}

		// Token: 0x0601F6A8 RID: 128680 RVA: 0x00ACCD38 File Offset: 0x00ACAF38
		public static AddTableUpgradeAction AddMovedSitesTable()
		{
			Table table = new Table("MovedSites", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new List<Column>
			{
				new Column("OriginalSiteId", SqlDbType.UniqueIdentifier, false),
				new Column("RedirectSiteId", SqlDbType.UniqueIdentifier, false)
			}.ToArray());
			Index index = new Index("PK_MovedSites_OriginalSiteId", table, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[] { "OriginalSiteId" });
			table.Indicies.Add(index.Name, index);
			Index index2 = new Index("IX_MovedSites_RedirectSiteId", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "RedirectSiteId" });
			table.Indicies.Add(index2.Name, index2);
			table.TVFs.Add("TVF_MovedSites_OriginalSiteId", new TVF("OriginalSiteId", index, TVF.LockHint.NoLock | TVF.LockHint.RepeatableRead, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("OriginalSiteId")
			}));
			table.TVFs.Add("TVF_MovedSites_RedirectSiteId", new TVF("RedirectSiteId", index2, TVF.LockHint.NoLock | TVF.LockHint.RepeatableRead, ForceSeekOptions.IndexAndColumnHint, new Restriction[]
			{
				new ParameterRestriction("RedirectSiteId")
			}));
			return new AddTableUpgradeAction(table);
		}
	}
}
