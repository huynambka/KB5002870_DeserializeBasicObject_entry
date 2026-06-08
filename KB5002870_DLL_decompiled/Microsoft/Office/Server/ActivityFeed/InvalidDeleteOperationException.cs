using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class InvalidDeleteOperationException : ActivityFeedException
{
	public InvalidDeleteOperationException()
	{
	}

	public InvalidDeleteOperationException(string msg)
	{
	}

	public InvalidDeleteOperationException(string msg, Exception e)
	{
	}

	protected InvalidDeleteOperationException(SerializationInfo i, StreamingContext c)
	{
	}
}
