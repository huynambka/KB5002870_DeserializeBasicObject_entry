using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidLinkException : ActivityFeedException
{
	public InvalidLinkException()
	{
	}

	public InvalidLinkException(string msg)
	{
	}

	public InvalidLinkException(string msg, Exception e)
	{
	}

	protected InvalidLinkException(SerializationInfo i, StreamingContext c)
	{
	}
}
