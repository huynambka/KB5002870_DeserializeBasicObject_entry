using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal interface IContainerSqlPart : ISqlPart
{
	IEnumerable<SqlColumnReferenceBase> GetAllReferencedColumns();

	IEnumerable<SqlTableReference> GetAllReferencedTables();
}
