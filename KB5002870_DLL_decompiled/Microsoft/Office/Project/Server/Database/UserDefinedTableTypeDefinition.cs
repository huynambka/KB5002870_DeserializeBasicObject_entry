using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class UserDefinedTableTypeDefinition : IUserDefinedTableTypeDefinition
{
	public IEnumerable<IColumnDefinition> ColumnDefinitions { get; private set; }

	public string Name { get; private set; }

	public string FullText { get; private set; }

	public IEnumerable<IConstraint> TypeTableConstraints { get; private set; }

	public IEnumerable<string> Dependencies { get; private set; }

	public UserDefinedTableTypeDefinition(string name, string fullText, IEnumerable<IColumnDefinition> columnDefinitions, IEnumerable<IConstraint> typeTableConstraints, HashSet<string> dependencies)
	{
		Name = name;
		FullText = fullText;
		TypeTableConstraints = typeTableConstraints;
		Dependencies = dependencies;
		ColumnDefinitions = columnDefinitions;
	}
}
