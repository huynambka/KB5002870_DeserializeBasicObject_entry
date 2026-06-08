using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TimelineDataSourceToolPart : ToolPart, IDisposable
{
	private struct WebPartSourceInfo
	{
		internal string Title { get; set; }

		internal string Id { get; set; }
	}

	private const string _invalidUrl = "InvalidUrl";

	private const string _invalidTypeOrSource = "InvalidTypeOrSource";

	private const string _validateUrlId = "ValidateUrl";

	private const string ToolPartQualifier = "TimelineDataSourceToolPart";

	private SPTimelineWebPart _timelineWebPart;

	private SPWeb _currentWeb;

	private SPSite _currentSiteCollection;

	private SPSite _temporarySiteCollection;

	private static readonly Guid TaskListFeatureUid = new Guid("F9CE21F8-F437-4f7e-8BC6-946378C850F0");

	private string toolPartTitle = WebPartPageResource.GetString("Timeline_DataSource_ToolPart_Title");

	private Label dataSourceHint;

	private string dataSourceHintString = WebPartPageResource.GetString("Timeline_DataSource_ToolPart_Hint");

	private Label pageAddressLabel;

	private TextBox pageAddressTextBox;

	private string pageAddressTitle = WebPartPageResource.GetString("Timeline_DataSource_PageURL_Label");

	private string pageAddressDescription = WebPartPageResource.GetString("Timeline_DataSource_PageURL_Descr");

	private Label validAddressMessage;

	private LinkButton validatePageAddress;

	private Label typeLabel;

	private DropDownList typeDropDown;

	private string typeTitle = WebPartPageResource.GetString("Timeline_DataSource_Type_Label");

	private string typeDescription = WebPartPageResource.GetString("Timeline_DataSource_Type_Descr");

	private Label sourceLabel;

	private DropDownList sourceDropDown;

	private string sourceTitle = WebPartPageResource.GetString("Timeline_DataSource_Source_Label");

	private string sourceDescription = WebPartPageResource.GetString("Timeline_DataSource_Source_Descr");

	private Label viewNameLabel;

	private DropDownList viewNameDropdown;

	private string viewNameTitle = WebPartPageResource.GetString("Timeline_DataSource_ToolPart_ViewName_Label");

	private string viewNameDescription = WebPartPageResource.GetString("Timeline_DataSource_ToolPart_ViewName_Desc");

	private bool m_Disposed;

	public SPWeb CurrentWeb
	{
		get
		{
			if (_currentWeb == null)
			{
				_currentWeb = CurrentSiteCollection.OpenWeb();
			}
			return _currentWeb;
		}
		set
		{
			_currentWeb = value;
		}
	}

	public SPSite CurrentSiteCollection
	{
		get
		{
			if (_currentSiteCollection == null)
			{
				_currentSiteCollection = new SPSite(GetStoredPageAddress());
			}
			return _currentSiteCollection;
		}
		set
		{
			_currentSiteCollection = value;
		}
	}

	public List<SPList> TaskLists => (from list in CurrentWeb.Lists.OfType<SPList>()
		where list.TemplateFeatureId == TaskListFeatureUid
		select list).ToList();

	private List<WebPartSourceInfo> WebPartSources
	{
		get
		{
			List<WebPartSourceInfo> list = new List<WebPartSourceInfo>();
			string address = pageAddressTextBox.Text;
			if (IsAddressValid(ref address))
			{
				pageAddressTextBox.Text = address;
				WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(Page);
				foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in currentWebPartManager.WebParts)
				{
					if (webPart is ITimelineDataProvider)
					{
						list.Add(new WebPartSourceInfo
						{
							Title = webPart.DisplayTitle,
							Id = webPart.ID
						});
					}
				}
			}
			return list;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		Title = toolPartTitle;
		_timelineWebPart = base.ParentToolPane.SelectedWebPart as SPTimelineWebPart;
		if (_timelineWebPart == null)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("TATWebpart_ParentToolPane_Error"));
		}
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (Page.IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("SecurityValidationTimedOut"));
		}
		base.OnLoad(e);
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void ApplyChanges()
	{
		string address = pageAddressTextBox.Text;
		if (IsAddressValid(ref address))
		{
			pageAddressTextBox.Text = address;
			if (AreTypeAndSourceValid())
			{
				_timelineWebPart.PageAddress = pageAddressTextBox.Text;
				if (Context != null)
				{
					Uri contextUri = SPAlternateUrl.ContextUri;
					string leftPart = contextUri.GetLeftPart(UriPartial.Authority);
					if (_timelineWebPart.PageAddress.StartsWith(leftPart, StringComparison.OrdinalIgnoreCase))
					{
						_timelineWebPart.PageAddress = pageAddressTextBox.Text.Substring(leftPart.Length);
					}
				}
				_timelineWebPart.TypeSelection = typeDropDown.SelectedValue;
				_timelineWebPart.SourceSelection = sourceDropDown.SelectedValue;
				validAddressMessage.Visible = false;
				if (!string.IsNullOrEmpty(viewNameDropdown.SelectedValue))
				{
					_timelineWebPart.ViewName = viewNameDropdown.SelectedValue;
				}
				ApplyDataSourceSelections();
				base.ApplyChanges();
			}
			else
			{
				if (!string.IsNullOrEmpty(typeDropDown.SelectedValue))
				{
					DisplayAddressErrorMessage("InvalidTypeOrSource");
					RefreshTypeAndSourceDropDowns(addBlankOption: true);
					throw new WebPartPageUserException();
				}
				base.ApplyChanges();
			}
		}
		else
		{
			if (!string.IsNullOrEmpty(pageAddressTextBox.Text))
			{
				DisplayAddressErrorMessage("InvalidUrl");
				throw new WebPartPageUserException();
			}
			base.ApplyChanges();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		CreateToolPartControls();
		base.CreateChildControls();
	}

	private void CreateToolPartControls()
	{
		Table table = new Table();
		TableRow row = TimelineToolPartUtilities.CreateLabelRow(ref dataSourceHint, dataSourceHintString, null, hidden: false);
		TableRow row2 = TimelineToolPartUtilities.CreateLabelRow(ref pageAddressLabel, pageAddressTitle, pageAddressDescription, hidden: false);
		TableRow row3 = TimelineToolPartUtilities.CreateTextBoxRow(ref pageAddressTextBox, "PageAddressTextBox", pageAddressDescription, GetStoredPageAddress(), multiline: false, "TimelineDataSourceToolPart");
		TableRow row4 = TimelineToolPartUtilities.CreateLabelRow(ref validAddressMessage, "", null, hidden: true);
		TableRow row5 = TimelineToolPartUtilities.CreateLinkButtonRow(ref validatePageAddress, WebPartPageResource.GetString("Timeline_DataSource_ValidateURL_Button_Label"), WebPartPageResource.GetString("Timeline_DataSource_ValidateURL_Button_Description"), validatePageAddress_OnClientClick, "ValidateUrl");
		TableRow row6 = TimelineToolPartUtilities.CreateLabelRow(ref typeLabel, typeTitle, typeDescription, hidden: false);
		TableRow row7 = TimelineToolPartUtilities.CreateDropdownRow(ref typeDropDown, "TypeDropDown", typeDescription, "TimelineDataSourceToolPart", typeDropDown_SelectedIndexChanged, hidden: false);
		RefreshTypeDropDown(addBlankOption: false);
		SelectStartingValue(typeDropDown, _timelineWebPart.TypeSelection);
		TableRow row8 = TimelineToolPartUtilities.CreateLabelRow(ref sourceLabel, sourceTitle, sourceDescription, hidden: false);
		TableRow row9 = TimelineToolPartUtilities.CreateDropdownRow(ref sourceDropDown, "SourceDropDown", sourceDescription, "TimelineDataSourceToolPart", sourceDropDown_SelectedIndexChanged, hidden: false);
		RefreshSourcesDropDown(addBlankOption: false);
		SelectStartingValue(sourceDropDown, _timelineWebPart.SourceSelection);
		TableRow row10 = TimelineToolPartUtilities.CreateLabelRow(ref viewNameLabel, viewNameTitle, viewNameDescription, hidden: true);
		TableRow row11 = TimelineToolPartUtilities.CreateDropdownRow(ref viewNameDropdown, "ViewNameDropDown", viewNameDescription, "TimelineDataSourceToolPart", null, hidden: true);
		RefreshViewDropDown();
		SelectStartingValue(viewNameDropdown, _timelineWebPart.ViewName);
		table.Rows.Add(row);
		table.Rows.Add(row2);
		table.Rows.Add(row3);
		table.Rows.Add(row4);
		table.Rows.Add(row5);
		table.Rows.Add(row6);
		table.Rows.Add(row7);
		table.Rows.Add(row8);
		table.Rows.Add(row9);
		table.Rows.Add(row10);
		table.Rows.Add(row11);
		Controls.Add(table);
	}

	private void SelectStartingValue(DropDownList dropDownControl, string startingValue)
	{
		bool flag = false;
		foreach (ListItem item in dropDownControl.Items)
		{
			if (item.Value == startingValue)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			startingValue = string.Empty;
		}
		if (!string.IsNullOrEmpty(startingValue))
		{
			dropDownControl.SelectedValue = startingValue;
		}
	}

	private string GetStoredPageAddress()
	{
		string address = _timelineWebPart.PageAddress;
		if (Context != null)
		{
			if (!string.IsNullOrEmpty(address) && Uri.IsWellFormedUriString(address, UriKind.Relative))
			{
				Uri contextUri = SPAlternateUrl.ContextUri;
				string leftPart = contextUri.GetLeftPart(UriPartial.Authority);
				address = leftPart + address;
			}
			if (string.IsNullOrEmpty(address) || !IsAddressValid(ref address))
			{
				address = SPAlternateUrl.GetOriginalUriFromRequest(Context.Request).ToString();
			}
		}
		return address;
	}

	private void AddTypesToDropdown()
	{
		if (TaskLists.Count > 0)
		{
			typeDropDown.Items.Add(new ListItem(WebPartPageResource.GetString("Timeline_DataSource_Type_List"), SPTimelineWebPart.TimelineTypeTaskList));
		}
		if (WebPartSources.Count > 0)
		{
			typeDropDown.Items.Add(new ListItem(WebPartPageResource.GetString("Timeline_DataSource_Type_Webpart"), SPTimelineWebPart.TimelineTypeConnected));
		}
	}

	private List<WebPartSourceInfo> GetWebPartSources()
	{
		if (typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeConnected)
		{
			return WebPartSources;
		}
		return new List<WebPartSourceInfo>();
	}

	protected void RefreshTypeAndSourceDropDowns(bool addBlankOption)
	{
		RefreshTypeDropDown(addBlankOption);
		RefreshSourcesDropDown(addBlankOption);
		RefreshViewDropDown();
		typeDropDown.Enabled = true;
		sourceDropDown.Enabled = true;
	}

	protected void RefreshTypeDropDown(bool addBlankOption)
	{
		typeDropDown.Items.Clear();
		if (addBlankOption)
		{
			typeDropDown.Items.Add("");
		}
		AddTypesToDropdown();
	}

	protected void RefreshSourcesDropDown(bool addBlankOption)
	{
		if (typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeConnected)
		{
			List<WebPartSourceInfo> webPartSources = GetWebPartSources();
			sourceDropDown.Items.Clear();
			if (addBlankOption)
			{
				sourceDropDown.Items.Add("");
			}
			{
				foreach (WebPartSourceInfo item in webPartSources)
				{
					sourceDropDown.Items.Add(new ListItem(item.Title, item.Id));
					if (item.Id == _timelineWebPart.SourceSelection)
					{
						sourceDropDown.SelectedValue = item.Id;
					}
				}
				return;
			}
		}
		sourceDropDown.Items.Clear();
		if (addBlankOption)
		{
			sourceDropDown.Items.Add("");
		}
		PopulateSourceDropDownWithLists();
	}

	protected void PopulateSourceDropDownWithLists()
	{
		TaskLists.ForEach(delegate(SPList list)
		{
			string text = CurrentWeb.Title + " - " + list.Title;
			string text2 = list.ID.ToString(null, CultureInfo.InvariantCulture);
			sourceDropDown.Items.Add(new ListItem(text, text2));
			if (text2 == _timelineWebPart.SourceSelection)
			{
				sourceDropDown.SelectedValue = text2;
			}
		});
	}

	protected void DisplayAddressErrorMessage(string errorType)
	{
		validAddressMessage.ForeColor = Color.Red;
		if (errorType == "InvalidUrl")
		{
			validAddressMessage.Text = WebPartPageResource.GetString("Timeline_DataSource_PageURL_Error");
		}
		else
		{
			validAddressMessage.Text = WebPartPageResource.GetString("Timeline_DataSource_TypeOrSource_Error");
		}
		validAddressMessage.Visible = true;
		typeDropDown.Enabled = false;
		sourceDropDown.Enabled = false;
	}

	protected bool AreTypeAndSourceValid()
	{
		if (typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeTaskList)
		{
			return GetListFromSelection() != null;
		}
		if (typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeConnected)
		{
			foreach (WebPartSourceInfo webPartSource in WebPartSources)
			{
				if (sourceDropDown.SelectedValue == webPartSource.Id)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected bool IsAddressValid(ref string address)
	{
		try
		{
			if (!SPSite.ValidateDomainCompatibility(address, SPAlternateUrl.ContextUri.AbsoluteUri))
			{
				return false;
			}
			_temporarySiteCollection = new SPSite(address);
			SPWeb sPWeb = _temporarySiteCollection.OpenWeb();
			if (sPWeb.DoesUserHavePermissions(SPBasePermissions.ViewPages))
			{
				CurrentSiteCollection = _temporarySiteCollection;
				CurrentWeb = sPWeb;
				address = CurrentWeb.Url;
				return true;
			}
			return false;
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (FileNotFoundException)
		{
			return false;
		}
		catch (UriFormatException)
		{
			return false;
		}
	}

	protected void RefreshViewDropDown()
	{
		RefreshViewDropDown(viewNameDropdown, _timelineWebPart.ViewName, GetViewNames());
		viewNameLabel.Visible = true;
		viewNameDropdown.Visible = true;
	}

	internal static void RefreshViewDropDown(DropDownList viewNameDropdown, string startingValue, List<string> viewNames)
	{
		viewNameDropdown.Items.Clear();
		bool flag = false;
		foreach (string viewName in viewNames)
		{
			viewNameDropdown.Items.Add(viewName);
			if (viewName == startingValue)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			startingValue = string.Empty;
		}
		viewNameDropdown.SelectedValue = startingValue;
	}

	protected void ApplyDataSourceSelections()
	{
		if (typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeTaskList)
		{
			_timelineWebPart.TimelineType = SPTimelineWebPart.TimelineTypeTaskList;
			_timelineWebPart.CurrentTaskListWebAddress = pageAddressTextBox.Text;
			SetUpListConnection();
		}
		else
		{
			_timelineWebPart.TimelineType = SPTimelineWebPart.TimelineTypeConnected;
			SetUpWebPartConnection();
		}
	}

	protected void SetUpListConnection()
	{
		if (!string.IsNullOrEmpty(sourceDropDown.SelectedItem.Value))
		{
			_timelineWebPart.ListId = sourceDropDown.SelectedItem.Value;
			return;
		}
		throw new WebPartPageUserException();
	}

	protected void SetUpWebPartConnection()
	{
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(Page);
		WebPart webPart = null;
		WebPart webPart2 = null;
		bool flag = false;
		bool flag2 = false;
		foreach (System.Web.UI.WebControls.WebParts.WebPart webPart5 in currentWebPartManager.WebParts)
		{
			WebPart webPart4 = webPart5 as WebPart;
			if (!flag && webPart5 is SPTimelineWebPart)
			{
				webPart = webPart4;
				if (webPart.ConnectionID == Guid.Empty)
				{
					webPart.ConnectionID = Guid.NewGuid();
				}
				flag = true;
			}
			if (!flag2 && webPart5.ID == sourceDropDown.SelectedValue)
			{
				webPart2 = webPart4;
				if (webPart2.ConnectionID == Guid.Empty)
				{
					webPart2.ConnectionID = Guid.NewGuid();
				}
				flag2 = true;
			}
		}
		if (!flag || !flag2)
		{
			throw new InvalidOperationException();
		}
		ProviderConnectionPointCollection providerConnectionPoints = currentWebPartManager.GetProviderConnectionPoints(webPart2);
		ProviderConnectionPoint providerConnectionPoint = null;
		foreach (ProviderConnectionPoint item in providerConnectionPoints)
		{
			if (item.InterfaceType == typeof(ITimelineDataProvider))
			{
				providerConnectionPoint = item;
				break;
			}
		}
		ConsumerConnectionPointCollection consumerConnectionPoints = currentWebPartManager.GetConsumerConnectionPoints(webPart);
		ConsumerConnectionPoint consumerConnectionPoint = null;
		foreach (ConsumerConnectionPoint item2 in consumerConnectionPoints)
		{
			if (item2.InterfaceType == typeof(ITimelineDataProvider))
			{
				consumerConnectionPoint = item2;
				break;
			}
		}
		WebPartConnectionCollection connections = currentWebPartManager.Connections;
		foreach (WebPartConnection item3 in connections)
		{
			if (item3.ConsumerID == webPart.ID)
			{
				currentWebPartManager.DisconnectWebParts(item3);
			}
		}
		currentWebPartManager.ConnectWebParts(webPart2, providerConnectionPoint, webPart, consumerConnectionPoint);
	}

	protected void typeDropDown_SelectedIndexChanged(object sender, EventArgs e)
	{
		RefreshSourcesDropDown(addBlankOption: false);
		if (typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeTaskList)
		{
			RefreshViewDropDown();
			return;
		}
		viewNameLabel.Visible = false;
		viewNameDropdown.Visible = false;
	}

	protected void sourceDropDown_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (typeDropDown.SelectedValue == SPTimelineWebPart.TimelineTypeTaskList)
		{
			RefreshViewDropDown();
		}
	}

	protected void validatePageAddress_OnClientClick(object sender, EventArgs e)
	{
		string address = pageAddressTextBox.Text;
		if (IsAddressValid(ref address))
		{
			pageAddressTextBox.Text = address;
			validAddressMessage.ForeColor = Color.LimeGreen;
			validAddressMessage.Text = WebPartPageResource.GetString("Timeline_DataSource_PageURL_Valid");
			validAddressMessage.Visible = true;
			RefreshTypeAndSourceDropDowns(addBlankOption: false);
		}
		else
		{
			DisplayAddressErrorMessage("InvalidUrl");
		}
	}

	private SPList GetListFromSelection()
	{
		SPList retVal = null;
		TaskLists.ForEach(delegate(SPList list)
		{
			if (sourceDropDown.SelectedValue == list.ID.ToString())
			{
				retVal = list;
			}
		});
		return retVal;
	}

	private List<string> GetViewNames()
	{
		SPList sPList = GetListFromSelection();
		if (sPList == null && !string.IsNullOrEmpty(_timelineWebPart.ListId))
		{
			sPList = _timelineWebPart.GetList(_timelineWebPart.ListId);
		}
		return GetViewNames(sPList);
	}

	internal static List<string> GetViewNames(SPList list)
	{
		List<string> list2 = new List<string>();
		if (list != null)
		{
			SPFolder rootFolder = list.RootFolder;
			if (rootFolder == null || !rootFolder.Exists)
			{
				return list2;
			}
			foreach (string key in rootFolder.Properties.Keys)
			{
				if (key.StartsWith("Timeline_", StringComparison.OrdinalIgnoreCase))
				{
					string value = rootFolder.Properties[key].ToString();
					if (!string.IsNullOrEmpty(value))
					{
						string item = key.Substring("Timeline_".Length);
						list2.Add(item);
					}
				}
			}
			if (list2.Count == 0)
			{
				list2.Add(WebPartPageResource.GetString("Timeline_List_DefaultViewName"));
			}
		}
		list2.Sort();
		return list2;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed override void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected virtual void Dispose(bool disposing)
	{
		if (m_Disposed)
		{
			return;
		}
		if (disposing)
		{
			if (_currentWeb != null)
			{
				_currentWeb.Dispose();
				_currentWeb = null;
			}
			if (_currentSiteCollection != null)
			{
				_currentSiteCollection.Dispose();
				_currentSiteCollection = null;
			}
			if (_temporarySiteCollection != null)
			{
				_temporarySiteCollection.Dispose();
				_temporarySiteCollection = null;
			}
		}
		m_Disposed = true;
	}
}
