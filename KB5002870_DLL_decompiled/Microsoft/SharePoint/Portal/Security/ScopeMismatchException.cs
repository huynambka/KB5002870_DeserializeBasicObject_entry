using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Security;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ScopeMismatchException : Exception
{
	public ScopeMismatchException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
