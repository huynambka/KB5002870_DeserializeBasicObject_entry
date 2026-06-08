using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceDataWrongFormatException : AudienceException
{
	public AudienceDataWrongFormatException(string Message)
	{
	}

	public AudienceDataWrongFormatException(string Message, Exception e)
	{
	}
}
