using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUncleanDatabaseException : ArgumentException
{
	internal SPUncleanDatabaseException(string databaseName, string serverName)
		: base(SPResource.GetString("UncleanDatabase", databaseName, serverName))
	{
	}
}
