using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-1019-0000-0000-000000000000")]
public struct sSecurityPermission
{
	[MarshalAs(UnmanagedType.BStr)]
	public string strMemberId;

	[MarshalAs(UnmanagedType.BStr)]
	public string strName;

	public uint dwMask;

	public uint dwMemberIsUser;

	public uint dwMemberGlobal;

	public bool fIsSiteAdmin;

	[MarshalAs(UnmanagedType.BStr)]
	public string strLogin;

	[MarshalAs(UnmanagedType.BStr)]
	public string strSID;
}
