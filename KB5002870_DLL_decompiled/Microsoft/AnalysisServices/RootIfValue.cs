using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("2476FBA6-E149-48d9-95B5-A3AABA476D68")]
public enum RootIfValue
{
	ParentIsBlankSelfOrMissing,
	ParentIsBlank,
	ParentIsSelf,
	ParentIsMissing
}
