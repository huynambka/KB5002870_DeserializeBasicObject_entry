using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace Microsoft.Office.Project.Server.Schema;

internal static class TypedDataSetUtilities
{
	public static void AllowNullsInNonTypedColumns(DataTable table, params string[] typedColumnNames)
	{
		HashSet<string> typedColumnsSet = new HashSet<string>(typedColumnNames);
		Action<DataColumn> allowNullInNonTypedColumns = delegate(DataColumn column)
		{
			if (!column.AllowDBNull && !typedColumnsSet.Contains(column.ColumnName))
			{
				column.AllowDBNull = true;
			}
		};
		table.ColumnChanged += delegate(object sender, DataColumnChangeEventArgs e)
		{
			allowNullInNonTypedColumns(e.Column);
		};
		table.ColumnChanging += delegate(object sender, DataColumnChangeEventArgs e)
		{
			allowNullInNonTypedColumns(e.Column);
		};
		table.Columns.CollectionChanged += delegate(object sender, CollectionChangeEventArgs e)
		{
			if (e.Action == CollectionChangeAction.Refresh)
			{
				foreach (DataColumn column in table.Columns)
				{
					allowNullInNonTypedColumns(column);
				}
				return;
			}
			DataColumn dataColumn = e.Element as DataColumn;
			if (e.Action == CollectionChangeAction.Remove)
			{
				typedColumnsSet.Remove(dataColumn.ColumnName);
			}
			else
			{
				allowNullInNonTypedColumns(dataColumn);
			}
		};
	}

	internal static TDataType ReadVersionedColumnValue<TDataType>(this DataRow row, DataColumn column)
	{
		return (TDataType)row[column, (row.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current];
	}
}
