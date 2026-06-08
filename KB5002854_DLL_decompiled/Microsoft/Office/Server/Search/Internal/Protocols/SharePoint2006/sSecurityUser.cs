using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-1017-0000-0000-000000000000")]
public struct sSecurityUser
{
	[MarshalAs(UnmanagedType.BStr)]
	public string strName;

	[MarshalAs(UnmanagedType.BStr)]
	public string strId;

	[MarshalAs(UnmanagedType.BStr)]
	public string strLogin;

	[MarshalAs(UnmanagedType.BStr)]
	public string strSID;

	public bool fIsSiteAdmin;

	public bool fIsShareByEmailGuest;

	public bool fIsShareByLinkGuest;

	public int padding;
}
