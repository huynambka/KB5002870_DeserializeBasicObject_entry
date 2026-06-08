using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-100A-0000-0000-000000000000")]
public struct sList3
{
	[MarshalAs(UnmanagedType.BStr)]
	public string InternalName;

	[MarshalAs(UnmanagedType.BStr)]
	public string Title;

	[MarshalAs(UnmanagedType.BStr)]
	public string Description;

	[MarshalAs(UnmanagedType.BStr)]
	public string BaseType;

	[MarshalAs(UnmanagedType.BStr)]
	public string BaseTemplate;

	[MarshalAs(UnmanagedType.BStr)]
	public string DefaultViewUrl;

	[MarshalAs(UnmanagedType.BStr)]
	public string DefaultViewItemUrl;

	[MarshalAs(UnmanagedType.BStr)]
	public string LastModified;

	[MarshalAs(UnmanagedType.BStr)]
	public string Author;

	[MarshalAs(UnmanagedType.BStr)]
	public string RootFolder;

	[MarshalAs(UnmanagedType.BStr)]
	public string ScopeID;

	[MarshalAs(UnmanagedType.BStr)]
	public string IRMPolicyTitle;

	public uint ItemCount;

	public uint CRC;

	public bool InheritedSecurity;

	public bool AllowAnonymousAccess;

	public bool AnonymousViewListItems;

	public bool AnonymousOpenListItems;

	public bool AnonymousViewPages;

	public bool AnonymousViewFormPages;

	public bool NoIndex;

	public int ReadSecurity;

	public bool DefaultTitle;

	public bool HasAppendOnlyField;

	public bool CrawlNonDefaultViews;

	public bool IsIRMProtected;
}
