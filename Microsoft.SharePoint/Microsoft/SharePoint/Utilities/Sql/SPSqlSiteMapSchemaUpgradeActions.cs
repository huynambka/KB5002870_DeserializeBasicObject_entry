using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034A4 RID: 13476
	internal static class SPSqlSiteMapSchemaUpgradeActions
	{
		// Token: 0x0601F6BA RID: 128698 RVA: 0x00ACD93C File Offset: 0x00ACBB3C
		public static AddTableUpgradeAction AddExtensionMapTable()
		{
			Table table = new Table("ExtensionMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new Column("SiteSubscriptionId", SqlDbType.UniqueIdentifier, false),
				new Column("DatabaseId", SqlDbType.UniqueIdentifier, false),
				new Column("PartitionId", SqlDbType.NVarChar, 64, true),
				new Column("MapValue", SqlDbType.Int, false),
				new Column("Mode", SqlDbType.Int, true),
				new Column("Timestamp", SqlDbType.DateTime, true)
			});
			Index index = new Index("PK_ExtensionMap", table, IndexType.ClusteredPrimaryKey, new string[] { "SiteSubscriptionId", "DatabaseId" });
			table.Indicies.Add(index.Name, index);
			return new AddTableUpgradeAction(table);
		}

		// Token: 0x0601F6BB RID: 128699 RVA: 0x00ACD9FB File Offset: 0x00ACBBFB
		public static UpdateTVFLockHintsUpgradeAction UpdateTVF_SiteMap_Id_Visible()
		{
			return new UpdateTVFLockHintsUpgradeAction("SiteMap", "TVF_SiteMap_Id_Visible", TVF.LockHint.NoLock);
		}

		// Token: 0x0601F6BC RID: 128700 RVA: 0x00ACDA0D File Offset: 0x00ACBC0D
		public static UpdateTVFLockHintsUpgradeAction UpdateTVF_SiteMap_Path()
		{
			return new UpdateTVFLockHintsUpgradeAction("SiteMap", "TVF_SiteMap_Path", TVF.LockHint.NoLock);
		}

		// Token: 0x0601F6BD RID: 128701 RVA: 0x00ACDA20 File Offset: 0x00ACBC20
		public static AddColumnsToTableUpgradeAction AddVersionColumn()
		{
			Column[] array = new Column[]
			{
				new Column("Version", SqlDbType.Timestamp, true)
			};
			return new AddColumnsToTableUpgradeAction("ExtensionMap", array);
		}

		// Token: 0x0601F6BE RID: 128702 RVA: 0x00ACDA54 File Offset: 0x00ACBC54
		public static AddIndexToTableUpgradeAction AddIndexOnVersionColumnSiteMapTable()
		{
			return new AddIndexToTableUpgradeAction("SiteMap", "IX_SiteMap_Version", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "Version" }, new bool[] { true }, null, null);
		}

		// Token: 0x0601F6BF RID: 128703 RVA: 0x00ACDA90 File Offset: 0x00ACBC90
		public static AddIndexToTableUpgradeAction AddIndexOnVersionColumnExtensionMapTable()
		{
			return new AddIndexToTableUpgradeAction("ExtensionMap", "IX_ExtensionMap_Version", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[] { "Version" }, new bool[] { true }, null, null);
		}

		// Token: 0x0601F6C0 RID: 128704 RVA: 0x00ACDACC File Offset: 0x00ACBCCC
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
