using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct tagIDLDESC
{
	public ulong dwReserved;

	public ushort wIDLFlags;
}
