using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class UserProfileApplicationNotAvailableException : UserProfileException
{
	public UserProfileApplicationNotAvailableException()
	{
	}

	public UserProfileApplicationNotAvailableException(string msg)
	{
	}

	public UserProfileApplicationNotAvailableException(string msg, Exception e)
	{
	}

	protected UserProfileApplicationNotAvailableException(SerializationInfo i, StreamingContext c)
	{
	}
}
