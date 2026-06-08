using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceOperatorException : AudienceException
{
	public AudienceOperatorException(string Message)
	{
	}

	public AudienceOperatorException(string Message, Exception e)
	{
	}
}
