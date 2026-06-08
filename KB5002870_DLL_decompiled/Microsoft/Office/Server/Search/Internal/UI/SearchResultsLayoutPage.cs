using System;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SearchResultsLayoutPage : PublishingLayoutPage
{
	protected override void OnLoad(EventArgs e)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		((PublishingLayoutPage)this).OnLoad(e);
		string text = HttpContext.Current.Request.QueryString["k"];
		string locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PageTitle);
		string text2 = "";
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (text.Contains('#'))
			{
				text = text.Substring(text.IndexOf('#'));
			}
			text2 = string.Format(locResourceString, text);
		}
		else
		{
			text2 = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PageTitleEmptyQuery);
		}
		if (((Control)(object)this).Page.Master.FindControl("PlaceHolderPageTitle") is ContentPlaceHolder contentPlaceHolder)
		{
			EncodedLiteral val = new EncodedLiteral();
			((Literal)(object)val).Text = SPHttpUtility.HtmlEncode(text2);
			val.EncodeMethod = (SPEncodeMethod)0;
			contentPlaceHolder.Controls.Clear();
			contentPlaceHolder.Controls.Add((Control)(object)val);
		}
		else
		{
			ULS.SendTraceTag(6296722u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchResultsLayoutPage::PlaceHolderPageTitle is null");
		}
		ULS.SendTraceTag(6296723u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, string.Format("SearchResultsLayoutPage::Search results page title is '{0}'", "<PII title>"));
	}
}
