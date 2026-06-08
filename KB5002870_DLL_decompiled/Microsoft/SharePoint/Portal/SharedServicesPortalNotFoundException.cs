using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SharedServicesPortalNotFoundException : ApplicationException
{
	public SharedServicesPortalNotFoundException()
		: base("The portal site that provides shared services does not exist")
	{
	}
}
