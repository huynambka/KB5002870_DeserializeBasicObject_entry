using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class InvalidGetOperationException : ActivityFeedException
{
	public InvalidGetOperationException()
	{
	}

	public InvalidGetOperationException(string msg)
	{
	}

	public InvalidGetOperationException(string msg, Exception e)
	{
	}

	protected InvalidGetOperationException(SerializationInfo i, StreamingContext c)
	{
	}
}
