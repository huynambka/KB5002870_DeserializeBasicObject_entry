using System.Data.OleDb;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class CreateTableParameters : ProcParameters
{
	internal string tableName;

	internal string[] columnNames;

	internal OleDbType[] columnTypes;

	internal FormatInformation[] columnFormats;

	internal bool makeSystemTable;

	internal string IdentifierBase { get; set; }
}
