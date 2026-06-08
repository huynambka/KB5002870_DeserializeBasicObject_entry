using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class SqlConditionPart : IContainerSqlPart, ISqlPart
{
	private static readonly Regex FIND_PLACEHOLDERS = new Regex("(?<!\\{)\\{[0-9]+?\\}(?!})");

	private StringBuilder conditionFormula = new StringBuilder();

	private List<SqlColumnReferenceBase> referencedColumns;

	private Dictionary<string, object> parameters = new Dictionary<string, object>();

	public string Template => conditionFormula.ToString().TrimStart();

	public IEnumerable<KeyValuePair<string, object>> ParameterValues => parameters;

	protected SqlConditionPart()
	{
	}

	public static SqlConditionPart GetInstance()
	{
		return new SqlConditionPart();
	}

	public static SqlConditionPart GetInstance(string conditionTemplate, params SqlColumnReferenceBase[] referencedColumnsList)
	{
		foreach (Match item in FIND_PLACEHOLDERS.Matches(conditionTemplate))
		{
			string s = item.Value.TrimStart('{').TrimEnd('}');
			if (!int.TryParse(s, out var result))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid template argument: {0}", new object[1] { conditionTemplate }));
			}
			if (result < 0 || result >= referencedColumnsList.Length)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid template argument: {0}. The placeholder {{{1}}} does not have a value specified", new object[2] { conditionTemplate, result }));
			}
		}
		SqlConditionPart sqlConditionPart = new SqlConditionPart();
		sqlConditionPart.conditionFormula = new StringBuilder(conditionTemplate);
		sqlConditionPart.referencedColumns = new List<SqlColumnReferenceBase>(referencedColumnsList);
		return sqlConditionPart;
	}

	public void UpdateTableReferences(SqlTableReference oldTableRef, SqlTableReference newTableRef)
	{
		if (!oldTableRef.IsSameTable(newTableRef))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Cannot change table for column {0}. The specified new table is different: {1}", new object[2]
			{
				oldTableRef.GetSqlString(),
				newTableRef.GetSqlString()
			}));
		}
		if (referencedColumns != null)
		{
			for (int i = 0; i < referencedColumns.Count; i++)
			{
				referencedColumns[i] = referencedColumns[i].UpdateTableReferences(oldTableRef, newTableRef);
			}
		}
	}

	public IEnumerable<SqlColumnReferenceBase> GetAllReferencedColumns()
	{
		if (referencedColumns == null)
		{
			yield break;
		}
		foreach (SqlColumnReferenceBase colRef in referencedColumns)
		{
			yield return colRef;
			foreach (SqlColumnReference allReferencedColumn in colRef.GetAllReferencedColumns())
			{
				yield return allReferencedColumn;
			}
		}
	}

	public IEnumerable<SqlTableReference> GetAllReferencedTables()
	{
		if (referencedColumns == null)
		{
			yield break;
		}
		foreach (SqlColumnReferenceBase colRef in referencedColumns)
		{
			foreach (SqlTableReference allReferencedTable in colRef.GetAllReferencedTables())
			{
				yield return allReferencedTable;
			}
		}
	}

	public void AddColumnReference(SqlColumnReferenceBase colReference)
	{
		if (colReference == null)
		{
			throw new ArgumentNullException("colReference");
		}
		if (referencedColumns == null)
		{
			referencedColumns = new List<SqlColumnReferenceBase>();
		}
		conditionFormula.AppendFormat("{{{0}}}", referencedColumns.Count);
		referencedColumns.Add(colReference);
	}

	public void AddString(string piece)
	{
		if (string.IsNullOrWhiteSpace(piece))
		{
			throw new ArgumentException("piece argument cannot be null or empty string");
		}
		conditionFormula.Append(" " + piece);
	}

	public void AddParameter(string paramName, object paramValue)
	{
		parameters.Add(paramName, paramValue);
		conditionFormula.Append(" @" + paramName.TrimStart('@'));
	}

	public string GetSqlString()
	{
		if (referencedColumns == null || referencedColumns.Count == 0)
		{
			return Template;
		}
		return string.Format(CultureInfo.InvariantCulture, Template, referencedColumns.Select((SqlColumnReferenceBase refCol) => refCol.GetSqlString()).ToArray());
	}
}
