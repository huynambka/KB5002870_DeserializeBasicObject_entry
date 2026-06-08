using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is no longer applicable and has been deprecated.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class Workspaces : ToolBar
{
	public Workspaces()
	{
		base.Orientation = ToolBarOrientation.Vertical;
		base.PreRender += PreRenderControl;
		base.Title = StringResourceManager.GetString((LocStringId)4449);
	}

	protected void PreRenderControl(object sender, EventArgs e)
	{
		if (Page is IPersonalPage)
		{
			if (((IPersonalPage)Page).PersonalSite == null)
			{
				Visible = false;
				return;
			}
			string detailLink = ((IPersonalPage)Page).PersonalSiteLayoutsUrl + "mngsubwebs.aspx";
			base.DetailLink = detailLink;
			if (((IPersonalPage)Page).IsProfileError)
			{
				Visible = false;
				return;
			}
			_ = ((IPersonalPage)Page).Profile;
			if (((IPersonalPage)Page).PersonalWeb == null)
			{
				Controls.Add(new LiteralControl("<tr><td class=\"ms-vb\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4431)) + "</td></tr>"));
			}
			else
			{
				LoadWorkspaces();
			}
		}
		else if (!DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			Controls.Add(new LiteralControl("<tr><td class=\"ms-vb\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4431)) + "</td></tr>"));
		}
	}

	private void LoadWorkspaces()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			return;
		}
		try
		{
			SPWebCollection subwebsForCurrentUser = ((IPersonalPage)Page).PersonalWeb.GetSubwebsForCurrentUser();
			if (((SPBaseCollection)subwebsForCurrentUser).Count == 0)
			{
				Controls.Add(new LiteralControl("<tr><td class=\"ms-vb\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4431)) + "</td></tr>"));
				return;
			}
			foreach (SPWeb item in (SPBaseCollection)subwebsForCurrentUser)
			{
				SPWeb val = item;
				string url = val.Url;
				string text = ((val.Title.Length > 0) ? val.Title : val.Name);
				Controls.Add(new LiteralControl("\r\n                                    <tr><td width=0 class=\"ms-pvtbicon\"><img src=\"/_layouts/images/trans.gif\" alt=\"\" /></td>\r\n                                        <td class=\"ms-pvtbbutton\" width=\"100%\"><table width=\"100%\" cellpadding=0 cellspacing=0 style=\"table-layout: fixed\"><td style=\"word-wrap:break-word\" width=\"100%\"><a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(url) + "\">" + SPHttpUtility.HtmlEncode(text) + "</a></td></table></td>\r\n                                    </tr>"));
			}
		}
		catch (Exception)
		{
			Controls.Add(new LiteralControl("<tr><td class=\"ms-vb\" colspan=2>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4431)) + "</td></tr>"));
		}
	}
}
