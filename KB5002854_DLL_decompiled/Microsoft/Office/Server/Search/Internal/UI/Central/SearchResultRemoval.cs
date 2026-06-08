using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI.Central;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchResultRemoval : SearchApplicationAdminPageBase
{
	protected const string queryPostProcessingParameter = "ResultsRemoval_PostProcessing";

	protected const string sessionsRemovalList = "ResultsRemoval_RemovalList_Text";

	protected const string sessionsTimeoutInSeconds = "ResultsRemoval_SearchResultRemovalTimeoutInSeconds";

	protected InputFormTextBox removalList;

	protected InputFormCustomValidator addressesError;

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected Label removalStatusLabel;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected override void OnInit(EventArgs e)
	{
		base.AccessibleInReadOnlyMode = false;
		base.OnInit(e);
		if (((Page)(object)this).Request.QueryString["ResultsRemoval_PostProcessing"] != null && ((Page)(object)this).Session["ResultsRemoval_RemovalList_Text"] != null)
		{
			((TextBox)(object)removalList).Text = (string)((Page)(object)this).Session["ResultsRemoval_RemovalList_Text"];
			((Page)(object)this).Session["ResultsRemoval_RemovalList_Text"] = null;
			removalStatusLabel.Text = StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemovalPage_SearchResultRemovalFailed_Text);
			if (((Page)(object)this).Session["ResultsRemoval_SearchResultRemovalTimeoutInSeconds"] != null)
			{
				removalStatusLabel.Text += string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemoval_SubmitToCTSTimeout_Text), new object[1] { (int)((Page)(object)this).Session["ResultsRemoval_SearchResultRemovalTimeoutInSeconds"] });
				((Page)(object)this).Session["ResultsRemoval_SearchResultRemovalTimeoutInSeconds"] = null;
			}
			((BaseValidator)(object)addressesError).IsValid = false;
			addressesError.ErrorMessage = StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemovalPage_SearchResultRemovalFailed_ErrorText);
		}
	}

	protected void OnClickRemove(object sender, EventArgs e)
	{
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Expected O, but got Unknown
		removalStatusLabel.Text = string.Empty;
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		string value = "*";
		char[] separator = new char[2] { '\n', '\r' };
		List<string> list = new List<string>();
		string[] array = ((TextBox)(object)removalList).Text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			string text2 = text.Trim();
			if (text2.Contains(value))
			{
				addressesError.ErrorMessage = string.Format(CultureInfo.CurrentCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchResultRemoval_AddressContainsAsterisk_Error), new object[1] { text2 });
				((BaseValidator)(object)addressesError).IsValid = false;
				return;
			}
			if (list.Contains(text2))
			{
				addressesError.ErrorMessage = string.Format(CultureInfo.CurrentCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchResultRemoval_DuplicateAddress_Error), new object[1] { text2 });
				((BaseValidator)(object)addressesError).IsValid = false;
				return;
			}
			list.Add(text2);
		}
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			SPUtility.Redirect("error.aspx", (SPRedirectFlags)5, HttpContext.Current, "ErrorText=" + SPEncode.UrlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchSSPSettings_SSPNotCreated_Error)));
			return;
		}
		CrawlLog crawlLog = new CrawlLog(searchServiceApplication);
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		List<string> list2 = new List<string>();
		foreach (string item in list)
		{
			int? docIDFromDisplayURL = crawlLog.GetDocIDFromDisplayURL(item);
			if (!docIDFromDisplayURL.HasValue)
			{
				list2.Add(item);
			}
			else
			{
				dictionary.Add(docIDFromDisplayURL.Value, item);
			}
		}
		if (list2.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string item2 in list2)
			{
				string text3 = string.Empty;
				if (!item2.StartsWith("*"))
				{
					text3 = "*";
				}
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { text3, item2 }));
			}
			foreach (string value2 in dictionary.Values)
			{
				stringBuilder.AppendLine(value2);
			}
			((TextBox)(object)removalList).Text = stringBuilder.ToString();
			removalStatusLabel.Text = StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemovalPage_URLsNotFound_Text);
			((BaseValidator)(object)addressesError).IsValid = false;
			addressesError.ErrorMessage = StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemovalPage_URLsNotFound_ErrorText);
			return;
		}
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.Begin();
			bool timedOut = false;
			List<int> list3 = crawlLog.RemoveDocumentsFromSearchResults(new List<int>(dictionary.Keys), out timedOut);
			((TextBox)(object)removalList).Text = string.Empty;
			removalStatusLabel.Text = StringResourceManager.GetString(LocStringId.SSAAdmin_SearchResultRemovalPage_SearchResultRemovalSucceeded_Text);
			if (list3.Count > 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				foreach (int item3 in list3)
				{
					if (dictionary.ContainsKey(item3))
					{
						stringBuilder2.AppendLine(dictionary[item3]);
					}
				}
				((Page)(object)this).Session["ResultsRemoval_RemovalList_Text"] = stringBuilder2.ToString();
				if (timedOut)
				{
					((Page)(object)this).Session["ResultsRemoval_SearchResultRemovalTimeoutInSeconds"] = crawlLog.SearchResultRemovalTimeoutInSeconds;
				}
			}
			string originalServerRelativeRequestUrl = SPUtility.OriginalServerRelativeRequestUrl;
			originalServerRelativeRequestUrl = ((originalServerRelativeRequestUrl.IndexOf('?') == -1) ? (originalServerRelativeRequestUrl + "?ResultsRemoval_PostProcessing=true") : (originalServerRelativeRequestUrl + "&ResultsRemoval_PostProcessing=true"));
			val.End(originalServerRelativeRequestUrl, (SPRedirectFlags)65, HttpContext.Current, string.Empty);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		SPUtility.Redirect(FormatPageUrlWithSSAId("/searchadministration.aspx"), (SPRedirectFlags)65, HttpContext.Current);
	}

	private void Page_PreRender(object sender, EventArgs e)
	{
		pageHeader.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchResultRemoval_PageTitle_Label), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageTitle.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchResultRemoval_PageTitle_Label), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		S2LeftNav_CentralAdmin.HRef = SearchAdminPageBase.CentralAdministrationUrl;
		S2LeftNav_Searchfarmdashboard.HRef = SearchAdminPageBase.CentralAdministrationUrl + "searchfarmdashboard.aspx";
		S2LeftNav_Dashboard.HRef = $"/searchadministration.aspx?appid={base.SearchApplicationId.ToString()}";
		Diagnostics.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Diagnostics", base.SearchApplicationId, base.IsReadOnlyMode);
		CrawlContent.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("CrawlContent", base.SearchApplicationId, base.IsReadOnlyMode);
		QueriesAndResults.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Queries", base.SearchApplicationId, base.IsReadOnlyMode);
		Diagnostics.DataBind();
		CrawlContent.DataBind();
		QueriesAndResults.DataBind();
		if (base.IsReadOnlyMode)
		{
			CrawlContent.HeaderTemplate = null;
			CrawlContent.FooterTemplate = null;
			QueriesAndResults.HeaderTemplate = null;
			QueriesAndResults.FooterTemplate = null;
		}
		S2LeftNav_Searchfarmdashboard_Item.Visible = !base.IsReadOnlyMode;
	}
}
