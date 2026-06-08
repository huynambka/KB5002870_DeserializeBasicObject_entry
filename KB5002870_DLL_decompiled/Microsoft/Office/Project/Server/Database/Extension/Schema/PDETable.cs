using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.Office.Project.Server.Database.Extension.Schema;

internal class PDETable
{
	public static Table GetInstance(ITableDefinition source, Dictionary<string, Column> columns)
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (string.IsNullOrEmpty(source.Name))
		{
			throw new ArgumentException("Cannot create an ITable object with an empty name.", "source");
		}
		if (string.IsNullOrEmpty(source.Schema))
		{
			throw new ArgumentException("Cannot create an ITable object with an empty name.", "source");
		}
		if (!PDEColumn.CheckDuplicateColumns(source.Columns.Select((IColumnDefinition c) => c.ColumnIdentifier)))
		{
			throw new ArgumentException("Cannot create an ITable object with duplicate columns.", "source");
		}
		if (source.Columns.Any((IColumnDefinition c) => !c.IsComputed && !columns.ContainsKey(c.ColumnIdentifier)))
		{
			throw new ArgumentException("Cannot create an ITable object with unknown columns.", "source");
		}
		if (source.Indices != null)
		{
			if (source.Indices.Any((IIndexDefinition i) => !PDEColumn.CheckDuplicateColumns(i.Columns)))
			{
				throw new ArgumentException("Cannot create an ITable object with duplicate indexed columns in any index.", "source");
			}
			if (source.Indices.Any((IIndexDefinition i) => i.IncludedColumns != null && !PDEColumn.CheckDuplicateColumns(i.IncludedColumns)))
			{
				throw new ArgumentException("Cannot create an ITable object with duplicate included columns in any index.", "source");
			}
		}
		string text = RemoveSchemaFromName(source);
		return new Table(text, GetPartitionOptions(source), (IEnumerable<Column>)new List<Column>(from c in source.Columns
			where !c.IsComputed
			select columns[c.ColumnIdentifier]), source.IsPartitioned, (LargeValueTypesOffRowOption)1);
	}

	public static string RemoveSchemaFromName(ITableDefinition source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (string.IsNullOrEmpty(source.Name) || string.IsNullOrEmpty(source.Schema))
		{
			throw new ArgumentException("Invalid table name or schema", "source");
		}
		if (!source.Name.StartsWith(source.Schema + "."))
		{
			return source.Name;
		}
		return source.Name.Substring(source.Schema.Length + 1);
	}

	private static PartitionOptions GetPartitionOptions(ITableDefinition table)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		PartitionOptions val = (PartitionOptions)0;
		if (table.IsPartitioned)
		{
			val = (PartitionOptions)(val | 9);
		}
		if (table.Columns.Any((IColumnDefinition c) => c.IsIdentity))
		{
			val = (PartitionOptions)(val | 2);
		}
		return val;
	}
}
