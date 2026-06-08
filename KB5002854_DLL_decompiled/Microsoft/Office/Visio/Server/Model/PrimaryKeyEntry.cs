using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class PrimaryKeyEntry
{
	private string columnNameID;

	private Dictionary<long, string> rowIDToColumnValues;

	internal string ColumnNameID => columnNameID;

	internal PrimaryKeyEntry(string columnIdentfier)
	{
		columnNameID = columnIdentfier;
	}

	internal void AddRowColumnValue(long rowID, string columnValue)
	{
		if (rowIDToColumnValues == null)
		{
			rowIDToColumnValues = new Dictionary<long, string>();
		}
		if (rowIDToColumnValues.ContainsKey(rowID))
		{
			throw new ArgumentException(null, "rowID");
		}
		rowIDToColumnValues.Add(rowID, columnValue);
	}

	internal bool TryGetColumnValueForRow(long rowID, out string columnValue)
	{
		columnValue = null;
		if (rowIDToColumnValues != null)
		{
			return rowIDToColumnValues.TryGetValue(rowID, out columnValue);
		}
		return false;
	}

	internal Dictionary<long, string> GetRowIDToColumnMap()
	{
		return rowIDToColumnValues;
	}
}
