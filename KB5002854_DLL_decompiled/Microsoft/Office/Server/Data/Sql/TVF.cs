using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.Office.Server.Data.Sql;

[Serializable]
internal class TVF
{
	[Flags]
	public enum LockHint
	{
		None = 0,
		NoLock = 1,
		UpdLock = 2,
		XLock = 4,
		RepeatableRead = 8,
		HoldLock = 0x10,
		ReadPast = 0x20,
		PagLock = 0x40,
		UpdHoldLock = 0x80,
		TabHoldLock = 0x100,
		ReadPastXLock = 0x200
	}

	private const string ParameterDelimiter = ",\r\n    ";

	public const string ColumnDelimiter = ",\r\n        ";

	private const string WhereDelimiter = " AND\r\n        ";

	private const string DropFunctionTemplate = "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n";

	internal const string RefreshFunctionTemplate = "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{1}].[{0}]') AND type = 'IF')\r\n    EXEC sys.sp_refreshsqlmodule '[{1}].[{0}]'\r\n";

	internal const string RefreshViewTemplate = "\r\nDECLARE @ViewName sysname\r\nDECLARE viewsToRefresh CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT N'[' +\r\n        OBJECT_SCHEMA_NAME(sed.referencing_id) +\r\n        N'].[' +\r\n        OBJECT_NAME(sed.referencing_id) +\r\n        N']'\r\n    FROM sys.sql_expression_dependencies AS sed\r\n    INNER JOIN sys.objects AS o\r\n    ON o.object_id = sed.referencing_id\r\n        AND o.type = 'V'\r\n    WHERE sed.referenced_id = OBJECT_ID('[{0}].[{1}]')\r\n\r\nOPEN viewsToRefresh\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM viewsToRefresh INTO @ViewName\r\n    IF @@FETCH_STATUS <> 0 \r\n        BREAK\r\n    EXEC sys.sp_refreshview @ViewName\r\nEND\r\nCLOSE viewsToRefresh\r\nDEALLOCATE viewsToRefresh\r\n";

	private const string FunctionTemplate = "\r\nCREATE FUNCTION [{0}].[{1}]\r\n(\r\n    {2}\r\n)\r\nRETURNS TABLE AS RETURN\r\n    SELECT\r\n        {3}\r\n    FROM\r\n        [{0}].[{4}] WITH ({5})\r\n    WHERE\r\n        {6}\r\nGO\r\n";

	private const string s_NotForDeleteSuffix = "_NotForDelete";

	private const string s_ValueSuffix = "_Value";

	private const string FunctionTemplateForEqLike = "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n\r\nCREATE FUNCTION [{0}].[{1}]\r\n(\r\n    {2}\r\n)\r\nRETURNS TABLE AS RETURN\r\n    SELECT\r\n        T1.*\r\n    FROM\r\n    (SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {7}\r\n    UNION ALL\r\n    SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {8}) AS T2\r\n    INNER LOOP JOIN\r\n        {3} AS T1 WITH (INDEX={9}{6})\r\n    {10}\r\nGO\r\n";

	private const string ValueFunctionTemplateForEqLike = "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n\r\nCREATE FUNCTION [{0}].[{1}]\r\n(\r\n    {2}\r\n)\r\nRETURNS TABLE AS RETURN\r\n    SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {7}\r\n    UNION ALL\r\n    SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {8}\r\nGO\r\n";

	private string m_schemaName;

	private string m_funcbase;

	private string m_funcname;

	private List<Restriction> m_params;

	private Index m_idx;

	private Index m_ciForUnion;

	private bool m_forPaging;

	private ColumnCollection m_columnsToSelect;

	private ForceSeekOptions m_fsOption;

	internal static string s_TVFRegex = "TVF_[\\w_]+";

	public ForceSeekOptions ForceSeekOption => m_fsOption;

	public string SchemaName => m_schemaName;

	public string FunctionBase => m_funcbase;

	public string FunctionName => m_funcname;

	public IList<Restriction> Restrictions => m_params.AsReadOnly();

