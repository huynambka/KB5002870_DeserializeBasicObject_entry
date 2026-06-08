using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePointPortal2003;

[Guid("0FF1CE16-100F-0000-0000-000000000000")]
public struct SPSSite
{
	[MarshalAs(UnmanagedType.BStr)]
	public string strSiteId;

	[MarshalAs(UnmanagedType.BStr)]
	public string strPortalUrl;

	[MarshalAs(UnmanagedType.BStr)]
	public string strPortalUrlLastModified;

	public int iLocale;

	public int padding;

	[MarshalAs(UnmanagedType.BStr)]
	public string strSiteName;

	[MarshalAs(UnmanagedType.BStr)]
	public string strApplicationId;

	[MarshalAs(UnmanagedType.BStr)]
	public string strPartitionId;
}
