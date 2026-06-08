using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceADImportException : AudienceException
{
	public AudienceADImportException(string Message)
	{
	}

	public AudienceADImportException(string Message, Exception e)
	{
	}
}
