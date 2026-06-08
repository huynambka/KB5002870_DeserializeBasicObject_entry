using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ProfileImageStore
{
	public ProfileImageStore()
	{
	}

	public ProfileImageStore(UserProfile profile)
	{
	}

	public ProfileImageStore(UserProfile profile, SPServiceContext context)
	{
	}

	public string[] SaveUploadedFile(int profileType, string fileNamePrefix, bool isFeedAttachment, string clientFilePath, int fileSize, Stream fileStream)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
