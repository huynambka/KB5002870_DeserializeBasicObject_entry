using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-1005-0000-0000-000000000000")]
public struct sContentDatabaseHeader
{
	[MarshalAs(UnmanagedType.BStr)]
	public string ID;
}
