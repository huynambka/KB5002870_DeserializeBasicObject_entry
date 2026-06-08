using System.Net;

namespace Microsoft.SharePoint.Administration.AppDeployment;

public class IPAddressRange
{
	public IPAddress StartIPAddress { get; set; }

	public IPAddress EndIPAddress { get; set; }

	public IPAddressRange(IPAddress startAddress, IPAddress endAddress)
	{
		StartIPAddress = startAddress;
		EndIPAddress = endAddress;
	}
}
