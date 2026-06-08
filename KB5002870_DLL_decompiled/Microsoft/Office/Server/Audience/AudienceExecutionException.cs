using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceExecutionException : AudienceException
{
	public AudienceExecutionException(string Message)
	{
	}

	public AudienceExecutionException(string Message, Exception e)
	{
	}
}
