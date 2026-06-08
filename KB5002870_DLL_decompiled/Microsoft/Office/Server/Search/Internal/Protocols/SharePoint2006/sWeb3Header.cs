using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-1007-0000-0000-000000000000")]
public struct sWeb3Header
{
	[MarshalAs(UnmanagedType.BStr)]
	public string Url;

	[MarshalAs(UnmanagedType.BStr)]
	public string ID;

	[MarshalAs(UnmanagedType.BStr)]
	public string LastModified;
}
