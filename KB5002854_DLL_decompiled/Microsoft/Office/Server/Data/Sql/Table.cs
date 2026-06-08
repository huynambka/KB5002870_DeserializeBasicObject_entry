using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Server.Data.Sql;

[Serializable]
public class Table
{
	private string m_name;

	private Dictionary<string, TVF> m_tvfs;

	private Dictionary<string, Column> m_columns;

	private PartitionOptions m_backuprestore;

	private Column m_partitionKeyCol;

	private LargeValueTypesOffRowOption m_blobsOffRow;

	private bool m_allowLockEscalation;

	private bool m_hasColumnSet;

	private Dictionary<string, Index> m_indicies = new Dictionary<string, Index>(StringComparer.OrdinalIgnoreCase);

	internal Column PartitionColumn => m_partitionKeyCol;

	internal bool AllowLockEscalation => m_allowLockEscalation;

	internal PartitionOptions BackupSetting
	{
		get
		{
			return m_backuprestore;
		}
		set
		{
			m_backuprestore = value;
		}
	}

	internal LargeValueTypesOffRowOption LargeValuesOffRow => m_blobsOffRow;

	internal Dictionary<string, Column> SchemaColumns => m_columns;

	internal Dictionary<string, TVF> TVFs => m_tvfs;

	internal Dictionary<string, Index> Indicies => m_indicies;

	internal string Name => m_name;

	internal virtual bool HasCustomCopySql { get; set; }

	private static bool IsPrimaryKeyIndexType(IndexType it)
	{
		if (it != IndexType.ClusteredPrimaryKey)
		{
			return it == IndexType.NonClusteredPrimaryKey;
		}
		return true;
	}

	internal IEnumerable<Column> GetPrimaryKeyColumns()
	{
		List<Column> list = new List<Column>();
		foreach (Index value in Indicies.Values)
		{
			if (!IsPrimaryKeyIndexType(value.Type))
			{
				continue;
			}
			foreach (Column column in value.Columns)
			{
				list.Add(column);
			}
			break;
		}
		return list;
	}

	internal Column LookupPhysicalColumns(string colName)
	{
		foreach (Column physicalColumn in GetPhysicalColumns())
		{
			if (physicalColumn.Name.Equals(colName, StringComparison.OrdinalIgnoreCase))
			{
				return physicalColumn;
			}
		}
		throw new InvalidOperationException("Could not find physical column " + colName + " in table " + Name);
	}

	internal Column LookupLogicalColumns(string colName)
	{
		foreach (Column logicalColumn in GetLogicalColumns())
		{
			if (logicalColumn.Name.Equals(colName, StringComparison.OrdinalIgnoreCase))
			{
				return logicalColumn;
			}
		}
		throw new InvalidOperationException("Could not find logical column " + colName + " in table " + Name);
	}

	internal IEnumerable<Column> GetPhysicalColumns()
	{
		foreach (Column col in m_columns.Values)
		{
			if (!(col is ComputedColumn) && (!m_hasColumnSet || !(col is SparseColumn)))
			{
				yield return col;
			}
		}
	}

	internal IEnumerable<Column> GetLogicalColumns()
	{
		foreach (Column col in m_columns.Values)
		{
			if (!(col is SparseColumnSet))
			{
				yield return col;
			}
		}
	}

