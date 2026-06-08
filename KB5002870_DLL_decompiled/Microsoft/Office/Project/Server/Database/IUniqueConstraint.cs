using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface IUniqueConstraint : IConstraint
{
	bool? Clustered { get; }

	IEnumerable<IColumnWithSortOrder> Columns { get; }

	bool IsPrimaryKey { get; }
}
