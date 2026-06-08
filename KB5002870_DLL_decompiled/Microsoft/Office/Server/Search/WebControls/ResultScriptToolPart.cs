using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

public class ResultScriptToolPart : ResultsToolPart
{
	private const int _RowsToDisplayInTextArea = 5;

	private DisplayTemplateDropDown _ControlTemplateDropDown;

	private DisplayTemplateDropDown _ItemTemplateDropDown;

	private TextBox _SortOrdersTextBox;

	private TextBox _HitHighlightedPropertiesTextBox;

	private TextBox _SearchCenterXGeoTextBox;

	private TextBox _AdvancedURLTextBox;

	private CheckBox _RankedResultsCheckBox = new CheckBox();

	private CheckBox _PromotedResultsCheckBox = new CheckBox();

	private CheckBox _DidYouMeanCheckBox = new CheckBox();

	private CheckBox _PersonalFavoritesCheckBox = new CheckBox();

	private CheckBox _SearchCenterLinkCheckBox = new CheckBox();

	private CheckBox _AdvancedLinkCheckBox = new CheckBox();

	private CheckBox _ResultCountCheckBox = new CheckBox();

	private CheckBox _LanguageDropdownCheckBox = new CheckBox();

	private CheckBox _SortDropdownCheckBox = new CheckBox();

	private CheckBox _PagingCheckBox = new CheckBox();

	private CheckBox _PreferencesLinkCheckBox = new CheckBox();

	private CheckBox _AlertMeLinkCheckBox = new CheckBox();

	private CheckBox _ShowViewDuplicatesCheckBox = new CheckBox();

	private CheckBox _CrossGeoCheckBox = new CheckBox();

	private CheckBox _CrossGeo3SForwardingCheckBox = new CheckBox();

	private RadioButton _ResultTypesRadioButton = new RadioButton();

	private RadioButton _ItemTemplateRadioButton = new RadioButton();

	private string radioButtonGroupName = "ResultTypesRadioButtonGroup";

	private DropDownList _ResultTypesDropDown = new DropDownList();

	private string defaultResultTypeValue = "UseAllResultTypes";

	private ResultItemTypeManager _ResultItemTypeManager;

	private HtmlGenericControl templateSection;

	private string _xGeoTenantInstanceInfos = "";

	private bool TenantIsXGeo => false;

	private bool IsXGeoInUse
	{
		get
		{
			bool flag = SearchAdminUtils.IsSpo();
			if (resultScriptWebPart.IsXGeoFlighted && flag && TenantIsXGeo)
			{
				return !IsXGeo3SForwardingInUse;
			}
			return false;
		}
	}

	private bool IsXGeo3SForwardingInUse
	{
		get
		{
			bool flag = SearchAdminUtils.IsSpo();
			if (resultScriptWebPart.IsXGeo3SForwardingFlighted && flag)
			{
				return TenantIsXGeo;
			}
			return false;
		}
	}

	public override string ToolPartQualifier => "ResultScriptToolPart";