	public Index Index => m_idx;

	public Index ClusteredIndexForUnion => m_ciForUnion;

	public LockHint LockHints { get; set; }

	public void UpdateRestrictions(List<Restriction> restrictions)
	{
		List<Restriction> list = m_params;
		try
		{
			m_params = restrictions;
			VerifyIndexColumns();
		}
		catch
		{
			m_params = list;
			throw;
		}
	}

	public TVF(string functionBase, string functionSuffix, Index index, params Restriction[] restrictions)
		: this(functionBase, functionSuffix, index, null, forPaging: false, LockHint.None, ColumnCollection.AllColumns, restrictions)
	{
	}

	public TVF(string functionSuffix, Index index, LockHint lockHints, params Restriction[] restrictions)
		: this(functionSuffix, index, lockHints, ForceSeekOptions.IndexHint, restrictions)
	{
	}

	internal TVF(string functionSuffix, Index index, LockHint lockHints, ForceSeekOptions fsOption, params Restriction[] restrictions)
		: this("dbo", index.Table.Name, functionSuffix, index, null, forPaging: false, lockHints, fsOption, ColumnCollection.AllColumns, restrictions)
	{
	}

	public TVF(string functionBase, string functionSuffix, Index index, LockHint lockHints, params Restriction[] restrictions)
		: this(functionBase, functionSuffix, index, null, forPaging: false, lockHints, ColumnCollection.AllColumns, restrictions)
	{
	}

	public TVF(string functionBase, string functionSuffix, Index index, Index ciIndexForUnion, LockHint lockHints, ColumnCollection columnsToSelect, params Restriction[] restrictions)
		: this(functionBase, functionSuffix, index, ciIndexForUnion, forPaging: false, lockHints, columnsToSelect, restrictions)
	{
	}

	public TVF(string functionBase, string functionSuffix, Index index, Index ciIndexForUnion, bool forPaging, LockHint lockHints, ColumnCollection columnsToSelect, params Restriction[] restrictions)
		: this("dbo", functionBase, functionSuffix, index, ciIndexForUnion, forPaging, lockHints, columnsToSelect, restrictions)
	{
	}

	public TVF(string schemaName, string functionBase, string functionSuffix, Index index, Index ciIndexForUnion, bool forPaging, LockHint lockHints, ColumnCollection columnsToSelect, params Restriction[] restrictions)
		: this(schemaName, functionBase, functionSuffix, index, ciIndexForUnion, forPaging, lockHints, ForceSeekOptions.IndexHint, columnsToSelect, restrictions)
	{
	}

	internal TVF(string schemaName, string functionBase, string functionSuffix, Index index, Index ciIndexForUnion, bool forPaging, LockHint lockHints, ForceSeekOptions fsOption, ColumnCollection columnsToSelect, params Restriction[] restrictions)
	{
		m_fsOption = fsOption;
		m_schemaName = schemaName;
		m_funcbase = functionBase;
		m_funcname = functionSuffix;
		m_params = new List<Restriction>(restrictions);
		m_idx = index;
		LockHints = lockHints;
		m_ciForUnion = ciIndexForUnion;
		m_forPaging = forPaging;
		m_columnsToSelect = ((columnsToSelect == null) ? ColumnCollection.AllColumns : columnsToSelect);
		VerifyIndexColumns();
	}

	public List<string> GetAllNames()
	{
		List<string> list = new List<string>();
		foreach (LockHint value in Enum.GetValues(typeof(LockHint)))
		{
			if ((value & LockHints) == value)
			{
				string text = FunctionNameHinted(value, m_funcbase, m_funcname);
				list.Add(text);
				if (m_ciForUnion != null)
				{
					list.Add(text + "_NotForDelete");
					list.Add(text + "_Value");
				}
			}
		}
		return list;
	}

	public void GenerateTVF(TextWriter tw, bool addForceSeek)
	{
		GenerateTVF(tw, addForceSeek, dropExisting: true, null, SchemaName);
	}

