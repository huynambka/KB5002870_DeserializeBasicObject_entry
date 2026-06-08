using System;

namespace Microsoft.Office.Server.Search.Query;

[Flags]
[Obsolete("ResultType is obsolete. It's not necessary to specify it for queries and ResultTables have a string ResultTable.TableType instead. Special known values for that string are in class KnownTableTypes.")]
public enum ResultType
{
	None = 0,
	RelevantResults = 1,
	SpecialTermResults = 8,
	HighConfidenceResults = 4,
	DefinitionResults = int.MinValue,
	VisualBestBetsResults = 0x10,
	RefinementResults = 0x20,
	Extended = 0x40
}
