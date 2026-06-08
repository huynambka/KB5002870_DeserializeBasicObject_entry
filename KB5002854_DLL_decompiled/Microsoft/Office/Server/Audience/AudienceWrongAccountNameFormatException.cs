using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceWrongAccountNameFormatException : AudienceException
{
	public AudienceWrongAccountNameFormatException(string Message)
	{
	}

	public AudienceWrongAccountNameFormatException(string Message, Exception e)
	{
	}
}
