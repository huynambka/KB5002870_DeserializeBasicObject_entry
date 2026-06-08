using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("8F710175-730B-473e-AE51-81334E8B3B39")]
public enum HideIfValue
{
	Never,
	OnlyChildWithNoName,
	OnlyChildWithParentName,
	NoName,
	ParentName
}
