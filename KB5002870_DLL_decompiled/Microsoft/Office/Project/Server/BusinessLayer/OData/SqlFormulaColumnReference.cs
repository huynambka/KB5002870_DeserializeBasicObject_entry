using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class SqlFormulaColumnReference : SqlColumnReferenceBase
{
	private List<SqlColumnReferenceBase> referencedColumns;

	protected SqlFormulaColumnReference(string formula, List<SqlColumnReferenceBase> refCols)
		: base(formula)
	{
		referencedColumns = refCols;
	}

	public static SqlFormulaColumnReference GetInstance(string formula)
	{
		return new SqlFormulaColumnReference(formula, new List<SqlColumnReferenceBase>());
	}

	public override IEnumerable<SqlColumnReferenceBase> GetAllReferencedColumns()
	{
		return referencedColumns.AsReadOnly();
	}

	public void AddColumnReference(SqlColumnReferenceBase colRef)
	{
		if (colRef == null)
		{
			throw new ArgumentNullException("colRef", "Cannot add a null column reference");
		}
		referencedColumns.Add(colRef);
	}

	public override SqlColumnReferenceBase UpdateTableReferences(SqlTableReference oldTableRef, SqlTableReference newTableRef)
	{
		bool flag = false;
		List<SqlColumnReferenceBase> list = new List<SqlColumnReferenceBase>(referencedColumns.Count);
		for (int i = 0; i < referencedColumns.Count; i++)
		{
			list[i] = referencedColumns[i].UpdateTableReferences(oldTableRef, newTableRef);
			if (!object.ReferenceEquals(list[i], referencedColumns[i]))
			{
				flag = true;
			}
		}
		if (flag)
		{
			SqlFormulaColumnReference sqlFormulaColumnReference = new SqlFormulaColumnReference(columnDefinition, list);
			sqlFormulaColumnReference.SortAscending = base.SortAscending;
			return sqlFormulaColumnReference;
		}
		return this;
	}

	public override IEnumerable<SqlTableReference> GetAllReferencedTables()
	{
		return referencedColumns.SelectMany((SqlColumnReferenceBase col) => col.GetAllReferencedTables());
	}

	public override string GetSqlString()
	{
		if (referencedColumns.Count == 0)
		{
			return columnDefinition;
		}
		string[] args = referencedColumns.Select((SqlColumnReferenceBase colRef) => colRef.GetSqlString()).ToArray();
		return string.Format(CultureInfo.InvariantCulture, columnDefinition, args);
	}
}
