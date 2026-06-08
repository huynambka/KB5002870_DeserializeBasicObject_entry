using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class MySiteViewer : PlaceHolder
{
	private SPWeb m_web;

	private string m_strAccountName;

	private string m_strName;

	private bool m_bShowTasks;

	private int m_nMinHeight;

	internal MySiteViewer(SPWeb web, string strAccountName, string strName, bool bShowTasks, int nHeight)
	{
		m_web = web;
		m_strAccountName = strAccountName;
		m_strName = strName;
		m_bShowTasks = bShowTasks;
		m_nMinHeight = nHeight;
	}

	protected override void OnPreRender(EventArgs e)
	{
		Controls.Add(new SiteLink(m_strName));
		CrossListView crossListView = new CrossListView();
		string accountName = null;
		if (!((SPPrincipal)m_web.CurrentUser).LoginName.Equals(m_strAccountName))
		{
			accountName = m_strAccountName;
		}
		crossListView.HideFileTypes = "dwp;master;aspx;xsl;css";
		crossListView.Title = StringResourceManager.GetString((LocStringId)6616);
		crossListView.Web = m_web;
		crossListView.AccountName = accountName;
		crossListView.ShouldRenderTasks = m_bShowTasks;
		crossListView.IsMySiteViewer = true;
		Controls.Add(crossListView);
		if (m_bShowTasks)
		{
			CrossListView crossListView2 = new CrossListView();
			crossListView2.Title = StringResourceManager.GetString((LocStringId)6617);
			crossListView2.RenderTasks = true;
			crossListView2.Web = m_web;
			crossListView2.AccountName = accountName;
			crossListView2.ShouldRenderTasks = m_bShowTasks;
			crossListView2.IsMySiteViewer = true;
			Controls.Add(crossListView2);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("<table class=\"ms-sitedocs-mysiteviewer\" style=\"display:none\" width=\"100%\" height=");
		if (m_nMinHeight != 0)
		{
			writer.Write("\"" + m_nMinHeight.ToString(CultureInfo.InvariantCulture) + "px\" ");
		}
		else
		{
			writer.Write("\"100%\" ");
		}
		HttpEncodingUtility.HtmlAttributeEncode("id", ClientID, writer);
		writer.Write(">");
		RenderChildren(writer);
		writer.Write("<tr><td height=\"100%\"></td></tr></table>");
	}
}
