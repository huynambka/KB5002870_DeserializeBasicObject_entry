using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDatabaseConnection
{
	DbConnection DbConnection { get; }

	ReadOnlyCollection<IDataTableLight> Tables { get; }

	ReadOnlyCollection<IDataTableLight> Views { get; }

	ReadOnlyCollection<IForeignKey> ForeignKeys { get; }

	ReadOnlyCollection<string> Databases { get; }

	bool IsTopClauseSupported { get; }

	bool IsRowNumSupported { get; }

	DataTable GetTableSchemaInfo(string schemaName, string tableName, bool isView);
}
