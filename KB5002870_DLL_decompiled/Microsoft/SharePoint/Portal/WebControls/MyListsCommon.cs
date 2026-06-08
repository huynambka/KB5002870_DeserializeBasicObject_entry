using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is no longer applicable and has been deprecated.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class MyListsCommon : ToolBar
{
	private struct ListInfo
	{
		public string Url;

		public string Title;

		public bool IsRecent;

		public ListInfo(string url, string title, bool isRecent)
		{
			Url = url;
			Title = title;
			IsRecent = isRecent;
		}
	}

	private ArrayList m_alDocLibs = new ArrayList();

	private ArrayList m_alImgLibs = new ArrayList();

	private ArrayList m_alDiscLibs = new ArrayList();

	private ArrayList m_alOtherLibs = new ArrayList();

	public MyListsCommon()
	{
		base.Orientation = ToolBarOrientation.Vertical;
		base.PreRender += PreRenderControl;
	}

	protected void LoadListsFromWeb(SPWeb web)
	{
		//IL_018b: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Invalid comparison between Unknown and I4
		try
		{
			string text = PersonalSpaceGlobal.EnsureNoTrailingSlash(web.Url.Replace(web.ServerRelativeUrl, string.Empty));
			IPersonalPage personalPage = Page as IPersonalPage;
			_ = personalPage.Profile;
			DateTime value = DateTime.Now.Subtract(TimeSpan.FromDays(3.0));
			SPListCollection lists = web.Lists;
			SPSecurity.CatchAccessDeniedException = false;
			foreach (SPList item in (SPBaseCollection)lists)
			{
				SPList val = item;
				if (!val.Hidden && val.OnQuickLaunch)
				{
					string url = text + val.DefaultViewUrl;
					ListInfo listInfo = new ListInfo(url, val.Title, val.LastItemModifiedDate.CompareTo(value) > 0);
					if ((int)val.BaseTemplate == 109)
					{
						m_alImgLibs.Add(listInfo);
					}
					else if ((int)val.BaseType == 1)
					{
						m_alDocLibs.Add(listInfo);
					}
					else if ((int)val.BaseType == 3)
					{
						m_alDiscLibs.Add(listInfo);
					}
					else
					{
						m_alOtherLibs.Add(listInfo);
					}
				}
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(929593905u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "User viewing public page did not have access to personal site web '{0}': {1}.", web.ServerRelativeUrl, ex);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(929593906u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Error loading lists for personal site web: {0}.", ex3);
		}
	}

	protected void LoadOneSetOfListsForRender(StringBuilder strOutput, ArrayList alLists)
	{
		foreach (ListInfo alList in alLists)
		{
			AddList(strOutput, alList.Url, alList.Title, alList.IsRecent);
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (Visible)
		{
			output.WriteLine("<div class=\"ms-quicklaunchouter\">");
			output.WriteLine("<div class=\"ms-quickLaunch\" style=\"width:100%\">");
			output.WriteLine("<div class=\"ms-quicklaunchheader\">");
			output.WriteLine(SPHttpUtility.HtmlEncode(base.Title));
			output.WriteLine("</div>");
			output.WriteLine("<div style='padding:8px'><table cellspacing=0 cellpadding=0>");
			base.RenderChildren(output);
			output.WriteLine("</table></div>");
			output.WriteLine("</div>");
			output.WriteLine("</div>");
		}
	}

	protected void LoadListsForRender()
	{
		//IL_00cf: Expected O, but got Unknown
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			LoadOneSetOfListsForRender(stringBuilder, m_alDocLibs);
			LoadOneSetOfListsForRender(stringBuilder, m_alImgLibs);
			LoadOneSetOfListsForRender(stringBuilder, m_alDiscLibs);
			LoadOneSetOfListsForRender(stringBuilder, m_alOtherLibs);
			if (m_alImgLibs.Count > 0 || m_alDiscLibs.Count > 0 || m_alDocLibs.Count > 0 || m_alOtherLibs.Count > 0)
			{
				Controls.Add(new LiteralControl(stringBuilder.ToString()));
			}
			else
			{
				Controls.Add(new LiteralControl("<tr><td class=\"ms-vb\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4429)) + "</td></tr>"));
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929593907u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "My Site MyListsCommon.LoadListsForRender: Error loading lists from personal site: {0}.", ex2);
			Controls.Add(new LiteralControl("<tr><td class=\"ms-vb\" colspan=2>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4429)) + "</td></tr>"));
		}
	}

	private void AddList(StringBuilder strBuild, string strListUrl, string strListTitle, bool bNew)
	{
		strBuild.Append("<tr><td width=0 class=\"ms-navitem\"><img src=\"/_layouts/images/trans.gif\" alt=\"\" /></td>");
		strBuild.Append("<td class=\"ms-navitem\" width=\"100%\"><table width=\"100%\" cellpadding=0 cellspacing=0 style=\"table-layout: fixed\"><td style=\"word-wrap:break-word\" width=\"100%\"><a href=\"");
		strBuild.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(strListUrl, false, true)));
		strBuild.Append("\" class=\"ms-navitem\">");
		strBuild.Append(SPHttpUtility.HtmlEncode(strListTitle));
		strBuild.Append("</a>");
		if (bNew)
		{
			strBuild.Append(" <img alt=\"" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4472)) + "\" src=\"/_layouts/images/newlist.gif\">");
		}
		strBuild.Append("</td></table></td></tr>");
	}

	protected virtual void PreRenderControl(object sender, EventArgs e)
	{
	}
}
