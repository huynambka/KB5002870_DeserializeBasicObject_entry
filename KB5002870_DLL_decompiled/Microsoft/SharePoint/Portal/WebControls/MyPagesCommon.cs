using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is no longer applicable and has been deprecated.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class MyPagesCommon : ToolBar
{
	public MyPagesCommon()
	{
		base.Orientation = ToolBarOrientation.Vertical;
		base.PreRender += PreRenderControl;
	}

	protected void LoadPages(SPWeb web)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			return;
		}
		try
		{
			SPList val = web.Lists[StringResourceManager.GetString("MyPage_MyPagesActionBar_Title_Text")];
			if (val == null)
			{
				Controls.Add(new LiteralControl("<tr><td class=\"ms-vb\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4432)) + "</td></tr>"));
				return;
			}
			if (val.ItemCount > 0)
			{
				foreach (SPListItem item in (SPBaseCollection)val.Items)
				{
					SPListItem val2 = item;
					string text = (string)((SPItem)val2)["LinkFilename"];
					int length = text.LastIndexOf('.');
					string text2 = SPHttpUtility.HtmlEncode(text.Substring(0, length));
					string text3 = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(((SPItem)val2)["ServerUrl"].ToString(), false, true));
					Controls.Add(new LiteralControl("\r\n                                    <tr><td width=0 class=\"ms-pvtbicon\"><img src=\"/_layouts/images/trans.gif\" alt=\"\" /></td>\r\n                                        <td class=\"ms-pvtbbutton\" width=\"100%\"><table width=\"100%\" cellpadding=0 cellspacing=0 style=\"table-layout: fixed\"><td style=\"word-wrap:break-word\" width=\"100%\"><a href=\"" + text3 + "\">" + text2 + "</a></td></table></td>\r\n                                    </tr>"));
				}
				return;
			}
			Controls.Add(new LiteralControl("<tr><td class=\"ms-vb\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4430)) + "</td></tr>"));
		}
		catch (Exception)
		{
			Controls.Add(new LiteralControl("<tr><td class=\"ms-vb\" colspan=2>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4430)) + "</td></tr>"));
		}
	}

	protected virtual void PreRenderControl(object sender, EventArgs e)
	{
	}
}
