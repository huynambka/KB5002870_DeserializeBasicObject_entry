using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class ManageQuerySourcesDialog : LayoutsPageBase
{
	private const string NewMailAdded = "M";

	private const string NewLocationAdded = "L";

	private const string NewSourceViewState = "NewSourceViewState";

	private const string NewSourceSourceViewState = "NewSourceSourceViewState";

	private const char NewSourceSeparator = ';';

	private const string NewSourceId = "Adder__";

	private const string NewSourceSourceId = "AdderSource__";

	protected Button okButton;

	protected PlaceHolder newSourcesPlaceHolder;

	protected LinkButton btnAddMailbox;

	protected LinkButton btnAddLocation;

	protected HiddenField hdnAddNew;

	protected PlaceHolder newSourcesSourcePlaceHolder;

	protected LinkButton btnSourceAddMailbox;

	protected LinkButton btnSourceAddLocation;

	protected HiddenField hdnSourceAddNew;

	protected Panel sourceGroupsTabbedPanel;

	protected HtmlInputRadioButton sourcesRadio;

	protected Panel searchEverythingPanel;

	protected HtmlInputRadioButton discoverySetsRadio;

	protected HtmlInputRadioButton allCaseContentRadio;

	protected HtmlInputRadioButton searchEverythingRadio;

	protected Panel sourcesTabbedPanel;

	protected Panel sourcesPanel;

	protected Panel newSourcesPanel;

	protected Panel allContentPanel;

	protected HtmlGenericControl searchEverythingContainer;

	protected HiddenField DiscoveryTypeHidden;

	private List<DiscoverySourceAdder> newSourceControls;

	private List<DiscoverySourceAdder> newSourceSourceControls;

	private Dictionary<CheckBox, int> existingSources;

	private Dictionary<CheckBox, int> existingGroups;

	private Dictionary<CheckBox, int> existingSearchEverythingOptions;

	public DiscoveryTypeOption DiscoveryType
	{
		get
		{
			if (DiscoveryTypeHidden == null)
			{
				return DiscoveryTypeOption.None;
			}
			string value = DiscoveryTypeHidden.Value;
			int.TryParse(value, out var result);
			return (DiscoveryTypeOption)result;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4);
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	private void HandleNewSources(bool isAllContent, bool focus)
	{
		List<DiscoverySourceAdder> list = new List<DiscoverySourceAdder>();
		string key;
		HiddenField hiddenField;
		PlaceHolder placeHolder;
		string text;
		if (isAllContent)
		{
			key = "NewSourceViewState";
			hiddenField = hdnAddNew;
			placeHolder = newSourcesPlaceHolder;
			text = "Adder__";
		}
		else
		{
			key = "NewSourceSourceViewState";
			hiddenField = hdnSourceAddNew;
			placeHolder = newSourcesSourcePlaceHolder;
			text = "AdderSource__";
		}
		if (((Control)(object)this).ViewState[key] == null)
		{
			((Control)(object)this).ViewState[key] = string.Empty;
		}
		if (!string.IsNullOrEmpty(hiddenField.Value))
		{
			((Control)(object)this).ViewState[key] = (string)((Control)(object)this).ViewState[key] + hiddenField.Value + ';';
			hiddenField.Value = string.Empty;
		}
		string[] array = ((string)((Control)(object)this).ViewState[key]).Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		int num = 0;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			DiscoverySourceAdder discoverySourceAdder = new DiscoverySourceAdder();
			discoverySourceAdder.ClientIDMode = ClientIDMode.Static;
			discoverySourceAdder.ID = text + num.ToString(CultureInfo.InvariantCulture);
			discoverySourceAdder.ValidateUniqueness = true;
			if (text2.Equals("M"))
			{
				discoverySourceAdder.IsLocation = false;
			}
			else
			{
				if (!text2.Equals("L"))
				{
					continue;
				}
				discoverySourceAdder.IsLocation = true;
			}
			num++;
			placeHolder.Controls.Add(discoverySourceAdder);
			list.Add(discoverySourceAdder);
			if (focus && num == array.Length && ((Control)(object)this).Page.IsPostBack)
			{
				discoverySourceAdder.Focus();
			}
		}
		if (isAllContent)
		{
			newSourceControls = list;
		}
		else
		{
			newSourceSourceControls = list;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		btnAddMailbox.OnClientClick = "javascript:document.getElementById('" + hdnAddNew.ClientID + "').value = 'M'; return true;";
		btnAddLocation.OnClientClick = "javascript:document.getElementById('" + hdnAddNew.ClientID + "').value = 'L'; return true;";
		btnSourceAddMailbox.OnClientClick = "javascript:document.getElementById('" + hdnSourceAddNew.ClientID + "').value = 'M'; return true;";
		btnSourceAddLocation.OnClientClick = "javascript:document.getElementById('" + hdnSourceAddNew.ClientID + "').value = 'L'; return true;";
		allCaseContentRadio.Attributes["onclick"] = "javascript:showPanels(0)";
		discoverySetsRadio.Attributes["onclick"] = "javascript:showPanels(1)";
		sourcesRadio.Attributes["onclick"] = "javascript:showPanels(2)";
		if (DiscoveryType == DiscoveryTypeOption.DlpType)
		{
			searchEverythingRadio.Attributes["onclick"] = "javascript:showPanels(4)";
		}
		else
		{
			searchEverythingRadio.Attributes["onclick"] = "javascript:showPanels(3)";
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (DiscoveryType == DiscoveryTypeOption.DlpType)
			{
				searchEverythingRadio.Focus();
			}
			else
			{
				allCaseContentRadio.Focus();
			}
		}
		ParseQueryString(out var selectedSources, out var type);
		if (allCaseContentRadio.Checked)
		{
			allContentPanel.CssClass = "discovery-default";
		}
		else
		{
			allContentPanel.CssClass = "ms-hide";
		}
		if (searchEverythingRadio.Checked && DiscoveryType != DiscoveryTypeOption.DlpType)
		{
			searchEverythingPanel.CssClass = "discovery-default";
		}
		else
		{
			searchEverythingPanel.CssClass = "ms-hide";
		}
		if (discoverySetsRadio.Checked)
		{
			sourceGroupsTabbedPanel.CssClass = "discovery-default";
		}
		else
		{
			sourceGroupsTabbedPanel.CssClass = "ms-hide";
		}
		if (sourcesRadio.Checked)
		{
			sourcesTabbedPanel.CssClass = "discovery-default";
		}
		else
		{
			sourcesTabbedPanel.CssClass = "ms-hide";
		}
		if (DiscoveryType == DiscoveryTypeOption.DlpType)
		{
			btnSourceAddMailbox.CssClass = "ms-hide";
		}
		if (DiscoveryType != DiscoveryTypeOption.DlpType)
		{
			HandleNewSources(isAllContent: true, allCaseContentRadio.Checked);
		}
		HandleNewSources(isAllContent: false, sourcesRadio.Checked);
		Case current = Case.Current;
		existingGroups = new Dictionary<CheckBox, int>();
		if (DiscoveryType != DiscoveryTypeOption.DlpType)
		{
			foreach (SourceGroup sourceGroup in current.SourceGroups)
			{
				Panel panel = new Panel();
				panel.CssClass = "discovery-tabbed-panel";
				CheckBox checkBox = new CheckBox();
				if (!((Control)(object)this).Page.IsPostBack && SourceManagementType.SourceGroup == type && selectedSources.Contains(sourceGroup.ItemId))
				{
					checkBox.Checked = true;
				}
				HtmlAnchor htmlAnchor = new HtmlAnchor();
				htmlAnchor.HRef = sourceGroup.Item.Web.Url + "/" + sourceGroup.Item.ParentList.Forms[(PAGETYPE)4].Url + "?ID=" + sourceGroup.ItemId.ToString(CultureInfo.InvariantCulture);
				htmlAnchor.Target = "_blank";
				htmlAnchor.InnerText = sourceGroup.Name;
				panel.Controls.Add(checkBox);
				panel.Controls.Add(htmlAnchor);
				existingGroups[checkBox] = sourceGroup.ItemId;
				sourceGroupsTabbedPanel.Controls.Add(panel);
			}
		}
		existingSources = new Dictionary<CheckBox, int>();
		foreach (Source source in current.Sources)
		{
			Panel panel2 = new Panel();
			panel2.CssClass = "discovery-tabbed-panel";
			CheckBox checkBox2 = new CheckBox();
			panel2.Controls.Add(checkBox2);
			if (!((Control)(object)this).Page.IsPostBack && SourceManagementType.Source == type && selectedSources.Contains(source.ItemId))
			{
				checkBox2.Checked = true;
			}
			HtmlAnchor htmlAnchor2 = new HtmlAnchor();
			htmlAnchor2.HRef = source.Item.Web.Url + "/" + source.Item.ParentList.Forms[(PAGETYPE)4].Url + "?ID=" + source.ItemId.ToString(CultureInfo.InvariantCulture);
			htmlAnchor2.Target = "_blank";
			htmlAnchor2.InnerText = source.Name;
			panel2.Controls.Add(htmlAnchor2);
			existingSources[checkBox2] = source.ItemId;
			sourcesPanel.Controls.Add(panel2);
		}
		existingSearchEverythingOptions = new Dictionary<CheckBox, int>();
		if (DiscoveryType == DiscoveryTypeOption.DlpType)
		{
			string checkBoxTextForSearchEverything = GetCheckBoxTextForSearchEverything(SearchEverythingOptions.Sharepoint);
			if (!string.IsNullOrWhiteSpace(checkBoxTextForSearchEverything))
			{
				CheckBox checkBox3 = new CheckBox();
				checkBox3.Text = checkBoxTextForSearchEverything;
				if (searchEverythingRadio.Checked)
				{
					checkBox3.Checked = true;
				}
				existingSearchEverythingOptions[checkBox3] = 2;
			}
		}
		else
		{
			foreach (int value in Enum.GetValues(typeof(SearchEverythingOptions)))
			{
				string checkBoxTextForSearchEverything2 = GetCheckBoxTextForSearchEverything((SearchEverythingOptions)value);
				if (!string.IsNullOrWhiteSpace(checkBoxTextForSearchEverything2))
				{
					Panel panel3 = new Panel();
					panel3.CssClass = "discovery-tabbed-panel";
					CheckBox checkBox4 = new CheckBox();
					checkBox4.Text = checkBoxTextForSearchEverything2;
					if (!((Control)(object)this).Page.IsPostBack && SourceManagementType.SearchEverything == type && selectedSources.Contains(value))
					{
						checkBox4.Checked = true;
					}
					existingSearchEverythingOptions[checkBox4] = value;
					panel3.Controls.Add(checkBox4);
					searchEverythingPanel.Controls.Add(panel3);
				}
			}
		}
		okButton.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAddSourcesDialogOKButtonText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		okButton.Click += OkButton_Click;
		((LayoutsPageBase)this).OnLoad(e);
	}

	private static string GetCheckBoxTextForSearchEverything(SearchEverythingOptions searchEverythingOption)
	{
		return searchEverythingOption switch
		{
			SearchEverythingOptions.Exchange => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySearchEverythingExchangeText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), 
			SearchEverythingOptions.Sharepoint => SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySearchEverythingSharepointText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), 
			_ => null, 
		};
	}

	private void ParseQueryString(out List<int> selectedSources, out SourceManagementType type)
	{
		selectedSources = new List<int>();
		type = SourceManagementType.AllContent;
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["selectedIds"]))
		{
			string[] array = ((Page)this).Request.QueryString["selectedIds"].Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string s in array2)
			{
				if (int.TryParse(s, out var result))
				{
					selectedSources.Add(result);
				}
			}
		}
		searchEverythingContainer.Visible = false;
		if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["enableSearchEverything"]) && bool.TryParse(((Page)this).Request.QueryString["enableSearchEverything"], out var result2))
		{
			searchEverythingContainer.Visible = result2;
		}
		if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["selectionType"]) && int.TryParse(((Page)this).Request.QueryString["selectionType"], out var result3))
		{
			type = (SourceManagementType)result3;
		}
		switch (type)
		{
		case SourceManagementType.AllContent:
			allCaseContentRadio.Checked = true;
			break;
		case SourceManagementType.SourceGroup:
			discoverySetsRadio.Checked = true;
			break;
		case SourceManagementType.Source:
			sourcesRadio.Checked = true;
			break;
		case SourceManagementType.SearchEverything:
			searchEverythingRadio.Checked = true;
			break;
		}
	}

	private void OkButton_Click(object sender, EventArgs e)
	{
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		bool flag2 = false;
		bool flag3 = false;
		SourceManagementType sourceManagement;
		Dictionary<CheckBox, int> dictionary;
		if (sourcesRadio.Checked)
		{
			sourceManagement = SourceManagementType.Source;
			dictionary = existingSources;
			flag2 = true;
			flag3 = false;
		}
		else if (allCaseContentRadio.Checked)
		{
			sourceManagement = SourceManagementType.AllContent;
			dictionary = new Dictionary<CheckBox, int>();
			flag2 = true;
			flag3 = true;
		}
		else if (searchEverythingRadio.Checked)
		{
			sourceManagement = SourceManagementType.SearchEverything;
			dictionary = existingSearchEverythingOptions;
		}
		else
		{
			sourceManagement = SourceManagementType.SourceGroup;
			dictionary = existingGroups;
		}
		if (flag2)
		{
			if (!ValidateControls(flag3, out var hasUnvalidatedRootSite))
			{
				return;
			}
			if (hasUnvalidatedRootSite)
			{
				DisplayConfirmation();
				return;
			}
			Case current = Case.Current;
			List<DiscoverySourceAdder> list = ((!flag3) ? newSourceSourceControls : newSourceControls);
			foreach (DiscoverySourceAdder item in list)
			{
				if (string.IsNullOrEmpty(item.Value))
				{
					continue;
				}
				if (item.IsLocation)
				{
					Source source = item.CreateLocation(current);
					source.Update();
					if (flag)
					{
						stringBuilder.Append(',');
					}
					else
					{
						flag = true;
					}
					stringBuilder.Append(source.ItemId.ToString(CultureInfo.InvariantCulture));
					continue;
				}
				IList<int> list2 = current.CreateMailboxesFromSourceValidation(item.SourceValidator, createCustodians: true, !DiscoveryHelper.IsFlightedFeatureEnabled(DiscoveryHelper.FlightedFeatures.DisableGroupMembershipExpansion));
				foreach (int item2 in list2)
				{
					if (flag)
					{
						stringBuilder.Append(',');
					}
					else
					{
						flag = true;
					}
					stringBuilder.Append(item2.ToString(CultureInfo.InvariantCulture));
				}
			}
		}
		foreach (CheckBox key in dictionary.Keys)
		{
			if (key.Checked)
			{
				if (flag)
				{
					stringBuilder.Append(',');
				}
				else
				{
					flag = true;
				}
				stringBuilder.Append(dictionary[key].ToString(CultureInfo.InvariantCulture));
			}
		}
		CloseForm(stringBuilder.ToString(), sourceManagement);
	}

	private bool ValidateControls(bool isAllContent, out bool hasUnvalidatedRootSite)
	{
		hasUnvalidatedRootSite = false;
		List<DiscoverySourceAdder> list = ((!isAllContent) ? newSourceSourceControls : newSourceControls);
		bool flag = true && ((Page)this).IsValid;
		foreach (DiscoverySourceAdder item in list)
		{
			flag = item.IsValid && flag;
			if (item.IsLocation && !item.PreviouslyValidated && item.IsTopLevelSiteCollection)
			{
				hasUnvalidatedRootSite = true;
			}
		}
		return flag;
	}

	private void DisplayConfirmation()
	{
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__confirmDialog", "function confirmSave()\r\n                {\r\n                    if (confirm('" + SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryRootSiteWithManagedPathsConfirmation;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + "'))\r\n                    {\r\n                        var element = document.getElementById('" + okButton.ClientID + "');\r\n                        element.click();\r\n                    }\r\n                }\r\n                confirmSave();");
	}

	private void CloseForm(string selectedIds, SourceManagementType sourceManagement)
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "EDiscovery.SourcePickerControl.js", false);
		Page page = ((Control)(object)this).Page;
		Type type = ((Control)(object)this).Page.GetType();
		string[] array = new string[5] { "var closeCurrentDialog = function() \r\n                    {   var results = {};\r\n                        results['selectedIds'] = '", selectedIds, "';\r\n                        results['selectionType'] = '", null, null };
		int num = (int)sourceManagement;
		array[3] = num.ToString(CultureInfo.InvariantCulture);
		array[4] = "';\r\n                    results['idsControlId'] = (SP.UI.ModalDialog.get_childDialog().get_args())['idsControlId'];\r\n                    results['selectionControlId'] = (SP.UI.ModalDialog.get_childDialog().get_args())['selectionControlId'];\r\n                    results['updatePanelId'] = (SP.UI.ModalDialog.get_childDialog().get_args())['updatePanelId'];\r\n                    SP.UI.ModalDialog.get_childDialog().set_returnValue(results);\r\n                    SP.UI.ModalDialog.get_childDialog().close(SP.UI.DialogResult.OK);\r\n                }\r\n                ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');";
		SPPageContentManager.RegisterStartupScript(page, type, "__closeCurrentDialog", string.Concat(array));
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		CssRegistration.Register("EDiscovery.css");
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "EDiscovery.SourcePickerControl.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "EDiscovery.SourceAdderControl.js", false);
		string text = "EDiscoveryEnsureSourcePickerControl";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, GetJavascriptBlock());
		}
	}

	private string GetJavascriptBlock()
	{
		return "function loadEDiscovery()\r\n            {\r\n                EnsureScript('EDiscovery.SourcePickerControl.js', typeof(EDiscovery), null);\r\n                EnsureScript('EDiscovery.SourceAdderControl.js', typeof(EDiscovery), null);\r\n                EnsureScript('SP.js', TypeofFullName('SP.BaseType'), null);\r\n            }\r\n            _spBodyOnLoadFunctionNames.push('loadEDiscovery');\r\n\r\n            function showPanels(buttonClick)\r\n            {\r\n                var allSources = $get('" + allContentPanel.ClientID + "');\r\n                var discoverySets = $get('" + sourceGroupsTabbedPanel.ClientID + "');\r\n                var sources = $get('" + sourcesTabbedPanel.ClientID + "');\r\n                var searchEverything = $get('" + searchEverythingPanel.ClientID + "');\r\n                allSources.setAttribute('class', 'ms-hide');\r\n                discoverySets.setAttribute('class', 'ms-hide');\r\n                sources.setAttribute('class', 'ms-hide');\r\n                \r\n                if(searchEverything != null)\r\n                {\r\n                    searchEverything.setAttribute('class', 'ms-hide');\r\n                }\r\n\r\n                if (buttonClick == 0)\r\n                {\r\n                    allSources.setAttribute('class', '');\r\n                }\r\n                else if (buttonClick == 1)\r\n                {\r\n                    discoverySets.setAttribute('class', '');\r\n                }\r\n                else if (buttonClick == 2)\r\n                {\r\n                    sources.setAttribute('class', '');\r\n                }\r\n                else if (buttonClick == 3)\r\n                {\r\n                    searchEverything.setAttribute('class', '');\r\n                }\r\n                else if (buttonClick == 4)\r\n                {\r\n                    searchEverything.setAttribute('class', 'ms-hide');\r\n                }\r\n\r\n                var childDialog = window.top.g_childDialog;\r\n                if(childDialog)\r\n                {\r\n                    childDialog.autoSize();\r\n                }\r\n            }";
	}
}
