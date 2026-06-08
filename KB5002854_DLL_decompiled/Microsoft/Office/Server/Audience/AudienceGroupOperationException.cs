using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceGroupOperationException : AudienceException
{
	public AudienceGroupOperationException(string Message)
	{
	}

	public AudienceGroupOperationException(string Message, Exception e)
	{
	}
}
