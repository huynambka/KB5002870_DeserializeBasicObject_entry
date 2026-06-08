using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal sealed class IndexColumn
{
	internal string ColumnName { get; set; }

	internal string ColumnID { get; set; }

	internal bool IsSortDescending { get; set; }

	internal IndexColumn(string name, bool isSortDescending = false)
	{
		ColumnName = name;
		ColumnID = name;
		IsSortDescending = isSortDescending;
	}

	internal bool EqualsDefinition(IndexColumn compareIndexColumn)
	{
		if (ColumnID.Equals(compareIndexColumn.ColumnID, StringComparison.Ordinal))
		{
			return IsSortDescending == compareIndexColumn.IsSortDescending;
		}
		return false;
	}

	internal static bool EqualsDefinition(ICollection<IndexColumn> lhsIndexColumns, ICollection<IndexColumn> rhsIndexColumns)
	{
		if (lhsIndexColumns == null && rhsIndexColumns == null)
		{
			return true;
		}
		if (lhsIndexColumns != null && rhsIndexColumns != null && lhsIndexColumns.Count == rhsIndexColumns.Count)
		{
			foreach (IndexColumn rhsIndexColumn in rhsIndexColumns)
			{
				Func<IndexColumn, bool> predicate = (IndexColumn column) => string.Equals(column.ColumnID, rhsIndexColumn.ColumnID, StringComparison.Ordinal);
				IndexColumn indexColumn = lhsIndexColumns.FirstOrDefault(predicate);
				if (indexColumn == null || !indexColumn.EqualsDefinition(rhsIndexColumn))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	internal static bool IsDependentColumn(IEnumerable<IndexColumn> indexColumns, string name)
	{
		return indexColumns.Any((IndexColumn column) => string.Equals(column.ColumnName, name, StringComparison.Ordinal));
	}

	internal static void UpdateIndexColumnsWithColumnIds(IEnumerable<IndexColumn> indexColumns, Table table)
	{
		foreach (IndexColumn indexColumn in indexColumns)
		{
			indexColumn.ColumnID = table.Columns[indexColumn.ColumnName].ID ?? indexColumn.ColumnName;
		}
	}
}