	public void GenerateTVF(TextWriter tw, bool addForceSeek, bool dropExisting)
	{
		GenerateTVF(tw, addForceSeek, dropExisting, null, SchemaName);
	}

	public void GenerateTVF(TextWriter tw, bool addForceSeek, bool dropExisting, SPDatabaseObjectPermissionManager permMgr, string schemaName)
	{
		if (m_ciForUnion != null)
		{
			tw.Write(GenerateTVFWithUnionAllForLastParam(addForceSeek));
			return;
		}
		if (m_forPaging)
		{
			GenerateTVFForPaging(tw, dropExisting, permMgr, schemaName);
			return;
		}
		string parameters = GetParameters(m_idx, m_params);
		string text = GetWhere(m_idx, m_params);
		string text2 = m_columnsToSelect.ToString();
		foreach (LockHint value in Enum.GetValues(typeof(LockHint)))
		{
			if ((value & LockHints) == value)
			{
				string text3 = FunctionNameHinted(value, m_funcbase, m_funcname);
				string text4 = FunctionHint(value);
				if (dropExisting)
				{
					tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n", schemaName, text3);
				}
				string text5 = null;
				if (addForceSeek)
				{
					string colsForForceseek = GetColsForForceseek(m_idx, m_params);
					text5 = ((m_fsOption == ForceSeekOptions.IndexAndColumnHint && !string.IsNullOrWhiteSpace(colsForForceseek)) ? string.Format(CultureInfo.InvariantCulture, "FORCESEEK({0}({1}))", new object[2] { m_idx.Name, colsForForceseek }) : ((m_fsOption != ForceSeekOptions.IndexHint || parameters.Length <= 0) ? string.Format(CultureInfo.InvariantCulture, "INDEX={0}", new object[1] { m_idx.Name }) : string.Format(CultureInfo.InvariantCulture, "FORCESEEK, INDEX={0}", new object[1] { m_idx.Name })));
				}
				else
				{
					text5 = string.Format(CultureInfo.InvariantCulture, "INDEX={0}", new object[1] { m_idx.Name });
				}
				if (!string.IsNullOrWhiteSpace(text4))
				{
					text5 = text4 + text5;
				}
				tw.WriteLine("\r\nCREATE FUNCTION [{0}].[{1}]\r\n(\r\n    {2}\r\n)\r\nRETURNS TABLE AS RETURN\r\n    SELECT\r\n        {3}\r\n    FROM\r\n        [{0}].[{4}] WITH ({5})\r\n    WHERE\r\n        {6}\r\nGO\r\n", schemaName, text3, parameters, text2, m_idx.Table.Name, text5, text);
				tw.WriteLine();
				if (permMgr != null)
				{
					string grantPermissionScript = permMgr.GetGrantPermissionScript(text3, DatabaseObjectType.TVF, schemaName);
					tw.WriteLine(grantPermissionScript);
					tw.WriteLine("GO");
				}
			}
		}
	}

	private void GenerateTVFForPaging(TextWriter tw, bool dropExisting, SPDatabaseObjectPermissionManager permMgr, string schemaName)
	{
		string parameters = GetParameters(m_idx, m_params);
		foreach (LockHint value in Enum.GetValues(typeof(LockHint)))
		{
			if ((value & LockHints) == value)
			{
				string text = FunctionNameHinted(value, m_funcbase, m_funcname);
				string lockHint2 = FunctionHint(value);
				if (dropExisting)
				{
					tw.WriteLine("\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n", schemaName, text);
				}
				tw.WriteLine("\r\n        CREATE FUNCTION [{0}].[{1}]\r\n        (\r\n            {2}\r\n        )\r\n        RETURNS TABLE AS RETURN\r\n            {3}\r\n        GO", schemaName, text, parameters, m_idx.Table.GetQueryForPaging(m_idx, m_params, SchemaName, lockHint2));
				if (permMgr != null)
				{
					string grantPermissionScript = permMgr.GetGrantPermissionScript(text, DatabaseObjectType.TVF, schemaName);
					tw.WriteLine(grantPermissionScript);
					tw.WriteLine("GO");
				}
			}
		}
	}

