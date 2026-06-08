using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal sealed class IPAddressFormatter
{
	internal static string ToScrubFreeString(string ipAddress)
	{
		ULS.SendTraceTag(3973569u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "IPAddressFormatter.IPAddressFormatter: IPAddress = {0}.", ipAddress);
		if (ipAddress != null)
		{
			return ipAddress.Replace('.', '-').Trim();
		}
		return string.Empty;
	}
}
