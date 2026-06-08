using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MobileMyContentPageNavigation : SPMobileLinkNavigation
{
	private ProfilePropertyLoader m_objLoader;

	private ProfilePropertyLoader objLoader
	{
		get
		{
			if (m_objLoader == null)
			{
				m_objLoader = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page);
			}
			return m_objLoader;
		}
	}

	protected override bool DisplayNavigation
	{
		get
		{
			if (objLoader != null)
			{
				UserProfile profileCurrentUser = objLoader.ProfileCurrentUser;
				SPSite personalSite = profileCurrentUser.PersonalSite;
				try
				{
					return objLoader.IsSelf && personalSite != null;
				}
				finally
				{
					((IDisposable)personalSite)?.Dispose();
				}
			}
			return false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		if (objLoader != null)
		{
			UserProfile profileCurrentUser = objLoader.ProfileCurrentUser;
			if (profileCurrentUser != null)
			{
				return MobileUtility.GetMobileContentPageUrl(profileCurrentUser);
			}
		}
		return string.Empty;
	}
}
