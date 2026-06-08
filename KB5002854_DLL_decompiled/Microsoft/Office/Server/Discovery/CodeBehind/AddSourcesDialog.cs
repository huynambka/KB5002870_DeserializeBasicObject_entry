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

public class AddSourcesDialog : LayoutsPageBase
{
	private const int DefaultFieldCount = 3;

	internal const char ResultDelimiter = ',';

	internal const string SelectedIdsKey = "selectedIds";

	internal const string SelectionTypeKey = "selectionType";

	internal const string PropertyBagKey = "propertyBag";

	internal const string SearchEverythingOptionKey = "enableSearchEverything";

	private const string MailboxViewState = "mailboxInputs";

	private const string LocationViewState = "locationInputs";

	private const string MailboxConstId = "MAIL__";

	private const string LocationConstId = "LOCATION__";

	private const string PeopleConstId = "PEOPLE__";

	private const string SourceIdAttribute = "sourceId";

	protected Button okButton;

	protected Literal dialogTitle;

	protected Literal mailboxesTitle;

	protected Literal mailboxesDescription;

	protected Literal locationsTitle;

	protected Literal locationsDescription;

	protected HiddenField hdnMailboxAdd;

	protected HiddenField hdnLocationAdd;

	protected PlaceHolder mailboxSources;

	protected PlaceHolder locationSources;

	protected LinkButton mailboxAddButton;

	protected LinkButton locationAddButton;

	protected internal HtmlContainerControl mailboxDiv;

	private List<DiscoverySourceAdder> mailboxControls;

	private List<DiscoverySourceAdder> locationSourceControls;

	private Case parentCase;

	private Dictionary<CheckBox, int> existingMailboxes;

	private Dictionary<CheckBox, int> existingLocations;