	public ResultScriptToolPart()
	{
		((Part)(object)this).Title = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Heading);
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		((Control)(object)this).RenderControl(writer);
	}

	public override void ApplyChanges()
	{
		((Control)(object)this).EnsureChildControls();
		base.ApplyChanges();
		if (_ResultTypesRadioButton.Checked)
		{
			if (!_ResultTypesDropDown.SelectedValue.Equals(defaultResultTypeValue))
			{
				resultScriptWebPart.ResultTypeId = _ResultTypesDropDown.SelectedValue;
			}
			else
			{
				resultScriptWebPart.ResultTypeId = null;
			}
			resultScriptWebPart.SelectedProperties = ResultScriptWebPart.DefaultSelectedProperties;
			resultScriptWebPart.ItemTemplateId = null;
		}
		else
		{
			resultScriptWebPart.ResultTypeId = null;
			resultScriptWebPart.ItemTemplateId = _ItemTemplateDropDown.SelectedValue;
			resultScriptWebPart.HitHighlightedPropertiesJson = _HitHighlightedPropertiesTextBox.Text;
		}
		if (IsXGeo3SForwardingInUse)
		{
			resultScriptWebPart.EnableXGeo3SForwarding = _CrossGeo3SForwardingCheckBox.Checked;
		}
		if (IsXGeoInUse)
		{
			resultScriptWebPart.SearchCenterXGeoLocations = _SearchCenterXGeoTextBox.Text;
			resultScriptWebPart.ShowXGeoOptions = _CrossGeoCheckBox.Checked;
			resultScriptWebPart.XGeoTenantsInfo = _xGeoTenantInstanceInfos;
		}
		resultScriptWebPart.BypassResultTypes = !_ResultTypesRadioButton.Checked;
		resultScriptWebPart.RenderTemplateId = _ControlTemplateDropDown.SelectedValue;
		if (int.TryParse(_NumOfItemsTextBox.Text, out var result))
		{
			resultScriptWebPart.ResultsPerPage = result;
		}
		else
		{
			ShowError(_NumOfItemsTextBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ToolPart_Error_ValueNotInteger));
		}
		resultScriptWebPart.ShowResults = _RankedResultsCheckBox.Checked;
		resultScriptWebPart.ShowBestBets = _PromotedResultsCheckBox.Checked;
		resultScriptWebPart.ShowDidYouMean = _DidYouMeanCheckBox.Checked;
		resultScriptWebPart.ShowPersonalFavorites = _PersonalFavoritesCheckBox.Checked;
		resultScriptWebPart.ShowUpScopeMessage = _SearchCenterLinkCheckBox.Checked;
		resultScriptWebPart.ShowAdvancedLink = _AdvancedLinkCheckBox.Checked;
		resultScriptWebPart.ShowViewDuplicates = _ShowViewDuplicatesCheckBox.Checked;
		if (_AdvancedLinkCheckBox.Checked)
		{
			resultScriptWebPart.AdvancedSearchPageAddress = _AdvancedURLTextBox.Text;
		}
		resultScriptWebPart.ShowResultCount = _ResultCountCheckBox.Checked;
		resultScriptWebPart.ShowLanguageOptions = _LanguageDropdownCheckBox.Checked;
		resultScriptWebPart.ShowSortOptions = _SortDropdownCheckBox.Checked;
		if (resultScriptWebPart.ShowSortOptions)
		{
			resultScriptWebPart.AvailableSortsJson = _SortOrdersTextBox.Text;
		}
		resultScriptWebPart.ShowPaging = _PagingCheckBox.Checked;
		resultScriptWebPart.ShowPreferencesLink = _PreferencesLinkCheckBox.Checked;
		resultScriptWebPart.ShowAlertMe = _AlertMeLinkCheckBox.Checked;
	}

	protected override void CreateChildControls()
	{
		resultScriptWebPart = (ResultScriptWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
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

	protected override void CreateSections()
	{
		CreateQuerySectionControls();
		CreateTemplateSectionControls();
		CreateSettingsSectionControls();
	}

	protected override void CreateSettingsSectionControls()
	{
		if (settingsSection != null)
		{
			return;
		}
		settingsSection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_ExpandCategory_Settings), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_CollapseCategory_Settings), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Category_Settings), "searchResultsSettings", "WSSEndUser_ConfigureSearchResultsWP", true);
		Panel subSectionPanel = ScriptToolPart.GetSubSectionPanel();
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneSubHeading(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Heading_ResultsSettings)));
		_NumOfItemsTextBox = new TextBox();
		_NumOfItemsTextBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_NumberOfResults);
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_NumberOfResults), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_NumberOfResults), _NumOfItemsTextBox));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_RankedResultsCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_RankedResults), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_RankedResults)));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_PromotedResultsCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_PromotedResults), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_PromotedResults)));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_DidYouMeanCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_DidYouMean), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_DidYouMean)));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_PersonalFavoritesCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_PersonalFavorites), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_PersonalFavorites)));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_ShowViewDuplicatesCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_ViewDuplicates), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_ViewDuplicates)));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_SearchCenterLinkCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_SearchNavigationMenu), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_SearchNavigationMenu)));
		string format = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_SpecifySearchCenter));
		string searchSettingsLinkHtml = ScriptToolPart.GetSearchSettingsLinkHtml(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Hyperlink_SearchSettings), WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_Tooltip_Hyperlink_SearchSettings));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneLabel(string.Format(format, searchSettingsLinkHtml), textAlreadyEncoded: true, appendLineBreak: true));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneSubHeading(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Heading_ResultsControlSettings)));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_AdvancedLinkCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_AdvancedLink), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_AdvancedLink)));
		_AdvancedURLTextBox = new TextBox();
		_AdvancedURLTextBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_AdvancedURL);
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_AdvancedURL), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_AdvancedURL), _AdvancedURLTextBox));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_ResultCountCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_ResultCount), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_ResultCount)));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_LanguageDropdownCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Language), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_Language)));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_SortDropdownCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Sort), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_Sort)));
		subSectionPanel.Controls.Add(new LiteralControl("<br />"));
		_SortOrdersTextBox = new TextBox();
		_SortOrdersTextBox.TextMode = TextBoxMode.MultiLine;
		_SortOrdersTextBox.Rows = 5;
		_SortOrdersTextBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_SortOrders);
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_SortOrders), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_SortOrders), _SortOrdersTextBox));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_PagingCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Paging), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_Paging)));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_PreferencesLinkCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Preferences), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_Preferences)));
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_AlertMeLinkCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_AlertMe), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_AlertMe)));
		if (IsXGeo3SForwardingInUse)
		{
			string locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_CrossGeo3SForwardingCheckboxLabel);
			locResourceString = (string.IsNullOrEmpty(locResourceString) ? "Show Multi-Geo results" : locResourceString);
			string locResourceString2 = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_CrossGeo3SForwardingCheckbox);
			locResourceString2 = (string.IsNullOrEmpty(locResourceString2) ? "Check to include search results from multiple geographical regions." : locResourceString2);
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_CrossGeo3SForwardingCheckBox, locResourceString, locResourceString2));
		}
		subSectionPanel.Controls.Add(new LiteralControl("<br />"));
		if (IsXGeoInUse)
		{
			bool flag = !string.IsNullOrEmpty(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Heading_MultiRegionSettings));
			if (flag)
			{
				subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneSubHeading(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Heading_MultiRegionSettings)));
				subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_CrossGeoCheckBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_CrossGeoCheckboxLabel), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_CrossGeoCheckbox)));
			}
			else
			{
				subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneSubHeading("Multi-geo settings"));
				subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneCheckBox(_CrossGeoCheckBox, "Show region dropdown", "Check to enable users of multi-geo organizations to choose what region they search."));
			}
			subSectionPanel.Controls.Add(new LiteralControl("<br />"));
			_SearchCenterXGeoTextBox = new TextBox();
			_SearchCenterXGeoTextBox.TextMode = TextBoxMode.MultiLine;
			_SearchCenterXGeoTextBox.Rows = 5;
			if (flag)
			{
				_SearchCenterXGeoTextBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_SearchCenterXGeoTextBox_ToolTip);
				subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_SearchCenterXGeoTextBox_Label), "", _SearchCenterXGeoTextBox));
			}
			else
			{
				_SearchCenterXGeoTextBox.ToolTip = "Provide a list of regions and their search center urls. Use alias to change the display name of a region, if needed. Format is JSON: [{\"name\":\"eur\", \"alias\":\"Europe\", \"url\":\"http://contoso.eur.com/search/\"}]";
				subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty("Available regions in dropdown (JSON). Enter the search center URL for each region, and optionally enter an alias.", "", _SearchCenterXGeoTextBox));
			}
			subSectionPanel.Controls.Add(new LiteralControl("<br />"));
		}
		settingsSection.Controls.Add(subSectionPanel);
	}

	private string UpdateJsonWithRegions(List<string> regions, string json)
	{
		if (regions.Count == 0 && json != null)
		{
			return json;
		}
		if (regions.Count > 0)
		{
			string text = (string.IsNullOrEmpty(json) ? "[]" : json);
			foreach (string region in regions)
			{
				if (!text.Contains(region))
				{
					text = text.TrimEnd(']');
					text = text + ",{\"name\":\"" + region + "\",\"alias\":\"\",\"url\":\"\"}";
					text += "]";
				}
			}
			return (text[1] == ',') ? text.Remove(1, 1) : text;
		}
		return "";
	}

	private void CreateTemplateSectionControls()
	{
		if (templateSection == null)
		{
			templateSection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_ExpandCategory_Template), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_CollapseCategory_Template), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Category_Template), "searchResultsTemplate", "WSSEndUser_ConfigureSearchResultsWP", true);
			Panel subSectionPanel = ScriptToolPart.GetSubSectionPanel();
			string text = null;
			_ControlTemplateDropDown = new DisplayTemplateDropDown("SearchResults", "Control");
			_ControlTemplateDropDown.ID = ToolPartQualifier + "ControlTemplateDropDown";
			_ControlTemplateDropDown.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_ControlTemplate);
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Heading_ControlTemplate), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_ControlTemplate), _ControlTemplateDropDown));
			string text2 = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Hyperlink_ControlTemplates));
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				string urlToEncode = ((!SearchAdminUtils.IsSPFSKU()) ? (SPUtility.GetWebLayoutsFolder(SPContext.Current.Site.RootWeb) + SearchAdminUtils.Pages.DisplayTemplatesView) : (SPContext.Current.Site.GetCatalog((SPListTemplateType)116).RootFolder.ServerRelativeUrl + SearchAdminUtils.Pages.DisplayTemplatesCatalog));
				string text3 = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_CustomizeControlTemplate));
				string text4 = "<a href='" + HttpEncodingUtility.UrlPathEncode(urlToEncode) + "' title='" + text3 + "' target='_blank'>" + text2 + "</a>";
				text2 = text4;
			}
			text = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_CustomizeControlTemplates));
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneLabel(string.Format(text, text2), textAlreadyEncoded: true, appendLineBreak: true));
			_ResultTypesRadioButton = new RadioButton();
			_ResultTypesRadioButton.GroupName = radioButtonGroupName;
			_ResultTypesRadioButton.Text = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_UseResultTypes));
			_ResultTypesRadioButton.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_UseResultTypes);
			_ResultTypesDropDown.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_UseResultTypes);
			Panel subSectionPanel2 = ScriptToolPart.GetSubSectionPanel();
			_ResultTypesDropDown = new DropDownList();
			_ResultTypesDropDown.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_ResultTypesDropDown);
			subSectionPanel2.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_ResultTypesDropDown), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_ResultTypesDropDown), _ResultTypesDropDown));
			string text5 = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Hyperlink_ResultTypes));
			if (SPContext.Current != null)
			{
				string webLayoutsFolder = SPUtility.GetWebLayoutsFolder(SPContext.Current.Web);
				string text6 = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_ConfigureResultTypes));
				string urlToEncode2 = webLayoutsFolder + ManageResultTypes.pageUrl + "?level=" + SearchObjectAdminPageBase.LevelParameterValues[SearchObjectLevel.SPWeb];
				text5 = "<a href='" + HttpEncodingUtility.UrlPathEncode(urlToEncode2) + "' title='" + text6 + "' target='_blank'>" + text5 + "</a>";
			}
			text = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_ConfigureResultTypes));
			subSectionPanel2.Controls.Add(ScriptToolPart.AddToolPaneLabel(string.Format(text, text5), textAlreadyEncoded: true, appendLineBreak: true));
			subSectionPanel.Controls.Add(_ResultTypesRadioButton);
			subSectionPanel.Controls.Add(subSectionPanel2);
			_ItemTemplateRadioButton = new RadioButton();
			_ItemTemplateRadioButton.GroupName = radioButtonGroupName;
			_ItemTemplateRadioButton.Text = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_UseItemTemplate));
			_ItemTemplateRadioButton.ToolTip = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_UseItemTemplate));
			Panel subSectionPanel3 = ScriptToolPart.GetSubSectionPanel();
			_ItemTemplateDropDown = new DisplayTemplateDropDown("SearchResults", "Item");
			_ItemTemplateDropDown.ID = ToolPartQualifier + "ItemTemplateDropDown";
			_ItemTemplateDropDown.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_ItemTemplate);
			string text7 = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Hyperlink_ItemTemplates));
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				string urlToEncode3 = ((!SearchAdminUtils.IsSPFSKU()) ? (SPUtility.GetWebLayoutsFolder(SPContext.Current.Site.RootWeb) + SearchAdminUtils.Pages.DisplayTemplatesView) : (SPContext.Current.Site.GetCatalog((SPListTemplateType)116).RootFolder.ServerRelativeUrl + SearchAdminUtils.Pages.DisplayTemplatesCatalog));
				string text8 = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_CustomizeControlTemplate));
				string text9 = "<a href='" + HttpEncodingUtility.UrlPathEncode(urlToEncode3) + "' title='" + text8 + "' target='_blank'>" + text7 + "</a>";
				text7 = text9;
			}
			text = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_ConfigureResultTypes));
			subSectionPanel3.Controls.Add(new LiteralControl("<br />"));
			subSectionPanel3.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Heading_ItemTemplate), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_ItemTemplate), _ItemTemplateDropDown));
			subSectionPanel3.Controls.Add(ScriptToolPart.AddToolPaneLabel(string.Format(text, text7), textAlreadyEncoded: true, appendLineBreak: true));
			_HitHighlightedPropertiesTextBox = new TextBox();
			_HitHighlightedPropertiesTextBox.TextMode = TextBoxMode.MultiLine;
			_HitHighlightedPropertiesTextBox.Rows = 5;
			_HitHighlightedPropertiesTextBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_HitHighlightedProperties);
			subSectionPanel3.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_HitHighlightedProperties), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Tooltip_HitHighlightedProperties), _HitHighlightedPropertiesTextBox));
			subSectionPanel.Controls.Add(_ItemTemplateRadioButton);
			subSectionPanel.Controls.Add(subSectionPanel3);
			templateSection.Controls.Add(subSectionPanel);
		}
	}

	protected override void CreateQuerySectionControls()
	{
		if (querySection != null)
		{
			return;
		}
		querySection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_ExpandCategory_Criteria), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_CollapseCategory_Criteria), WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_Category_Criteria), "searchResultsCriteria", "WSSEndUser_ConfigureSearchResultsWP", true);
		CmsDataFormWebPart.ApplyToolPartToggleSwitchStateField((Control)querySection, "searchResultsCriteria", true);
		Panel subSectionPanel = ScriptToolPart.GetSubSectionPanel();
		_QueryGroupDropDown = new QueryGroupDropDown();
		_QueryGroupDropDown.ID = ToolPartQualifier + "QueryGroupDropDown";
		_QueryBuilderMessage = new Label();
		subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.DisplayScriptWebPart_QueryGroup), null, _QueryGroupDropDown));
		_LaunchQueryBuilder = new Button();
		_LaunchQueryBuilder.Text = WebPartPlatform.Current.GetLocResourceString(LocStringId.ToolPart_QueryBuilder);
		_LaunchQueryBuilder.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.ToolPart_Tooltip_QueryBuilder);
		string text = string.Empty;
		if (HttpContext.Current != null)
		{
			text = HttpContext.Current.Request.RawUrl;
		}
		_LaunchQueryBuilder.OnClientClick = "Search.Configuration.QueryBuilder.launchQueryBuilder('" + text + "','" + SPContext.Current.ListId.ToString("B") + "','" + SPContext.Current.ItemId + "'," + resultScriptWebPart.ResultsPerPage + "'," + resultScriptWebPart.UseSimplifiedQueryBuilder + ",'" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.FormFieldNameForQuery) + "');return false;";
		if (resultScriptWebPart.UseSharedDataProvider)
		{
			_LaunchQueryBuilder.Enabled = false;
		}
		subSectionPanel.Controls.Add(_LaunchQueryBuilder);
		subSectionPanel.Controls.Add(new LiteralControl("<br />"));
		subSectionPanel.Controls.Add(new LiteralControl("<br />"));
		Label label = new Label();
		label.Text = WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_QueryBuilderHelpText);
		subSectionPanel.Controls.Add(label);
		subSectionPanel.Controls.Add(new LiteralControl("<br />"));
		string text2 = string.Empty;
		if (((Control)(object)this).Page != null && ((Control)(object)this).Page.Request != null && ((Control)(object)this).Page.Request.Form != null && !string.IsNullOrEmpty(((Control)(object)this).Page.Request.Form[base.FormFieldNameForQuery]))
		{
			text2 = ((Control)(object)this).Page.Request.Form[base.FormFieldNameForQuery];
		}
		else if (!resultScriptWebPart.UseSharedDataProvider && resultScriptWebPart.DataProvider != null)
		{
			QueryBuilderState queryBuilderState = new QueryBuilderState();
			queryBuilderState.QueryTemplate = resultScriptWebPart.DataProvider.QueryTemplate;
			queryBuilderState.Async = resultScriptWebPart.DataProvider.AsynchronousResultRetrieval;
			queryBuilderState.RankModelId = resultScriptWebPart.DataProvider.FallbackRankingModelID;
			queryBuilderState.Sorts = resultScriptWebPart.DataProvider.FallbackSort;
			queryBuilderState.SourceId = resultScriptWebPart.DataProvider.SourceID;
			queryBuilderState.SourceName = resultScriptWebPart.DataProvider.SourceName;
			queryBuilderState.SourceLevel = resultScriptWebPart.DataProvider.SourceLevel;
			queryBuilderState.CollapseSpecification = resultScriptWebPart.DataProvider.CollapseSpecification;
			queryBuilderState.Properties = resultScriptWebPart.DataProvider.Properties;
			queryBuilderState.ClientType = resultScriptWebPart.DataProvider.ClientType;
			queryBuilderState.EnableQueryRules = resultScriptWebPart.DataProvider.EnableQueryRules;
			queryBuilderState.TrimDuplicates = resultScriptWebPart.DataProvider.TrimDuplicates;
			queryBuilderState.TimeZoneId = resultScriptWebPart.DataProvider.TimeZoneId;
			queryBuilderState.RankRules = resultScriptWebPart.DataProvider.RankRules;
			if (resultScriptWebPart.DataProvider.FallbackRefinementFilters != null)
			{
				queryBuilderState.Filters = resultScriptWebPart.DataProvider.FallbackRefinementFilters.ToArray();
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			text2 = javaScriptSerializer.Serialize(queryBuilderState);
		}
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, base.FormFieldNameForQuery, text2);
		subSectionPanel.Controls.Add(new LiteralControl("<br />"));
		querySection.Controls.Add(subSectionPanel);
	}

	private void PopulateResultTypesDropDown(string resultTypeId)
	{
		_ResultTypesDropDown.Items.Add(new ListItem(SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_ResultTypesDropDown_Default)), defaultResultTypeValue));
		if (!(SPServiceContext.Current != (SPServiceContext)null) || SPContext.Current == null)
		{
			return;
		}
		try
		{
			_ResultItemTypeManager = new ResultItemTypeManager(SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1712341u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Getting SearchServiceApplication proxy failed: {0}", ex.GetType());
		}
		if (_ResultItemTypeManager == null)
		{
			return;
		}
		ICollection<ResultItemType> resultItemTypes = _ResultItemTypeManager.GetResultItemTypes(new SearchObjectOwner(SearchObjectLevel.SPWeb, SPContext.Current.Web), includeHigherLevel: true);
		foreach (ResultItemType item in resultItemTypes)
		{
			_ResultTypesDropDown.Items.Add(new ListItem(item.Name, item.ID.ToString()));
		}
		if (!string.IsNullOrEmpty(resultTypeId))
		{
			ListItem listItem = _ResultTypesDropDown.Items.FindByValue(resultTypeId);
			if (listItem != null)
			{
				_ResultTypesDropDown.SelectedValue = resultTypeId;
			}
		}
		else
		{
			_ResultTypesDropDown.SelectedValue = defaultResultTypeValue;
		}
	}

	private void PopulateData()
	{
		_NumOfItemsTextBox.Text = resultScriptWebPart.ResultsPerPage.ToString();
		_RankedResultsCheckBox.Checked = resultScriptWebPart.ShowResults;
		_PromotedResultsCheckBox.Checked = resultScriptWebPart.ShowBestBets;
		_DidYouMeanCheckBox.Checked = resultScriptWebPart.ShowDidYouMean;
		_PersonalFavoritesCheckBox.Checked = resultScriptWebPart.ShowPersonalFavorites;
		_SearchCenterLinkCheckBox.Checked = resultScriptWebPart.ShowUpScopeMessage;
		_AdvancedLinkCheckBox.Checked = resultScriptWebPart.ShowAdvancedLink;
		_ShowViewDuplicatesCheckBox.Checked = resultScriptWebPart.ShowViewDuplicates;
		if (!string.IsNullOrEmpty(resultScriptWebPart.AdvancedSearchPageAddress))
		{
			_AdvancedURLTextBox.Text = resultScriptWebPart.AdvancedSearchPageAddress;
		}
		_AdvancedURLTextBox.Enabled = _AdvancedLinkCheckBox.Checked;
		_ResultCountCheckBox.Checked = resultScriptWebPart.ShowResultCount;
		_LanguageDropdownCheckBox.Checked = resultScriptWebPart.ShowLanguageOptions;
		if (IsXGeo3SForwardingInUse)
		{
			_CrossGeo3SForwardingCheckBox.Checked = resultScriptWebPart.EnableXGeo3SForwarding;
		}
		if (IsXGeoInUse)
		{
			_CrossGeoCheckBox.Checked = resultScriptWebPart.ShowXGeoOptions;
		}
		_SortDropdownCheckBox.Checked = resultScriptWebPart.ShowSortOptions;
		if (resultScriptWebPart.AvailableSorts != null)
		{
			_SortOrdersTextBox.Text = resultScriptWebPart.AvailableSortsJson;
		}
		_SortOrdersTextBox.Enabled = resultScriptWebPart.ShowSortOptions;
		_PagingCheckBox.Checked = resultScriptWebPart.ShowPaging;
		_PreferencesLinkCheckBox.Checked = resultScriptWebPart.ShowPreferencesLink;
		_AlertMeLinkCheckBox.Checked = resultScriptWebPart.ShowAlertMe;
		_ControlTemplateDropDown.FillTemplateDropDown(resultScriptWebPart.RenderTemplateId);
		_ItemTemplateDropDown.FillTemplateDropDown(resultScriptWebPart.ItemTemplateId);
		if (IsXGeoInUse)
		{
			List<string> regions = new List<string>();
			string text = UpdateJsonWithRegions(regions, resultScriptWebPart.SearchCenterXGeoLocations);
			_SearchCenterXGeoTextBox.Text = text;
		}
		if (resultScriptWebPart.HitHighlightedProperties != null)
		{
			_HitHighlightedPropertiesTextBox.Text = resultScriptWebPart.HitHighlightedPropertiesJson;
		}
		PopulateResultTypesDropDown(resultScriptWebPart.ResultTypeId);
		_ItemTemplateRadioButton.Checked = resultScriptWebPart.BypassResultTypes;
		_ResultTypesRadioButton.Checked = !resultScriptWebPart.BypassResultTypes;
		_ItemTemplateDropDown.Enabled = resultScriptWebPart.BypassResultTypes;
		_HitHighlightedPropertiesTextBox.Enabled = resultScriptWebPart.BypassResultTypes;
		_ResultTypesDropDown.Enabled = !resultScriptWebPart.BypassResultTypes;
		_SortDropdownCheckBox.Attributes["onClick"] = "SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_SortOrdersTextBox.ClientID) + "', !this.checked);";
		_AdvancedLinkCheckBox.Attributes["onClick"] = "SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_AdvancedURLTextBox.ClientID) + "', !this.checked);";
		_ResultTypesRadioButton.Attributes["onClick"] = "SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_ItemTemplateDropDown.ClientID) + ";" + SPHttpUtility.EcmaScriptStringLiteralEncode(_HitHighlightedPropertiesTextBox.ClientID) + "', this.checked);SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_ResultTypesDropDown.ClientID) + "', !this.checked);";
		_ItemTemplateRadioButton.Attributes["onClick"] = "SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_ItemTemplateDropDown.ClientID) + ";" + SPHttpUtility.EcmaScriptStringLiteralEncode(_HitHighlightedPropertiesTextBox.ClientID) + "', !this.checked);SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_ResultTypesDropDown.ClientID) + "', this.checked);";
	}
}
