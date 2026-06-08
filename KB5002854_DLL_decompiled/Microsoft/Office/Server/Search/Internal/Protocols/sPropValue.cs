using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols;

[Guid("0FF1CE16-1014-0000-0000-000000000000")]
public struct sPropValue
{
	[MarshalAs(UnmanagedType.BStr)]
	public string strPropertyName;

	[MarshalAs(UnmanagedType.BStr)]
	public string strValue;

	public uint dwType;
}
