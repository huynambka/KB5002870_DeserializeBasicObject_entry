using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class PartitionNotFoundException : UserProfileApplicationNotAvailableException
{
	public PartitionNotFoundException()
	{
	}

	public PartitionNotFoundException(string message)
	{
	}

	public PartitionNotFoundException(Guid partitionId)
	{
	}

	public PartitionNotFoundException(string message, Exception innerException)
	{
	}

	protected PartitionNotFoundException(SerializationInfo info, StreamingContext context)
	{
	}
}
