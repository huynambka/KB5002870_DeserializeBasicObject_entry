using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class NotFoundActivityTemplateException : ActivityFeedException
{
	public NotFoundActivityTemplateException()
	{
	}

	public NotFoundActivityTemplateException(string msg)
	{
	}

	public NotFoundActivityTemplateException(string msg, Exception e)
	{
	}

	protected NotFoundActivityTemplateException(SerializationInfo i, StreamingContext c)
	{
	}
}
