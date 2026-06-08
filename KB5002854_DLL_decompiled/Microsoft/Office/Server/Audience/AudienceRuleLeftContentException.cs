using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceRuleLeftContentException : AudienceException
{
	public AudienceRuleLeftContentException(string Message)
	{
	}

	public AudienceRuleLeftContentException(string Message, Exception e)
	{
	}
}
