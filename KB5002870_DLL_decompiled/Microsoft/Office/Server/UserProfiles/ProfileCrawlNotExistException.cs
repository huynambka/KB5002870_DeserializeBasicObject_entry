using System;
using System.Security.Permissions;

namespace Microsoft.Office.Server.UserProfiles;

internal class ProfileCrawlNotExistException : ApplicationException
{
	[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
	public ProfileCrawlNotExistException(string Message)
	{
	}

	[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
	public ProfileCrawlNotExistException(string Message, Exception e)
	{
	}
}
