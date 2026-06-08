using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

public class ContentBySearchToolPart : ResultsToolPart
{
	private const string hiddenSlotNamesFieldSuffix = "_SLOTNAMES";

	private const string hiddenSlotCountFieldSuffix = "_SLOTCOUNT";

	private const string hiddenSelectdPropertiesSuffix = "_SELECTEDPROPERTIES";

	private const string slotSeparator = "#:#";

	private const string nonSlotMappedPropertyToken = "#:no mapping allowed:#";

	private const string slotDivIdPrefix = "SlotDiv";

	private const string slotLabelIdPrefix = "SlotLabel";

	private const string slotTextBoxIdPrefix = "SlotTextBox";

	private const string slotDropDownIdPrefix = "SlotDropDown";

	private const string DefaultItemTemplateDrownDownValue = "CBSDefaultItem";

	private const string DefaultCBSMappings = "'Image Url':'PictureURL;PictureThumbnailURL','Line 1':'Title','Line 1 Link Url':'Path','Line 2':'Description','Line 3':'Price','FileExtension'";

	private const string DefaultCatalogMappings = "'Managed property':'Title'";

	private DisplayTemplateDropDown _DisplayTemplateDropDown;

	private ContentBySearchWebPart contentBySearchWebPart;

	private DisplayTemplateDropDown _ItemTemplateDropDown;

	private DropDownList _ResultTableDropDown;

	protected TextBox _StartingItemIndexTextBox;

	protected Panel _StartingItemIndexPanel;

	private CheckBox _PropertyMappingCheckBox;

	private Label _PropertyMappingCheckBoxLabel;

	private CheckBox _HideWhenEmptyCheckBox;

	private Label _HideWhenEmptyCheckBoxLabel;

	private LiteralControl[] slotDivs;

	private Label[] slotLabels;

	private TextBox[] slotTextBoxes;

	private ManagedPropertyControl[] slotDropDownLists;

	private bool serverRenderingEnabledForCatalog;

	private int maxSlots = -1;

	private HtmlGenericControl presentationSection;

	private Table presentationSectionContainer;

	private HtmlGenericControl propertyMappingsSection;

	private Dictionary<string, string> templatePropertyMappings = new Dictionary<string, string>();

	internal static string[] DefaultCBSSelectedProperties = new string[9] { "PictureURL", "Description", "Path", "Title", "PictureThumbnailURL", "FileExtension", "SecondaryFileExtension", "ContentTypeId", "IsAllDayEvent" };

	public override string ToolPartQualifier => "CBSToolPart";

	private int MaxSlots
	{
		get
		{
			if (maxSlots < 0)
			{
				int num = -1;
				foreach (ListItem item in _ItemTemplateDropDown.Items)
				{
					string text = item.Attributes["PropertyMappings"];
					if (!string.IsNullOrEmpty(text))
					{
						Dictionary<string, List<string>> dictionary = ResultScriptWebPart.ParsePropertyMappingsString(text);
						if (dictionary.Count > num)
						{
							num = dictionary.Count;
						}
					}
				}
				maxSlots = num;
			}
			return maxSlots;
		}
	}

