using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UserProfileException : Exception
{
	internal Microsoft.Office.Server.UserProfiles.UserProfileError ProfileError
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public UserProfileException()
	{
	}

	public UserProfileException(string msg)
	{
	}

	[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
	public UserProfileException(string msg, Exception e)
	{
	}

	protected UserProfileException(SerializationInfo i, StreamingContext c)
	{
	}

	internal UserProfileException(Microsoft.Office.Server.UserProfiles.UserProfileError error)
	{
	}

	internal UserProfileException(Microsoft.Office.Server.UserProfiles.UserProfileError error, Exception innerException)
	{
	}
}
