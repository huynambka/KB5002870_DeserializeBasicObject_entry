using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationPages;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LanguagePickerControl : UserControl
{
	private const string _langFollowDisplayLanguages = "ui-ui";

	protected HiddenField HfMultipleDisplayLanguages;

	protected HiddenField HfMultipleContentLanguages;

	protected DropDownList DdlAnotherDisplayLanguage;

	protected DropDownList DdlAnotherContentLanguage;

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

	private void PopulateLanguageDropDown(DropDownList ddList, string emptyValue, string selectedValue)
	{
		ddList.Items.Clear();
		ddList.Items.Add(new ListItem((string)HttpContext.GetGlobalResourceObject("wss", "languagepickercontrol_addnewlanguagelabel", CultureInfo.CurrentUICulture), emptyValue));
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
		PopulateLanguageDropDown(DdlAnotherDisplayLanguage, "", null);
		string text = "ui-ui," + (string)HttpContext.GetGlobalResourceObject("wss", "languagepickercontrol_followdisplaylanguages", CultureInfo.CurrentUICulture);
		PopulateLanguageDropDown(DdlAnotherContentLanguage, text, text);
		if (!base.IsPostBack)
		{
			HfMultipleDisplayLanguages.Value = m_uiLangsInitialValue;
			HfMultipleContentLanguages.Value = m_contentLangsInitialValue;
		}
	}

	public void SetInitialValues(string uiLangsInitialValue, string contentLangsInitialValue)
	{
		m_uiLangsInitialValue = uiLangsInitialValue;
		m_contentLangsInitialValue = contentLangsInitialValue;
	}
}
