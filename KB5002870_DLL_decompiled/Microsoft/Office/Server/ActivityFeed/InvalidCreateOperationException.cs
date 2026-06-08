using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class InvalidCreateOperationException : ActivityFeedException
{
	public InvalidCreateOperationException()
	{
	}

	public InvalidCreateOperationException(string msg)
	{
	}

	public InvalidCreateOperationException(string msg, Exception e)
	{
	}

	protected InvalidCreateOperationException(SerializationInfo i, StreamingContext c)
	{
	}
}
