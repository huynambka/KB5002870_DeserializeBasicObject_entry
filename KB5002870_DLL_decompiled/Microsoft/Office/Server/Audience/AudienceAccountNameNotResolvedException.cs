using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceAccountNameNotResolvedException : AudienceException
{
	public AudienceAccountNameNotResolvedException(string Message)
	{
	}

	public AudienceAccountNameNotResolvedException(string Message, Exception e)
	{
	}
}
