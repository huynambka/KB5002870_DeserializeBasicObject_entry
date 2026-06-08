using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class ForeignKeyConstraint : IForeignKeyDefinition
{
	public string Schema { get; private set; }

	public string PrimaryTable { get; private set; }

	public string ReferencedTable { get; private set; }

	public IEnumerable<string> PrimaryColumns { get; private set; }

	public IEnumerable<string> ReferencedColumns { get; private set; }

	public string Name { get; private set; }

	public ForeignKeyConstraint(string schema, string name, string primaryTable, string referencedTable, string[] primaryColumns, string[] referencedColumns)
	{
		Schema = schema;
		Name = name;
		PrimaryTable = primaryTable;
		ReferencedTable = referencedTable;
		PrimaryColumns = primaryColumns;
		ReferencedColumns = referencedColumns;
	}
}
