using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-100D-0000-0000-000000000000")]
public struct sFPUrl3
{
	[MarshalAs(UnmanagedType.BStr)]
	public string strUrl;

	[MarshalAs(UnmanagedType.BStr)]
	public string ObjectId;

	[MarshalAs(UnmanagedType.BStr)]
	public string strLastModified;

	public bool fIsFolder;

	public int padding;
}
