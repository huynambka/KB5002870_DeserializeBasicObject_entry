using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidListException : ActivityFeedException
{
	public InvalidListException()
	{
	}

	public InvalidListException(string msg)
	{
	}

	public InvalidListException(string msg, Exception e)
	{
	}

	protected InvalidListException(SerializationInfo i, StreamingContext c)
	{
	}
}
