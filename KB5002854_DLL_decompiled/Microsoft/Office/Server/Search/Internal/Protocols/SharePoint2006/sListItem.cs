using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-1012-0000-0000-000000000000")]
public struct sListItem
{
	[MarshalAs(UnmanagedType.BStr)]
	public string strId;

	[MarshalAs(UnmanagedType.BStr)]
	public string strLastModified;

	[MarshalAs(UnmanagedType.BStr)]
	public string strUrl;
}
