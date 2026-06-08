using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class TenantOUNotFoundException : UserProfileApplicationNotAvailableException
{
	public TenantOUNotFoundException()
	{
	}

	public TenantOUNotFoundException(string OU)
	{
	}

	public TenantOUNotFoundException(string message, Exception innerException)
	{
	}

	protected TenantOUNotFoundException(SerializationInfo info, StreamingContext context)
	{
	}
}
