using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class MyTSSummaryPage : PJWebPage
{
	protected const string PeriodRangeCol = "WPRD_RANGE";

	protected const string TSStatusCol = "TS_STATUS";

	protected const string TSStatusEnumCol = "TS_STATUSEnum";

	protected const string LinkCol = "TSlink";

	protected const string KeyCol = "TKey";

	protected const string PersistKey = "PWAUserProp_TSList_ViewOption";

	protected DataSet _ds;

	protected Guid _resUID;

	protected Guid currentPeriodUID;

	protected HtmlGenericControl idTSListDiv;

	protected HtmlGenericControl idNoPeriodDiv;

	protected XmlGrid idGrid;

	protected Label idError;

	protected string sourceURL;

	protected int tsRange;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.MyTSSummary;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_MYTSSUMMARY");
		sourceURL = base.PjContext.GetCurrentPageUrl();
		if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request["tsRange"]))
		{
			tsRange = int.Parse(((Control)(object)this).Page.Request["tsRange"], CultureInfo.InvariantCulture);
			base.PjContext.PSI.PWAWebService.AdminPersistUserWebpartProperties(PageUID.ToString(), new string[1] { "tsRange" }, new string[1] { tsRange.ToString() }, null);
		}
		else
		{
			DataSet dataSet = base.PjContext.PSI.PWAWebService.AdminGetUserWebpartProperties(PageUID.ToString());
			if (dataSet.Tables.Count > 0)
			{
				DataRow[] array = dataSet.Tables[0].Select("NAME LIKE 'tsRange%'");
				if (array.Length > 0)
				{
					tsRange = int.Parse(array[0].Field<string>("STRING_VALUE"), CultureInfo.InvariantCulture);
				}
			}
		}
		if (InitRibbon(RibbonTab.Ribbon_ContextualTabs_MyTimesheets_Home, new RibbonTab[1] { RibbonTab.Ribbon_ContextualTabs_MyTimesheets_Home }, new RibbonContextualGroup[1]
		{
			new RibbonContextualGroup(RibbonContextualGroupId.Ribbon_ContextualTabs_MyTimesheets, RibbonContextualGroupCommand.MyTimesheetsGroup)
			{
				NormalizeGroup = true
			}
		}))
		{
			SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
			((Ribbon)(object)current).Minimized = false;
		}
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("ps.teammembers.js"), false, false);
		_resUID = base.PjContext.UserGuid;
		SetTSHoursPerDay(base.PjTextConverter);
		idGrid.GridStructure = GetGridStruct();
		LogUserEngagement("MyTSSummary");
	}

	private void idGrid_ItemCreated(object sender, DataGridItemEventArgs e)
	{
		if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem)
		{
			return;
		}
		XmlGridRow xmlGridRow = (XmlGridRow)e.Item.DataItem;
		if (xmlGridRow.GridData.DataSource is DataTable dataTable)
		{
			DataRow[] array = dataTable.Select(PJUtility.FormatString("{0} = '{1}'", "TKey", xmlGridRow["TKey"]));
			if (array.Length == 1 && !array[0].IsNull("TS_UID"))
			{
				e.Item.Attributes.Add("tsUID", array[0]["TS_UID"].ToString());
				e.Item.Attributes.Add("tsStatus", array[0]["TS_STATUSEnum"].ToString());
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		LoadSummaryData();
		idGrid.ItemCreated += idGrid_ItemCreated;
		idGrid.DataSource = _ds;
		idGrid.AllowPaging = false;
		idGrid.AllowSorting = true;
		idGrid.DataBind();
		if (idGrid.GridStructure.Columns["TS_GRAND_TOTAL_ACT_VALUE"] != null)
		{
			idGrid.GridStructure.Columns["TS_GRAND_TOTAL_ACT_VALUE"].TextConv.MinutesPerDay = base.PjTextConverter.MinutesPerDay;
			idGrid.GridStructure.Columns["TS_GRAND_TOTAL_ACT_VALUE"].TextConv.MinutesPerWeek = base.PjTextConverter.MinutesPerWeek;
		}
		idGrid.HeaderStyle.Height = new Unit(22);
		AddClientIDReference(idGrid);
	}

	protected void LoadSummaryData()
	{
		DateTime currentLocalDateTime = PJUtility.GetCurrentLocalDateTime();
		DateTime startDate = DateTime.MinValue;
		DateTime finishDate = DateTime.MinValue;
		if (tsRange <= 0)
		{
			startDate = currentLocalDateTime.AddMonths(-3);
			finishDate = currentLocalDateTime;
		}
		else if (tsRange == 1)
		{
			startDate = currentLocalDateTime.AddMonths(-3);
			finishDate = currentLocalDateTime.AddMonths(6);
		}
		else if (tsRange == 2)
		{
			startDate = currentLocalDateTime.AddMonths(-6);
			finishDate = currentLocalDateTime;
		}
		else if (tsRange == 3)
		{
			startDate = currentLocalDateTime.AddMonths(-12);
			finishDate = currentLocalDateTime;
		}
		else if (tsRange >= 4)
		{
			ref DateTime reference = ref startDate;
			reference = new DateTime(1980, 1, 1);
			ref DateTime reference2 = ref finishDate;
			reference2 = new DateTime(2149, 1, 1);
		}
		int listMode;
		if (tsRange == 5)
		{
			listMode = 65;
		}
		else
		{
			listMode = 32;
		}
		base.PjContext.TryPSITag(914531u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			_ds = psi.TimeSheetWebService.ReadTimesheetList(_resUID, startDate, finishDate, listMode);
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
		if (_ds.Tables[0].Rows.Count == 0)
		{
			idTSListDiv.Visible = false;
			idNoPeriodDiv.Visible = true;
		}
		else
		{
			idTSListDiv.Visible = true;
			idNoPeriodDiv.Visible = false;
			PostProcessData();
		}
	}

	protected void PostProcessData()
	{
		DataTable dataTable = _ds.Tables[0];
		dataTable.Columns.Add(new DataColumn("WPRD_RANGE", Type.GetType("System.String")));
		dataTable.Columns.Add(new DataColumn("TS_STATUS", Type.GetType("System.String")));
		dataTable.Columns.Add(new DataColumn("TSlink", Type.GetType("System.String")));
		dataTable.Columns.Add(new DataColumn("TKey", Type.GetType("System.String")));
		dataTable.Columns.Add(new DataColumn("TS_STATUSEnum", Type.GetType("System.Int32")));
		currentPeriodUID = (Guid)_ds.Tables[0].Rows[0]["WPRD_UID"];
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			DataRow dataRow = dataTable.Rows[i];
			dataRow["TS_STATUSEnum"] = dataRow["TS_STATUS_ENUM"];
			if (dataRow["RES_UID"] == DBNull.Value)
			{
				dataRow["TKey"] = dataRow["WPRD_UID"].ToString();
			}
			else
			{
				dataRow["TKey"] = dataRow["WPRD_UID"].ToString() + dataRow["RES_UID"].ToString();
			}
			dataRow["WPRD_RANGE"] = PJUtility.PJFormatPeriodString((string)dataRow["WPRD_NAME"], (DateTime)dataRow["WPRD_START_DATE"], (DateTime)dataRow["WPRD_FINISH_DATE"]);
			dataRow["TSlink"] = "";
			TimesheetEnum.PeriodState periodState = (TimesheetEnum.PeriodState)(byte)dataRow["WPRD_STATE_ENUM"];
			if (periodState == TimesheetEnum.PeriodState.Closed)
			{
				dataRow["TS_STATUSEnum"] = 99;
			}
			DateTime todaysLocalDate = PJUtility.GetTodaysLocalDate();
			if ((DateTime)dataRow["WPRD_START_DATE"] <= todaysLocalDate && (DateTime)dataRow["WPRD_FINISH_DATE"] >= todaysLocalDate)
			{
				currentPeriodUID = (Guid)dataRow["WPRD_UID"];
			}
			if (dataRow["TS_STATUS_ENUM"] == DBNull.Value)
			{
				if (periodState == TimesheetEnum.PeriodState.Closed)
				{
					dataRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_PERIOD_CLOSED");
					dataRow["TS_NAME"] = GetLocalizedString("TIMESHEET_STATUS_PERIOD_CLOSED");
					continue;
				}
				dataRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_NOT_CREATED");
				if (base.PjContext == null || !base.PjContext.IsReadOnly)
				{
					dataRow["TSlink"] = PJUtility.FormatString("javascript:CreateTS()");
				}
				dataRow["TS_NAME"] = GetLocalizedString("TIMESHEET_CREATION_CLICK");
				continue;
			}
			TimesheetEnum.Status status = (TimesheetEnum.Status)dataRow.Field<byte>("TS_STATUS_ENUM");
			dataRow["TSlink"] = base.PjContext.GetWebPartPageUrl(string.Format(CultureInfo.InvariantCulture, "Timesheet.aspx?tsUID={0}&Source={1}", new object[2]
			{
				dataRow["TS_UID"],
				sourceURL
			}));
			switch (status)
			{
			case TimesheetEnum.Status.InProgress:
			{
				bool flag = !(bool)dataRow["TS_IS_CONTROLLED_BY_OWNER"];
				if (periodState == TimesheetEnum.PeriodState.Closed)
				{
					dataRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_PERIOD_CLOSED");
				}
				else if (flag)
				{
					dataRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_DELEGATE");
				}
				else
				{
					dataRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_IN_PROGRESS");
				}
				break;
			}
			case TimesheetEnum.Status.Submitted:
			case TimesheetEnum.Status.PendingSubmit:
				dataRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_SUBMITTED");
				break;
			case TimesheetEnum.Status.Approved:
				dataRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_APPROVED");
				break;
			case TimesheetEnum.Status.Rejected:
				dataRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_REJECTED");
				break;
			case TimesheetEnum.Status.Acceptable:
				dataRow["TS_STATUS"] = GetLocalizedString("TIMESHEET_STATUS_ACCEPTABLE");
				break;
			}
		}
	}

	protected XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.FixedLayout = true;
		xmlGridStructure.KeyColumn = "TKey";
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("TS_NAME", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_TS_NAME"), "TS_NAME", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("WPRD_RANGE", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_PERIOD_RANGE"), "WPRD_RANGE", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn("TS_COMMENTS", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_TS_COMMENTS"), "TS_COMMENTS", editable: false, base.PjContext);
		XmlGridNumericColumn xmlGridNumericColumn = new XmlGridNumericColumn("TS_GRAND_TOTAL_ACT_VALUE", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_TOTAL"), "TS_GRAND_TOTAL_ACT_VALUE", editable: false, ConversionType.Work, DurationFormatType.Invalid, base.TSActualsUnit, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn3 = new XmlGridTextColumn("TS_NEXT_APPROVER_RES_NAME", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_NEXT_APPROVER"), "TS_NEXT_APPROVER_RES_NAME", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn4 = new XmlGridTextColumn("TS_STATUS", GetLocalizedString("TIMESHEET_SUMMARY_GRID_TITLE_TS_STATUS"), "TS_STATUS", editable: false, base.PjContext);
		bool flag = (xmlGridNumericColumn.WrapText = true);
		bool flag3 = (xmlGridTextColumn4.WrapText = flag);
		bool flag5 = (xmlGridTextColumn.WrapText = flag3);
		bool flag7 = (xmlGridTextColumn3.WrapText = flag5);
		bool wrapText = (xmlGridLinkColumn.WrapText = flag7);
		xmlGridTextColumn2.WrapText = wrapText;
		xmlGridTextColumn2.OnAfterInitCell += CommentInitCell;
		xmlGridLinkColumn.Url = "{19}";
		xmlGridTextColumn.SortExpression = "WPRD_START_DATE";
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridNumericColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn4);
		xmlGridStructure.Columns.Add(xmlGridTextColumn3);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		object webAdminSettings = GetWebAdminSettings("WADMIN_TS_TIED_MODE");
		if (webAdminSettings == null || webAdminSettings is DBNull || !(bool)webAdminSettings)
		{
			ContextMenu contextMenu = new ContextMenu("idCreate", base.PjContext);
			contextMenu.AddItem(new ContextMenuItem("1", GetLocalizedString("TIMESHEET_CREATE_OPT_1"), PJUtility.PWAImagePath("NewTimesheet.gif"), PJUtility.FormatString("CreateTS({0})", 1)));
			contextMenu.AddItem(new ContextMenuItem("2", GetLocalizedString("TIMESHEET_CREATE_OPT_2"), PJUtility.PWAImagePath("NewTimesheet.gif"), PJUtility.FormatString("CreateTS({0})", 2)));
			contextMenu.AddItem(new ContextMenuItem("3", GetLocalizedString("TIMESHEET_CREATE_OPT_3"), PJUtility.PWAImagePath("NewTimesheet.gif"), PJUtility.FormatString("CreateTS({0})", 3)));
			contextMenu.AddItem(new ContextMenuItem("5", GetLocalizedString("TIMESHEET_CREATE_OPT_5"), PJUtility.PWAImagePath("NewTimesheet.gif"), PJUtility.FormatString("CreateTS({0})", 5)));
			xmlGridStructure.AddContextMenu(contextMenu);
			xmlGridLinkColumn.ContextMenuID = "idCreate";
			xmlGridLinkColumn.OnAfterInitCell += SetupContextMenu;
		}
		xmlGridStructure.AddSortColumn("WPRD_START_DATE", ListSortDirection.Descending);
		return xmlGridStructure;
	}

	protected static void CommentInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		HtmlAnchor htmlAnchor = args.Cell.Controls[0] as HtmlAnchor;
		htmlAnchor.InnerHtml = htmlAnchor.InnerHtml.Replace("\n", "<BR/>");
	}

	protected static void SetupContextMenu(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (args.Row["TS_UID"] != DBNull.Value || (byte)args.Row["WPRD_STATE_ENUM"] == 1)
		{
			args.Cell.Attributes.Remove("ContextMenuID");
			if (args.Row["TS_IS_CONTROLLED_BY_OWNER"] != DBNull.Value && !(bool)args.Row["TS_IS_CONTROLLED_BY_OWNER"])
			{
				args.Cell.Attributes.Add("TS_UID", args.Row["TS_UID"].ToString());
			}
		}
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new CreateTimesheetCallBack();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
