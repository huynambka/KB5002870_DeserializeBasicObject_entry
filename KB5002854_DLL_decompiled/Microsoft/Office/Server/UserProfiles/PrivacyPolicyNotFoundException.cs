using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PrivacyPolicyNotFoundException : PrivacyPolicyException
{
	public PrivacyPolicyNotFoundException()
	{
	}

	public PrivacyPolicyNotFoundException(string msg)
	{
	}

	public PrivacyPolicyNotFoundException(string msg, Exception e)
	{
	}
}
