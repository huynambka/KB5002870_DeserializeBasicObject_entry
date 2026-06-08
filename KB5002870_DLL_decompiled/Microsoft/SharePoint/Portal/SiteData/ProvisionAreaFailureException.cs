using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProvisionAreaFailureException : Exception
{
	public ProvisionAreaFailureException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
