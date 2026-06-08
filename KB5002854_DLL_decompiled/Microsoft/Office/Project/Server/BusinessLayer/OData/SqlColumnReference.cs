using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class SqlColumnReference : SqlColumnReferenceBase
{
	private SqlTableReference tableRef;

	protected SqlColumnReference(string columnName, SqlTableReference tableRef)
		: base(columnName)
	{
		this.tableRef = tableRef;
		base.SortAscending = true;
	}

	public static SqlColumnReference GetInstance(string columnName, SqlTableReference tableRef)
	{
		if (tableRef == null)
		{
			throw new ArgumentNullException("tableRef", "TableRef should not be null");
		}
		return new SqlColumnReference(columnName, tableRef);
	}

	public override IEnumerable<SqlColumnReferenceBase> GetAllReferencedColumns()
	{
		return new SqlColumnReference[0];
	}

	public override IEnumerable<SqlTableReference> GetAllReferencedTables()
	{
		return new SqlTableReference[1] { tableRef };
	}

	public override SqlColumnReferenceBase UpdateTableReferences(SqlTableReference oldTableRef, SqlTableReference newTableRef)
	{
		if (!newTableRef.IsSameTable(newTableRef))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Cannot change table for column {0}. The specified new table is different: {1}", new object[2]
			{
				tableRef.GetSqlString(),
				newTableRef.GetSqlString()
			}));
		}
		if (object.ReferenceEquals(tableRef, oldTableRef))
		{
			SqlColumnReference sqlColumnReference = new SqlColumnReference(columnDefinition, newTableRef);
			sqlColumnReference.SortAscending = base.SortAscending;
			return sqlColumnReference;
		}
		return this;
	}

	public override string GetSqlString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[{0}].[{1}]", new object[2] { tableRef.TableAlias, columnDefinition });
	}
}
