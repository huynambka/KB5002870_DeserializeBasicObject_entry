using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WhereaboutsWebPartMobileAdapter : WebPartMobileAdapter
{
	private SPList m_whereaboutsList;

	public new WhereaboutsWebPart Control
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return base.Control as WhereaboutsWebPart;
		}
	}

	protected override string WebPartIconUrl
	{
		get
		{
			if (WhereaboutsList == null || string.IsNullOrEmpty(WhereaboutsList.ImageUrl))
			{
				return base.WebPartIconUrl;
			}
			return WhereaboutsList.ImageUrl;
		}
	}

	internal SPList WhereaboutsList
	{
		get
		{
			if (m_whereaboutsList == null && HttpContext.Current != null)
			{
				SPContext context = SPContext.GetContext(HttpContext.Current);
				if (context != null)
				{
					m_whereaboutsList = SPMobileUtility.GetListFromCache(context.MobileContext, SPListTemplateType.Whereabouts);
				}
			}
			return m_whereaboutsList;
		}
	}

	private string WhereaboutsViewPageUrl => SPMobileUtility.GetViewUrl(WhereaboutsList);

	protected override void OnPreRenderForMobile(EventArgs e)
	{
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected override void CreateControlsForSummaryView()
	{
		if (WhereaboutsList == null)
		{
			base.CreateControlsForSummaryView();
			return;
		}
		Image image = CreateWebPartIcon(WebPartIconLink.NoLink);
		image.BreakAfter = false;
		base.Controls.Add(image);
		Link link = new Link();
		link.Text = base.WebPartTitle;
		link.NavigateUrl = WhereaboutsViewPageUrl;
		link.StyleReference = "MobileWebPartTitleLinkStyle";
		Link child = link;
		base.Controls.Add(child);
	}

	protected override void CreateControlsForSummaryViewAdv()
	{
		if (WhereaboutsList == null)
		{
			base.CreateControlsForSummaryViewAdv();
			return;
		}
		SPMobileLink sPMobileLink = new SPMobileLink();
		sPMobileLink.Text = base.WebPartTitle;
		sPMobileLink.NavigateUrl = WhereaboutsViewPageUrl;
		sPMobileLink.CssClass = "mb-wp-title-link";
		sPMobileLink.BreakAfter = false;
		SPMobileLink child = sPMobileLink;
		base.Controls.Add(child);
	}
}
