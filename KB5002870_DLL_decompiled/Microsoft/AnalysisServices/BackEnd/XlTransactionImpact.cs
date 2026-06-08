using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

public class XlTransactionImpact
{
	public sealed class TableMember
	{
		public string Table;

		public string Name;

		public TableMember(string Table, string Name)
		{
			this.Table = Table;
			this.Name = Name;
		}
	}

	public sealed class TableMemberRename
	{
		public string Table;

		public string OldName;

		public string NewName;

		public TableMemberRename(string Table, string OldName, string NewName)
		{
			this.Table = Table;
			this.OldName = OldName;
			this.NewName = NewName;
		}
	}

	public class TableMemberComparer : IEqualityComparer<TableMember>
	{
		public static TableMemberComparer Instance = new TableMemberComparer();

		public bool Equals(TableMember x, TableMember y)
		{
			if (string.CompareOrdinal(x.Table, y.Table) == 0)
			{
				return string.CompareOrdinal(x.Name, y.Name) == 0;
			}
			return false;
		}

		public int GetHashCode(TableMember mem)
		{
			return mem.Table.GetHashCode() / 2 + mem.Name.GetHashCode() / 2;
		}
	}

	public class TableMemberRenameComparer : IEqualityComparer<TableMemberRename>
	{
		public static TableMemberRenameComparer Instance = new TableMemberRenameComparer();

		public bool Equals(TableMemberRename x, TableMemberRename y)
		{
			if (string.CompareOrdinal(x.Table, y.Table) == 0 && string.CompareOrdinal(x.OldName, y.OldName) == 0)
			{
				return string.CompareOrdinal(x.NewName, y.NewName) == 0;
			}
			return false;
		}

		public int GetHashCode(TableMemberRename mem)
		{
			return mem.Table.GetHashCode() / 3 + mem.OldName.GetHashCode() / 3 + mem.NewName.GetHashCode() / 3;
		}
	}

	private XlTransactionImpactBits impactBits;

	private readonly HashSet<string> tablesChangedData = new HashSet<string>(ObjectComparingUtil.NameComparer);

	private readonly HashSet<string> tablesCreated = new HashSet<string>(ObjectComparingUtil.NameComparer);

	private readonly HashSet<string> tablesDeleted = new HashSet<string>(ObjectComparingUtil.NameComparer);

	private readonly HashSet<string> tablesRefreshed = new HashSet<string>(ObjectComparingUtil.NameComparer);

	private readonly HashSet<string> refreshedDataSources = new HashSet<string>(ObjectComparingUtil.IdComparer);

	private readonly Dictionary<string, string> renamedTables = new Dictionary<string, string>(ObjectComparingUtil.NameComparer);

	private readonly HashSet<TableMember> measuresCreated = new HashSet<TableMember>(TableMemberComparer.Instance);

	private readonly HashSet<TableMember> measuresDeleted = new HashSet<TableMember>(TableMemberComparer.Instance);

	private readonly HashSet<TableMember> measuresModified = new HashSet<TableMember>(TableMemberComparer.Instance);

	private readonly HashSet<TableMemberRename> measuresRenamed = new HashSet<TableMemberRename>(TableMemberRenameComparer.Instance);

	private readonly HashSet<TableMember> columnsCreated = new HashSet<TableMember>(TableMemberComparer.Instance);

	private readonly HashSet<TableMember> columnsDeleted = new HashSet<TableMember>(TableMemberComparer.Instance);

	private readonly HashSet<TableMember> columnsModified = new HashSet<TableMember>(TableMemberComparer.Instance);

	private readonly HashSet<TableMemberRename> columnsRenamed = new HashSet<TableMemberRename>(TableMemberRenameComparer.Instance);

	private readonly HashSet<TableMember> hierarchiesCreated = new HashSet<TableMember>(TableMemberComparer.Instance);

	private readonly HashSet<TableMember> hierarchiesDeleted = new HashSet<TableMember>(TableMemberComparer.Instance);

	private readonly HashSet<TableMember> hierarchiesModified = new HashSet<TableMember>(TableMemberComparer.Instance);

