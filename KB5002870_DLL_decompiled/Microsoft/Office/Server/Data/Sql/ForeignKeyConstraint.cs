using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Server.Data.Sql;

[Serializable]
public class ForeignKeyConstraint
{
	[Flags]
	internal enum FKOptions
	{
		None = 0,
		OnUpdateCascade = 1,
		OnDeleteCascade = 2
	}

	private Table m_tblLeft;

	private Table m_tblRight;

	private string m_tblRightName;

	private List<Column> m_colsLeft;

	private string[] m_colsRight;

	private string[] m_tblLeftExps;

	private string[] m_tblRightExps;

	private SqlSchema m_schema;

	private string m_name;

	private FKOptions m_opts;

	internal FKOptions Options => m_opts;

	internal string Name => m_name;

	internal string[] LeftExpressions => m_tblLeftExps;

	internal string[] RightExpressions => m_tblRightExps;

	internal Table LeftTable => m_tblLeft;

	internal string LeftTableName => m_tblLeft.Name;

	internal string RightTableName => m_tblRightName;

	internal Table RightTable
	{
		get
		{
			if (m_tblRight != null)
			{
				return m_tblRight;
			}
			return m_schema.Tables[m_tblRightName];
		}
	}

	internal IList<Column> LeftCols => m_colsLeft.AsReadOnly();

	internal IList<Column> RightCols
	{
		get
		{
			List<Column> list = new List<Column>(m_colsRight.Length);
			Table rightTable = RightTable;
			string[] colsRight = m_colsRight;
			foreach (string text in colsRight)
			{
				Column column = rightTable.LookupLogicalColumns(text);
				if (column == null)
				{
					throw new ArgumentException("Invalid constraint column " + text + " for table " + rightTable.Name);
				}
				list.Add(column);
			}
			return list.AsReadOnly();
		}
	}

	private static string GetPrimaryTableName(Table primaryTable)
	{
		if (primaryTable == null)
		{
			throw new ArgumentNullException("primaryTable");
		}
		return primaryTable.Name;
	}

	public ForeignKeyConstraint(string name, Table foreignTable, IEnumerable<Column> foreignColumns, Table primaryTable, IEnumerable<Column> primaryColumns)
		: this(null, name, foreignTable, ToNamesArray(foreignColumns), new string[0], primaryTable, GetPrimaryTableName(primaryTable), ToNamesArray(primaryColumns), new string[0], FKOptions.None)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (foreignTable == null)
		{
			throw new ArgumentNullException("foreignTable");
		}
		if (foreignColumns == null)
		{
			throw new ArgumentNullException("foreignColumns");
		}
		if (primaryTable == null)
		{
			throw new ArgumentNullException("primaryTable");
		}
		if (primaryColumns == null)
		{
			throw new ArgumentNullException("primaryColumns");
		}
	}

	private static string[] ToNamesArray(IEnumerable<Column> columns)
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

	internal ForeignKeyConstraint(SqlSchema schm, string fkconsName, Table tblLeft, string[] colsLeft, string[] tblLeftExps, string tblRightName, string[] colsRight, string[] tblRightExps, FKOptions opts)
		: this(schm, fkconsName, tblLeft, colsLeft, tblLeftExps, null, tblRightName, colsRight, tblRightExps, opts)
	{
	}

	internal ForeignKeyConstraint(SqlSchema schm, string fkconsName, Table tblLeft, string[] colsLeft, string[] tblLeftExps, Table tblRight, string tblRightName, string[] colsRight, string[] tblRightExps, FKOptions opts)
	{
		m_schema = schm;
		m_name = fkconsName;
		m_opts = opts;
		if (colsLeft.Length != colsRight.Length)
		{
			throw new ArgumentException("Invalid number of constraint columns for tables " + tblLeft.Name + " and " + tblRightName);
		}
		m_colsLeft = new List<Column>(colsLeft.Length);
		foreach (string text in colsLeft)
		{
			Column column = tblLeft.LookupLogicalColumns(text);
			if (column == null)
			{
				throw new ArgumentException("Invalid constraint column " + text + " for table " + tblLeft.Name);
			}
			m_colsLeft.Add(column);
		}
		m_colsRight = colsRight;
		m_tblRight = tblRight;
		m_tblRightName = tblRightName;
		m_tblRightExps = tblRightExps;
		m_tblLeft = tblLeft;
		m_tblLeftExps = tblLeftExps;
	}

	internal static string GetFKOptionsAsString(FKOptions optsIn)
	{
		string text = string.Empty;
		if ((optsIn & FKOptions.OnDeleteCascade) != FKOptions.None)
		{
			text += "ON DELETE CASCADE ";
		}
		if ((optsIn & FKOptions.OnUpdateCascade) != FKOptions.None)
		{
			text += "ON UPDATE CASCADE ";
		}
		return text;
	}

	internal string GetRightPredAndLeftRightJoin(string leftTblName, string rightTblName)
	{
		string text = "1=1";
		int num = 0;
		checked
		{
			while (RightExpressions != null && num < RightExpressions.Length)
			{
				text += string.Format(CultureInfo.InvariantCulture, " AND {2}.{0} {1}", new object[3]
				{
					RightTable.LookupLogicalColumns(RightExpressions[num]).Name,
					RightExpressions[num + 1],
					rightTblName
				});
				num += 2;
			}
			for (int i = 0; i < LeftCols.Count; i++)
			{
				text += string.Format(CultureInfo.InvariantCulture, " AND {2}.{0} = {3}.{1}", LeftCols[i].Name, RightCols[i].Name, leftTblName, rightTblName);
			}
			return text;
		}
	}

	internal string GetLeftPredicate(string tblName)
	{
		string text = "1=1";
		int num = 0;
		checked
		{
			while (LeftExpressions != null && num < LeftExpressions.Length)
			{
				text += string.Format(CultureInfo.InvariantCulture, " AND {2}.{0} {1}", new object[3]
				{
					LeftTable.LookupLogicalColumns(LeftExpressions[num]).Name,
					LeftExpressions[num + 1],
					tblName
				});
				num += 2;
			}
			for (int i = 0; i < LeftCols.Count; i++)
			{
				if (LeftCols[i].Nullable)
				{
					text += string.Format(CultureInfo.InvariantCulture, " AND {1}.{0} IS NOT NULL", new object[2]
					{
						LeftCols[i].Name,
						tblName
					});
				}
			}
			return text;
		}
	}
}
