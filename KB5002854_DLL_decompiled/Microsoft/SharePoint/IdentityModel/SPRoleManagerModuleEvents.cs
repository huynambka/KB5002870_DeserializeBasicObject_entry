using System;
using System.Web.Security;

namespace Microsoft.SharePoint.IdentityModel;

public sealed class SPRoleManagerModuleEvents
{
	private SPRoleManagerModuleEvents()
	{
	}

	public static void GetRoles(object sender, RoleManagerEventArgs eventArguments)
	{
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		if (eventArguments == null)
		{
			throw new ArgumentNullException("eventArguments");
		}
		eventArguments.RolesPopulated = true;
	}
}
