using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class EventsPage : PJWebPage
{
	protected HtmlInputHidden _operation;

	protected HtmlInputHidden _rowUID;

	protected HtmlInputHidden _rowID;

	protected HtmlInputHidden _eventId;

	protected HtmlInputHidden _eventUId;

	protected XmlGrid _eventsGrid;

	protected XmlGrid _eventHandlersGrid;

	protected Toolbar _toolbar;

	protected EventsDataSet _events;

	protected ToolbarButton _btnAdd;

	protected ToolbarButton _btnDelete;

	protected Label _sourceName;

	protected Label _eventName;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.Events;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!base.PjContext.IsCentralAdmin)
		{
			throw new SPException("GENERAL_ERROR_GENERIC_ACCESS_DENIED_PAGE");
		}
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_EVENTS");
		string text = string.Empty;
		if (((Control)(object)this).Page.Request["id"] != null)
		{
			text = ((Control)(object)this).Page.Request["id"];
		}
		if (_eventsGrid.SelectedRowIDs.Length > 0)
		{
			text = _eventsGrid.SelectedRowIDs[0];
		}
		AddClientIDReferences();
		InitEventsXmlGrid();
		InitToolbar();
		InitEventHandlersXmlGrid();
		RefreshEventHandlersGrid(text);
		if (!string.IsNullOrEmpty(text))
		{
			_btnAdd.Enabled = true;
		}
		LogUserEngagement("Events");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_operation);
		AddClientIDReference(_rowUID);
		AddClientIDReference(_rowID);
		AddClientIDReference(_eventId);
		AddClientIDReference(_eventsGrid);
		AddClientIDReference(_eventHandlersGrid);
		AddClientIDReference(_toolbar);
	}

	private void InitToolbar()
	{
		_btnAdd = new ToolbarButton("btnAdd", PJUtility.GetLocalizedString("ADMIN_EVENTS_ADD_NEW_LBL"), null, "W", PJUtility.PWAImagePath("NewItem.gif"), null, null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		_btnDelete = new ToolbarButton("btnDelete", PJUtility.GetLocalizedString("ADMIN_EVENTS_DELETE_LBL"), null, "N", PJUtility.PWAImagePath("Delete.gif"), null, null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		_btnAdd.ServerClick += AddHandler;
		_btnDelete.ServerClick += DeleteHandler;
		_btnDelete.UseCallback = false;
		_btnDelete.OnClientClick = "DeleteHandler()";
		_toolbar.PjContext = base.PjContext;
		_toolbar.Add(_btnAdd);
		_toolbar.Add(_btnDelete);
		_btnDelete.Enabled = false;
	}

	private void InitEventsXmlGrid()
	{
		_events = base.PjContext.InProc.Events.ElevatedReadEventsList();
		DataColumn dataColumn = new DataColumn("EventUid", typeof(Guid));
		dataColumn.DefaultValue = Guid.Empty;
		dataColumn.AllowDBNull = false;
		_events.Tables[0].Columns.Add(dataColumn);
		byte[] array = new byte[8];
		byte[] d = array;
		foreach (EventsDataSet.EventRow item in _events.Event)
		{
			item["EventUid"] = new Guid(item.EventId, 0, 0, d);
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			_eventsGrid.GridStructure = GetEventsGridStruct();
			_eventsGrid.HeaderStyle.Height = new Unit(22);
		}
		_eventsGrid.DataSource = _events;
		_eventsGrid.AllowSorting = false;
		_eventsGrid.PagerStyle.Mode = PagerMode.NumericPages;
		_eventsGrid.PageSize = 200;
	}

	private void InitEventHandlersXmlGrid()
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			_eventHandlersGrid.GridStructure = GetEventHandlersGridStruct();
			_eventHandlersGrid.HeaderStyle.Height = new Unit(22);
		}
		_eventHandlersGrid.PagerStyle.Mode = PagerMode.NumericPages;
		_eventHandlersGrid.AllowSorting = false;
		_eventHandlersGrid.PageSize = 200;
	}

	private XmlGridStructure GetEventsGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.Height = "300px";
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("Source", PJUtility.GetLocalizedString("ADMIN_EVENTS_SOURCE_LBL"), "SourceName", editable: false, base.PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("Event", PJUtility.GetLocalizedString("ADMIN_EVENTS_EVENT_LBL"), "EventName", editable: false, base.PjContext);
		string postBackClientHyperlink = ((Control)(object)this).Page.ClientScript.GetPostBackClientHyperlink((Control)(object)this, "");
		xmlGridLinkColumn.Url = postBackClientHyperlink;
		xmlGridLinkColumn.OnAfterInitCell += colEntity_OnAfterInitCell;
		xmlGridStructure.KeyColumn = "EventUid";
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.SelectionType = XmlGridSelection.None;
		xmlGridStructure.GroupDisplayColumn = "Source";
		xmlGridStructure.AddGroupColumn("SourceName", ListSortDirection.Ascending);
		xmlGridStructure.AddSortColumn("EventName", ListSortDirection.Ascending);
		xmlGridStructure.CollapseGroups = false;
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		return xmlGridStructure;
	}

	private static void colEntity_OnAfterInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if (args.Row.IsGroupHeader && args.Cell.Controls[0] is HtmlAnchor htmlAnchor)
		{
			htmlAnchor.HRef = null;
		}
	}

	private XmlGridStructure GetEventHandlersGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.Height = "300px";
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("Name", PJUtility.GetLocalizedString("ADMIN_EVENTS_NAME_LBL"), "Name", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("Description", PJUtility.GetLocalizedString("ADMIN_EVENTS_DESCRIPTION_LBL"), "Description", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn("Assembly", PJUtility.GetLocalizedString("ADMIN_EVENTS_ASSEMBLY_LBL"), "AssemblyName", editable: false, base.PjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("ClassName", PJUtility.GetLocalizedString("ADMIN_EVENTS_CLASS_NAME_LBL"), "ClassName", editable: false, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("Order", PJUtility.GetLocalizedString("ADMIN_EVENTS_ORDER_LBL"), "Order", editable: false, base.PjContext);
		XmlGridTextColumn value3 = new XmlGridTextColumn("EndpointUrl", PJUtility.GetLocalizedString("ADMIN_EVENTS_ENDPOINTURL_LBL"), "EndpointUrl", editable: false, base.PjContext);
		xmlGridStructure.KeyColumn = "EventHandlerUid";
		xmlGridLinkColumn.Url = SPHttpUtility.UrlPathEncode("EventsAddMod.aspx?operation=update&rowid={0}&" + PJContext.Current.SiteIdParameter, true);
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(value3);
		xmlGridTextColumn.Tooltip = "{1}";
		xmlGridTextColumn2.Tooltip = "{2}";
		xmlGridStructure.SelectionType = XmlGridSelection.WebStyle;
		xmlGridStructure.AddSortColumn("Order", ListSortDirection.Ascending);
		return xmlGridStructure;
	}

	private void AddHandler(object sender, CommandEventArgs e)
	{
		base.PjContext.RedirectPWAPage("Admin/EventsAddMod.aspx?" + base.PjContext.SiteIdParameter + "&operation=create&eventId=" + _eventId.Value);
	}

	private void DeleteHandler(object sender, CommandEventArgs e)
	{
		try
		{
			base.PjContext.InProc.Events.ElevatedDeleteEventHandlerAssociations(StringArrayToGuidArray(_eventHandlersGrid.SelectedRowIDs));
			RefreshEventHandlersGrid(_eventUId.Value);
		}
		catch (SoapException e2)
		{
			AddPageError(new PSClientError(e2));
		}
		catch (Exception)
		{
		}
	}

	public void RefreshEventHandlersGrid(string rowUid)
	{
		if (!string.IsNullOrEmpty(rowUid))
		{
			DataRow[] array = _events.Event.Select("EventUid = '" + rowUid + "'");
			if (array != null && array.Length >= 1)
			{
				PSEventID pSEventID = (PSEventID)array[0]["EventId"];
				EventHandlersDataSet eventHandlersDataSet = base.PjContext.InProc.Events.ElevatedReadEventHandlerAssociationsForEvent(pSEventID);
				DataColumn dataColumn = new DataColumn("SourceName", typeof(string));
				dataColumn.DefaultValue = PSEventNameMap.GetSourceName(pSEventID);
				eventHandlersDataSet.EventHandlers.Columns.Add(dataColumn);
				dataColumn = new DataColumn("EventName", typeof(string));
				dataColumn.DefaultValue = PSEventNameMap.GetEventName(pSEventID);
				eventHandlersDataSet.EventHandlers.Columns.Add(dataColumn);
				_eventHandlersGrid.DataSource = eventHandlersDataSet;
				_eventId.Value = array[0]["EventId"].ToString();
				_eventUId.Value = rowUid;
				_sourceName.Text = SPHttpUtility.HtmlEncode(PSEventNameMap.GetSourceName(pSEventID));
				_eventName.Text = SPHttpUtility.HtmlEncode(PSEventNameMap.GetEventName(pSEventID));
				return;
			}
		}
		_sourceName.Text = SPHttpUtility.HtmlEncode(string.Empty);
		_eventName.Text = SPHttpUtility.HtmlEncode(string.Empty);
	}

	private Guid[] StringArrayToGuidArray(string[] rows)
	{
		List<Guid> list = new List<Guid>();
		foreach (string g in rows)
		{
			list.Add(new Guid(g));
		}
		return list.ToArray();
	}

	protected string GetSelectedEventUidSanitized()
	{
		if (Guid.TryParseExact(_eventUId.Value, "D", out var result))
		{
			return result.ToString("D");
		}
		return string.Empty;
	}
}