	internal string GetQueryForPaging(Index idx, List<Restriction> paramNames, string schemaName, string lockHint)
	{
		string text = null;
		if (idx == null || !Index.IsIndexCompatibleForPaging(idx))
		{
			throw new ArgumentNullException();
		}
		if (paramNames.Count != idx.Columns.Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		bool flag = false;
		if (!string.IsNullOrEmpty(idx.WhereClause))
		{
			string text2 = idx.WhereClause.Replace("WHERE", "");
			text += string.Format(CultureInfo.InvariantCulture, "({0}) AND (", new object[1] { text2 });
		}
		checked
		{
			for (int i = 0; i < idx.Columns.Count; i++)
			{
				string text3 = "@" + paramNames[i].ParamName;
				if (paramNames[i] is ParameterPagingRestriction)
				{
					text = text + idx.Columns[i].Name + " > " + text3;
					if (i < idx.Columns.Count - 1)
					{
						text += string.Format(CultureInfo.InvariantCulture, " OR ({0} = {1} AND (", new object[2]
						{
							idx.Columns[i].Name,
							text3
						});
					}
				}
				else
				{
					flag = true;
					text += string.Format(CultureInfo.InvariantCulture, "{0} AND ((", new object[1] { paramNames[i].GetWhere(idx.Table) });
				}
			}
			string empty = string.Empty;
			if (!string.IsNullOrEmpty(idx.WhereClause))
			{
				empty = string.Format(CultureInfo.InvariantCulture, " INDEX={0}", new object[1] { idx.Name });
			}
			else if (flag)
			{
				string text4 = string.Empty;
				for (int j = 0; j < paramNames.Count; j++)
				{
					Restriction restriction = paramNames[j];
					if (!(restriction.GetType() == typeof(ParameterRestriction)))
					{
						break;
					}
					text4 = ((text4.Length != 0) ? (text4 + "," + restriction.ParamName) : (text4 + restriction.ParamName));
				}
				empty = string.Format(CultureInfo.InvariantCulture, "FORCESEEK({0}({1}))", new object[2] { idx.Name, text4 });
			}
			else
			{
				empty = string.Format(CultureInfo.InvariantCulture, "FORCESCAN, INDEX={0}", new object[1] { idx.Name });
			}
			if (!string.IsNullOrWhiteSpace(lockHint))
			{
				empty = lockHint + empty;
			}
			for (int k = 0; k < idx.Columns.Count - 1; k++)
			{
				text += "))";
			}
			if (!string.IsNullOrEmpty(idx.WhereClause))
			{
				text += ")";
			}
			return string.Format(CultureInfo.InvariantCulture, "\r\n    SELECT\r\n        *\r\n    FROM\r\n        [{3}].[{0}] WITH ({1})\r\n    WHERE\r\n        {2}", idx.Table.Name, empty, text, schemaName);
		}
	}

	public Table(string name, PartitionOptions partOpts, IEnumerable<Column> columns, bool partitioned, LargeValueTypesOffRowOption largeValueTypesOption)
		: this(name, partOpts, largeValueTypesOption, partitioned ? "SiteId" : null, ToArray(columns))
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (columns == null)
		{
			throw new ArgumentNullException("columns");
		}
	}

	internal Table(string name, PartitionOptions partOpts, LargeValueTypesOffRowOption blobsOffRow, string partitionKeyCol, Column[] columns)
		: this(name, partOpts, blobsOffRow, allowLockEscalation: false, partitionKeyCol, columns)
	{
	}

	internal Table(string name, PartitionOptions partOpts, LargeValueTypesOffRowOption blobsOffRow, bool allowLockEscalation, string partitionKeyCol, Column[] columns)
	{
		m_name = name;
		m_backuprestore = partOpts;
		m_blobsOffRow = blobsOffRow;
		m_allowLockEscalation = allowLockEscalation;
		m_columns = new Dictionary<string, Column>(StringComparer.OrdinalIgnoreCase);
		m_tvfs = new Dictionary<string, TVF>(StringComparer.OrdinalIgnoreCase);
		AddColumns(columns);
		if (partitionKeyCol != null)
		{
			m_partitionKeyCol = SchemaColumns[partitionKeyCol];
		}
	}

	private static T[] ToArray<T>(IEnumerable<T> enumerable)
	{
		int num = 0;
		checked
		{
			foreach (T item in enumerable)
			{
				_ = item;
				num++;
			}
			T[] array = new T[num];
			int num2 = 0;
			foreach (T item2 in enumerable)
			{
				array[num2] = item2;
				num2++;
			}
			return array;
		}
	}

	internal static bool CanSerializeAndDeserialize(PartitionOptions bt)
	{
		return (bt & PartitionOptions.ShouldBackupAndRestore) != 0;
	}

	internal static bool CanDelete(PartitionOptions bt)
	{
		return (bt & PartitionOptions.ShouldDelete) != 0;
	}

	internal static bool NeedsPartitionColumn(PartitionOptions bt)
	{
		if (!CanSerializeAndDeserialize(bt))
		{
			return CanDelete(bt);
		}
		return true;
	}

	internal bool HasIdentity()
	{
		foreach (Column logicalColumn in GetLogicalColumns())
		{
			if (logicalColumn is IdentityColumn)
			{
				return true;
			}
		}
		return false;
	}

	internal void AddColumns(Column[] columns)
	{
		foreach (Column column in columns)
		{
			if (column is SparseColumnSet)
			{
				m_hasColumnSet = true;
			}
			m_columns.Add(column.Name, column);
		}
	}

	internal void AddColumnsNoDuplicate(Column[] columns)
	{
		foreach (Column column in columns)
		{
			if (column is SparseColumnSet)
			{
				m_hasColumnSet = true;
			}
			m_columns[column.Name] = column;
		}
	}
}
