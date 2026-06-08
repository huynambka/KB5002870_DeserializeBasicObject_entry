using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceInCompilationException : AudienceException
{
	public AudienceInCompilationException(string Message)
	{
	}

	public AudienceInCompilationException(string Message, Exception e)
	{
	}
}
