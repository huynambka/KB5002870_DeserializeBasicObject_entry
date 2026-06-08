using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("B3C87F4E-DC00-449d-AADB-57A239DC0B1C")]
public enum ActionInvocation
{
	Interactive,
	OnOpen,
	Batch
}
