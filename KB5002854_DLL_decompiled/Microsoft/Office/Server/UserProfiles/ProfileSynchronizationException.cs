using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProfileSynchronizationException : Exception
{
	public ProfileSynchronizationException()
	{
	}

	public ProfileSynchronizationException(string msg)
	{
	}

	[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
	public ProfileSynchronizationException(string msg, Exception e)
	{
	}

	protected ProfileSynchronizationException(SerializationInfo i, StreamingContext c)
	{
	}
}
