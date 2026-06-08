using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class IndexDefinition : IIndexDefinition
{
	public string Name { get; private set; }

	public IEnumerable<string> Columns { get; private set; }

	public IEnumerable<string> IncludedColumns { get; private set; }

	public bool IsPrimaryKey { get; private set; }

	public bool IsClustered { get; private set; }

	public bool IsUnique { get; private set; }

	public IndexDefinition(string name, string[] columns, string[] includedColumns, bool isPrimary, bool isClustered, bool isUnique)
	{
		Name = name;
		Columns = columns;
		IncludedColumns = includedColumns;
		IsPrimaryKey = isPrimary;
		IsClustered = isClustered;
		IsUnique = isUnique;
	}
}
