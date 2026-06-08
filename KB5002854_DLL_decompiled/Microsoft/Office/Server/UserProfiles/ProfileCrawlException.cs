using System;
using System.Security.Permissions;

namespace Microsoft.Office.Server.UserProfiles;

internal class ProfileCrawlException : ApplicationException
{
	[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
	public ProfileCrawlException(string Message)
	{
	}

	[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
	public ProfileCrawlException(string Message, Exception e)
	{
	}
}
