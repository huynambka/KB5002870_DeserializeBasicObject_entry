using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class UserProfileApplicationProxyNotFoundException : UserProfileApplicationNotAvailableException
{
	public UserProfileApplicationProxyNotFoundException()
	{
	}

	public UserProfileApplicationProxyNotFoundException(string message)
	{
	}

	public UserProfileApplicationProxyNotFoundException(Guid applicationId)
	{
	}

	public UserProfileApplicationProxyNotFoundException(string message, Exception innerException)
	{
	}

	protected UserProfileApplicationProxyNotFoundException(SerializationInfo info, StreamingContext context)
	{
	}
}
