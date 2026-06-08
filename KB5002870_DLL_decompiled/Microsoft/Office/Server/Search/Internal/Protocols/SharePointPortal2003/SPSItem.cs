using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePointPortal2003;

[Guid("0FF1CE16-1010-0000-0000-000000000000")]
public struct SPSItem
{
	[MarshalAs(UnmanagedType.BStr)]
	public string ID;

	[MarshalAs(UnmanagedType.BStr)]
	public string LastModified;
}
