using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePostsListViewNavigation : SPMobileListViewNavigation
{
	private bool m_FlipViewType;

	public override SPList List => MoblogUtility.GetPostsList(MobileContext);

	protected override string PageFileName
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "bloghome.aspx";
		}
	}

	public bool FlipViewType
	{
		get
		{
			return m_FlipViewType;
		}
		set
		{
			m_FlipViewType = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string pageUrl = SPMobileUtility.GetPageUrl(PageFileName, Web);
		if (!string.IsNullOrEmpty(pageUrl))
		{
			pageUrl = MoblogUtility.AppendViewType(pageUrl, FlipViewType);
			return MoblogUtility.AppendCategory(pageUrl);
		}
		return base.GenerateUrl();
	}
}
