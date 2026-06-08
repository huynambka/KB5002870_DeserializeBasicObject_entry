using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SummaryResultsToolPart : SearchResultsBaseToolPart
{
	private const int _RowsToDisplayInLocationDescription = 5;

	private FederatedResultsWebPart _SelectedWebpart;

	protected string _LocationSectionId;

	protected HtmlGenericControl _LocationSection;

	protected DropDownList _LocationDropDownList;

	protected Label _LocationTypeLabelControl;

	protected TextBox _LocationDescriptionTextBox;

	protected CheckBox _LoadAsynchronouslyCheckBox;

	protected CheckBox _ShowLoadingImageCheckBox;

	protected TextBox _LoadingImageUrl;

	protected List<bool> _HasMoreLinkList = new List<bool>();

	protected bool _SelectedLocationHasMoreLink;

	protected List<bool> _IsSharepointLocationList = new List<bool>();

	protected List<string> _LocationDescriptions = new List<string>();

	protected bool _SelectedLocationSharepoint;

	private string _InvalidSummaryWebpartError = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_InvalidWebpart_Error);

	private string _LoadAsynchronouslyCheckBoxLabel = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_LoadAsynchronously_Label);

	private string _LoadAsynchronouslyCheckBoxTooltip = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_LoadAsynchronously_Tootip);

	private string _ShowLoadingImageCheckBoxLabel = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_ShowLoadingImage_Label);

	private string _ShowLoadingImageCheckBoxTooltip = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_ShowLoadingImage_Tootip);

	private string _LoadingImageUrlLabel = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_LoadingImageUrl_Label);

	private string _LoadingImageUrlTooltip = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_LoadingImage_Tootip);

	private string _LocationSectionLabel = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_LocationSection_Label);

	private string _LocationDropDownListLabel = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_Location_Label);

	private string _LocationDropDownListToolTip = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_Location_Tooltip);

	private string _LocationTypeLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_LocationType_Label);

	private string _LocationDescriptionLabel = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_LocationDescription_Label);

	private string _LocationTypeLocalSharepoint = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_FederatedLocationType_LocalSharepoint_Text);

	private string _LocationTypeOpenSearch = StringResourceManager.GetString(LocStringId.SearchResultsBaseToolPart_FederatedLocationType_OpenSearch_Text);

	private string _NoneLabel = StringResourceManager.GetString(LocStringId.SearchResults_NoneDropDownListOption_Label);

	private string _ToolPartTitle = StringResourceManager.GetString(LocStringId.SummaryResultsToolPart_Title_Label);

	protected override string ToolPartTitle => _ToolPartTitle;

	protected override string ToolPartQualifier => "SummaryResults";

	protected override void OnInit(EventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		_SelectedWebpart = ((ToolPart)this).ParentToolPane.SelectedWebPart as FederatedResultsWebPart;
		if (_SelectedWebpart == null)
		{
			throw new WebPartPageUserException(_InvalidSummaryWebpartError);
		}
		base.OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		ApplyStateField(_LocationSection, _LocationSectionId, isExpandedByDefault: true);
		base.OnPreRender(e);
		if (!((Control)(object)this).Page.ClientScript.IsStartupScriptRegistered(((Control)(object)this).Page.GetType(), ((Control)(object)this).ID + "_SummaryToolpart"))
		{
			((Control)(object)this).Page.ClientScript.RegisterStartupScript(((Control)(object)this).Page.GetType(), ((Control)(object)this).ID + "_SummaryToolpart", GetScripts(), addScriptTags: false);
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public override void ApplyChanges()
	{
		ApplyLocationSectionChanges();
		base.ApplyChanges();
	}

	protected override void CreateChildControls()
	{
		CreateLocationSection();
		PopulateLocationSection();
		base.CreateChildControls();
	}

	protected override void AddResultsDisplayPropertySectionControls(Table SectionTable)
	{
		base.AddResultsDisplayPropertySectionControls(SectionTable);
		_LoadAsynchronouslyCheckBox = SearchResultsBaseToolPart.CreateToolPaneCheckBox(ShouldBeChecked: false, _LoadAsynchronouslyCheckBoxLabel, _LoadAsynchronouslyCheckBoxTooltip);
		AddToolPaneControl(SectionTable, null, _LoadAsynchronouslyCheckBox, ShowDottedLine: false);
		_ShowLoadingImageCheckBox = SearchResultsBaseToolPart.CreateToolPaneCheckBox(ShouldBeChecked: false, _ShowLoadingImageCheckBoxLabel, _ShowLoadingImageCheckBoxTooltip);
		AddToolPaneControl(SectionTable, null, _ShowLoadingImageCheckBox, ShowDottedLine: false);
		_LoadingImageUrl = new TextBox();
		_LoadingImageUrl.ToolTip = _LoadingImageUrlTooltip;
		AddToolPaneControl(SectionTable, _LoadingImageUrlLabel, _LoadingImageUrl, ShowDottedLine: false);
	}

	protected override void PopulateResultsDisplayPropertiesSection()
	{
		base.PopulateResultsDisplayPropertiesSection();
		if (_LoadAsynchronouslyCheckBox != null && (_ShowLoadingImageCheckBox != null || _LoadingImageUrl != null))
		{
			_LoadAsynchronouslyCheckBox.Checked = _SelectedWebpart.LoadAsynchronously;
			_LoadAsynchronouslyCheckBox.Attributes["onClick"] = "SetDisabledPropertyOnChkBox('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_ShowLoadingImageCheckBox.ClientID) + "', !this.checked); var ctrId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_ShowLoadingImageCheckBox.ClientID) + "'; var ctrl = document.getElementById(ctrId); if(ctrl) { SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_LoadingImageUrl.ClientID) + "', !(ctrl.checked && this.checked));}";
			_ShowLoadingImageCheckBox.Checked = _SelectedWebpart.ShowLoadingImage;
			_LoadingImageUrl.Text = _SelectedWebpart.LoadingImageUrl;
			_LoadingImageUrl.Enabled = _SelectedWebpart.LoadAsynchronously && _SelectedWebpart.ShowLoadingImage;
			_ShowLoadingImageCheckBox.Attributes["onClick"] = "SetDisabledProperty('" + SPHttpUtility.EcmaScriptStringLiteralEncode(_LoadingImageUrl.ClientID) + "', !this.checked);";
		}
	}

	protected override void ApplyResultsDisplayPropertiesSectionChanges()
	{
		base.ApplyResultsDisplayPropertiesSectionChanges();
		if (_LoadAsynchronouslyCheckBox != null)
		{
			_SelectedWebpart.LoadAsynchronously = _LoadAsynchronouslyCheckBox.Checked;
		}
		if (_ShowLoadingImageCheckBox != null)
		{
			_SelectedWebpart.ShowLoadingImage = _ShowLoadingImageCheckBox.Checked;
		}
		if (_LoadingImageUrl != null)
		{
			_SelectedWebpart.LoadingImageUrl = _LoadingImageUrl.Text;
		}
	}

	protected override void PopulateMoreResultsSection()
	{
		base.PopulateMoreResultsSection();
		_ShowMoreLinkCheckBox.Enabled = _SelectedLocationHasMoreLink;
		_MoreLinkLabelTextBox.Enabled = _SelectedLocationHasMoreLink && _ShowMoreLinkCheckBox.Checked;
	}

	protected virtual void CreateLocationSection()
	{
		Table table = SearchResultsBaseToolPart.CreateSectionTable();
		AddLocationSectionControls(table);
		_LocationSectionId = ToolPartQualifier + "_LocationSection";
		_LocationSection = SearchResultsBaseToolPart.CreateToolPartToggleSwitch((Control)(object)this, string.Format(_ExpandToggleSwitchTooltip, _LocationSectionLabel), string.Format(_CollapseToggleSwitchTooltip, _LocationSectionLabel), _LocationSectionLabel, _LocationSectionId, null);
		_LocationSection.Controls.Add(table);
	}

	protected virtual void AddLocationSectionControls(Table SectionTable)
	{
		_LocationDropDownList = new DropDownList();
		_LocationDropDownList.ToolTip = _LocationDropDownListToolTip;
		_LocationDropDownList.AutoPostBack = false;
		AddToolPaneControl(SectionTable, _LocationDropDownListLabel, _LocationDropDownList, ShowDottedLine: false);
		_LocationTypeLabelControl = new Label();
		AddToolPaneControl(SectionTable, _LocationTypeLabel, _LocationTypeLabelControl, ShowDottedLine: false);
		_LocationDescriptionTextBox = new TextBox();
		_LocationDescriptionTextBox.Enabled = false;
		_LocationDescriptionTextBox.TextMode = TextBoxMode.MultiLine;
		_LocationDescriptionTextBox.Rows = 5;
		AddToolPaneControl(SectionTable, _LocationDescriptionLabel, _LocationDescriptionTextBox, ShowDottedLine: false);
	}

	protected virtual void PopulateLocationSection()
	{
		if (_LocationDropDownList == null)
		{
			ULS.SendTraceTag(1684944435u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "_LocationDropDownList is null. Not populating the location section.");
			return;
		}
		_LocationDropDownList.Items.Add(new ListItem(_NoneLabel, "None"));
		_HasMoreLinkList.Add(item: false);
		_IsSharepointLocationList.Add(item: false);
		_LocationDescriptions.Add(_NoneLabel);
		if (SearchContext.Current == null)
		{
			return;
		}
		LocationConfigurationCollection locationConfigurations = LocationCacheManager.GetLocationCache((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), forceRefresh: false).LocationConfigurations;
		if (locationConfigurations == null)
		{
			return;
		}
		int num = 1;
		int num2 = 0;
		_SelectedLocationHasMoreLink = _HasMoreLinkList[num2];
		_SelectedLocationSharepoint = _IsSharepointLocationList[num2];
		foreach (LocationConfiguration item2 in locationConfigurations)
		{
			try
			{
				ListItem item = new ListItem(item2.Name, item2.InternalName);
				_LocationDropDownList.Items.Add(item);
				_HasMoreLinkList.Add(!string.IsNullOrEmpty(item2.MoreLinkTemplate));
				_IsSharepointLocationList.Add(item2.Type == LocationType.LocalSharepoint);
				if (!string.IsNullOrEmpty(item2.AdminDescription))
				{
					_LocationDescriptions.Add(item2.AdminDescription);
				}
				else
				{
					_LocationDescriptions.Add(string.Empty);
				}
				if (!string.IsNullOrEmpty(_SelectedWebpart.Location) && item2.InternalName.Equals(_SelectedWebpart.Location, StringComparison.InvariantCulture))
				{
					num2 = num;
				}
				num++;
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		_LocationDropDownList.SelectedIndex = num2;
		_LocationDropDownList.Attributes.Add("onchange", "javascript:OnLocationChange(this);");
		if (num2 >= 0)
		{
			_SelectedLocationHasMoreLink = _HasMoreLinkList[num2];
			_SelectedLocationSharepoint = _IsSharepointLocationList[num2];
			string text = (_SelectedLocationSharepoint ? _LocationTypeLocalSharepoint : _LocationTypeOpenSearch);
			if (num2 != 0)
			{
				_LocationTypeLabelControl.Text = text;
			}
			_LocationDescriptionTextBox.Text = _LocationDescriptions[num2];
		}
	}

	private string GetScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n<script type=\"text/javascript\" language=\"javascript\">\r\n");
		stringBuilder.Append("\r\nvar arrMoreLinkAvail = new Array();");
		for (int i = 0; i < _HasMoreLinkList.Count; i++)
		{
			stringBuilder.Append("arrMoreLinkAvail[" + i + "]=" + (_HasMoreLinkList[i] ? "true" : "false") + ";");
		}
		stringBuilder.Append("\r\nvar arrIsLocSharepoint = new Array();");
		for (int j = 0; j < _IsSharepointLocationList.Count; j++)
		{
			stringBuilder.Append("arrIsLocSharepoint[" + j + "]=" + (_IsSharepointLocationList[j] ? "true" : "false") + ";");
		}
		stringBuilder.Append("\r\nvar arrLocTypeText = new Array();\r\narrLocTypeText[0] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_NoneLabel) + "';\r\narrLocTypeText[1] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_LocationTypeLocalSharepoint) + "';\r\narrLocTypeText[2] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_LocationTypeOpenSearch) + "';\r\n");
		stringBuilder.Append("\r\nvar arrLocDesc = new Array();");
		for (int k = 0; k < _LocationDescriptions.Count; k++)
		{
			stringBuilder.Append("arrLocDesc[" + k + "]= '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_LocationDescriptions[k]) + "';");
		}
		stringBuilder.Append("\r\nfunction OnLocationChange(ddl)\r\n{\r\n  var isMoreLinkAvailable = arrMoreLinkAvail[ddl.selectedIndex];\r\n  var isSelLocSharepoint = arrIsLocSharepoint[ddl.selectedIndex];\r\n  SetLocationInfo(ddl);\r\n  SetMoreLinkSectionControlsState(isMoreLinkAvailable);\r\n  SetSharepointOnlyControlsState(isSelLocSharepoint);\r\n}");
		stringBuilder.Append("\r\nfunction SetLocationInfo(ddl)\r\n{\r\n  if (ddl == null)\r\n     return;\r\n  var lcTypeId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_LocationTypeLabelControl.ClientID) + "';\r\n  var lcDescId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_LocationDescriptionTextBox.ClientID) + "';\r\n  \r\n  var lcType = document.getElementById(lcTypeId);\r\n  if (lcType == null)\r\n    return;\r\n\r\n  var isSelLocSharepoint = arrIsLocSharepoint[ddl.selectedIndex];\r\n  if (ddl.selectedIndex == 0)\r\n    lcType.innerText = arrLocTypeText[0];\r\n  else if (isSelLocSharepoint)\r\n    lcType.innerText = arrLocTypeText[1];\r\n  else\r\n    lcType.innerText = arrLocTypeText[2];\r\n\r\n  var lcDesc = document.getElementById(lcDescId);\r\n  if (lcDesc == null)\r\n    return;\r\n  lcDesc.value = arrLocDesc[ddl.selectedIndex];\r\n}");
		stringBuilder.Append("\r\nfunction SetMoreLinkSectionControlsState(enable)\r\n{\r\n  var chkBoxId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_ShowMoreLinkCheckBox.ClientID) + "';\r\n  var txtBoxId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_ShowMoreLinkCheckBox.ClientID) + "';\r\n  if (chkBoxId == null || txtBoxId == null)\r\n    return;\r\n  SetDisabledProperty(chkBoxId, !enable);\r\n  var chkBox = document.getElementById(chkBoxId);\r\n  if (chkBox == null)\r\n    return;\r\n  SetDisabledProperty(txtBoxId, !(enable && chkBox.checked));\r\n  \r\n}");
		stringBuilder.Append("\r\nfunction SetDisabledPropertyOnChkBox(ctlId, value)\r\n{\r\n  if (ctlId == null)\r\n    return;\r\n  var ctrl = document.getElementById(ctlId);\r\n  if (ctrl == null)\r\n    return;\r\n  ctrl.disabled = value;\r\n  var sib = ctrl.nextSibling;\r\n  if (sib == null)\r\n    return;\r\n  sib.disabled = value;\r\n}\r\n");
		stringBuilder.Append("\r\nfunction SetSharepointOnlyControlsState(isSharepoint)\r\n{\r\n  var igNoiseChkBoxId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_IgnoreNoiseWordsCheckBox.ClientID) + "';\r\n  var remDupChkBoxId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_RemoveDuplicatesCheckBox.ClientID) + "';\r\n  var enStemChkBoxId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_EnableStemmingCheckBox.ClientID) + "';\r\n  SetDisabledPropertyOnChkBox(igNoiseChkBoxId, !isSharepoint);\r\n  SetDisabledPropertyOnChkBox(remDupChkBoxId, !isSharepoint);\r\n  SetDisabledPropertyOnChkBox(enStemChkBoxId, !isSharepoint);\r\n}\r\n");
		stringBuilder.Append("\r\nfunction InitChkBoxControls()\r\n{\r\n  var shwLdingImgId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(_ShowLoadingImageCheckBox.ClientID) + "';\r\n  var shwLdingImgEnabled = " + (_SelectedWebpart.LoadAsynchronously ? "true" : "false") + ";\r\n  var isSharePointLoc = " + (_SelectedLocationSharepoint ? "true" : "false") + ";\r\n  SetDisabledPropertyOnChkBox(shwLdingImgId, !shwLdingImgEnabled);\r\n  SetSharepointOnlyControlsState(isSharePointLoc);\r\n}\r\nInitChkBoxControls();\r\n");
		stringBuilder.Append("\r\n</script>\r\n            ");
		return stringBuilder.ToString();
	}

	protected virtual void ApplyLocationSectionChanges()
	{
		if (_LocationDropDownList != null)
		{
			int selectedIndex = _LocationDropDownList.SelectedIndex;
			if (selectedIndex <= 0)
			{
				_SelectedWebpart.Location = string.Empty;
			}
			else
			{
				_SelectedWebpart.Location = _LocationDropDownList.SelectedItem.Value;
			}
		}
	}
}
