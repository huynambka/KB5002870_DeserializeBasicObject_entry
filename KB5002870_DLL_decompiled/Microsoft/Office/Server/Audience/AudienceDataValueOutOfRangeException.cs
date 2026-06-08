using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceDataValueOutOfRangeException : AudienceException
{
	public AudienceDataValueOutOfRangeException(string Message)
	{
	}

	public AudienceDataValueOutOfRangeException(string Message, Exception e)
	{
	}
}
