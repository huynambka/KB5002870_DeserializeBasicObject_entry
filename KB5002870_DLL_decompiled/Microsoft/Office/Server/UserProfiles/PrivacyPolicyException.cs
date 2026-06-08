using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PrivacyPolicyException : ApplicationException
{
	public PrivacyPolicyException()
	{
	}

	public PrivacyPolicyException(string msg)
	{
	}

	[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
	public PrivacyPolicyException(string msg, Exception e)
	{
	}
}
