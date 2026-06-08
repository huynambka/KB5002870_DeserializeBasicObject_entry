using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("0FF1CE16-1013-0000-0000-000000000000")]
public struct sProperty
{
	[MarshalAs(UnmanagedType.BStr)]
	public string strName;

	[MarshalAs(UnmanagedType.BStr)]
	public string strTitle;

	[MarshalAs(UnmanagedType.BStr)]
	public string strType;

	public uint dwMultiValueState;
}
