using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-1006-0000-0000-000000000000")]
public struct sSite3
{
	[MarshalAs(UnmanagedType.BStr)]
	public string Url;

	[MarshalAs(UnmanagedType.BStr)]
	public string ID;

	[MarshalAs(UnmanagedType.BStr)]
	public string LastModified;

	[MarshalAs(UnmanagedType.BStr)]
	public string PortalUrl;

	[MarshalAs(UnmanagedType.BStr)]
	public string UserProfileGUID;

	[MarshalAs(UnmanagedType.BStr)]
	public string RootWebId;

	[MarshalAs(UnmanagedType.BStr)]
	public string ChangeId;

	[MarshalAs(UnmanagedType.BStr)]
	public string PartitionId;

	[MarshalAs(UnmanagedType.BStr)]
	public string ContentDatabaseId;

	[MarshalAs(UnmanagedType.BStr)]
	public string SiteTemplate;

	[MarshalAs(UnmanagedType.BStr)]
	public string WebApplicationId;

	[MarshalAs(UnmanagedType.BStr)]
	public string GroupId;

	[MarshalAs(UnmanagedType.BStr)]
	public string AllowedDomainList;

	[MarshalAs(UnmanagedType.BStr)]
	public string ComplianceAttribute;

	[MarshalAs(UnmanagedType.BStr)]
	public string DepartmentId;

	[MarshalAs(UnmanagedType.BStr)]
	public string GeoLocation;

	public int SiteTemplateId;

	public int ShareByEmailEnabled;

	public int RestrictedToRegion;

	public uint CRC;
}
