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
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchReset : SearchApplicationAdminPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected InputFormButtonAtBottom resetButton;

	protected InputFormClientButtonAtBottom cmdCancel;

	protected InputFormCheckBox disableAlertsCheckbox;

	protected InputFormSection SSAResetSection;

	protected InputFormSectionHelpArea SSAResetSectionHelpArea;

	protected InputFormSectionFieldArea SSAResetSectionFieldArea;

	protected InputFormSectionHelpText SSAResetSectionHelpText;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private void Page_PreRender(object sender, EventArgs e)
	{
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		RegisterScripts();
		string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchReset_PageTitle_Label), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageTitle.Text = text;
		pageHeader.Text = text;
		if (searchServiceApplication.CloudIndex && ((Control)(object)this).Page.Master.FindControl("PlaceHolderMain") is ContentPlaceHolder contentPlaceHolder)
		{
			Control control = contentPlaceHolder.FindControl("pageStatus");
			SPPageStatusSetter val = (SPPageStatusSetter)(object)((control is SPPageStatusSetter) ? control : null);
			if (val != null)
			{
				string arg = string.Format("<a href=\"{0}\">{1}</a>", "http://go.microsoft.com/fwlink/?LinkId=746175", SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchReset_CloudSsaBanner_LinkTitle)));
				val.AddStatus($"<strong>{SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Topology_SSA_SearchCenterCloudStatus_Title))}</strong>", string.Format(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchReset_CloudSsaBanner_Text)), arg));
			}
		}
		string arg2 = FormatPageUrlWithSSAId("/SearchAdministration.aspx");
		string clientOnClickScript = $"window.location='{arg2}'";
		cmdCancel.ClientOnClickScript = clientOnClickScript;
		string text2;
		if (searchServiceApplication.CloudIndex)
		{
			SSAResetSectionHelpArea.Title = "";
			text2 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchReset_ResetSectionHelp_Label_CloudSsa), new object[1] { searchServiceApplication.AlertsEnabled ? StringResourceManager.GetString(LocStringId.SearchReset_ResetSectionHelp_Label_Optional) : "" });
		}
		else
		{
			text2 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchReset_ResetSectionHelp_Label_Main), new object[1] { searchServiceApplication.AlertsEnabled ? StringResourceManager.GetString(LocStringId.SearchReset_ResetSectionHelp_Label_Optional) : "" });
		}
		SSAResetSectionHelpText.Text = text2;
		((Control)(object)SSAResetSectionFieldArea).Visible = searchServiceApplication.AlertsEnabled;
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

	protected void OnClickReset(object sender, EventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		SearchServiceApplication searchServiceApplication = GetCurrentSearchApplication(cached: false);
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.Begin();
			searchServiceApplication.Reset(searchServiceApplication.AlertsEnabled && ((CheckBox)(object)disableAlertsCheckbox).Checked);
			val.End(FormatPageUrlWithSSAId("/searchadministration.aspx"), (SPRedirectFlags)65, HttpContext.Current, string.Empty);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script language='javascript'>");
		stringBuilder.Append("\r\n                    function OnReset()\r\n                    {\r\n                        return confirm('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SearchReset_ResetPrompt_Label)));
		stringBuilder.Append("');\r\n                    }");
		stringBuilder.Append("\r\n                    function OnLoad()\r\n                    {\r\n                        document.getElementById('");
		stringBuilder.Append(((Control)(object)resetButton).ClientID);
		stringBuilder.Append("').onclick = function()\r\n                            {\r\n                                return OnReset();\r\n                            }\r\n                    }\r\n\r\n                    // append an onload event handler\r\n                    if (_spBodyOnLoadFunctionNames == null)\r\n                    {\r\n                        _spBodyOnLoadFunctionNames = new Array();\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('OnLoad');\r\n\r\n                </script>");
		((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__SearchResetScripts__", stringBuilder.ToString());
	}
}
