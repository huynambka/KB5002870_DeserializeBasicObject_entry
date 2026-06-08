using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class UniqueConstraint : Constraint, IUniqueConstraint, IConstraint
{
	public bool? Clustered { get; private set; }

	public IEnumerable<IColumnWithSortOrder> Columns { get; private set; }

	public bool IsPrimaryKey { get; private set; }

	public UniqueConstraint(bool? clustered, IEnumerable<IColumnWithSortOrder> columns, string constraintIdentifier, bool isPrimaryKey)
		: base(constraintIdentifier)
	{
		Clustered = clustered;
		Columns = columns;
		IsPrimaryKey = isPrimaryKey;
	}
}
