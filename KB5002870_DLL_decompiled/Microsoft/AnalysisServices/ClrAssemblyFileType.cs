using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("4ED058B4-6CD9-4ca4-9125-73CD589C56AE")]
public enum ClrAssemblyFileType
{
	Main,
	Dependent,
	Debug
}