	private string GenerateTVFWithUnionAllForLastParam(bool addForceSeek)
	{
		checked
		{
			StringBuilder stringBuilder = new StringBuilder(m_params.Count * 30);
			List<Restriction> list = new List<Restriction>(m_params.Count);
			foreach (Restriction item in m_params)
			{
				list.Add(item);
			}
			string paramName = list[list.Count - 1].ParamName;
			ParameterLikeRestrictionNoNull parameterLikeRestrictionNoNull = new ParameterLikeRestrictionNoNull(paramName);
			List<Restriction> list2 = new List<Restriction>(list.Count + 1);
			foreach (Restriction item2 in list)
			{
				list2.Add(item2);
			}
			list2.Add(parameterLikeRestrictionNoNull);
			string parameters = GetParameters(m_idx, list2);
			string text = GetWhere(m_idx, list);
			list[list.Count - 1] = parameterLikeRestrictionNoNull;
			string text2 = GetWhere(m_idx, list);
			foreach (LockHint value in Enum.GetValues(typeof(LockHint)))
			{
				if ((value & LockHints) != value)
				{
					continue;
				}
				string text3 = FunctionNameHinted(value, m_funcbase, m_funcname);
				string text4 = text3 + "_NotForDelete";
				string text5 = FunctionHint(value);
				string text6 = "ON\n";
				foreach (Column column in m_ciForUnion.Columns)
				{
					if (text6 != "ON\n")
					{
						text6 += " AND\n";
					}
					text6 = ((!column.Nullable) ? (text6 + string.Format(CultureInfo.InvariantCulture, "                    T1.{0} = T2.{0}", new object[1] { column.Name })) : (text6 + string.Format(CultureInfo.InvariantCulture, "                    ((T1.{0} IS NULL AND T2.{0} IS NULL) OR (T1.{0} = T2.{0}))", new object[1] { column.Name })));
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n\r\nCREATE FUNCTION [{0}].[{1}]\r\n(\r\n    {2}\r\n)\r\nRETURNS TABLE AS RETURN\r\n    SELECT\r\n        T1.*\r\n    FROM\r\n    (SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {7}\r\n    UNION ALL\r\n    SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {8}) AS T2\r\n    INNER LOOP JOIN\r\n        {3} AS T1 WITH (INDEX={9}{6})\r\n    {10}\r\nGO\r\n", SchemaName, text4, parameters, m_idx.Table.Name, text5, m_idx.Name, (parameters.Length > 0 && addForceSeek) ? ", FORCESEEK" : "", text, text2, m_ciForUnion.Name, text6);
				string text7 = text3 + "_Value";
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[{0}].[{1}]') AND type = 'IF')\r\n    DROP FUNCTION [{0}].[{1}]\r\nGO\r\n\r\nCREATE FUNCTION [{0}].[{1}]\r\n(\r\n    {2}\r\n)\r\nRETURNS TABLE AS RETURN\r\n    SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {7}\r\n    UNION ALL\r\n    SELECT\r\n        *\r\n    FROM\r\n        {3} WITH ({4}INDEX={5}{6})\r\n    WHERE\r\n        {8}\r\nGO\r\n", SchemaName, text7, parameters, m_idx.Table.Name, text5, m_idx.Name, (parameters.Length > 0 && addForceSeek) ? ", FORCESEEK" : "", text, text2);
			}
			return stringBuilder.ToString();
		}
	}

	private static string FunctionNameHinted(LockHint lh, string functionBase, string functionSuffix)
	{
		string text = "";
		text = lh switch
		{
			LockHint.NoLock => "NoLock_", 
			LockHint.UpdLock => "UpdLock_", 
			LockHint.XLock => "XLock_", 
			LockHint.RepeatableRead => "RepeatableRead_", 
			LockHint.HoldLock => "HoldLock_", 
			LockHint.ReadPast => "ReadPast_", 
			LockHint.PagLock => "PagLock_", 
			LockHint.UpdHoldLock => "UpdHoldLock_", 
			LockHint.TabHoldLock => "TabHoldLock_", 
			LockHint.ReadPastXLock => "ReadPastXLock_", 
			_ => "", 
		};
		return string.Format(CultureInfo.InvariantCulture, "TVF_{0}_{1}{2}", new object[3] { functionBase, text, functionSuffix });
	}

	private static string FunctionHint(LockHint lh)
	{
		return lh switch
		{
			LockHint.NoLock => "NOLOCK, ", 
			LockHint.UpdLock => "UPDLOCK, ", 
			LockHint.XLock => "XLOCK, ", 
			LockHint.RepeatableRead => "REPEATABLEREAD, ", 
			LockHint.HoldLock => "HOLDLOCK, ", 
			LockHint.ReadPast => "READPAST, ", 
			LockHint.PagLock => "PAGLOCK, ", 
			LockHint.UpdHoldLock => "UPDLOCK, HOLDLOCK, ", 
			LockHint.TabHoldLock => "TABLOCK, HOLDLOCK, ", 
			LockHint.ReadPastXLock => "READPAST, XLOCK, ", 
			_ => "", 
		};
	}

	private static string GetParameters(Index index, List<Restriction> restricts)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (Restriction restrict in restricts)
		{
			string parameter = restrict.GetParameter(index.Table);
			if (parameter != null)
			{
				if (!flag)
				{
					stringBuilder.Append(",\r\n    ");
				}
				stringBuilder.Append(parameter);
				flag = false;
			}
		}
		return stringBuilder.ToString();
	}

