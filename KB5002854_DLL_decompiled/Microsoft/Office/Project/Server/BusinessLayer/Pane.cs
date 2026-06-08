using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct Pane
{
	public const byte None = 0;

	public const byte Gantt = 1;

	public const byte Timephased = 2;
}
