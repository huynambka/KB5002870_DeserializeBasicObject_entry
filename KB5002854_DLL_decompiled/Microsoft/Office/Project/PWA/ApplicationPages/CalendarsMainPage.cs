using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class CalendarsMainPage : PJWebPage
{
	private const string checkedOutNameColumnName = "CAL_CHECKED_OUT_BY_RES_NAME";

	protected Toolbar idToolbar;

	protected ToolbarButton btnAdd;

	protected ToolbarButton btnEdit;

	protected ToolbarButton btnCopy;

	protected ToolbarButton btnDelete;

	protected XmlGrid idCalendarsGrid;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.CalendarsMain;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_CALENDARSMAIN");
		InitializeToolbar();
		CalendarDataSet calendarDataSet = base.PjContext.PSI.CalendarWebService.ListCalendars();
		DataColumn checkedOutNameColumn = AddCheckedOutByColumn(calendarDataSet);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idCalendarsGrid.GridStructure = GetGridStruct(checkedOutNameColumn);
			idCalendarsGrid.HeaderStyle.Height = new Unit(22);
			idCalendarsGrid.PagerStyle.Mode = PagerMode.NumericPages;
		}
		idCalendarsGrid.ItemCreated += OnGridItemCreated;
		XmlGridBinding dataSource = new XmlGridBinding(calendarDataSet.Calendars, idCalendarsGrid.GridStructure);
		idCalendarsGrid.DataSource = dataSource;
		idCalendarsGrid.AllowSorting = true;
		idCalendarsGrid.DataBind();
		if (base.PjContext.ContextInfo.DelegateGuid.Equals(Guid.Empty))
		{
			ScriptLink.RegisterOnDemand((Page)(object)this, PJUtility.PWALibraryPath("ActiveXTaskLauncher.js"), false);
		}
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("ps.core.js"), false, false);
		LogUserEngagement("CalendarsMain");
	}

	private void InitializeToolbar()
	{
		btnAdd = new ToolbarButton("btnAdd", PJUtility.GetLocalizedString("ADMIN_CALENDARSMAIN_ADD_CALENDAR"), null, "A", PJUtility.PWAImagePath("CalNew.gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		btnEdit = new ToolbarButton("btnEdit", PJUtility.GetLocalizedString("ADMIN_CALENDARSMAIN_MODIFY_CALENDAR"), null, "M", PJUtility.PWAImagePath("CalEdit.gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		btnCopy = new ToolbarButton("btnCopy", PJUtility.GetLocalizedString("ADMIN_CALENDARSMAIN_COPY_CALENDAR"), null, "C", PJUtility.PWAImagePath("CalCopy.gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		btnDelete = new ToolbarButton("btnDelete", PJUtility.GetLocalizedString("ADMIN_CALENDARSMAIN_DELETE_CALENDAR"), null, "D", PJUtility.PWAImagePath("CalDelete.gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		btnAdd.OnClientClick = "AddCalendar()";
		btnEdit.OnClientClick = "EditCalendar()";
		btnCopy.OnClientClick = "CopyCalendar()";
		btnDelete.OnClientClick = "DeleteCalendar()";
		ToolbarButton toolbarButton = btnAdd;
		bool enabled = (btnEdit.Enabled = base.PjContext.ContextInfo.DelegateGuid.Equals(Guid.Empty));
		toolbarButton.Enabled = enabled;
		idToolbar.PjContext = base.PjContext;
		idToolbar.Add(btnAdd);
		idToolbar.Add(btnEdit);
		idToolbar.Add(btnCopy);
		idToolbar.Add(btnDelete);
		AddClientIDReference(idToolbar);
	}

	private DataColumn AddCheckedOutByColumn(CalendarDataSet calendarDataSet)
	{
		CalendarDataSet.CalendarsDataTable calendars = calendarDataSet.Calendars;
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>(calendars.Count);
		for (int i = 0; i < calendars.Count; i++)
		{
			CalendarDataSet.CalendarsRow calendarsRow = calendars[i];
			if (!calendarsRow.IsCAL_CHECKOUTBYNull())
			{
				dictionary[calendarsRow.CAL_CHECKOUTBY] = string.Empty;
			}
		}
		DataColumn dataColumn = new DataColumn("CAL_CHECKED_OUT_BY_RES_NAME", typeof(string), null);
		calendars.Columns.Add(dataColumn);
		if (dictionary.Count > 0)
		{
			Guid[] array = new Guid[dictionary.Count];
			dictionary.Keys.CopyTo(array, 0);
			ResourceDataSet resourceDataSet = base.PjContext.PSI.PWAWebService.ResourceUserGuidsToNames(array);
			for (int j = 0; j < calendars.Count; j++)
			{
				CalendarDataSet.CalendarsRow calendarsRow2 = calendars[j];
				if (calendarsRow2.IsCAL_CHECKOUTBYNull())
				{
					continue;
				}
				string value = calendarsRow2.CAL_CHECKOUTBY.ToString(null, CultureInfo.InvariantCulture);
				if (resourceDataSet.Resources.Count > 0)
				{
					ResourceDataSet.ResourcesRow resourcesRow = resourceDataSet.Resources.FindByRES_UID(calendarsRow2.CAL_CHECKOUTBY);
					if (resourcesRow != null)
					{
						value = resourcesRow.RES_NAME;
					}
				}
				calendarsRow2[dataColumn] = value;
			}
		}
		return dataColumn;
	}

	protected void GenerateAXControlInitFunction()
	{
		((Page)(object)this).Response.Write(ActiveXTaskLauncherUtil.GenerateInitializationScript(showAlerts: true, base.PjContext.SitePath));
	}

	private void OnGridItemCreated(object sender, DataGridItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			XmlGridRow xmlGridRow = (XmlGridRow)e.Item.DataItem;
			e.Item.Attributes.Add("CAL_UID", xmlGridRow["CAL_UID"].ToString());
			e.Item.Attributes.Add("CAL_NAME", xmlGridRow["CAL_NAME"].ToString());
			e.Item.Attributes.Add("CAL_CHECKED_OUT_BY_RES_NAME", xmlGridRow["CAL_CHECKED_OUT_BY_RES_NAME"].ToString());
		}
	}

	private XmlGridStructure GetGridStruct(DataColumn checkedOutNameColumn)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.Height = "200px";
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.FixedLayout = true;
		XmlGridTextColumn value = new XmlGridTextColumn("Name", PJUtility.GetLocalizedString("ADMIN_CALENDARSMAIN_TITLE_NAME_COL"), "CAL_NAME", editable: false, base.PjContext);
		XmlGridImageColumn xmlGridImageColumn = new XmlGridImageColumn("CheckOutBy", PJUtility.GetLocalizedString("ADMIN_CALENDARSMAIN_TITLE_CHECKEDOUT_COL"), "CAL_CHECKED_OUT_BY_RES_NAME", base.PjContext);
		xmlGridImageColumn.AddTranslation(DBNull.Value, "");
		xmlGridImageColumn.AddTranslation("*", PJUtility.PWAImagePath("CHKMRK.gif"));
		xmlGridImageColumn.Tooltip = "{" + checkedOutNameColumn.Ordinal + "}";
		xmlGridStructure.KeyColumn = "CAL_UID";
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(xmlGridImageColumn);
		xmlGridStructure.SelectionType = XmlGridSelection.CellOnly;
		xmlGridStructure.GroupDisplayColumn = "CAL_NAME";
		xmlGridStructure.AddSortColumn("Name", ListSortDirection.Ascending);
		return xmlGridStructure;
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new CalendarsMainPageCallBack();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
