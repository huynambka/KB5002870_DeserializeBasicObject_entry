using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[Guid("A42CBA11-9E3D-4338-84A9-1F4B9576D919")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BdcServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => Resources.ResourceManager.GetString("ApplicationRegistry_BdcService_TypeName");

	public BdcServiceInstance()
	{
	}

	internal BdcServiceInstance(SPServer server, BdcService service)
		: base(server, service)
	{
	}

	internal BdcServiceInstance(string name, SPServer server, BdcService service)
		: base(server, service)
	{
		Name = name;
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole && SPServerRole.Application != serverRole)
		{
			return SPServerRole.WebFrontEnd == serverRole;
		}
		return true;
	}
}
