using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-101A-0000-0000-000000000000")]
public struct sView
{
	[MarshalAs(UnmanagedType.BStr)]
	public string strId;

	[MarshalAs(UnmanagedType.BStr)]
	public string strUrl;

	[MarshalAs(UnmanagedType.BStr)]
	public string strTitle;

	public bool NoIndex;
}
