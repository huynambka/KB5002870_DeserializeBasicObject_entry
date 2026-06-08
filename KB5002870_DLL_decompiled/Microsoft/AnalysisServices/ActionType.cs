using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("88E621E0-2F95-4eda-BBE8-550F24C76D30")]
public enum ActionType
{
	Url,
	Html,
	Statement,
	DrillThrough,
	Dataset,
	Rowset,
	CommandLine,
	Proprietary,
	Report
}
