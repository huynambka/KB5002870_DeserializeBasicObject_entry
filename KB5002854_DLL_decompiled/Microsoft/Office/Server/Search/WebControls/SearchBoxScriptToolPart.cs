using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

public class SearchBoxScriptToolPart : ScriptToolPart
{
	private DisplayTemplateDropDown _ControlTemplateDropDown;

	private SearchBoxScriptWebPart _SearchBoxScriptWebPart;

	private Dictionary<string, CheckBox> _QueryGroupCheckBoxes;

	private TextBox _ResultsPageURLTextBox;

	private TextBox _MinimumCharactersTextBox;

	private TextBox _SuggestionsDelayTextBox;

	private TextBox _NumberOfSuggestionsTextBox;

	private TextBox _NumberOfPersonalFavoritesTextBox;

	private TextBox _AdvancedURLTextBox;

	private CheckBox _SiteSettingsCheckBox = new CheckBox();

	private CheckBox _SuggestionsCheckBox = new CheckBox();

	private CheckBox _PersonalFavoritesCheckBox = new CheckBox();

	private CheckBox _PeopleSuggestionsCheckBox = new CheckBox();

	private CheckBox _PreferencesLinkCheckBox = new CheckBox();

	private CheckBox _AdvancedLinkCheckBox = new CheckBox();

	private CheckBox _FocusCheckBox = new CheckBox();

	private RadioButton _CurrentPageRadioButton = new RadioButton();

	private RadioButton _CustomResultsPageRadioButton = new RadioButton();

	private RadioButton _ShowNavRadioButton = new RadioButton();

	private string radioButtonGroupName = "QueryRadioButtonGroup";

	private HtmlGenericControl querySection;

	private HtmlGenericControl suggestionsSection;

	private HtmlGenericControl settingsSection;

	private Panel queryGroupCheckBoxesContainer;

	public override string ToolPartQualifier => "SearchBoxScriptToolPart";

