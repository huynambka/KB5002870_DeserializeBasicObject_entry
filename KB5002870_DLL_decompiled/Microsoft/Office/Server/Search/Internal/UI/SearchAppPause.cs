using System;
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
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchAppPause : SearchApplicationAdminPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected InputFormButtonAtBottom pauseResumeButton;

	protected InputFormClientButtonAtBottom cmdCancel;

	protected InputFormSection SSAPauseSection;

	protected InputFormSectionHelpArea SSAPauseSectionTitle;

	protected InputFormSectionHelpText SSAPauseSectionDescription;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		UpdateUI();
	}

	protected void Page_PreRender(object sender, EventArgs e)
	{
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		RegisterScripts();
		if ((searchServiceApplication.IsPaused() & 0x80) != 0)
		{
			string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAppPause_PageTitle_LabelResume), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			pageTitle.Text = text;
			pageHeader.Text = text;
		}
		else
		{
			string text2 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAppPause_PageTitle_LabelPause), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
			pageTitle.Text = text2;
			pageHeader.Text = text2;
		}
		string arg = FormatPageUrlWithSSAId("/SearchAdministration.aspx");
		string clientOnClickScript = $"window.location='{arg}'";
		cmdCancel.ClientOnClickScript = clientOnClickScript;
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

	protected void OnClickPause(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		SPLongOperation val = new SPLongOperation(((Control)(object)this).Page);
		try
		{
			val.Begin();
			searchServiceApplication.Pause();
			val.End(SearchApplicationAdminPageBase.FormatPageUrl("/searchadministration.aspx", (IBackupRestore)(object)searchServiceApplication), (SPRedirectFlags)65, HttpContext.Current, string.Empty);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void OnClickResume(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		SPLongOperation val = new SPLongOperation(((Control)(object)this).Page);
		try
		{
			val.Begin();
			searchServiceApplication.Resume();
			val.End(SearchApplicationAdminPageBase.FormatPageUrl("/searchadministration.aspx", (IBackupRestore)(object)searchServiceApplication), (SPRedirectFlags)65, HttpContext.Current, string.Empty);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void RegisterScripts()
	{
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script language='javascript'>");
		stringBuilder.Append("\r\n                    function OnPause()\r\n                    {\r\n                        return confirm('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAppPause_PausePrompt_Label), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name })));
		stringBuilder.Append("');\r\n                    }");
		stringBuilder.Append("\r\n                    function OnResume()\r\n                    {\r\n                        return confirm('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAppPause_ResumePrompt_Label), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name })));
		stringBuilder.Append("');\r\n                    }");
		stringBuilder.Append("\r\n                    function OnLoad()\r\n                    {\r\n                        document.getElementById('");
		stringBuilder.Append(((Control)(object)pauseResumeButton).ClientID);
		if ((searchServiceApplication.IsPaused() & 0x80) != 0)
		{
			stringBuilder.Append("').onclick = function()\r\n                            {\r\n                                return OnResume();\r\n                            }\r\n                    }\r\n\r\n                    // append an onload event handler\r\n                    if (_spBodyOnLoadFunctionNames == null)\r\n                    {\r\n                        _spBodyOnLoadFunctionNames = new Array();\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('OnLoad');\r\n\r\n                </script>");
		}
		else
		{
			stringBuilder.Append("').onclick = function()\r\n                            {\r\n                                return OnPause();\r\n                            }\r\n                    }\r\n\r\n                    // append an onload event handler\r\n                    if (_spBodyOnLoadFunctionNames == null)\r\n                    {\r\n                        _spBodyOnLoadFunctionNames = new Array();\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('OnLoad');\r\n\r\n                </script>");
		}
		((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__SearchAppPauseScripts__", stringBuilder.ToString());
	}

	private void UpdateUI()
	{
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		if ((searchServiceApplication.IsPaused() & 0x80) != 0)
		{
			((Button)(object)pauseResumeButton).Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAppPause_Resume_Label);
			((Button)(object)pauseResumeButton).Click += OnClickResume;
			((WebControl)(object)pauseResumeButton).AccessKey = StringResourceManager.GetString(LocStringId.SearchAppPause_Resume_AccessKey);
			SSAPauseSectionTitle.Title = StringResourceManager.GetString(LocStringId.SearchAppPause_ResumeSection_Label);
			SSAPauseSectionDescription.Text = StringResourceManager.GetString(LocStringId.SearchAppPause_ResumeSectionHelp_Label);
		}
		else
		{
			((Button)(object)pauseResumeButton).Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchAppPause_Pause_Label);
			((Button)(object)pauseResumeButton).Click += OnClickPause;
			((WebControl)(object)pauseResumeButton).AccessKey = StringResourceManager.GetString(LocStringId.SearchAppPause_Pause_AccessKey);
			SSAPauseSectionTitle.Title = StringResourceManager.GetString(LocStringId.SearchAppPause_PauseSection_Label);
			SSAPauseSectionDescription.Text = StringResourceManager.GetString(LocStringId.SearchAppPause_PauseSectionHelp_Label);
		}
	}
}
