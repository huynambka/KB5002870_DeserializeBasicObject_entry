using System.Diagnostics;

namespace Microsoft.Spatial;

internal static class DebugUtils
{
	[Conditional("DEBUG")]
	internal static void CheckNoExternalCallers()
	{
	}
}
