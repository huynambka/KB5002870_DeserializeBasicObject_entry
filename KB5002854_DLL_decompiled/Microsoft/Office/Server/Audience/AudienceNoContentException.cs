using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceNoContentException : AudienceException
{
	public AudienceNoContentException(string Message)
	{
	}

	public AudienceNoContentException(string Message, Exception e)
	{
	}
}
