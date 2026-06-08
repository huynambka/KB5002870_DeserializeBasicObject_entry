using System;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal sealed class DatabasePermissionsException : Exception
{
	internal DatabasePermissionsException()
		: base("The process context does not have the required SQL server role membership")
	{
	}

	internal DatabasePermissionsException(Exception innerException)
		: base("The process context does not have the required SQL server role membership", innerException)
	{
	}
}
