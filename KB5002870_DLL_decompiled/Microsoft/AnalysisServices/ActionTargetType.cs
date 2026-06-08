using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("4B273BB8-914C-4b23-A8D2-7DED53B5D185")]
public enum ActionTargetType
{
	Cube,
	Cells,
	Set,
	Hierarchy,
	Level,
	DimensionMembers,
	HierarchyMembers,
	LevelMembers,
	AttributeMembers
}
