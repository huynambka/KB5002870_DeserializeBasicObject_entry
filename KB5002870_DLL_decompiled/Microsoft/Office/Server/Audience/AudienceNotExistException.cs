using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceNotExistException : AudienceException
{
	public AudienceNotExistException(string Message)
	{
	}

	public AudienceNotExistException(string Message, Exception e)
	{
	}
}
