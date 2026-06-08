using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-1008-0000-0000-000000000000")]
public struct sWeb3
{
	[MarshalAs(UnmanagedType.BStr)]
	public string Url;

	[MarshalAs(UnmanagedType.BStr)]
	public string ID;

	[MarshalAs(UnmanagedType.BStr)]
	public string Title;

	[MarshalAs(UnmanagedType.BStr)]
	public string Description;

	[MarshalAs(UnmanagedType.BStr)]
	public string Author;

	[MarshalAs(UnmanagedType.BStr)]
	public string LastModified;

	[MarshalAs(UnmanagedType.BStr)]
	public string Created;

	[MarshalAs(UnmanagedType.BStr)]
	public string ScopeID;

	[MarshalAs(UnmanagedType.BStr)]
	public string DefaultHomePage;

	[MarshalAs(UnmanagedType.BStr)]
	public string DefaultHomePageScopeID;

	[MarshalAs(UnmanagedType.BStr)]
	public string ListId;

	[MarshalAs(UnmanagedType.BStr)]
	public string ItemId;

	public uint CRC;

	public uint Language;

	public uint WebVersion;

	public bool ExternalSecurity;

	public bool InheritedSecurity;

	public bool AllowAnonymousAccess;

	public bool AnonymousWebLists;

	public bool AnonymousViewListItems;

	public bool AnonymousOpenListItems;

	public bool AnonymousViewPages;

	public bool AnonymousViewFormPages;

	public bool NoIndex;
}
