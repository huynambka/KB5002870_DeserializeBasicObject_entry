using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProfileCreationIgnoredException : UserProfileException
{
	public ProfileCreationIgnoredException()
	{
	}

	public ProfileCreationIgnoredException(string msg)
	{
	}

	public ProfileCreationIgnoredException(string msg, Exception e)
	{
	}

	protected ProfileCreationIgnoredException(SerializationInfo info, StreamingContext context)
	{
	}
}
