using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal abstract class SqlColumnReferenceBase : IContainerSqlPart, ISqlPart
{
	protected string columnDefinition;

	internal bool SortAscending { get; set; }

	protected SqlColumnReferenceBase(string columnDefinition)
	{
		this.columnDefinition = columnDefinition;
		SortAscending = true;
	}

	public abstract IEnumerable<SqlColumnReferenceBase> GetAllReferencedColumns();

	public abstract SqlColumnReferenceBase UpdateTableReferences(SqlTableReference oldTableRef, SqlTableReference newTableRef);

	public abstract IEnumerable<SqlTableReference> GetAllReferencedTables();

	public abstract string GetSqlString();
}