	private static string GetWhere(Index index, List<Restriction> restricts)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (Restriction restrict in restricts)
		{
			string value = restrict.GetWhere(index.Table);
			if (!flag)
			{
				stringBuilder.Append(" AND\r\n        ");
			}
			stringBuilder.Append(value);
			flag = false;
		}
		return stringBuilder.ToString();
	}

	private static bool ListRestrictionAnyForceSeek(Column col, List<Restriction> restricts)
	{
		foreach (Restriction restrict in restricts)
		{
			bool flag = false;
			if (restrict is ConstantRestriction)
			{
				flag = true;
			}
			else if (restrict is ParameterRestriction)
			{
				flag = true;
			}
			else if (restrict is ConstantOrConstantRestriction)
			{
				flag = ((ConstantOrConstantRestriction)restrict).ShouldUseInIndexSeek;
			}
			if (flag && restrict.ParamName.Equals(col.Name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static string GetColsForForceseek(Index index, List<Restriction> restricts)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (Column column in index.Columns)
		{
			if (ListRestrictionAnyForceSeek(column, restricts))
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(column.Name);
				flag = false;
				continue;
			}
			break;
		}
		return stringBuilder.ToString();
	}

	private void VerifyIndexColumns()
	{
		int num = -1;
		checked
		{
			foreach (Column column in m_idx.Columns)
			{
				bool flag = false;
				foreach (Restriction item in m_params)
				{
					if (string.Compare(item.ParamName, column.Name, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					num++;
					continue;
				}
				break;
			}
			if (num != -1 && num != m_idx.Columns.Count - 1)
			{
				for (num++; num < m_idx.Columns.Count; num++)
				{
					foreach (Restriction item2 in m_params)
					{
						if (string.Compare(item2.ParamName, m_idx.Columns[num].Name, StringComparison.OrdinalIgnoreCase) == 0)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "TVFs : WARNING Function {0} specifies column {1} that doesn't match index {2}.", new object[3]
							{
								m_funcbase + "_" + m_funcname,
								item2.ParamName,
								m_idx.Name
							}));
						}
					}
				}
			}
			if (m_ciForUnion != null && !Index.IsIndexTypeClustered(m_idx.Table.Indicies[m_ciForUnion.Name].Type))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "CI {0} for TVF_{1}_{2} is not correct CI", new object[3] { m_ciForUnion.Name, m_funcbase, m_funcname }));
			}
		}
	}
}
