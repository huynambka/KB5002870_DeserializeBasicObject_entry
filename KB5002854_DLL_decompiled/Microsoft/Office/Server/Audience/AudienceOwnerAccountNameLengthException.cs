using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceOwnerAccountNameLengthException : AudienceException
{
	public AudienceOwnerAccountNameLengthException(string Message)
	{
	}

	public AudienceOwnerAccountNameLengthException(string Message, Exception e)
	{
	}
}
