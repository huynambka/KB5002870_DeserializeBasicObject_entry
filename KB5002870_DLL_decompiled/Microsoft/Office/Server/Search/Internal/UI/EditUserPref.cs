using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditUserPref : LayoutsPageBase
{
	protected InputFormCheckBox CheckBoxQuerySuggest;

	protected InputFormRadioButton RadioButtonBrowserLang;

	protected InputFormRadioButton RadioButtonPick;

	protected InputFormCheckBoxList CheckBoxListPick;

	protected DropDownList DropDownListDefaultLang;

	protected InputFormCheckBoxListValidator ValidatorCheckBoxListPick;

	protected InputFormCompareValidator ValidatorDropDownListDefaultLang;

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
		DataVerification.ThrowIfNull(RadioButtonBrowserLang, "RadioButtonBrowserLang");
		DataVerification.ThrowIfNull(RadioButtonPick, "RadioButtonPick");
		DataVerification.ThrowIfNull(CheckBoxListPick, "CheckBoxListPick");
		DataVerification.ThrowIfNull(DropDownListDefaultLang, "DropDownListDefaultLang");
		DataVerification.ThrowIfNull(ValidatorCheckBoxListPick, "ValidatorCheckBoxListPick");
		DataVerification.ThrowIfNull(ValidatorDropDownListDefaultLang, "ValidatorDropDownListDefaultLang");
		if (!((Page)this).IsPostBack)
		{
			PopulateCheckBoxListPick(Preference);
			PopulateDropDownListDefaultLang(Preference);
			if (Preference != null)
			{
				((CheckBox)(object)CheckBoxQuerySuggest).Checked = Preference.IsSettingEnabled(UserPreference.Settings.ShowPrequerySuggestion);
				if (Preference.QueryLanguages == null || Preference.QueryLanguages.Length < 1)
				{
					((CheckBox)(object)RadioButtonBrowserLang).Checked = true;
					SelectUseBrowserLang(selected: true);
				}
				else
				{
					((CheckBox)(object)RadioButtonPick).Checked = true;
					SelectUseBrowserLang(selected: false);
				}
			}
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected void CheckBoxListPick_SelectedIndexChanged(object sender, EventArgs e)
	{
		PopulateDropDownListDefaultLang(null);
	}

	protected void RadioButtonBrowserLang_CheckedChanged(object sender, EventArgs e)
	{
		SelectUseBrowserLang(selected: true);
	}

	protected void RadioButtonPick_CheckedChanged(object sender, EventArgs e)
	{
		SelectUseBrowserLang(selected: false);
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
		if (((CheckBox)(object)RadioButtonBrowserLang).Checked)
		{
			Preference.QueryLanguages = null;
		}
		else
		{
			List<int> list = new List<int>(DropDownListDefaultLang.Items.Count);
			int result = -1;
			if (int.TryParse(DropDownListDefaultLang.SelectedValue, out result))
			{
				list.Add(result);
			}
			else
			{
				ULS.SendTraceTag(1701590883u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Parsing selected int value from '{0}' failed", DropDownListDefaultLang.SelectedValue);
			}
			foreach (ListItem item in DropDownListDefaultLang.Items)
			{
				if (item != null && !item.Selected)
				{
					if (int.TryParse(item.Value, out result))
					{
						list.Add(result);
						continue;
					}
					ULS.SendTraceTag(1701590884u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Parsing int value from '{0}' failed", item.Value);
				}
			}
			Preference.QueryLanguages = list.ToArray();
		}
		UserPreference.SetUserPreference(Preference);
	}

	private void SelectUseBrowserLang(bool selected)
	{
		if (selected)
		{
			((WebControl)(object)CheckBoxListPick).Enabled = false;
			DropDownListDefaultLang.Enabled = false;
			((WebControl)(object)ValidatorCheckBoxListPick).Enabled = false;
			((WebControl)(object)ValidatorDropDownListDefaultLang).Enabled = false;
		}
		else
		{
			((WebControl)(object)CheckBoxListPick).Enabled = true;
			DropDownListDefaultLang.Enabled = true;
			((WebControl)(object)ValidatorCheckBoxListPick).Enabled = true;
			((WebControl)(object)ValidatorDropDownListDefaultLang).Enabled = true;
		}
	}

	private void PopulateCheckBoxListPick(UserPreference up)
	{
		int[] queryLanguages = SearchAdminUtils.QueryLanguages;
		for (int i = 0; i < queryLanguages.Length; i++)
		{
			int num = queryLanguages[i];
			string queryLanguageDisplayName = SearchAdminUtils.GetQueryLanguageDisplayName(num);
			if (!string.IsNullOrEmpty(queryLanguageDisplayName))
			{
				ListItem listItem = new ListItem();
				listItem.Text = queryLanguageDisplayName;
				listItem.Value = num.ToString(CultureInfo.InvariantCulture);
				if (up != null && up.QueryLanguages != null)
				{
					listItem.Selected = Array.IndexOf(up.QueryLanguages, num) != -1;
				}
				((ListControl)(object)CheckBoxListPick).Items.Add(listItem);
			}
		}
	}

	private void PopulateDropDownListDefaultLang(UserPreference up)
	{
		ListItem selectedItem = DropDownListDefaultLang.SelectedItem;
		DropDownListDefaultLang.Items.Clear();
		int num = 0;
		foreach (ListItem item in ((ListControl)(object)CheckBoxListPick).Items)
		{
			if (item == null || !item.Selected)
			{
				continue;
			}
			num++;
			ListItem listItem2 = new ListItem();
			listItem2.Text = SPHttpUtility.HtmlDecode(item.Text);
			listItem2.Value = item.Value;
			if (up != null)
			{
				if (up.QueryLanguages != null && up.QueryLanguages.Length > 0 && string.CompareOrdinal(listItem2.Value, up.QueryLanguages[0].ToString(CultureInfo.InvariantCulture)) == 0)
				{
					listItem2.Selected = true;
				}
			}
			else if (selectedItem != null && string.CompareOrdinal(listItem2.Value, selectedItem.Value) == 0)
			{
				listItem2.Selected = true;
			}
			DropDownListDefaultLang.Items.Add(listItem2);
		}
		switch (num)
		{
		case 5:
			SetUnselectedEnabled(enabled: false);
			break;
		case 4:
			SetUnselectedEnabled(enabled: true);
			break;
		}
		if (DropDownListDefaultLang.Items.Count < 1)
		{
			DropDownListDefaultLang.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.EditUserPref_SearchLanguagePickDefaultFiller_Text), "-1"));
		}
	}

	private void SetUnselectedEnabled(bool enabled)
	{
		foreach (ListItem item in ((ListControl)(object)CheckBoxListPick).Items)
		{
			if (item != null && !item.Selected)
			{
				item.Enabled = enabled;
			}
		}
	}
}
