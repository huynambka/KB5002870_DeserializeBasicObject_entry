using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("C747044A-9D00-4588-B922-2C33E50A7826")]
public enum KeyErrorAction
{
	ConvertToUnknown,
	DiscardRecord
}
