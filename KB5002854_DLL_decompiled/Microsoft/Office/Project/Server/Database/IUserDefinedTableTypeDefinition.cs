using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface IUserDefinedTableTypeDefinition
{
	string Name { get; }

	string FullText { get; }

	IEnumerable<IColumnDefinition> ColumnDefinitions { get; }

	IEnumerable<IConstraint> TypeTableConstraints { get; }

	IEnumerable<string> Dependencies { get; }
}
