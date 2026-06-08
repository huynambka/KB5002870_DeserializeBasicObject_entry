using System;

namespace Microsoft.AnalysisServices.BackEnd;

[Flags]
public enum XlTransactionImpactBits
{
	None = 0,
	RelationshipsChanged = 1,
	DataSourcesCreatedOrDeleted = 8,
	Unknown = 0x10,
	ExcelIgnorable = 0x20,
	TableQueryChanged = 0x40,
	DeferUpdates = 0x80,
	ModelingCompleted = 0x100
}
