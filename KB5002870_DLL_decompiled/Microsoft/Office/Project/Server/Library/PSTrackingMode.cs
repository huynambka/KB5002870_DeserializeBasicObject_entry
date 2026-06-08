using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Library;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct PSTrackingMode
{
	public const int None = 0;

	public const int TimePhased = 1;

	public const int PercentComplete = 2;

	public const int ActualHours = 3;
}
