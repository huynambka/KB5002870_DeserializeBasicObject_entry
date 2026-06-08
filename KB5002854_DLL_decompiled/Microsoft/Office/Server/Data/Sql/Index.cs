using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace Microsoft.Office.Server.Data.Sql;

[Serializable]
public class Index
{
	private string m_name;

	private Table m_table;

	private List<Column> m_columns;

	private List<Column> m_includeCols;

	private IndexType m_type;

	private FillFactor m_factor;

	private List<bool> m_sortAsc;

	private string m_whereClause;

	private bool m_createOnline;

	internal string Name => m_name;

	internal Table Table => m_table;

	internal IList<Column> Columns => m_columns.AsReadOnly();

	internal IList<Column> IncludeColumns
	{
		get
		{
			if (m_includeCols != null)
			{
				return m_includeCols.AsReadOnly();
			}
			return null;
		}
	}

	internal IList<bool> SortColumnAsc
	{
		get
		{
			if (m_sortAsc != null)
			{
				return m_sortAsc.AsReadOnly();
			}
			return null;
		}
	}

	internal FillFactor FillFactorSetting => m_factor;

	internal string FillFactorText => FillFactorSetting switch
	{
		FillFactor.Default => "95", 
		FillFactor.NotFull => "95", 
		FillFactor.Full => "100", 
		FillFactor.NotFullLargeRow => "80", 
		_ => throw new InvalidOperationException("The property FillFactor has an llegal value or there is a missing case in FillFactorText."), 
	};

	internal IndexType Type => m_type;

	internal bool CreateOnline => m_createOnline;

	internal string WhereClause
	{
		get
		{
			if (string.IsNullOrEmpty(m_whereClause))
			{
				return "";
			}
			return string.Format(CultureInfo.InvariantCulture, " WHERE {0}", new object[1] { m_whereClause });
		}
	}

	private static string[] ColumnsToStringArray(IEnumerable<Column> columns)
	{
		int num = 0;
		checked
		{
			foreach (Column column in columns)
			{
				_ = column;
				num++;
			}
			string[] array = new string[num];
			int num2 = 0;
			foreach (Column column2 in columns)
			{
				array[num2] = column2.Name;
				num2++;
			}
			return array;
		}
	}

	public Index(string name, Table table, IndexType type, IEnumerable<Column> columns)
		: this(name, table, type, FillFactor.Default, ColumnsToStringArray(columns), null, null, null, createOnline: false)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (table == null)
		{
			throw new ArgumentNullException("table");
		}
		if (columns == null)
		{
			throw new ArgumentNullException("columns");
		}
	}

	internal Index(string name, Table table, IndexType type, string[] columns)
		: this(name, table, type, FillFactor.Default, columns, null, null, null, createOnline: false)
	{
	}

	internal Index(string name, Table table, IndexType type, FillFactor ffactor, string[] columns)
		: this(name, table, type, ffactor, columns, null, null, null, createOnline: false)
	{
	}

	internal Index(string name, Table table, IndexType type, FillFactor ffactor, string[] columns, bool[] sortAsc, string[] includeCols, string whereClause)
		: this(name, table, type, ffactor, columns, sortAsc, includeCols, whereClause, createOnline: false)
	{
	}

	internal Index(string name, Table table, IndexType type, FillFactor ffactor, string[] columns, bool[] sortAsc, string[] includeCols, string whereClause, bool createOnline)
	{
		m_name = name;
		m_table = table;
		m_columns = new List<Column>();
		if (sortAsc != null)
		{
			m_sortAsc = new List<bool>(sortAsc);
		}
		m_type = type;
		m_factor = ffactor;
		m_whereClause = whereClause;
		m_createOnline = createOnline;
		bool flag = includeCols != null && includeCols.Length > 0;
		foreach (string text in columns)
		{
			Column column = table.LookupLogicalColumns(text);
			if (column == null)
			{
				throw new ArgumentException("Bad column in index. " + name + ":" + text);
			}
			m_columns.Add(column);
		}
		if (flag)
		{
			m_includeCols = new List<Column>();
			foreach (string text2 in includeCols)
			{
				Column column2 = table.LookupLogicalColumns(text2);
				if (column2 == null)
				{
					throw new ArgumentException("Bad include column in index. " + name + ":" + text2);
				}
				m_includeCols.Add(column2);
			}
		}
		if (flag && IsIndexTypePK(type))
		{
			throw new InvalidOperationException("Cannot include columns on a PK");
		}
	}

	internal static bool IsIndexCompatibleForPaging(Index i)
	{
		if (!IsIndexTypeUnique(i.Type))
		{
			return false;
		}
		foreach (Column column in i.Columns)
		{
			if (column.Nullable)
			{
				return false;
			}
			switch (column.BaseType)
			{
			case SqlDbType.NVarChar:
			case SqlDbType.VarBinary:
				if (column.Size == -1)
				{
					return false;
				}
				break;
			default:
				return false;
			case SqlDbType.BigInt:
			case SqlDbType.Bit:
			case SqlDbType.Int:
			case SqlDbType.UniqueIdentifier:
			case SqlDbType.TinyInt:
				break;
			}
		}
		return true;
	}

	internal static bool IsIndexTypeUnique(IndexType t)
	{
		switch (t)
		{
		case IndexType.ClusteredPrimaryKey:
		case IndexType.NonClusteredPrimaryKey:
		case IndexType.ClusteredUnique:
		case IndexType.NonClusteredUnique:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsIndexTypePK(IndexType t)
	{
		switch (t)
		{
		case IndexType.ClusteredPrimaryKey:
		case IndexType.NonClusteredPrimaryKey:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsIndexTypeClustered(IndexType t)
	{
		switch (t)
		{
		case IndexType.ClusteredPrimaryKey:
		case IndexType.ClusteredNonUnique:
		case IndexType.ClusteredUnique:
			return true;
		default:
			return false;
		}
	}
}