	public SearchBoxScriptToolPart()
	{
		((Part)(object)this).Title = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Heading);
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		PopulateData();
		FixQueryGroupCheckBoxTitles();
		SetEnabledForAllFields();
		((ToolPart)this).RenderToolPart(output);
	}

	public override void ApplyChanges()
	{
		((Control)(object)this).EnsureChildControls();
		base.ApplyChanges();
		if (_SiteSettingsCheckBox.Checked)
		{
			_SearchBoxScriptWebPart.UseSharedSettings = true;
		}
		else
		{
			_SearchBoxScriptWebPart.UseSharedSettings = false;
			if (_CustomResultsPageRadioButton.Checked)
			{
				if (!string.IsNullOrEmpty(_ResultsPageURLTextBox.Text))
				{
					_SearchBoxScriptWebPart.ResultsPageAddress = _ResultsPageURLTextBox.Text;
				}
				else
				{
					ShowError(_ResultsPageURLTextBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ToolPart_Error_StringValueEmpty));
				}
				_SearchBoxScriptWebPart.TryInplaceQuery = false;
				_SearchBoxScriptWebPart.ShowNavigation = false;
			}
			else if (_CurrentPageRadioButton.Checked)
			{
				_SearchBoxScriptWebPart.TryInplaceQuery = true;
				_SearchBoxScriptWebPart.ShowNavigation = false;
				List<string> list = new List<string>();
				foreach (string key in _QueryGroupCheckBoxes.Keys)
				{
					if (_QueryGroupCheckBoxes[key].Checked)
					{
						list.Add(key);
					}
				}
				if (list != null && list.Count > 0)
				{
					_SearchBoxScriptWebPart.QueryGroupNames = list.ToArray();
				}
				else
				{
					ShowError(_CurrentPageRadioButton, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Error_NoWebPartSelected));
				}
			}
			else if (_ShowNavRadioButton.Checked)
			{
				_SearchBoxScriptWebPart.TryInplaceQuery = false;
				_SearchBoxScriptWebPart.ShowNavigation = true;
			}
		}
		_SearchBoxScriptWebPart.ShowQuerySuggestions = _SuggestionsCheckBox.Checked;
		_SearchBoxScriptWebPart.ShowPeopleNameSuggestions = _PeopleSuggestionsCheckBox.Checked;
		if (int.TryParse(_NumberOfSuggestionsTextBox.Text, out var result))
		{
			_SearchBoxScriptWebPart.QuerySuggestionCount = result;
		}
		else
		{
			ShowError(_NumberOfSuggestionsTextBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ToolPart_Error_ValueNotInteger));
		}
		if (_PersonalFavoritesCheckBox.Checked)
		{
			if (int.TryParse(_NumberOfPersonalFavoritesTextBox.Text, out var result2))
			{
				_SearchBoxScriptWebPart.PersonalResultCount = result2;
			}
			else
			{
				ShowError(_NumberOfPersonalFavoritesTextBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ToolPart_Error_ValueNotInteger));
			}
		}
		else
		{
			_SearchBoxScriptWebPart.PersonalResultCount = 0;
		}
		if (int.TryParse(_SuggestionsDelayTextBox.Text, out var result3))
		{
			_SearchBoxScriptWebPart.QuerySuggestionCompletionInterval = result3;
		}
		else
		{
			ShowError(_SuggestionsDelayTextBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ToolPart_Error_ValueNotInteger));
		}
		if (int.TryParse(_MinimumCharactersTextBox.Text, out var result4))
		{
			_SearchBoxScriptWebPart.QuerySuggestionMinimumPrefixLength = result4;
		}
		else
		{
			ShowError(_MinimumCharactersTextBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ToolPart_Error_ValueNotInteger));
		}
		_SearchBoxScriptWebPart.ShowAdvancedLink = _AdvancedLinkCheckBox.Checked;
		if (_AdvancedLinkCheckBox.Checked)
		{
			_SearchBoxScriptWebPart.AdvancedSearchPageAddress = _AdvancedURLTextBox.Text;
		}
		_SearchBoxScriptWebPart.ShowPreferencesLink = _PreferencesLinkCheckBox.Checked;
		_SearchBoxScriptWebPart.RenderTemplateId = _ControlTemplateDropDown.SelectedValue;
		_SearchBoxScriptWebPart.SetFocusOnPageLoad = _FocusCheckBox.Checked;
	}

	protected override void CreateChildControls()
	{
		_SearchBoxScriptWebPart = (SearchBoxScriptWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
		CreateSections();
		base.CreateChildControls();
		PopulateData();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		CreateClientScripts();
		((EditorPart)(object)this).OnPreRender(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Control)(object)this).EnsureChildControls();
	}

	private void CreateClientScripts()
	{
		AddSetDisabledPropertyClientScript();
	}

	private void AddSetDisabledPropertyClientScript()
	{
		string setDisabledPropertyScript = ScriptToolPart.GetSetDisabledPropertyScript();
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ResultScriptToolPart), "setDisabledProperty", setDisabledPropertyScript);
	}

	protected void CreateSections()
	{
		CreateQuerySectionControls();
		CreateSuggestionsSectionControls();
		CreateSettingsSectionControls();
	}

	protected void CreateSettingsSectionControls()
	{
		if (settingsSection == null)
		{
			settingsSection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_ExpandCategory_Settings), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_CollapseCategory_Settings), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Category_Settings), "searchBoxSettings", "WSSEndUser_ConfigureSearchBoxWP", true);
			Panel subSectionPanel = ScriptToolPart.GetSubSectionPanel();
			_PreferencesLinkCheckBox = new CheckBox();
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_PreferencesLinkCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Preferences), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_Preferences)));
			_AdvancedLinkCheckBox = new CheckBox();
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_AdvancedLinkCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Advanced), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_Advanced)));
			_AdvancedURLTextBox = new TextBox();
			_AdvancedURLTextBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_AdvancedURL);
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_AdvancedURL), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_AdvancedURL), _AdvancedURLTextBox));
			_ControlTemplateDropDown = new DisplayTemplateDropDown("SearchBox", "Control");
			_ControlTemplateDropDown.ID = ToolPartQualifier + "ControlTemplateDropDown";
			_ControlTemplateDropDown.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_DisplayTemplate);
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_DisplayTemplate), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_DisplayTemplate), _ControlTemplateDropDown));
			string text = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Hyperlink_ControlTemplates));
			if (SPContext.Current != null)
			{
				string defaultViewUrl = DisplayTemplateDropDown.GetCurrentMasterpageGallery().DefaultViewUrl;
				string text2 = "<a href='" + HttpEncodingUtility.UrlPathEncode(defaultViewUrl) + "' target='_blank'>" + text + "</a>";
				text = text2;
			}
			string format = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_ControlTemplates));
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneLabel(string.Format(format, text), textAlreadyEncoded: true, appendLineBreak: true));
			_FocusCheckBox = new CheckBox();
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_FocusCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Focus), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_Focus)));
			settingsSection.Controls.Add(subSectionPanel);
		}
	}

	protected void CreateSuggestionsSectionControls()
	{
		if (suggestionsSection == null)
		{
			suggestionsSection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_ExpandCategory_QuerySuggestions), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_CollapseCategory_QuerySuggestions), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Category_QuerySuggestions), "searchBoxQuerySuggestions", "WSSEndUser_ConfigureSearchBoxWP", true);
			Panel subSectionPanel = ScriptToolPart.GetSubSectionPanel();
			_SuggestionsCheckBox = new CheckBox();
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_SuggestionsCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Suggestions), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_Suggestions)));
			_PeopleSuggestionsCheckBox = new CheckBox();
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_PeopleSuggestionsCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_PeopleSuggestions), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_PeopleSuggestions)));
			subSectionPanel.Controls.Add(new LiteralControl("<br />"));
			_NumberOfSuggestionsTextBox = new TextBox();
			_NumberOfSuggestionsTextBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_NumberOfSuggestions);
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_NumberOfSuggestions), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_NumberOfSuggestions), _NumberOfSuggestionsTextBox));
			_MinimumCharactersTextBox = new TextBox();
			_MinimumCharactersTextBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_MinimumCharacters);
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_MinimumCharacters), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_MinimumCharacters), _MinimumCharactersTextBox));
			_SuggestionsDelayTextBox = new TextBox();
			_SuggestionsDelayTextBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_SuggestionsDelay);
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_SuggestionsDelay), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_SuggestionsDelay), _SuggestionsDelayTextBox));
			_PersonalFavoritesCheckBox = new CheckBox();
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_PersonalFavoritesCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_PersonalFavorites), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_PersonalFavorites)));
			_NumberOfPersonalFavoritesTextBox = new TextBox();
			_NumberOfPersonalFavoritesTextBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_NumberOfPersonalFavorites);
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_NumberOfPersonalFavorites), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_NumberOfPersonalFavorites), _NumberOfPersonalFavoritesTextBox));
			suggestionsSection.Controls.Add(subSectionPanel);
		}
	}

	protected void CreateQuerySectionControls()
	{
		if (querySection == null)
		{
			querySection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_ExpandCategory_Query), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_CollapseCategory_Query), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Category_Query), "searchBoxQuery", "WSSEndUser_ConfigureSearchBoxWP", true);
			CmsDataFormWebPart.ApplyToolPartToggleSwitchStateField((Control)querySection, "searchBoxQuery", true);
			Panel subSectionPanel = ScriptToolPart.GetSubSectionPanel();
			string searchSettingsLinkHtml = ScriptToolPart.GetSearchSettingsLinkHtml(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Hyperlink_SearchSettings), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_Hyperlink_SearchSettings));
			_SiteSettingsCheckBox = new CheckBox();
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_SiteSettingsCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_UseSearchSettings), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_SiteCollectionSettings)));
			if (!string.IsNullOrEmpty(searchSettingsLinkHtml))
			{
				_SiteSettingsCheckBox.Text = string.Format(_SiteSettingsCheckBox.Text, searchSettingsLinkHtml);
			}
			Panel subSectionPanel2 = ScriptToolPart.GetSubSectionPanel();
			_CurrentPageRadioButton = new RadioButton();
			_CurrentPageRadioButton.GroupName = radioButtonGroupName;
			subSectionPanel2.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_CurrentPageRadioButton, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_IssueQueryToCurrentPage), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_IssueQueryToCurrentPage)));
			Panel subSectionPanel3 = ScriptToolPart.GetSubSectionPanel();
			queryGroupCheckBoxesContainer = new Panel();
			subSectionPanel3.Controls.Add(queryGroupCheckBoxesContainer);
			subSectionPanel2.Controls.Add(subSectionPanel3);
			_CustomResultsPageRadioButton = new RadioButton();
			_CustomResultsPageRadioButton.GroupName = radioButtonGroupName;
			subSectionPanel2.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_CustomResultsPageRadioButton, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_IssueQueryToCustomResultsPage), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_IssueQueryToCustomResultsPage)));
			Panel subSectionPanel4 = ScriptToolPart.GetSubSectionPanel();
			_ResultsPageURLTextBox = new TextBox();
			_ResultsPageURLTextBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_ResultsPageURL);
			subSectionPanel4.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_ResultsPageURL), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_ResultsPageURL), _ResultsPageURLTextBox));
			subSectionPanel2.Controls.Add(subSectionPanel4);
			_ShowNavRadioButton = new RadioButton();
			_ShowNavRadioButton.GroupName = radioButtonGroupName;
			subSectionPanel2.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_ShowNavRadioButton, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_ShowNavigation), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBoxScriptToolPart_Tooltip_ShowNavigation)));
			subSectionPanel.Controls.Add(subSectionPanel2);
			querySection.Controls.Add(subSectionPanel);
		}
	}

	private void PopulateQueryGroupCheckBoxes()
	{
		if (queryGroupCheckBoxesContainer == null)
		{
			return;
		}
		if (_QueryGroupCheckBoxes == null)
		{
			_QueryGroupCheckBoxes = new Dictionary<string, CheckBox>();
		}
		List<string> list = new List<string>();
		if (_SearchBoxScriptWebPart.QueryGroupNames != null)
		{
			for (int i = 0; i < _SearchBoxScriptWebPart.QueryGroupNames.Length; i++)
			{
				list.Add(_SearchBoxScriptWebPart.QueryGroupNames[i]);
			}
		}
		if (base.AppManager == null)
		{
			return;
		}
		foreach (QueryGroup value in base.AppManager.QueryGroups.Values)
		{
			DataProviderScriptWebPart dataProvider = value.DataProvider;
			ULS.SendTraceTag(1415175u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "SearchBoxScriptToolPart: loop appManager.QueryGroups.Values: Adding missing provider   [{0}] HasProvider={1}", value.Name, dataProvider == null);
			if (dataProvider != null)
			{
				string text = ((Part)(object)dataProvider).Title ?? string.Empty;
				if (!_QueryGroupCheckBoxes.ContainsKey(value.Name))
				{
					CheckBox checkBox = new CheckBox();
					_QueryGroupCheckBoxes.Add(value.Name, checkBox);
					queryGroupCheckBoxesContainer.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(checkBox, text, text));
					checkBox.Checked = list.Contains(value.Name);
				}
			}
		}
	}

	private void FixQueryGroupCheckBoxTitles()
	{
		Dictionary<string, QueryGroup> queryGroups = base.AppManager.QueryGroups;
		foreach (string item in _QueryGroupCheckBoxes.Keys.Intersect(queryGroups.Keys))
		{
			CheckBox checkBox = _QueryGroupCheckBoxes[item];
			string text = checkBox.Text;
			if (string.IsNullOrEmpty(text))
			{
				foreach (ResultScriptWebPart item2 in queryGroups[item].Displays.OfType<ResultScriptWebPart>())
				{
					if (!item2.UseSharedDataProvider)
					{
						text = ((WebPart)item2).EffectiveTitle;
						break;
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = (checkBox.Text = QueryGroupDropDown.GetDisplayName(text, item));
				checkBox.ToolTip = text;
			}
		}
	}

	private void SetEnabledForAllFields()
	{
		_NumberOfPersonalFavoritesTextBox.Enabled = _PersonalFavoritesCheckBox.Checked;
		bool flag = _SiteSettingsCheckBox.Checked;
		_ResultsPageURLTextBox.Enabled = !flag && _CustomResultsPageRadioButton.Checked;
		_CurrentPageRadioButton.Enabled = !flag;
		_CustomResultsPageRadioButton.Enabled = !flag;
		_ShowNavRadioButton.Enabled = !flag;
		bool enabled = !flag && _CurrentPageRadioButton.Checked;
		if (_QueryGroupCheckBoxes != null)
		{
			foreach (CheckBox value in _QueryGroupCheckBoxes.Values)
			{
				value.Enabled = enabled;
			}
		}
		_AdvancedLinkCheckBox.Attributes["onClick"] = "SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_AdvancedURLTextBox.ClientID) + "', !this.checked);";
		_PersonalFavoritesCheckBox.Attributes["onClick"] = "SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_NumberOfPersonalFavoritesTextBox.ClientID) + "', !this.checked);";
		string text = string.Empty;
		if (_QueryGroupCheckBoxes != null)
		{
			foreach (string key in _QueryGroupCheckBoxes.Keys)
			{
				text = text + SPHttpUtility.EcmaScriptStringLiteralEncode(_QueryGroupCheckBoxes[key].ClientID) + ";";
			}
		}
		int num = text.LastIndexOf(';');
		if (num > 0)
		{
			text = text.Remove(num);
		}
		_SiteSettingsCheckBox.Attributes["onClick"] = string.Format("\r\n                SetDisabledProperty(\"{0};{1};{2}\", this.checked);\r\n                SetDisabledProperty(\"{3}\", this.checked || !document.getElementById(\"{0}\").checked);\r\n                SetDisabledProperty(\"{4}\", this.checked || !document.getElementById(\"{1}\").checked);", SPHttpUtility.EcmaScriptStringLiteralEncode(_CurrentPageRadioButton.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(_CustomResultsPageRadioButton.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(_ShowNavRadioButton.ClientID), text, SPHttpUtility.EcmaScriptStringLiteralEncode(_ResultsPageURLTextBox.ClientID));
		_CurrentPageRadioButton.Attributes["onClick"] = $"\r\n                SetDisabledProperty(\"{text}\", !this.checked);\r\n                SetDisabledProperty(\"{SPHttpUtility.EcmaScriptStringLiteralEncode(_ResultsPageURLTextBox.ClientID)}\", this.checked);";
		_CustomResultsPageRadioButton.Attributes["onClick"] = $"\r\n                SetDisabledProperty(\"{text}\", this.checked);\r\n                SetDisabledProperty(\"{SPHttpUtility.EcmaScriptStringLiteralEncode(_ResultsPageURLTextBox.ClientID)}\", !this.checked);";
		_ShowNavRadioButton.Attributes["onClick"] = $"\r\n                SetDisabledProperty(\"{text};{SPHttpUtility.EcmaScriptStringLiteralEncode(_ResultsPageURLTextBox.ClientID)}\", this.checked);";
	}

	private void PopulateData()
	{
		_SuggestionsCheckBox.Checked = _SearchBoxScriptWebPart.ShowQuerySuggestions;
		_PersonalFavoritesCheckBox.Checked = _SearchBoxScriptWebPart.PersonalResultCount > 0;
		_PeopleSuggestionsCheckBox.Checked = _SearchBoxScriptWebPart.ShowPeopleNameSuggestions;
		_MinimumCharactersTextBox.Text = _SearchBoxScriptWebPart.QuerySuggestionMinimumPrefixLength.ToString();
		_SuggestionsDelayTextBox.Text = _SearchBoxScriptWebPart.QuerySuggestionCompletionInterval.ToString();
		_NumberOfSuggestionsTextBox.Text = _SearchBoxScriptWebPart.QuerySuggestionCount.ToString();
		_NumberOfPersonalFavoritesTextBox.Text = _SearchBoxScriptWebPart.PersonalResultCount.ToString();
		_NumberOfPersonalFavoritesTextBox.Enabled = _PersonalFavoritesCheckBox.Checked;
		_PreferencesLinkCheckBox.Checked = _SearchBoxScriptWebPart.ShowPreferencesLink;
		_AdvancedLinkCheckBox.Checked = _SearchBoxScriptWebPart.ShowAdvancedLink;
		_SiteSettingsCheckBox.Checked = _SearchBoxScriptWebPart.UseSharedSettings;
		if (!string.IsNullOrEmpty(_SearchBoxScriptWebPart.AdvancedSearchPageAddress))
		{
			_AdvancedURLTextBox.Text = _SearchBoxScriptWebPart.AdvancedSearchPageAddress;
		}
		_FocusCheckBox.Checked = _SearchBoxScriptWebPart.SetFocusOnPageLoad;
		if (!string.IsNullOrEmpty(_SearchBoxScriptWebPart.ResultsPageAddress))
		{
			_ResultsPageURLTextBox.Text = _SearchBoxScriptWebPart.ResultsPageAddress;
		}
		_ControlTemplateDropDown.FillTemplateDropDown(_SearchBoxScriptWebPart.RenderTemplateId);
		_SiteSettingsCheckBox.Checked = _SearchBoxScriptWebPart.UseSharedSettings;
		if (_SearchBoxScriptWebPart.TryInplaceQuery)
		{
			_CurrentPageRadioButton.Checked = true;
		}
		else if (_SearchBoxScriptWebPart.ShowNavigation)
		{
			_ShowNavRadioButton.Checked = true;
		}
		else
		{
			_CustomResultsPageRadioButton.Checked = true;
		}
		if (!string.IsNullOrEmpty(_SearchBoxScriptWebPart.ResultsPageAddress))
		{
			_ResultsPageURLTextBox.Text = _SearchBoxScriptWebPart.ResultsPageAddress;
		}
		PopulateQueryGroupCheckBoxes();
	}
}
