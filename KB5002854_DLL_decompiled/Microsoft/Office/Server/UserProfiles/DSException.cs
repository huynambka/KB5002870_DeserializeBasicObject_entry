using System;
using System.Security.Permissions;

namespace Microsoft.Office.Server.UserProfiles;

internal class DSException : ApplicationException
{
	public DSException(string msg)
	{
	}

	[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
	public DSException(string msg, Exception e)
	{
	}
}
