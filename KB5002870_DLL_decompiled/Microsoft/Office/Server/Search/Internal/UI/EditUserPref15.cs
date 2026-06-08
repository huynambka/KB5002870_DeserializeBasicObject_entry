using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditUserPref15 : LayoutsPageBase
{
	protected InputFormCheckBox CheckBoxQuerySuggest;

	protected InputFormCheckBox CheckBoxPersonalSuggest;

	protected InputFormRadioButton RadioButtonOpenInClient;

	protected InputFormRadioButton RadioButtonOpenInBrowser;

	protected HyperLink UserLanguageSettings;

	protected HyperLink UserAlertsSettings;

	protected Button BtnClearHistory;

	private UserPreference Preference
	{
		get
		{
			UserPreference userPreference = ((Control)(object)this).ViewState["UserPreference"] as UserPreference;
			if (userPreference == null)
			{
				userPreference = UserPreference.GetUserPreference(lookupFromCache: false);
				((Control)(object)this).ViewState["UserPreference"] = userPreference;
			}
			return userPreference;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			SPUtility.ValidateFormDigest();
		}
		DataVerification.ThrowIfNull(CheckBoxQuerySuggest, "CheckBoxQuerySuggest");
		DataVerification.ThrowIfNull(CheckBoxPersonalSuggest, "CheckBoxPersonalSuggest");
		DataVerification.ThrowIfNull(RadioButtonOpenInClient, "RadioButtonOpenInClient");
		DataVerification.ThrowIfNull(RadioButtonOpenInBrowser, "RadioButtonOpenInBrowser");
		DataVerification.ThrowIfNull(UserLanguageSettings, "UserLanguageSettings");
		DataVerification.ThrowIfNull(UserAlertsSettings, "UserAlertsSettings");
		if (!((Page)this).IsPostBack)
		{
			SPWeb web = SPContext.Current.Web;
			UserLanguageSettings.NavigateUrl = SearchCommon.GetUserAdvancedLanguageSettingsUrl();
			string strUrl = SPUtility.GetWebLayoutsFolder(web) + "MySubs.aspx";
			strUrl = SearchAdminUtils.AppendQueryStringParameterToUrl(strUrl, "SearchAlerts", "1");
			UserAlertsSettings.NavigateUrl = strUrl;
			((CheckBox)(object)CheckBoxQuerySuggest).Checked = Preference.IsSettingEnabled(UserPreference.Settings.ShowPrequerySuggestion);
			((CheckBox)(object)CheckBoxPersonalSuggest).Checked = Preference.IsSettingEnabled(UserPreference.Settings.ShowPersonalSuggestions);
			if (Preference.IsSettingEnabled(UserPreference.Settings.OpenDocumentsInClient))
			{
				((CheckBox)(object)RadioButtonOpenInClient).Checked = true;
			}
			else
			{
				((CheckBox)(object)RadioButtonOpenInBrowser).Checked = true;
			}
			((Control)(object)CheckBoxQuerySuggest).Focus();
		}
		RegisterScripts();
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		Save();
		Redirect();
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		Redirect();
	}

	protected void BtnClearHistory_Click(object sender, EventArgs e)
	{
		UserPreference.ClearUserClickHistory(Preference);
	}

	private static void Redirect()
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)597, HttpContext.Current);
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                    function OnClearHistory()\r\n                    {\r\n                        return confirm('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditUserPref_ClearHistoryPrompt_Text)));
		stringBuilder.Append("');\r\n                    }");
		stringBuilder.Append("\r\n                    function OnLoad()\r\n                    {\r\n                        document.getElementById('");
		stringBuilder.Append(BtnClearHistory.ClientID);
		stringBuilder.Append("').onclick = function()\r\n                            {\r\n                                return OnClearHistory();\r\n                            }\r\n                    }\r\n\r\n                    // append an onload event handler\r\n                    if (_spBodyOnLoadFunctionNames == null)\r\n                    { \r\n                        _spBodyOnLoadFunctionNames = new Array();\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('OnLoad');\r\n            ");
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__EditUserPrefScripts__", stringBuilder.ToString());
	}

	private void Save()
	{
		DataVerification.ThrowIfNull(Preference, "this.Preference");
		if (((CheckBox)(object)CheckBoxQuerySuggest).Checked)
		{
			Preference.EnableSetting(UserPreference.Settings.ShowPrequerySuggestion);
		}
		else
		{
			Preference.DisableSetting(UserPreference.Settings.ShowPrequerySuggestion);
		}
		if (((CheckBox)(object)CheckBoxPersonalSuggest).Checked)
		{
			Preference.EnableSetting(UserPreference.Settings.ShowPersonalSuggestions);
		}
		else
		{
			Preference.DisableSetting(UserPreference.Settings.ShowPersonalSuggestions);
		}
		if (((CheckBox)(object)RadioButtonOpenInBrowser).Checked)
		{
			Preference.DisableSetting(UserPreference.Settings.OpenDocumentsInClient);
		}
		else
		{
			Preference.EnableSetting(UserPreference.Settings.OpenDocumentsInClient);
		}
		UserPreference.SetUserPreference(Preference);
	}
}
