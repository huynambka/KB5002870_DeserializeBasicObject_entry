using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class NotFoundActivityEventException : ActivityFeedException
{
	public NotFoundActivityEventException()
	{
	}

	public NotFoundActivityEventException(string msg)
	{
	}

	public NotFoundActivityEventException(string msg, Exception e)
	{
	}

	protected NotFoundActivityEventException(SerializationInfo i, StreamingContext c)
	{
	}
}
