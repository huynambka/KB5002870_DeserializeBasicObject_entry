using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceDuplicateNameException : AudienceException
{
	public AudienceDuplicateNameException(string Message)
	{
	}

	public AudienceDuplicateNameException(string Message, Exception e)
	{
	}
}
