using System.Collections.Generic;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

internal static class SPSqlSiteMapSchemaUpgradeActions
{
	public static AddTableUpgradeAction AddExtensionMapTable()
	{
		Table table = new Table("ExtensionMap", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[6]
		{
			new Column("SiteSubscriptionId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("DatabaseId", SqlDbType.UniqueIdentifier, nullable: false),
			new Column("PartitionId", SqlDbType.NVarChar, 64, nullable: true),
			new Column("MapValue", SqlDbType.Int, nullable: false),
			new Column("Mode", SqlDbType.Int, nullable: true),
			new Column("Timestamp", SqlDbType.DateTime, nullable: true)
		});
		Index index = new Index("PK_ExtensionMap", table, IndexType.ClusteredPrimaryKey, new string[2] { "SiteSubscriptionId", "DatabaseId" });
		table.Indicies.Add(index.Name, index);
		return new AddTableUpgradeAction(table);
	}

	public static UpdateTVFLockHintsUpgradeAction UpdateTVF_SiteMap_Id_Visible()
	{
		return new UpdateTVFLockHintsUpgradeAction("SiteMap", "TVF_SiteMap_Id_Visible", TVF.LockHint.NoLock);
	}

	public static UpdateTVFLockHintsUpgradeAction UpdateTVF_SiteMap_Path()
	{
		return new UpdateTVFLockHintsUpgradeAction("SiteMap", "TVF_SiteMap_Path", TVF.LockHint.NoLock);
	}

	public static AddColumnsToTableUpgradeAction AddVersionColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("Version", SqlDbType.Timestamp, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("ExtensionMap", columns);
	}

	public static AddIndexToTableUpgradeAction AddIndexOnVersionColumnSiteMapTable()
	{
		return new AddIndexToTableUpgradeAction("SiteMap", "IX_SiteMap_Version", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "Version" }, new bool[1] { true }, null, null);
	}

	public static AddIndexToTableUpgradeAction AddIndexOnVersionColumnExtensionMapTable()
	{
		return new AddIndexToTableUpgradeAction("ExtensionMap", "IX_ExtensionMap_Version", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "Version" }, new bool[1] { true }, null, null);
	}

	public static AddTableUpgradeAction AddMovedSitesTable()
	{
		List<Column> list = new List<Column>();
		list.Add(new Column("OriginalSiteId", SqlDbType.UniqueIdentifier, nullable: false));
		list.Add(new Column("RedirectSiteId", SqlDbType.UniqueIdentifier, nullable: false));
		Table table = new Table("MovedSites", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, list.ToArray());
		Index index = new Index("PK_MovedSites_OriginalSiteId", table, IndexType.ClusteredPrimaryKey, FillFactor.Full, new string[1] { "OriginalSiteId" });
		table.Indicies.Add(index.Name, index);
		Index index2 = new Index("IX_MovedSites_RedirectSiteId", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[1] { "RedirectSiteId" });
		table.Indicies.Add(index2.Name, index2);
		table.TVFs.Add("TVF_MovedSites_OriginalSiteId", new TVF("OriginalSiteId", index, TVF.LockHint.NoLock | TVF.LockHint.RepeatableRead, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("OriginalSiteId")));
		table.TVFs.Add("TVF_MovedSites_RedirectSiteId", new TVF("RedirectSiteId", index2, TVF.LockHint.NoLock | TVF.LockHint.RepeatableRead, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("RedirectSiteId")));
		return new AddTableUpgradeAction(table);
	}
}