	private readonly HashSet<TableMemberRename> hierarchiesRenamed = new HashSet<TableMemberRename>(TableMemberRenameComparer.Instance);

	public string[] TableListChangedData => tablesChangedData.ToArray();

	public string[] TableListCreated => tablesCreated.ToArray();

	public string[] TableListDeleted => tablesDeleted.ToArray();

	public string[] TableListRefreshed => tablesRefreshed.ToArray();

	public string[] DataSourceIdListRefreshed => refreshedDataSources.ToArray();

	public string[] TableListRenamed
	{
		get
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, string> renamedTable in renamedTables)
			{
				list.Add(renamedTable.Key);
				list.Add(renamedTable.Value);
			}
			return list.ToArray();
		}
	}

	public string[] ColumnsCreated => ConvertTableMemberListToStringArray(columnsCreated);

	public string[] ColumnsDeleted => ConvertTableMemberListToStringArray(columnsDeleted);

	public string[] ColumnsModified => ConvertTableMemberListToStringArray(columnsModified);

	public string[] HierarchiesCreated => ConvertTableMemberListToStringArray(hierarchiesCreated);

	public string[] HierarchiesDeleted => ConvertTableMemberListToStringArray(hierarchiesDeleted);

	public string[] HierarchiesModified => ConvertTableMemberListToStringArray(hierarchiesModified);

	public string[] MeasuresCreated => ConvertTableMemberListToStringArray(measuresCreated);

	public string[] MeasuresDeleted => ConvertTableMemberListToStringArray(measuresDeleted);

	public string[] MeasuresModified => ConvertTableMemberListToStringArray(measuresModified);

	public string[] ColumnsRenamed => ConvertTableMemberRenameListToStringArray(columnsRenamed);

	public string[] HierarchiesRenamed => ConvertTableMemberRenameListToStringArray(hierarchiesRenamed);

	public string[] MeasuresRenamed => ConvertTableMemberRenameListToStringArray(measuresRenamed);

	public bool RelationshipsChanged => (impactBits & XlTransactionImpactBits.RelationshipsChanged) != 0;

	public bool DataSourcesCreatedOrDeleted => (impactBits & XlTransactionImpactBits.DataSourcesCreatedOrDeleted) != 0;

	public bool IsUnknown => (impactBits & XlTransactionImpactBits.Unknown) != 0;

	public bool IsExcelIgnorable => (impactBits & XlTransactionImpactBits.ExcelIgnorable) != 0;

	public bool TableQueryChanged => (impactBits & XlTransactionImpactBits.TableQueryChanged) != 0;

	public bool IsModelingCompleted => (impactBits & XlTransactionImpactBits.ModelingCompleted) != 0;

	public bool IsDeferred => (impactBits & XlTransactionImpactBits.DeferUpdates) != 0;

	public void AddBits(XlTransactionImpactBits bits)
	{
		impactBits |= bits;
	}

	public void TableChangedData(string tableName)
	{
		tablesChangedData.Add(tableName);
	}

	public void TablesChangedData(IEnumerable<string> tables)
	{
		foreach (string table in tables)
		{
			tablesChangedData.Add(table);
		}
	}

	public void TableCreated(string tableName)
	{
		tablesCreated.Add(tableName);
		tablesChangedData.Add(tableName);
	}

	public void TableDeleted(string tableName)
	{
		tablesDeleted.Add(tableName);
	}

	public void TableRefreshed(string tableName)
	{
		tablesRefreshed.Add(tableName);
		tablesChangedData.Add(tableName);
	}

	public void ColumnCreated(string tableName, string columnName)
	{
		ColumnCreated(new TableMember(tableName, columnName));
	}

	public void ColumnCreated(TableMember mem)
	{
		TableChangedData(mem.Table);
		columnsCreated.Add(mem);
	}

	public void ColumnDeleted(string tableName, string columnName)
	{
		ColumnDeleted(new TableMember(tableName, columnName));
	}

	public void ColumnDeleted(TableMember mem)
	{
		TableChangedData(mem.Table);
		columnsDeleted.Add(mem);
	}

	public void ColumnModified(string tableName, string columnName)
	{
		ColumnModified(new TableMember(tableName, columnName));
	}

	public void ColumnModified(TableMember mem)
	{
		TableChangedData(mem.Table);
		columnsModified.Add(mem);
	}

	public void ColumnRenamed(string tableName, string oldColumnName, string newColumnName)
	{
		TableChangedData(tableName);
		columnsRenamed.Add(new TableMemberRename(tableName, oldColumnName, newColumnName));
	}

	public void ColumnRenamed(TableMember oldMem, TableMember newMem)
	{
		ColumnRenamed(oldMem.Table, oldMem.Name, newMem.Name);
	}

	public void HierarchyCreated(string tableName, string hierarchyName)
	{
		HierarchyCreated(new TableMember(tableName, hierarchyName));
	}

	public void HierarchyCreated(TableMember mem)
	{
		TableChangedData(mem.Table);
		hierarchiesCreated.Add(mem);
	}

	public void HierarchyDeleted(string tableName, string hierarchyName)
	{
		HierarchyDeleted(new TableMember(tableName, hierarchyName));
	}

	public void HierarchyDeleted(TableMember mem)
	{
		TableChangedData(mem.Table);
		hierarchiesDeleted.Add(mem);
	}

	public void HierarchyModified(string tableName, string hierarchyName)
	{
		HierarchyModified(new TableMember(tableName, hierarchyName));
	}

	public void HierarchyModified(TableMember mem)
	{
		TableChangedData(mem.Table);
		hierarchiesModified.Add(mem);
	}

	public void HierarchyRenamed(string tableName, string oldHierarchyName, string newHierarchyName)
	{
		TableChangedData(tableName);
		hierarchiesRenamed.Add(new TableMemberRename(tableName, oldHierarchyName, newHierarchyName));
	}

	public void HierarchyRenamed(TableMember oldMem, TableMember newMem)
	{
		HierarchyRenamed(oldMem.Table, oldMem.Name, newMem.Name);
	}

	public void MeasureCreated(string tableName, string measureName)
	{
		MeasureCreated(new TableMember(tableName, measureName));
	}

	public void MeasureCreated(TableMember mem)
	{
		measuresCreated.Add(mem);
	}

	public void MeasureDeleted(TableMember mem)
	{
		measuresDeleted.Add(mem);
	}

	public void MeasureModified(string tableName, string measureName)
	{
		MeasureModified(new TableMember(tableName, measureName));
	}

	public void MeasureModified(TableMember mem)
	{
		TableChangedData(mem.Table);
		measuresModified.Add(mem);
	}

	public void MeasureRenamed(string tableName, string oldMeasureName, string newMeasureName)
	{
		measuresRenamed.Add(new TableMemberRename(tableName, oldMeasureName, newMeasureName));
	}

	public void MeasureRenamed(TableMember oldMem, TableMember newMem)
	{
		MeasureRenamed(oldMem.Table, oldMem.Name, newMem.Name);
	}

	public void AddRenamedTable(string oldName, string newName)
	{
		tablesDeleted.Add(oldName);
		tablesCreated.Add(newName);
		renamedTables[oldName] = newName;
	}

	public void AddRefreshedDataSource(string dataSourceId)
	{
		refreshedDataSources.Add(dataSourceId);
	}

	private static string[] ConvertTableMemberListToStringArray(HashSet<TableMember> list)
	{
		if (list.Count() == 0)
		{
			return null;
		}
		List<string> list2 = new List<string>();
		foreach (TableMember item in list)
		{
			list2.Add(item.Table);
			list2.Add(item.Name);
		}
		return list2.ToArray();
	}

	private static string[] ConvertTableMemberRenameListToStringArray(HashSet<TableMemberRename> list)
	{
		if (list.Count == 0)
		{
			return null;
		}
		List<string> list2 = new List<string>();
		foreach (TableMemberRename item in list)
		{
			list2.Add(item.Table);
			list2.Add(item.OldName);
			list2.Add(item.NewName);
		}
		return list2.ToArray();
	}
}
