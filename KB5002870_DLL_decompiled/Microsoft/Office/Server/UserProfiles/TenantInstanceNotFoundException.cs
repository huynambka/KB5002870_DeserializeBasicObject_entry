using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class TenantInstanceNotFoundException : UserProfileApplicationNotAvailableException
{
	public TenantInstanceNotFoundException()
	{
	}

	public TenantInstanceNotFoundException(Guid partitionId, Guid instanceId)
	{
	}

	public TenantInstanceNotFoundException(Guid partitionId, string dataLocation)
	{
	}

	public TenantInstanceNotFoundException(string message, Exception innerException)
	{
	}

	protected TenantInstanceNotFoundException(SerializationInfo info, StreamingContext context)
	{
	}
}
