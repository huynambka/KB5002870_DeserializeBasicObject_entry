using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePointPortal2003;

[Guid("0FF1CE16-1011-0000-0000-000000000000")]
public struct SPSPropValue
{
	[MarshalAs(UnmanagedType.BStr)]
	public string URI;

	[MarshalAs(UnmanagedType.BStr)]
	public string Value;

	[MarshalAs(UnmanagedType.BStr)]
	public string Type;

	public int Count;

	public int UseLCID;

	public uint LCID;

	public int padding;
}
