using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("64D709A8-D8E4-4711-ABF8-59156178A14A")]
public enum ProcessType
{
	ProcessFull,
	ProcessAdd,
	ProcessUpdate,
	ProcessIndexes,
	ProcessData,
	ProcessDefault,
	ProcessClear,
	ProcessStructure,
	ProcessClearStructureOnly,
	ProcessScriptCache,
	ProcessRecalc,
	ProcessDefrag
}
