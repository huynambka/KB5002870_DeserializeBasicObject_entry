using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidTypeException : ActivityFeedException
{
	public InvalidTypeException()
	{
	}

	public InvalidTypeException(string msg)
	{
	}

	public InvalidTypeException(string msg, Exception e)
	{
	}

	protected InvalidTypeException(SerializationInfo i, StreamingContext c)
	{
	}
}
