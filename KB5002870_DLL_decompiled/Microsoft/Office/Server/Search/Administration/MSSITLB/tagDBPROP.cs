using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct tagDBPROP
{
	public uint dwPropertyID;

	public uint dwOptions;

	public uint dwStatus;

	public tagDBID colid;

	[MarshalAs(UnmanagedType.Struct)]
	public object vValue;
}
