using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.AzureSearchService;

[Guid("0FF1CE16-101F-0000-0000-000000000000")]
public struct sSubmitDocument
{
	[MarshalAs(UnmanagedType.BStr)]
	public string TenantID;

	[MarshalAs(UnmanagedType.BStr)]
	public string DocIDString;

	public uint DocID;

	[MarshalAs(UnmanagedType.BStr)]
	public string ParsedContent;

	[MarshalAs(UnmanagedType.BStr)]
	public string CrawlProperties;

	public uint Operation;

	public uint Priority;

	[MarshalAs(UnmanagedType.BStr)]
	public string SPOIndexTypeName;

	[MarshalAs(UnmanagedType.BStr)]
	public string CorrelationID;

	public bool IsDocumentTraceEnabled;

	public bool IsDocumentContentTraceEnabled;

	[MarshalAs(UnmanagedType.BStr)]
	public string SiteCollectionID;

	[MarshalAs(UnmanagedType.BStr)]
	public string WebID;

	[MarshalAs(UnmanagedType.BStr)]
	public string ListID;

	[MarshalAs(UnmanagedType.BStr)]
	public string UniqueID;

	[MarshalAs(UnmanagedType.BStr)]
	public string UserProfileID;

	[MarshalAs(UnmanagedType.BStr)]
	public string LastModifiedDateTime;

	[MarshalAs(UnmanagedType.BStr)]
	public string SubmitDateTime;

	[MarshalAs(UnmanagedType.BStr)]
	public string UpdateGroup;

	public bool IsExternalContent;

	public uint NoIndex;

	public uint OldNoIndex;

	[MarshalAs(UnmanagedType.BStr)]
	public string GroupID;

	[MarshalAs(UnmanagedType.BStr)]
	public string OldSPOIndexTypeName;

	[MarshalAs(UnmanagedType.BStr)]
	public string ChangeTime;

	[MarshalAs(UnmanagedType.BStr)]
	public string OldSCSClientID;

	[MarshalAs(UnmanagedType.BStr)]
	public string GeoLocation;
}
