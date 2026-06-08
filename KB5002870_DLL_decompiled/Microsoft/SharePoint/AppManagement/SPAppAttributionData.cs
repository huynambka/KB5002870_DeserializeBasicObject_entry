using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.AppManagement;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPAppAttributionData
{
	private SPAppPrincipalInstallationMetadata appInstanceMetadata;

	private SPAppPrincipalInfo appPrincipalInfo;

	public SPAppPrincipalInstallationMetadata AppInstanceMetadata
	{
		get
		{
			return appInstanceMetadata;
		}
		set
		{
			appInstanceMetadata = value;
		}
	}

	public SPAppPrincipalInfo AppPrincipalInfo
	{
		get
		{
			return appPrincipalInfo;
		}
		set
		{
			appPrincipalInfo = value;
		}
	}
}
