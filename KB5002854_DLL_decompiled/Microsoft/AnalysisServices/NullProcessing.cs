using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("23CE68CA-EEC2-4488-93A9-2E9A20C2C17A")]
public enum NullProcessing
{
	Preserve,
	Error,
	UnknownMember,
	ZeroOrBlank,
	Automatic
}