	private bool IsTimeBasedHold
	{
		get
		{
			if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["propertyBag"]))
			{
				string text = ((Page)this).Request.QueryString["propertyBag"];
				string[] array = text.Split('~');
				for (int i = 0; i < array.Length; i += 2)
				{
					if (array[i].Equals("tbhKey"))
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4);
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	private bool AddSelectedSources(Table sourceTable, List<Source> sources, Dictionary<CheckBox, int> existingSources, List<int> selectedSources, bool focused)
	{
		foreach (Source source in sources)
		{
			if (selectedSources.Contains(source.ItemId))
			{
				CheckBox checkBox = new CheckBox();
				if (!((Control)(object)this).Page.IsPostBack)
				{
					checkBox.Checked = true;
				}
				checkBox.ToolTip = SPHttpUtility.HtmlEncode(source.DisplayId);
				checkBox.Attributes["sourceId"] = source.ItemId.ToString(CultureInfo.InvariantCulture);
				TableRow tableRow = new TableRow();
				existingSources.Add(checkBox, source.ItemId);
				TableCell tableCell = new TableCell();
				HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
				htmlGenericControl.Attributes["class"] = "discovery-addsource-checkbox";
				htmlGenericControl.Controls.Add(checkBox);
				tableCell.Controls.Add(htmlGenericControl);
				HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("span");
				htmlGenericControl2.InnerText = source.Name;
				tableCell.Controls.Add(htmlGenericControl2);
				tableRow.Cells.Add(tableCell);
				sourceTable.Rows.Add(tableRow);
				if (!focused)
				{
					checkBox.Focus();
					focused = true;
				}
			}
		}
		return focused;
	}

	private bool AddNewSourceControls(string sourceViewState, string sourceIdConstant, bool isLocation, List<DiscoverySourceAdder> sourceControls, Table sourceTable, bool focused, bool focuseLastSource)
	{
		for (int i = 0; i < (int)((Control)(object)this).ViewState[sourceViewState]; i++)
		{
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			DiscoverySourceAdder discoverySourceAdder = new DiscoverySourceAdder();
			discoverySourceAdder.ClientIDMode = ClientIDMode.Static;
			discoverySourceAdder.ID = sourceIdConstant + i.ToString(CultureInfo.InvariantCulture);
			discoverySourceAdder.IsLocation = isLocation;
			discoverySourceAdder.OnlyValidateHoldableSources = IsTimeBasedHold;
			tableCell.Controls.Add(discoverySourceAdder);
			sourceControls.Add(discoverySourceAdder);
			tableRow.Cells.Add(tableCell);
			sourceTable.Rows.Add(tableRow);
			if (!focused)
			{
				discoverySourceAdder.Focus();
				focused = true;
			}
			if (focuseLastSource && i == (int)((Control)(object)this).ViewState[sourceViewState] - 1)
			{
				discoverySourceAdder.Focus();
			}
		}
		return focused;
	}

	protected override void OnLoad(EventArgs e)
	{
		dialogTitle.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAddSourcesDialogTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		mailboxesTitle.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAddSourcesMailboxesHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		mailboxesDescription.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAddSourcesMailboxesDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		locationsTitle.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAddSourcesLocationsHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		locationsDescription.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAddSourcesLocationsDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		mailboxAddButton.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAddNewMailbox;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		mailboxAddButton.OnClientClick = "javascript: document.getElementById('" + hdnMailboxAdd.ClientID + "').value = '1'; return true;";
		locationAddButton.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAddNewLocation;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		locationAddButton.OnClientClick = "javascript: document.getElementById('" + hdnLocationAdd.ClientID + "').value = '1'; return true;";
		if (IsTimeBasedHold)
		{
			locationsTitle.Visible = false;
			locationsDescription.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryTBHAddSourcesLocationsDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			mailboxDiv.Attributes["class"] = "ms-hide";
		}
		parentCase = new Case(SPContext.Current.Web);
		GetCurrentSources(out var locations, out var mailboxes);
		List<int> selectedSources = GetSelectedSources();
		existingLocations = new Dictionary<CheckBox, int>();
		existingMailboxes = new Dictionary<CheckBox, int>();
		bool isPostBack = ((Control)(object)this).Page.IsPostBack;
		Table table = new Table();
		mailboxSources.Controls.Add(table);
		isPostBack = AddSelectedSources(table, mailboxes, existingMailboxes, selectedSources, isPostBack);
		bool focuseLastSource = false;
		if (((Control)(object)this).ViewState["mailboxInputs"] == null)
		{
			if (existingMailboxes.Count < 3)
			{
				((Control)(object)this).ViewState["mailboxInputs"] = 3 - existingMailboxes.Count;
			}
			else
			{
				((Control)(object)this).ViewState["mailboxInputs"] = 1;
			}
		}
		if (hdnMailboxAdd.Value == "1")
		{
			((Control)(object)this).ViewState["mailboxInputs"] = (int)((Control)(object)this).ViewState["mailboxInputs"] + 1;
			hdnMailboxAdd.Value = string.Empty;
			focuseLastSource = true;
		}
		mailboxControls = new List<DiscoverySourceAdder>();
		isPostBack = AddNewSourceControls("mailboxInputs", "MAIL__", isLocation: false, mailboxControls, table, isPostBack, focuseLastSource);
		Table table2 = new Table();
		locationSources.Controls.Add(table2);
		isPostBack = AddSelectedSources(table2, locations, existingLocations, selectedSources, isPostBack);
		bool focuseLastSource2 = false;
		if (((Control)(object)this).ViewState["locationInputs"] == null)
		{
			if (existingLocations.Count < 3)
			{
				((Control)(object)this).ViewState["locationInputs"] = 3 - existingLocations.Count;
			}
			else
			{
				((Control)(object)this).ViewState["locationInputs"] = 1;
			}
		}
		if (hdnLocationAdd.Value == "1")
		{
			((Control)(object)this).ViewState["locationInputs"] = (int)((Control)(object)this).ViewState["locationInputs"] + 1;
			hdnLocationAdd.Value = string.Empty;
			focuseLastSource2 = true;
		}
		locationSourceControls = new List<DiscoverySourceAdder>();
		AddNewSourceControls("locationInputs", "LOCATION__", isLocation: true, locationSourceControls, table2, isPostBack, focuseLastSource2);
		okButton.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAddSourcesDialogOKButtonText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		okButton.Click += OkButton_Click;
		((LayoutsPageBase)this).OnLoad(e);
	}

	private List<int> GetSelectedSources()
	{
		List<int> list = new List<int>();
		if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["selectedIds"]))
		{
			string[] array = ((Page)this).Request.QueryString["selectedIds"].Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string s in array2)
			{
				if (int.TryParse(s, out var result))
				{
					list.Add(result);
				}
			}
		}
		return list;
	}

	private void GetCurrentSources(out List<Source> locations, out List<Source> mailboxes)
	{
		locations = new List<Source>();
		mailboxes = new List<Source>();
		foreach (Source source in parentCase.Sources)
		{
			if (source.IsLocation)
			{
				locations.Add(source);
			}
			else
			{
				mailboxes.Add(source);
			}
		}
	}

	internal void OkButton_Click(object sender, EventArgs e)
	{
		if (!ValidateControls(out var hasUnvalidatedRootSite))
		{
			return;
		}
		if (!hasUnvalidatedRootSite)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (CheckBox key in existingLocations.Keys)
			{
				if (key.Checked && !hashSet.Contains(existingLocations[key]))
				{
					hashSet.Add(existingLocations[key]);
				}
			}
			foreach (CheckBox key2 in existingMailboxes.Keys)
			{
				if (key2.Checked && !hashSet.Contains(existingMailboxes[key2]))
				{
					hashSet.Add(existingMailboxes[key2]);
				}
			}
			for (int i = 0; i < mailboxControls.Count; i++)
			{
				DiscoverySourceAdder adder = mailboxControls[i];
				CreateSource(adder, hashSet, isLocation: false);
			}
			for (int j = 0; j < locationSourceControls.Count; j++)
			{
				DiscoverySourceAdder adder2 = locationSourceControls[j];
				CreateSource(adder2, hashSet, isLocation: true);
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (int item in hashSet)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(item.ToString(CultureInfo.InvariantCulture));
			}
			CloseForm(stringBuilder.ToString());
		}
		else
		{
			DisplayConfirmation();
		}
	}

	private void CreateSource(DiscoverySourceAdder adder, HashSet<int> sources, bool isLocation)
	{
		if (string.IsNullOrEmpty(adder.Value))
		{
			return;
		}
		if (isLocation)
		{
			Source source;
			if (adder.WebId != Guid.Empty)
			{
				if (!parentCase.TryGetLocationBySiteIdAndWebId(adder.SiteId, adder.WebId, out source))
				{
					source = adder.CreateLocation(parentCase);
					source.Update();
				}
			}
			else if (!parentCase.TryGetSourceByContainerId(adder.ContainerId, out source))
			{
				source = adder.CreateLocation(parentCase);
				source.Update();
			}
			if (!sources.Contains(source.ItemId))
			{
				sources.Add(source.ItemId);
			}
			return;
		}
		IList<int> list = parentCase.CreateMailboxesFromSourceValidation(adder.SourceValidator, createCustodians: true, expandGroupMembership: true);
		foreach (int item in list)
		{
			if (!sources.Contains(item))
			{
				sources.Add(item);
			}
		}
	}

	private bool ValidateControls(out bool hasUnvalidatedRootSite)
	{
		bool flag = true;
		hasUnvalidatedRootSite = false;
		flag = flag && ((Page)this).IsValid;
		foreach (DiscoverySourceAdder mailboxControl in mailboxControls)
		{
			flag = mailboxControl.IsValid && flag;
		}
		foreach (DiscoverySourceAdder locationSourceControl in locationSourceControls)
		{
			flag = locationSourceControl.IsValid && flag;
			if (locationSourceControl.IsValid && !locationSourceControl.PreviouslyValidated && locationSourceControl.IsTopLevelSiteCollection)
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

	private void CloseForm(string selectedIds)
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "function closeCurrentDialog()\r\n                    {   var results = {};\r\n                        results['selectedIds'] = '" + selectedIds + "'; \r\n                        results['selectionType'] = '2';\r\n                        results['idsControlId'] = (SP.UI.ModalDialog.get_childDialog().get_args())['idsControlId'];\r\n                        results['selectionControlId'] = (SP.UI.ModalDialog.get_childDialog().get_args())['selectionControlId'];\r\n                        results['updatePanelId'] = (SP.UI.ModalDialog.get_childDialog().get_args())['updatePanelId'];\r\n                        SP.UI.ModalDialog.get_childDialog().set_returnValue(results);\r\n                        SP.UI.ModalDialog.get_childDialog().close(SP.UI.DialogResult.OK);\r\n                    }\r\n                    ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');");
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "EDiscovery.SourcePickerControl.js", false);
	}
}
