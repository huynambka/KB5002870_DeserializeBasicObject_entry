using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class InvalidConfigurationException : ApplicationException
{
	internal InvalidConfigurationException()
		: this(null)
	{
	}

	internal InvalidConfigurationException(Exception innerException)
		: base("The default configuration database setting is not defined.", innerException)
	{
	}
}
