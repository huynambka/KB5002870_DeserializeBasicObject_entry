using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SiteLink : WebControl
{
	private string m_strSearchUserName;

	public SiteLink()
	{
	}

	internal SiteLink(string strSearchUserName)
	{
		m_strSearchUserName = strSearchUserName;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (m_strSearchUserName != null)
		{
			try
			{
				SPServiceContext current = SPServiceContext.Current;
				UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(current);
				text = SearchCommon.GetSearchCenterUrl();
				int documentResultsScope = proxy.GetDocumentResultsScope(current);
				string text3 = ((documentResultsScope == -1) ? null : SearchBoxEx.GetScopeAlternateResultsPage(documentResultsScope));
				if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text3))
				{
					Visible = false;
					return;
				}
				text = PersonalSpaceGlobal.EnsureTrailingSlash(text) + text3 + "?" + SPHttpUtility.UrlKeyValueEncode("k", "author:\"" + m_strSearchUserName + "\"");
				text2 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)4481), new object[1] { m_strSearchUserName });
			}
			catch (Exception ex)
			{
				Visible = false;
				ULS.SendTraceTag(929593722u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "SiteLink: Failed to load user '{0}' for SiteDocuments WebPart: {1}.", ex);
				return;
			}
		}
		else if (string.IsNullOrEmpty(text))
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			text = contextWeb.Url;
			text2 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)6614), new object[1] { contextWeb.Title });
		}
		writer.Write("<tr><td class=\"ms-vb\" style=\"padding-left:4px; padding-right:4px\"><a ");
		HttpEncodingUtility.HtmlUrlAttributeEncode("href", text, writer);
		writer.Write(" target='_top'>" + SPHttpUtility.HtmlEncode(text2) + "</a></td></tr>");
	}
}
