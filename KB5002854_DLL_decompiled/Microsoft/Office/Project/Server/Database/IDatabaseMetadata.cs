using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

public interface IDatabaseMetadata
{
	IEnumerable<IFunctionDefinition> Functions { get; }

	IEnumerable<IStoredProcedureDefinition> Procedures { get; }

	IEnumerable<ITableDefinition> Tables { get; }

	IEnumerable<IUserDefinedDataTypeDefinition> UserDefinedDataTypes { get; }

	IEnumerable<IUserDefinedTableTypeDefinition> UserDefinedTableTypes { get; }

	IEnumerable<IForeignKeyDefinition> ForeignKeys { get; }

	IEnumerable<IViewDefinition> Views { get; }

	IEnumerable<IViewIndexDefinition> ViewIndexes { get; }

	IEnumerable<StatisticsDefinition> Statistics { get; }
}