	public ContentBySearchToolPart()
	{
		((Part)(object)this).Title = WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_Heading);
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		((Control)(object)this).RenderControl(writer);
	}

	public override void ApplyChanges()
	{
		((Control)(object)this).EnsureChildControls();
		DataProviderScriptWebPart dataProvider = resultScriptWebPart.DataProvider;
		base.ApplyChanges();
		if (dataProvider == null && resultScriptWebPart.DataProvider != null)
		{
			((ContentBySearchWebPart)resultScriptWebPart).SetCBSDefaultSettings();
		}
		int result = 1;
		if (int.TryParse(_StartingItemIndexTextBox.Text, out result))
		{
			contentBySearchWebPart.StartingItemIndex = result;
		}
		else
		{
			ShowError(_StartingItemIndexTextBox, WebPartPlatform.Current.GetLocResourceString(LocStringId.ToolPart_Error_ValueNotInteger));
		}
		contentBySearchWebPart.RenderTemplateId = _DisplayTemplateDropDown.SelectedValue;
		contentBySearchWebPart.TargetResultTable = _ResultTableDropDown.SelectedValue;
		contentBySearchWebPart.ShouldHideControlWhenEmpty = _HideWhenEmptyCheckBox.Checked;
		SetWebPartAlternateErrorMessage(contentBySearchWebPart);
		SetItemTemplate(_ItemTemplateDropDown.SelectedItem.Value);
		string text = string.Empty;
		if (_PropertyMappingCheckBox.Checked)
		{
			int result2 = 0;
			int.TryParse(((Control)(object)this).Page.Request.Form[propertyMappingsSection.ClientID + "_SLOTCOUNT"], out result2);
			string text2 = ((Control)(object)this).Page.Request.Form[propertyMappingsSection.ClientID + "_SLOTNAMES"];
			string[] separator = new string[1] { "#:#" };
			string[] array = text2.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			bool flag = true;
			for (int i = 0; i < result2 && i < array.Length && i < slotTextBoxes.Length; i++)
			{
				if (!flag)
				{
					text += ',';
				}
				string text3 = slotTextBoxes[i].Text ?? string.Empty;
				if (string.Equals(text3, "#:no mapping allowed:#", StringComparison.OrdinalIgnoreCase))
				{
					text += array[i];
				}
				else
				{
					object obj = text;
					text = string.Concat(obj, array[i], ':', text3.Replace("\"", "").Replace("'", ""));
				}
				flag = false;
			}
		}
		contentBySearchWebPart.PropertyMappings = text;
	}

	protected override void CreateChildControls()
	{
		contentBySearchWebPart = (ContentBySearchWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
		if (contentBySearchWebPart is CatalogItemReuseWebPart)
		{
			CatalogItemReuseWebPart catalogItemReuseWebPart = (CatalogItemReuseWebPart)contentBySearchWebPart;
			serverRenderingEnabledForCatalog = catalogItemReuseWebPart.UseServerSideRenderFormat;
		}
		base.CreateChildControls();
		PopulateCBSData();
		HideControlsInServerSideMode();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		CreateClientScripts();
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, propertyMappingsSection.ClientID + "_SLOTNAMES", string.Empty);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, propertyMappingsSection.ClientID + "_SLOTCOUNT", "0");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, presentationSection.ClientID + "_SELECTEDPROPERTIES", "");
		((EditorPart)(object)this).OnPreRender(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Control)(object)this).EnsureChildControls();
		StringBuilder stringBuilder = new StringBuilder();
		if (_DisplayTemplateDropDown != null)
		{
			foreach (ListItem item in _DisplayTemplateDropDown.Items)
			{
				RegisterTemplateOnDemand(item.Value, out var clientLoadingScript);
				stringBuilder.AppendLine(clientLoadingScript);
			}
		}
		if (_ItemTemplateDropDown != null)
		{
			foreach (ListItem item2 in _ItemTemplateDropDown.Items)
			{
				RegisterTemplateOnDemand(item2.Value, out var clientLoadingScript2);
				stringBuilder.AppendLine(clientLoadingScript2);
			}
		}
		string text = stringBuilder.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "DisplayTemplatesClientSideLoading", text);
		}
	}

	private void CreateClientScripts()
	{
		AddPropertyMappingCheckboxClientScript();
		AddPropertyDropDownChangeClientScript();
		AddLoadSlotsClientScript();
		AddUpdateSlotsClientScript();
	}

	private void AddPropertyMappingCheckboxClientScript()
	{
		string text = "\r\n                function mso_togglePropertyMappings()\r\n                {\r\n                    if (!document.getElementById) return;\r\n                    var checkBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_PropertyMappingCheckBox.ClientID) + "');";
		for (int i = 0; i < MaxSlots; i++)
		{
			string text2 = text;
			text = text2 + "\r\n                            document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(slotTextBoxes[i].ClientID) + "').disabled = !checkBox.checked;\r\n                            document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(slotDropDownLists[i].ClientID) + "').disabled = !checkBox.checked;";
		}
		text += "\r\n                    if(!checkBox.checked)\r\n                    {\r\n                        mso_resetCurrentSlots();\r\n                    }\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentBySearchToolPart), "togglePropertyMappings", text);
	}

	private void AddPropertyDropDownChangeClientScript()
	{
		string text = "\r\n                function mso_propertyDropdownChange(dropDownClientId, textBoxClientId)\r\n                {\r\n                    if (!document.getElementById) return;\r\n\r\n                    var dropDown = document.getElementById(dropDownClientId);\r\n                    var textBox = document.getElementById(textBoxClientId);\r\n                    \r\n                    textBox.value = dropDown.value;\r\n                }";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentBySearchToolPart), "propertyDropdownChange", text);
	}

	private void AddLoadSlotsClientScript()
	{
		string text = contentBySearchWebPart.PropertyMappings;
		bool flag = true;
		if (string.IsNullOrEmpty(text))
		{
			flag = false;
			text = GetPropertyMappingsForCurrentTemplate();
		}
		string text2 = "\r\n            function mso_loadSlots()\r\n            {\r\n                ";
		text2 = (flag ? (text2 + "mso_updateSlots(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "\",true);") : (text2 + "mso_updateSlots(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "\",false);"));
		text2 += "\r\n            }\r\n\r\n            _spBodyOnLoadFunctionNames.push('mso_loadSlots');\r\n            ";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ContentBySearchToolPart), "loadSlots", text2);
	}

	private void AddUpdateSlotsClientScript()
	{
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(slotLabels[0].ClientID).Substring(0, SPHttpUtility.EcmaScriptStringLiteralEncode(slotLabels[0].ClientID).IndexOf(ToolPartQualifier, 0) + ToolPartQualifier.Length);
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		string text2 = javaScriptSerializer.Serialize(templatePropertyMappings);
		string text3 = "\r\n            var templatePropMappings = " + text2 + ";\r\n            var templateSlotsUIData = null;\r\n            function mso_ensureSlotsUIData()\r\n            {\r\n                if(templateSlotsUIData != null) return;\r\n\r\n                templateSlotsUIData = {\r\n                    currentlySelectedTemplate: '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_ItemTemplateDropDown.SelectedValue) + "',\r\n                    maxSlots: " + MaxSlots.ToString(CultureInfo.InvariantCulture) + ",\r\n                    checkBox: document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_PropertyMappingCheckBox.ClientID) + "'),\r\n                    slotElements: new Object(),\r\n                    slotLabelIdPrefix: '" + text + "SlotLabel',\r\n                    slotTextBoxIdPrefix: '" + text + "SlotTextBox',\r\n                    slotDivIdPrefix: '" + ToolPartQualifier + "SlotDiv',\r\n                    nonSlotMappedPropertyToken: '#:no mapping allowed:#',\r\n                    slotCountField: document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(propertyMappingsSection.ClientID + "_SLOTCOUNT") + "'),\r\n                    slotNamesField: document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(propertyMappingsSection.ClientID + "_SLOTNAMES") + "'),\r\n                    selectedPropsField: document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(presentationSection.ClientID + "_SELECTEDPROPERTIES") + "')\r\n                };\r\n            }\r\n";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(ContentBySearchToolPart), "updateSlots", text3);
	}

	private void RegisterTemplateScript(string path)
	{
		if (!string.IsNullOrEmpty(path) && path.EndsWith(".js"))
		{
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, path, false);
		}
	}

	private void RegisterTemplateOnDemand(string path, out string clientLoadingScript)
	{
		if (!string.IsNullOrEmpty(path) && path.EndsWith(".js"))
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, path, false);
			clientLoadingScript = "SP.SOD.executeFunc('" + path + "','Srch.U.getRenderTemplateCollection()." + path.ToLowerInvariant() + "',null);";
		}
		else
		{
			clientLoadingScript = string.Empty;
		}
	}

	private void CreatePropertySlotControls()
	{
		slotDivs = new LiteralControl[MaxSlots];
		slotLabels = new Label[MaxSlots];
		slotTextBoxes = new TextBox[MaxSlots];
		slotDropDownLists = new ManagedPropertyControl[MaxSlots];
		for (int i = 0; i < MaxSlots; i++)
		{
			string text = i.ToString(CultureInfo.InvariantCulture);
			slotDivs[i] = new LiteralControl("<div id=\"" + ToolPartQualifier + "SlotDiv" + text + "\" style='display:none;position:relative' class=\"UserSectionHead\">");
			slotLabels[i] = new Label();
			slotLabels[i].ID = ToolPartQualifier + "SlotLabel" + text;
			slotLabels[i].AssociatedControlID = ToolPartQualifier + "SlotTextBox" + text;
			slotLabels[i].ToolTip = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_PropertyMappingLabel_ToolTip));
			slotTextBoxes[i] = new TextBox();
			slotTextBoxes[i].ID = ToolPartQualifier + "SlotTextBox" + text;
			slotDropDownLists[i] = new ManagedPropertyControl();
			slotDropDownLists[i].ID = ToolPartQualifier + "SlotDropDown" + text;
			propertyMappingsSection.Controls.Add(slotDivs[i]);
			propertyMappingsSection.Controls.Add(slotLabels[i]);
			propertyMappingsSection.Controls.Add(new LiteralControl("<br>"));
			propertyMappingsSection.Controls.Add(slotTextBoxes[i]);
			propertyMappingsSection.Controls.Add(slotDropDownLists[i]);
			propertyMappingsSection.Controls.Add(new LiteralControl("</div>"));
			slotDropDownLists[i].Attributes.Add("onchange", "mso_propertyDropdownChange('" + SPHttpUtility.EcmaScriptStringLiteralEncode(slotDropDownLists[i].ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(slotTextBoxes[i].ClientID) + "');");
			slotDropDownLists[i].Attributes.Add("style", "width:252px;z-index:1");
			slotTextBoxes[i].CssClass = "cbs_tp_slot_textbox";
			slotTextBoxes[i].Style.Add(HtmlTextWriterStyle.BackgroundColor, "white");
			slotTextBoxes[i].Style.Add(HtmlTextWriterStyle.Padding, "0px 5px 2px 2px");
		}
	}

	private void CreatePropertyMappingsSectionControls()
	{
		if (propertyMappingsSection == null)
		{
			propertyMappingsSection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_ExpandCategory_PropertyMappings), WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_CollapseCategory_PropertyMappings), WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_Category_PropertyMappings), "configurePropMappings", (string)null, true);
			CmsDataFormWebPart.ApplyToolPartToggleSwitchStateField((Control)propertyMappingsSection, "configurePropMappings", false);
			_PropertyMappingCheckBox = new CheckBox();
			_PropertyMappingCheckBox.Attributes.Add("onClick", "mso_togglePropertyMappings()");
			propertyMappingsSection.Controls.Add(_PropertyMappingCheckBox);
			_PropertyMappingCheckBoxLabel = new Label();
			_PropertyMappingCheckBoxLabel.Text = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_PropertyMappingCheckbox_Label));
			_PropertyMappingCheckBoxLabel.ToolTip = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_PropertyMappingLabel_ToolTip));
			propertyMappingsSection.Controls.Add(_PropertyMappingCheckBoxLabel);
			propertyMappingsSection.Controls.Add(new LiteralControl("<br><br>"));
			CreatePropertySlotControls();
		}
	}

	protected override void CreateSettingsSectionControls()
	{
		if (settingsSection == null)
		{
			base.CreateSettingsSectionControls();
			_ResultTableDropDown = new DropDownList();
			_ResultTableDropDown.ID = ToolPartQualifier + "ResultTableDropDown";
			_ResultTableDropDown.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_TargetResultTable_Tooltip);
			PopulateResultTableDropDown();
			settingsSection.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_TargetResultTable), WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_TargetResultTable_Tooltip), _ResultTableDropDown));
			_StartingItemIndexTextBox = new TextBox();
			_StartingItemIndexTextBox.ID = ToolPartQualifier + "StartingItemIndexTextBox";
			_StartingItemIndexTextBox.Text = "1";
			_StartingItemIndexTextBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.Results_StartingItemIndex_Tooltip);
			_StartingItemIndexPanel = ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.Results_StartingItemIndex), null, _StartingItemIndexTextBox);
			settingsSection.Controls.Add(_StartingItemIndexPanel);
			CreateToolpaneAlternateErrorSection(settingsSection.Controls);
		}
	}

	private void CreatePresentationSectionControls()
	{
		if (presentationSection == null)
		{
			presentationSection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_ExpandCategory_Presentation), WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_CollapseCategory_Presentation), WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_Category_Presentation), "configurePresentation", "WSSEndUser_CBSDisplayTemplates", true, ref presentationSectionContainer);
			if (!serverRenderingEnabledForCatalog)
			{
				CmsDataFormWebPart.ApplyToolPartToggleSwitchStateField((Control)presentationSection, "configurePresentation", true);
			}
			_DisplayTemplateDropDown = new DisplayTemplateDropDown("Content Web Parts", "Control");
			_DisplayTemplateDropDown.ID = ToolPartQualifier + "DisplayTemplateDropDown";
			_DisplayTemplateDropDown.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_DisplayTemplate_Tooltip);
			presentationSection.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_DisplayTemplate), WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_DisplayTemplate_Tooltip), _DisplayTemplateDropDown));
			_ItemTemplateDropDown = new DisplayTemplateDropDown("Content Web Parts", "Item");
			_ItemTemplateDropDown.ID = ToolPartQualifier + "ItemTemplateDropDown";
			_ItemTemplateDropDown.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_ItemTemplate_Tooltip);
			PopulateItemTemplateDropDown(string.Empty);
			presentationSection.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_ItemTemplate), WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_ItemTemplate_Tooltip), _ItemTemplateDropDown));
			_HideWhenEmptyCheckBox = new CheckBox();
			presentationSection.Controls.Add(_HideWhenEmptyCheckBox);
			_HideWhenEmptyCheckBoxLabel = new Label();
			_HideWhenEmptyCheckBoxLabel.Text = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_HideWhenEmptyCheckbox_Label));
			_HideWhenEmptyCheckBoxLabel.ToolTip = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_HideWhenEmptyLabel_ToolTip));
			presentationSection.Controls.Add(_HideWhenEmptyCheckBoxLabel);
		}
	}

	protected override void CreateSections()
	{
		CreateQuerySectionControls();
		CreatePresentationSectionControls();
		CreatePropertyMappingsSectionControls();
		CreateSettingsSectionControls();
	}

	private void CreateDisplayStyleDropDown()
	{
		_DisplayTemplateDropDown.Attributes["onchange"] = "Search.Configuration.ContentBySearch.changeDisplayTemplate('" + ((Control)(object)contentBySearchWebPart).ClientID + "','" + _DisplayTemplateDropDown.ClientID + "','" + _ItemTemplateDropDown.ClientID + "'); return false;";
		string text = string.Empty;
		if (contentBySearchWebPart != null && !string.IsNullOrEmpty(contentBySearchWebPart.RenderTemplateId))
		{
			text = contentBySearchWebPart.RenderTemplateId;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "DefaultCBSResult";
		}
		_DisplayTemplateDropDown.FillTemplateDropDown(text);
		if (_DisplayTemplateDropDown.Items.Count == 0)
		{
			_DisplayTemplateDropDown.Items.Insert(0, new ListItem(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_DisplayTemplate_Default), "DefaultCBSResult"));
			_DisplayTemplateDropDown.SelectedValue = "DefaultCBSResult";
		}
	}

	private ListItem AddTemplateToDropDown(string templateDisplayName, string templateId, DropDownList list)
	{
		ListItem listItem = new ListItem(templateDisplayName, templateId);
		list.Items.Add(listItem);
		return listItem;
	}

	private void PopulateResultTableDropDown()
	{
		_ResultTableDropDown.Items.Clear();
		SortedSet<string> sortedSet = new SortedSet<string>();
		sortedSet.Add(KnownTableTypes.RelevantResults);
		sortedSet.Add(KnownTableTypes.SpecialTermResults);
		sortedSet.Add(KnownTableTypes.RefinementResults);
		sortedSet.Add(KnownTableTypes.PersonalFavoriteResults);
		SearchServiceApplicationProxy searchApplicationProxy = ManagedPropertyControl.GetSearchApplicationProxy();
		if ((SPPersistedObject)(object)searchApplicationProxy != (SPPersistedObject)null)
		{
			try
			{
				QueryRuleManager queryRuleManager = new QueryRuleManager(searchApplicationProxy);
				IEnumerable<string> existingResultTableTypes = queryRuleManager.GetExistingResultTableTypes(new SearchObjectFilter(SearchObjectLevel.SPWeb));
				foreach (string item in existingResultTableTypes)
				{
					sortedSet.Add(item);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1979105u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "ContentBySearchToolPart.PopulateResultTableDropDown: Unable to get result tables from the search service application: {0}", ex.GetType());
			}
		}
		foreach (string item2 in sortedSet)
		{
			_ResultTableDropDown.Items.Add(new ListItem(item2, item2));
		}
	}

	private void PopulateCBSData()
	{
		try
		{
			_HideWhenEmptyCheckBox.Checked = contentBySearchWebPart.ShouldHideControlWhenEmpty;
			if (!string.IsNullOrEmpty(contentBySearchWebPart.RenderTemplateId) && _DisplayTemplateDropDown.Items.FindByValue(contentBySearchWebPart.RenderTemplateId) != null)
			{
				_DisplayTemplateDropDown.SelectedValue = contentBySearchWebPart.RenderTemplateId;
			}
			if (!string.IsNullOrEmpty(contentBySearchWebPart.TargetResultTable) && _ResultTableDropDown.Items.FindByValue(contentBySearchWebPart.TargetResultTable) != null)
			{
				_ResultTableDropDown.SelectedValue = contentBySearchWebPart.TargetResultTable;
			}
			_StartingItemIndexTextBox.Text = contentBySearchWebPart.StartingItemIndex.ToString();
			LoadWebPartAlternateErrorMessage(contentBySearchWebPart);
			CreateDisplayStyleDropDown();
			PopulateItemTemplateDropDown(contentBySearchWebPart.ItemTemplateId);
		}
		catch (ArgumentOutOfRangeException)
		{
		}
	}

	private void HideControlsInServerSideMode()
	{
		if (serverRenderingEnabledForCatalog)
		{
			presentationSectionContainer.Visible = false;
			_NumOfItemsTextBox.Enabled = false;
			_StartingItemIndexPanel.Visible = false;
		}
	}

	private void PopulateItemTemplateDropDown(string selectedTemplate)
	{
		if (serverRenderingEnabledForCatalog)
		{
			ListItem listItem = new ListItem(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_ItemTemplateOption_Default), "CBSDefaultItem");
			listItem.Attributes["PropertyMappings"] = SPHttpUtility.NoEncode("'Managed property':'Title'");
			_ItemTemplateDropDown.Items.Add(listItem);
		}
		else
		{
			_ItemTemplateDropDown.Attributes["onchange"] = "mso_updateSlotsForTemplateId(this.value,false);Search.Configuration.ContentBySearch.changeDisplayTemplate('" + ((Control)(object)contentBySearchWebPart).ClientID + "','" + _DisplayTemplateDropDown.ClientID + "','" + _ItemTemplateDropDown.ClientID + "'); return false;";
			if (string.IsNullOrEmpty(selectedTemplate))
			{
				selectedTemplate = "CBSDefaultItem";
			}
			_ItemTemplateDropDown.FillTemplateDropDown(selectedTemplate);
			if (_ItemTemplateDropDown.Items.Count == 0)
			{
				ListItem listItem2 = new ListItem(WebPartPlatform.Current.GetLocResourceString(LocStringId.CBS_ItemTemplateOption_Default), "CBSDefaultItem");
				listItem2.Attributes["PropertyMappings"] = SPHttpUtility.HtmlEncode("'Image Url':'PictureURL;PictureThumbnailURL','Line 1':'Title','Line 1 Link Url':'Path','Line 2':'Description','Line 3':'Price','FileExtension'");
				_ItemTemplateDropDown.Items.Add(listItem2);
			}
			if (!string.IsNullOrEmpty(selectedTemplate) && _ItemTemplateDropDown.Items.FindByValue(selectedTemplate) != null)
			{
				_ItemTemplateDropDown.SelectedValue = selectedTemplate;
			}
		}
		foreach (ListItem item in _ItemTemplateDropDown.Items)
		{
			templatePropertyMappings[item.Value] = item.Attributes["PropertyMappings"];
		}
	}

	private string GetPropertyMappingsForCurrentTemplate()
	{
		string result = string.Empty;
		ListItem selectedItem = _ItemTemplateDropDown.SelectedItem;
		if (selectedItem != null && selectedItem.Attributes["PropertyMappings"] != null)
		{
			result = selectedItem.Attributes["PropertyMappings"];
			result = result.Replace('"', '\'');
		}
		return result;
	}

	private void SetItemTemplate(string itemTemplate)
	{
		contentBySearchWebPart.BypassResultTypes = true;
		contentBySearchWebPart.ItemTemplateId = itemTemplate;
		if (string.Equals(itemTemplate, "CBSDefaultItem", StringComparison.OrdinalIgnoreCase))
		{
			contentBySearchWebPart.SelectedProperties = DefaultCBSSelectedProperties;
		}
		else
		{
			contentBySearchWebPart.SelectedProperties = ResultScriptWebPart.DefaultSelectedProperties;
		}
	}
}
