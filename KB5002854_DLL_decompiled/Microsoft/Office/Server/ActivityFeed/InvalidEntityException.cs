using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidEntityException : ActivityFeedException
{
	public InvalidEntityException()
	{
	}

	public InvalidEntityException(string msg)
	{
	}

	public InvalidEntityException(string msg, Exception e)
	{
	}

	protected InvalidEntityException(SerializationInfo i, StreamingContext c)
	{
	}
}
