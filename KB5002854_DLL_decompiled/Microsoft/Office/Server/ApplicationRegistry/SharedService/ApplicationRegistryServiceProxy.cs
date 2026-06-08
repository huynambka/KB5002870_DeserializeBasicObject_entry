using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.ApplicationRegistry.SharedService;

[Guid("4EE7E376-4233-4a8d-BD7E-463E8213209B")]
internal sealed class ApplicationRegistryServiceProxy : SPServiceProxy
{
	public ApplicationRegistryServiceProxy()
	{
	}

	internal ApplicationRegistryServiceProxy(SPFarm farm)
		: this(string.Empty, farm)
	{
	}

	internal ApplicationRegistryServiceProxy(string name, SPFarm farm)
		: base(name, farm)
	{
	}
}
