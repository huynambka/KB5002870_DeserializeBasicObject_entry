using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidTemplateException : ActivityFeedException
{
	public InvalidTemplateException()
	{
	}

	public InvalidTemplateException(string msg)
	{
	}

	public InvalidTemplateException(string msg, Exception e)
	{
	}

	protected InvalidTemplateException(SerializationInfo i, StreamingContext c)
	{
	}
}
