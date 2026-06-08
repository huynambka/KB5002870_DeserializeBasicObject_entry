using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class SqlJoinReference : IContainerSqlPart, ISqlPart
{
	private JoinType joinType;

	private SqlConditionPart onClause;

	private SqlTableReference tableRef;

	public JoinType JoinType => joinType;

	public SqlTableReference ToTable => tableRef;

	protected SqlJoinReference(SqlTableReference tableRef, JoinType joinType, SqlConditionPart onClause)
	{
		this.joinType = joinType;
		this.onClause = onClause;
		this.tableRef = tableRef;
	}

	public static SqlJoinReference GetInstance(SqlTableReference tableRef, JoinType joinType, SqlConditionPart onClause)
	{
		if (tableRef == null)
		{
			throw new ArgumentNullException("tableRef", "tableRef argument cannot be null");
		}
		return new SqlJoinReference(tableRef, joinType, onClause);
	}

	public IEnumerable<SqlColumnReferenceBase> GetAllReferencedColumns()
	{
		return onClause.GetAllReferencedColumns();
	}

	public IEnumerable<SqlTableReference> GetAllReferencedTables()
	{
		yield return tableRef;
		foreach (SqlTableReference allReferencedTable in onClause.GetAllReferencedTables())
		{
			yield return allReferencedTable;
		}
	}

	public string GetSqlString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} {1} ON {2}", new object[3]
		{
			joinType.ToString().Replace('_', ' '),
			tableRef.GetSqlString(),
			onClause.GetSqlString()
		});
	}
}
