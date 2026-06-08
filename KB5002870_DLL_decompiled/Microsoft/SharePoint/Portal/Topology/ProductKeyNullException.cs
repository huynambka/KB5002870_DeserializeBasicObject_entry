using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ProductKeyNullException : Exception
{
	internal ProductKeyNullException()
		: this(null)
	{
	}

	internal ProductKeyNullException(Exception innerException)
		: base("Product registry key not found.", innerException)
	{
	}
}
