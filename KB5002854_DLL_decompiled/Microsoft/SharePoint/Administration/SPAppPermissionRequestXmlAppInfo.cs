using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class SPAppPermissionRequestXmlAppInfo
{
	public string AppPrincipal { get; set; }

	public bool AllowAppOnlyPolicy { get; set; }

	internal bool InternalAppPrincipal
	{
		get
		{
			if (AppPrincipalCreatioinInfo != null)
			{
				return AppPrincipalCreatioinInfo.InternalAppPrincipal;
			}
			return false;
		}
	}

	internal List<string> EndpointAuthorities
	{
		get
		{
			if (AppPrincipalCreatioinInfo != null)
			{
				return AppPrincipalCreatioinInfo.EndpointAuthorities;
			}
			return new List<string>();
		}
	}

	internal string RedirectUrl
	{
		get
		{
			if (AppPrincipalCreatioinInfo != null)
			{
				return AppPrincipalCreatioinInfo.RedirectUrl;
			}
			return null;
		}
	}

	internal string AppSecret
	{
		get
		{
			if (AppPrincipalCreatioinInfo != null)
			{
				return AppPrincipalCreatioinInfo.AppSecret;
			}
			return null;
		}
	}

	internal bool AutoDeployed
	{
		get
		{
			if (AppPrincipalCreatioinInfo != null)
			{
				return AppPrincipalCreatioinInfo.AutoDeployed;
			}
			return false;
		}
	}

	public SPAppPermissionRequestPrincipalCreationInfo AppPrincipalCreatioinInfo { get; set; }
}
