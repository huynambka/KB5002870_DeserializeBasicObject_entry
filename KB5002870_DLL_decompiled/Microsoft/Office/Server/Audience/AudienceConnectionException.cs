using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceConnectionException : AudienceException
{
	public AudienceConnectionException(string Message)
	{
	}

	public AudienceConnectionException(string Message, Exception e)
	{
	}
}
