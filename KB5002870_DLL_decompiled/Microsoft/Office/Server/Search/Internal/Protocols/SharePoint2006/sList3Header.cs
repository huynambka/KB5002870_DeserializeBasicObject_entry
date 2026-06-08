using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-1009-0000-0000-000000000000")]
public struct sList3Header
{
	[MarshalAs(UnmanagedType.BStr)]
	public string InternalName;

	[MarshalAs(UnmanagedType.BStr)]
	public string LastModified;

	[MarshalAs(UnmanagedType.BStr)]
	public string DefaultViewUrl;
}
