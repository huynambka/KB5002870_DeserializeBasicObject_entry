using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileSubWebControls : SPMobileComponent
{
	private SPWebCollection m_webcollection;

	private string ItemStsIconUrl => "/" + SPUtility.ContextLayoutsFolder + "/images/mb_siteworkspace.png";

	private SPWebCollection webcollection
	{
		get
		{
			if (m_webcollection == null && SPContext.Current.Web != null)
			{
				m_webcollection = SPContext.Current.Web.GetSubwebsForCurrentUser();
			}
			return m_webcollection;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		bool flag = false;
		foreach (SPWeb item in webcollection)
		{
			if (!item.IsAppWeb)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		SPMobileLabel sPMobileLabel = new SPMobileLabel();
		sPMobileLabel.Text = (string)HttpContext.GetGlobalResourceObject("wss", "allapps_sites", CultureInfo.CurrentUICulture);
		SPMobilePanel sPMobilePanel = new SPMobilePanel();
		sPMobilePanel.CssClass = "mb-lists-group-panel";
		sPMobilePanel.Controls.Add(sPMobileLabel);
		Controls.Add(sPMobilePanel);
		foreach (SPWeb item2 in webcollection)
		{
			if (item2 != null && !item2.IsAppWeb)
			{
				CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
				CultureInfo currentCulture = CultureInfo.CurrentCulture;
				string text = item2.Title;
				if (!Thread.CurrentThread.CurrentUICulture.Equals(currentUICulture) || !Thread.CurrentThread.CurrentCulture.Equals(currentCulture))
				{
					Thread.CurrentThread.CurrentUICulture = currentUICulture;
					Thread.CurrentThread.CurrentCulture = currentCulture;
				}
				if (NeedEllipsisRendering)
				{
					text = GetEllipsisString(item2.Title);
				}
				SPMobileStripLink sPMobileStripLink = new SPMobileStripLink();
				sPMobileStripLink.Text = text;
				sPMobileStripLink.NavigateUrl = SPMobileUtility.AppendMobileQueryString(SPHttpUtility.UrlPathEncode(item2.Url, allowHashParameter: true, encodeUnicodeCharacters: true), redirectToMobilePage: true);
				sPMobileStripLink.ImageUrl = ItemStsIconUrl;
				SPMobileStripLink child = sPMobileStripLink;
				Controls.Add(new LiteralControl("<div class=\"mb-lists-list-panel\">"));
				Controls.Add(child);
				Controls.Add(new LiteralControl("</div>"));
			}
		}
	}
}
