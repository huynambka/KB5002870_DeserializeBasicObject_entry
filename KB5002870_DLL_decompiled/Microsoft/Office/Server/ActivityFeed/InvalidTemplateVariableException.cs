using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidTemplateVariableException : ActivityFeedException
{
	public InvalidTemplateVariableException()
	{
	}

	public InvalidTemplateVariableException(string msg)
	{
	}

	public InvalidTemplateVariableException(string msg, Exception e)
	{
	}

	protected InvalidTemplateVariableException(SerializationInfo i, StreamingContext c)
	{
	}
}
