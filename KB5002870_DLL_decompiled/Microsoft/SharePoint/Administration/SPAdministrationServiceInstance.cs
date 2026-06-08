using System.Runtime.InteropServices;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("C853A6D4-05B1-4d76-BD6A-BAFCE940F6E3")]
internal class SPAdministrationServiceInstance : SPWindowsServiceInstance
{
	public SPAdministrationServiceInstance()
	{
	}

	public SPAdministrationServiceInstance(string name, SPServer server, SPAdministrationService service)
		: base(name, server, service)
	{
	}

	public void AutoStart()
	{
		SPAdvApi32.SetServiceStartupType(base.Service.Name, 2);
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole && SPServerRole.Application != serverRole && SPServerRole.WebFrontEnd != serverRole && SPServerRole.DistributedCache != serverRole && SPServerRole.Search != serverRole)
		{
			return SPServerRole.Custom == serverRole;
		}
		return true;
	}
}
