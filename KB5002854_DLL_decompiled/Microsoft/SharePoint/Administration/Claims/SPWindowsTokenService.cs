using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("ED43BF2A-DEF6-4E1A-935A-A6000BACDAED")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPWindowsTokenService : SPWindowsService
{
	public override string TypeName => SPResource.GetString("SPWindowsTokenServiceTypeName");

	public override string Description => SPResource.GetString("SPWindowsTokenServiceTypeDescription");

	public override string DisplayName => SPResource.GetString("SPWindowsTokenServiceDisplayName");

	public SPWindowsTokenService()
	{
	}

	public SPWindowsTokenService(string name, SPFarm farm)
		: base(name, farm)
	{
		base.ProcessIdentity.CurrentIdentityType = IdentityType.LocalSystem;
		if (SPServerRoleManager.IsMinRoleFeatureEnabled())
		{
			AutoProvision = false;
		}
		else
		{
			AutoProvision = true;
		}
	}
}
