using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct TemporalGroup
{
	public const byte Current = 0;

	public const byte NearFuture = 1;

	public const byte Future = 2;

	public const byte Completed = 3;

	public const byte None = 8;
}
