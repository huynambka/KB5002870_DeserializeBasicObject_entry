using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("D246FE04-DE1E-48f1-9C9E-A57EE2392D98")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class UserProfileServiceInstance : SPIisWebServiceInstance
{
	public UserProfileServiceInstance(string name, SPServer server, Microsoft.Office.Server.Administration.UserProfileService service)
	{
	}

	public UserProfileServiceInstance()
	{
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
