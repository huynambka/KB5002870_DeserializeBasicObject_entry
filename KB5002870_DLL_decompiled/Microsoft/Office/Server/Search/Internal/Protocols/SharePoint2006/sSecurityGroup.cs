using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-1016-0000-0000-000000000000")]
public struct sSecurityGroup
{
	[MarshalAs(UnmanagedType.BStr)]
	public string strName;

	[MarshalAs(UnmanagedType.BStr)]
	public string strId;
}
