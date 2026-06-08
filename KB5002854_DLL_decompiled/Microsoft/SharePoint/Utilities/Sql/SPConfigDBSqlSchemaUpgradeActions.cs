using System.Collections.Generic;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql;

internal static class SPConfigDBSqlSchemaUpgradeActions
{
	public static AddColumnsToTableUpgradeAction AddVersionColumn()
	{
		Column[] columns = new Column[1]
		{
			new Column("Version", SqlDbType.Timestamp, nullable: true)
		};
		return new AddColumnsToTableUpgradeAction("ExtensionMap", columns);
	}

	public static AddIndexToTableUpgradeAction AddDependenciesDependantIdIndex()
	{
		return new AddIndexToTableUpgradeAction("Dependencies", "Dependencies_DependantId", IndexType.NonClusteredNonUnique, FillFactor.Full, new string[1] { "DependantId" }, null, null, null);
	}

	public static AddTVFUpgradeAction AddDependenciesDependantIdTVF()
	{
		return new AddTVFUpgradeAction("Dependencies", "Dependencies_DependantId", "TVF_Dependencies_DependantId", TVF.LockHint.NoLock, ForceSeekOptions.IndexAndColumnHint, new ParameterRestriction("DependantId"));
	}

	public static AddIndexToTableUpgradeAction AddIndexOnVersionColumnSiteMapTable()
	{
		string[] columns = new string[1] { "Version" };
		bool[] sortAsc = new bool[1];
		return new AddIndexToTableUpgradeAction("SiteMap", "IX_SiteMap_Version", IndexType.NonClusteredNonUnique, FillFactor.Full, columns, sortAsc, null, null);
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
