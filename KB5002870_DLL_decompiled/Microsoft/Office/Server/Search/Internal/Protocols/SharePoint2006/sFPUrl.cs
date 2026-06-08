using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-1015-0000-0000-000000000000")]
public struct sFPUrl
{
	[MarshalAs(UnmanagedType.BStr)]
	public string strUrl;

	[MarshalAs(UnmanagedType.BStr)]
	public string strLastModified;

	public bool fIsFolder;

	public int padding;
}
