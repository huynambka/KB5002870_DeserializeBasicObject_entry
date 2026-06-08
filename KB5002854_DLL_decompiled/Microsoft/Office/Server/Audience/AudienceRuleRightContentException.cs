using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceRuleRightContentException : AudienceException
{
	public AudienceRuleRightContentException(string Message)
	{
	}

	public AudienceRuleRightContentException(string Message, Exception e)
	{
	}
}
