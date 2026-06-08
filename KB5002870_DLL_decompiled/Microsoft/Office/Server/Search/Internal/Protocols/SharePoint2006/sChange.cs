using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-100E-0000-0000-000000000000")]
public struct sChange
{
	[MarshalAs(UnmanagedType.BStr)]
	public string AccessUrl;

	[MarshalAs(UnmanagedType.BStr)]
	public string TenantID;

	[MarshalAs(UnmanagedType.BStr)]
	public string DisplayUrl;

	[MarshalAs(UnmanagedType.BStr)]
	public string ObjectId;

	[MarshalAs(UnmanagedType.BStr)]
	public string SiteId;

	[MarshalAs(UnmanagedType.BStr)]
	public string ParentId;

	[MarshalAs(UnmanagedType.BStr)]
	public string ChangeTime;

	[MarshalAs(UnmanagedType.BStr)]
	public string ServerUrl;

	[MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)]
	public byte[] PackedContent;

	public uint Action;

	public uint Scope;

	public uint CRC;

	public uint ObjectType;

	public bool UseSecurityId;

	public bool IgnoreHostHopForRootSite;

	public bool IsSiteDeletedForMigration;
}
