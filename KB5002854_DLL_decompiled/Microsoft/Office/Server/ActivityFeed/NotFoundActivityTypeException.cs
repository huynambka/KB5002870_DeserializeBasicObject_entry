using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class NotFoundActivityTypeException : ActivityFeedException
{
	public NotFoundActivityTypeException()
	{
	}

	public NotFoundActivityTypeException(string msg)
	{
	}

	public NotFoundActivityTypeException(string msg, Exception e)
	{
	}

	protected NotFoundActivityTypeException(SerializationInfo i, StreamingContext c)
	{
	}
}
