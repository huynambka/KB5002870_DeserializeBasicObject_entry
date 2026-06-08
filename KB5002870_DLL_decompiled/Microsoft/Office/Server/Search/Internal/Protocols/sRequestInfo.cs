using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols;

[Guid("0FF1CE16-101E-0000-0000-000000000000")]
public struct sRequestInfo
{
	[MarshalAs(UnmanagedType.BStr)]
	public string ErrorDescription;

	[MarshalAs(UnmanagedType.BStr)]
	public string CorrelationID;

	public uint SPRequestDuration;

	public uint SPIISLatency;

	public uint ContentLength;

	[MarshalAs(UnmanagedType.BStr)]
	public string ResponseCookies;
}
