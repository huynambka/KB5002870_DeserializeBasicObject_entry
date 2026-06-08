using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceNameDescriptionLengthException : AudienceException
{
	public AudienceNameDescriptionLengthException(string Message)
	{
	}

	public AudienceNameDescriptionLengthException(string Message, Exception e)
	{
	}
}
