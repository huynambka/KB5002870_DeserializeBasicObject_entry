using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceArgumentException : AudienceException
{
	public AudienceArgumentException(string Message)
	{
	}

	public AudienceArgumentException(string Message, Exception e)
	{
	}
}
