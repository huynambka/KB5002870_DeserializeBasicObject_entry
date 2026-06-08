using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-100C-0000-0000-000000000000")]
public struct sPermission3
{
	[MarshalAs(UnmanagedType.BStr)]
	public string strMemberId;

	public bool fViewListItems;

	public bool fManageLists;

	public bool fOpenItems;

	public bool fViewPages;

	public bool fViewFormPages;

	public int padding;
}
