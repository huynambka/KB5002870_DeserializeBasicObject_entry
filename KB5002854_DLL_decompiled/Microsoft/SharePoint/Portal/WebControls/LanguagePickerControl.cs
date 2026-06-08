using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LanguagePickerControl : UserControl
{
	protected HiddenField HfMultipleDisplayLanguages;

	protected HiddenField HfMultipleContentLanguages;

	protected HiddenField HfUILanguagesReadOnlyMode;

	protected HiddenField HfContentLanguagesReadOnlyMode;

	protected DropDownList DdlAnotherDisplayLanguage;

	protected DropDownList DdlAnotherContentLanguage;

	protected Button BtnAddDisplayLanguage;

	protected Button BtnAddContentLanguage;

	protected Panel DisplayProviderLink;

	protected Panel ContentProviderLink;

	private string m_uiLangsInitialValue;

	private string m_contentLangsInitialValue;

	private Dictionary<int, string> _languages;

	private Dictionary<int, string> SupportedLanguages
	{
		get
		{
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected O, but got Unknown
			if (_languages == null)
			{
				_languages = new Dictionary<int, string>();
				SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
				if (web != null)
				{
					SPLocaleCollection locales = web.RegionalSettings.Locales;
					foreach (SPLocale item in (SPBaseCollection)locales)
					{
						SPLocale val = item;
						_languages.Add(val.LCID, val.DisplayName);
					}
				}
			}
			return _languages;
		}
	}

	public string UILanguages => HfMultipleDisplayLanguages.Value;

	public string ContentLanguages => HfMultipleContentLanguages.Value;

	public SPUserSettingsProvider Provider { get; set; }

	public SPUser User { get; set; }

	private void PopulateLanguageDropDown(DropDownList ddList, string emptyValue, string selectedValue)
	{
		ddList.Items.Clear();
		ddList.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)2097), emptyValue));
		foreach (int key in SupportedLanguages.Keys)
		{
			CultureInfo cultureInfo = new CultureInfo(key);
			ddList.Items.Add(new ListItem(SupportedLanguages[key], cultureInfo.IetfLanguageTag));
		}
		if (string.IsNullOrEmpty(selectedValue))
		{
			ddList.SelectedValue = "";
		}
		else
		{
			ddList.SelectedValue = selectedValue;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		BtnAddDisplayLanguage.Attributes.Add("onclick", "return OnAddNewLanguage(LanguageType.Display);");
		BtnAddContentLanguage.Attributes.Add("onclick", "return OnAddNewLanguage(LanguageType.Content);");
		PopulateLanguageDropDown(DdlAnotherDisplayLanguage, "", null);
		string text = "ui-ui," + StringResourceManager.GetString((LocStringId)2096);
		PopulateLanguageDropDown(DdlAnotherContentLanguage, text, text);
		HfMultipleDisplayLanguages.Value = m_uiLangsInitialValue;
		HfMultipleContentLanguages.Value = m_contentLangsInitialValue;
		SPUser val = ((User != null) ? User : SPContext.GetContext(HttpContext.Current).Web.CurrentUser);
		object obj = null;
		if (Provider != null)
		{
			obj = Provider.GetProviderContext(val);
		}
		if (obj != null)
		{
			string text2 = "<a href=" + Provider.GetUserSettingsEditorUri(obj, val, SPAlternateUrl.ContextUri) + ">" + StringResourceManager.GetString((LocStringId)2102) + "</a>";
			if (!Provider.IsUserEditable(obj, val, (SPUserSettingsProperty)200))
			{
				HfUILanguagesReadOnlyMode.Value = "1";
				DdlAnotherDisplayLanguage.Style["display"] = "none";
				BtnAddDisplayLanguage.Style["display"] = "none";
				DisplayProviderLink.Controls.Add(new LiteralControl(text2));
			}
			else
			{
				HfUILanguagesReadOnlyMode.Value = "0";
				DdlAnotherDisplayLanguage.Style["display"] = "";
				BtnAddDisplayLanguage.Style["display"] = "";
			}
			if (!Provider.IsUserEditable(obj, val, (SPUserSettingsProperty)201))
			{
				HfContentLanguagesReadOnlyMode.Value = "1";
				DdlAnotherContentLanguage.Style["display"] = "none";
				BtnAddContentLanguage.Style["display"] = "none";
				ContentProviderLink.Controls.Add(new LiteralControl(text2));
			}
			else
			{
				HfContentLanguagesReadOnlyMode.Value = "0";
				DdlAnotherContentLanguage.Style["display"] = "";
				BtnAddContentLanguage.Style["display"] = "";
			}
		}
		else
		{
			HfUILanguagesReadOnlyMode.Value = "0";
			DdlAnotherDisplayLanguage.Style["display"] = "";
			BtnAddDisplayLanguage.Style["display"] = "";
			HfContentLanguagesReadOnlyMode.Value = "0";
			DdlAnotherContentLanguage.Style["display"] = "";
			BtnAddContentLanguage.Style["display"] = "";
		}
	}

	public void SetInitialValues(string uiLangsInitialValue, string contentLangsInitialValue)
	{
		m_uiLangsInitialValue = uiLangsInitialValue;
		m_contentLangsInitialValue = contentLangsInitialValue;
	}
}
