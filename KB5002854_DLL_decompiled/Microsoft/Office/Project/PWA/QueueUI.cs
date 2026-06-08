using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueueUI
{
	private enum GridColumns
	{
		CorrelationGUID,
		WaitTime,
		StrGroupPriority,
		StrCorrelationPriority,
		JobInfoGUID,
		JobGUID,
		StrLastAdminAction,
		JobGroupGUID,
		QueueEntryTime,
		QueueCompletedTime,
		Owner,
		JobName,
		StrMessageType,
		StrJobCompletionState,
		PercentComplete,
		QueuePosition,
		StrErrorInfo,
		QueueWakeupTime
	}

	private const string columnValue = "Value";

	private const string columnText = "Text";

	private const int GRID_PAGE_SIZE = 100;

	private QueueUI()
	{
	}

	public static void InitItemSwapper(ref ItemSwapper itemSwapper, string alphaValues, string betaValues, bool isPostBack)
	{
		if (itemSwapper == null)
		{
			throw new ArgumentNullException("itemSwapper");
		}
		string text = string.Empty;
		string text2 = string.Empty;
		DataTable JobStatesTable = null;
		DataTable JobStatesTableA = null;
		DataTable JobStatesTableB = null;
		bool sortBetaTable = true;
		switch (itemSwapper.ID)
		{
		case "itemSwapperJobTypes":
			text = PJUtility.GetLocalizedString("ADMIN_QUEUE_ITEMSWAPPER_AVAILABLE_JOBS_TEXT");
			text2 = PJUtility.GetLocalizedString("ADMIN_QUEUE_ITEMSWAPPER_SELECTED_JOBS_TEXT");
			JobStatesTable = GetJobTypesTable();
			JobStatesTableA = null;
			JobStatesTableB = JobStatesTable;
			break;
		case "itemSwapperJobStates":
			text = PJUtility.GetLocalizedString("ADMIN_QUEUE_ITEMSWAPPER_AVAILABLE_JOB_STATES_TEXT");
			text2 = PJUtility.GetLocalizedString("ADMIN_QUEUE_ITEMSWAPPER_SELECTED_JOB_STATES_TEXT");
			GetJobStateTables(ref JobStatesTable, ref JobStatesTableA, ref JobStatesTableB);
			break;
		case "itemSwapperColumns":
			text = PJUtility.GetLocalizedString("ADMIN_QUEUE_ITEMSWAPPER_AVAILABLE_COLUMNS_TEXT");
			text2 = PJUtility.GetLocalizedString("ADMIN_QUEUE_ITEMSWAPPER_SELECTED_COLUMNS_TEXT");
			JobStatesTableA = GetColumnsTableA();
			JobStatesTableB = GetColumnsTableB();
			JobStatesTable = JobStatesTableA.Copy();
			JobStatesTable.Merge(JobStatesTableB);
			sortBetaTable = false;
			itemSwapper.ShowBetaUpDownButtons = true;
			break;
		case "itemSwapperProjects":
			text = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_AVAILABLE_PROJECTS_TEXT");
			text2 = PJUtility.GetLocalizedString("SHARED_ITEMSWAPPER_SELECTED_PROJECTS_TEXT");
			JobStatesTable = CreateProjectsTable();
			JobStatesTableA = null;
			JobStatesTableB = null;
			break;
		}
		itemSwapper.LblAlphaList.Text = SPHttpUtility.HtmlEncode(text);
		itemSwapper.LblBetaList.Text = SPHttpUtility.HtmlEncode(text2);
		itemSwapper.ListWidth = "15em";
		itemSwapper.AlphaSelect.DataTextField = "Text";
		itemSwapper.AlphaSelect.DataValueField = "Value";
		itemSwapper.BetaSelect.DataTextField = "Text";
		itemSwapper.BetaSelect.DataValueField = "Value";
		if (isPostBack)
		{
			if (alphaValues == null)
			{
				throw new ArgumentNullException("alphaValues");
			}
			if (betaValues == null)
			{
				throw new ArgumentNullException("betaValues");
			}
			string[] alphaSelection = alphaValues.Split(QueueUIConstants.Separator, StringSplitOptions.RemoveEmptyEntries);
			string[] betaSelection = betaValues.Split(QueueUIConstants.Separator, StringSplitOptions.RemoveEmptyEntries);
			Type keyType = ((itemSwapper.ID == "itemSwapperProjects") ? typeof(Guid) : typeof(int));
			CreateItemSwapperTables(JobStatesTable, alphaSelection, betaSelection, keyType, sortBetaTable, out var dtA, out var dtB);
			itemSwapper.AlphaSelect.DataSource = dtA;
			itemSwapper.BetaSelect.DataSource = dtB;
		}
		else
		{
			itemSwapper.AlphaSelect.DataSource = JobStatesTableA;
			itemSwapper.BetaSelect.DataSource = JobStatesTableB;
		}
	}

	public static void InitGrid(XmlGrid JobsGrid, QueueStatusDataSet ds, bool isWebPart, bool isPostBack, string selectedColumns)
	{
		if (JobsGrid == null)
		{
			throw new ArgumentNullException("JobsGrid");
		}
		if (selectedColumns == null)
		{
			throw new ArgumentNullException("selectedColumns");
		}
		if (ds == null || ds.Status == null || ds.Status.Columns == null)
		{
			throw new ArgumentNullException("ds");
		}
		AddStatusTableColumns(ds);
		if (ds.Status.Columns["JobNameToolTip"] == null || ds.Status.Columns[GridColumns.JobGUID.ToString()] == null)
		{
			throw new ArgumentException("JobNameToolTip cannot be null");
		}
		int ordinal = ds.Status.Columns["JobNameToolTip"].Ordinal;
		int ordinal2 = ds.Status.Columns[GridColumns.JobGUID.ToString()].Ordinal;
		if (!isPostBack || JobsGrid.GridStructure == null || JobsGrid.GridStructure.Columns == null)
		{
			JobsGrid.GridStructure = new XmlGridStructure();
		}
		if (isPostBack)
		{
			if (JobsGrid.GridStructure.KeyColumn == null)
			{
				InitFullGridStructure(JobsGrid, isWebPart, ordinal, ordinal2);
			}
			if (!isWebPart)
			{
				JobsGrid.GridStructure.Columns.Clear();
				string[] array = selectedColumns.Split(QueueUIConstants.Separator, StringSplitOptions.RemoveEmptyEntries);
				DataTable columnsTableA = GetColumnsTableA();
				columnsTableA.Merge(GetColumnsTableB());
				string[] array2 = array;
				foreach (string s in array2)
				{
					GridColumns gridColumns = (GridColumns)int.Parse(s, CultureInfo.InvariantCulture);
					string title = columnsTableA.Rows.Find(gridColumns)["Text"].ToString();
					AddGridColumn(JobsGrid, gridColumns, title, ordinal, ordinal2);
				}
			}
		}
		else
		{
			InitFullGridStructure(JobsGrid, isWebPart, ordinal, ordinal2);
		}
		JobsGrid.AllowSorting = true;
		JobsGrid.AllowPaging = true;
		JobsGrid.PagingMode = XmlGrid.XmlGridPagingMode.PageDropdown;
		JobsGrid.PageSize = 100;
		JobsGrid.DataSource = ds;
		if (JobsGrid.CurrentPageIndex > ds.Status.Count / 100)
		{
			JobsGrid.CurrentPageIndex = 0;
		}
		if (!isWebPart)
		{
			JobsGrid.ItemCreated += JobsGrid_ItemCreated;
			JobsGrid.DataBind();
		}
	}

	private static void InitFullGridStructure(XmlGrid JobsGrid, bool isWebPart, int jobNameToolTipOrdinal, int jobGuidOrdinal)
	{
		JobsGrid.GridStructure.KeyColumn = "Value";
		DataTable dataTable = null;
		if (isWebPart)
		{
			JobsGrid.GridStructure.SelectionType = XmlGridSelection.None;
			dataTable = GetColumnsTableBforWebPart();
		}
		else
		{
			JobsGrid.GridStructure.SelectionType = XmlGridSelection.WebStyle;
			JobsGrid.GridStructure.AllowMultiSelect = true;
			dataTable = GetColumnsTableB();
		}
		foreach (DataRow row in dataTable.Rows)
		{
			GridColumns pc = (GridColumns)int.Parse(row["Value"].ToString(), CultureInfo.InvariantCulture);
			string title = row["Text"].ToString();
			AddGridColumn(JobsGrid, pc, title, jobNameToolTipOrdinal, jobGuidOrdinal);
		}
		JobsGrid.GridStructure.AddSortColumn("QueueEntryTime", ListSortDirection.Descending);
	}

	private static void JobsGrid_ItemCreated(object sender, DataGridItemEventArgs e)
	{
		if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
		{
			XmlGridRow xmlGridRow = (XmlGridRow)e.Item.DataItem;
			QueueConstants.JobState jobState = (QueueConstants.JobState)xmlGridRow["JobCompletionState"];
			bool flag = IsJobStateAllowedToRetryJob(jobState);
			bool flag2 = IsJobStateAllowedToCancelJob(jobState);
			e.Item.Attributes.Add("canRetry", flag ? "1" : "0");
			e.Item.Attributes.Add("canCancel", flag2 ? "1" : "0");
		}
	}

	private static bool IsJobStateAllowedToRetryJob(QueueConstants.JobState jobState)
	{
		if (jobState == QueueConstants.JobState.Failed)
		{
			return true;
		}
		return false;
	}

	private static bool IsJobStateAllowedToCancelJob(QueueConstants.JobState jobState)
	{
		if (jobState == QueueConstants.JobState.ReadyForProcessing || jobState == QueueConstants.JobState.OnHold || jobState == QueueConstants.JobState.ReadyForLaunch || jobState == QueueConstants.JobState.Sleeping || jobState == QueueConstants.JobState.SendIncomplete || jobState == QueueConstants.JobState.Processing || jobState == QueueConstants.JobState.CorrelationBlocked || jobState == QueueConstants.JobState.Failed)
		{
			return true;
		}
		return false;
	}

	public static bool IncludeWaitTime(string selectedColumns)
	{
		if (selectedColumns == null)
		{
			throw new ArgumentNullException("selectedColumns");
		}
		bool result = false;
		string[] array = selectedColumns.Split(QueueUIConstants.Separator, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string s in array2)
		{
			GridColumns gridColumns = (GridColumns)int.Parse(s, CultureInfo.InvariantCulture);
			if (gridColumns == GridColumns.WaitTime)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static QueueConstants.JobState[] GetNonSuccessfulJobStates()
	{
		Hashtable jobStateMap = GetJobStateMap(IncludeSuccess: false);
		QueueConstants.JobState[] array = new QueueConstants.JobState[jobStateMap.Count];
		int num = 0;
		foreach (DictionaryEntry item in jobStateMap)
		{
			array[num++] = (QueueConstants.JobState)item.Key;
		}
		return array;
	}

	public static void GetSortParams(XmlGrid JobsGrid, out QueueConstants.SortColumn sortColumn, out QueueConstants.SortOrder sortOrder)
	{
		sortColumn = QueueConstants.SortColumn.Undefined;
		sortOrder = QueueConstants.SortOrder.Undefined;
		if (JobsGrid == null || JobsGrid.GridStructure == null || JobsGrid.GridStructure.SortColumns == null)
		{
			return;
		}
		try
		{
			string text = JobsGrid.GridStructure.SortColumns[0].datasrc;
			if (text.StartsWith("Str", StringComparison.Ordinal))
			{
				text = text.Substring(3);
			}
			sortOrder = ((JobsGrid.GridStructure.SortColumns[0].order == ListSortDirection.Ascending) ? QueueConstants.SortOrder.Ascending : QueueConstants.SortOrder.Descending);
			sortColumn = (QueueConstants.SortColumn)Enum.Parse(typeof(QueueConstants.SortColumn), text, ignoreCase: true);
		}
		catch (ArgumentException)
		{
			sortColumn = QueueConstants.SortColumn.Undefined;
			sortOrder = QueueConstants.SortOrder.Undefined;
		}
	}

	private static void GetJobStateTables(ref DataTable JobStatesTable, ref DataTable JobStatesTableA, ref DataTable JobStatesTableB)
	{
		Hashtable jobStateMap = GetJobStateMap(IncludeSuccess: true);
		JobStatesTable = CreateTable(isSorted: true, typeof(int));
		JobStatesTableA = CreateTable(isSorted: true, typeof(int));
		JobStatesTableB = CreateTable(isSorted: true, typeof(int));
		foreach (DictionaryEntry item in jobStateMap)
		{
			QueueConstants.JobState jobState = (QueueConstants.JobState)item.Key;
			string text = (string)item.Value;
			JobStatesTable.Rows.Add(jobState, text);
			if (jobState == QueueConstants.JobState.Success)
			{
				JobStatesTableA.Rows.Add(jobState, text);
			}
			else
			{
				JobStatesTableB.Rows.Add(jobState, text);
			}
		}
	}

	private static DataTable GetJobTypesTable()
	{
		DataTable dataTable = CreateTable(isSorted: true, typeof(int));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ACProjectSave, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_ACPROJECTSAVE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.AdSyncERP, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_ADSYNCERP"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.AdSyncGroup, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_ADSYNCGROUP"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.AnalysisCreate, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_ANALYSISCREATE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.AnalysisDelete, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_ANALYSISDELETE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.AnalysisUpdate, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_ANALYSISSAVE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ArchiveCategories, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_ARCHIVECATEGORIES"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ArchiveCustomFields, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_ARCHIVECUSTOMFIELDS"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ArchiveGlobalProject, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_ARCHIVEGLOBALPROJECT"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ArchiveResources, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_ARCHIVERESOURCES"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ArchiveSystemSettings, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_ARCHIVESYSTEMSETTINGS"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ArchiveViews, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_ARCHIVEVIEWS"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.BumpPriority, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_BUMPPRIORITY"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.CBSProjRendezvous, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_CBSPROJRENDEZVOUS"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.CBSRequest, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_CBSREQUEST"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.CBSTsRendezvous, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_CBSTSRENDEZVOUS"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.CreateWssSite, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_CREATEWSSSITE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.DeleteWssSite, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_DELETEWSSSITE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.NotificationMessage, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_NOTIFICATIONMESSAGE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ProjectArchive, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTARCHIVE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ProjectArchiveRetentionDelete, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTARCHIVERETENTIONDELETE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ProjectCheckIn, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTCHECKIN"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ProjectCreate, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTCREATE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ProjectDelete, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTDELETE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ProjectPublish, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTPUBLISH"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ProjectRename, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTRENAME"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ProjectRestore, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTRESTORE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ProjectUpdate, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTUPDATE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ProjectUpdateTeam, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTUPDATETEAM"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.PublishNotifications, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PUBLISHNOTIFICATIONS"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.QueueCleanup, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_QUEUECLEANUP"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingAttributeCubeSettingsSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGATTRIBUTECUBESETTINGSSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingBaseCalendarSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGBASECALENDARSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingCustomFieldMetadataSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGCUSTOMFIELDMETADATASYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingEntityUserViewRefresh, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGENTITYUSERVIEWREFRESH"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingFiscalPeriodsSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGFISCALPERIODSSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingLookupTableSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGLOOKUPTABLESYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingProjectDelete, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGPROJECTDELETE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingProjectPublish, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGPROJECTPUBLISH"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingResourcesCapacityRangeSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGRESOURCESCAPACITYRANGESYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingResourceSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGRESOURCESYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingTimesheetAdjust, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RDSTIMESHEETADJUST"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingTimesheetProjectAggregation, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RDSTIMESHEETPROJECTAGGREGATION"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingTimesheetAssignmentsUpgrade, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RDSTIMESHEETASSNUPGRADE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingTimesheetAssignmentsRefresh, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RDSTIMESHEETASSNREFRESH"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingTimesheetClassSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGTIMESHEETCLASSSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingTimesheetDelete, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RDSTIMESHEETDELETE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingTimesheetPeriodDelete, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RDSTIMESHEETPERIODDELETE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingTimesheetPeriodSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGTIMESHEETPERIODSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingTimesheetSave, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RDSTIMESHEETSAVE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingTimesheetStatusSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGTIMESHEETSTATUSSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingWSSSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RDSWSSSYNC"));
		if (!PJContext.Current.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled())
		{
			dataTable.Rows.Add(QueueConstants.QueueMsgType.ResourcePlanCheckIn, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RESOURCEPLANCHECKIN"));
			dataTable.Rows.Add(QueueConstants.QueueMsgType.ResourcePlanDelete, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RESOURCEPLANDELETE"));
			dataTable.Rows.Add(QueueConstants.QueueMsgType.ResourcePlanPublish, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RESOURCEPLANPUBLISH"));
			dataTable.Rows.Add(QueueConstants.QueueMsgType.ResourcePlanSave, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RESOURCEPLANSAVE"));
		}
		dataTable.Rows.Add(QueueConstants.QueueMsgType.RestoreCategories, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RESTORECATEGORIES"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.RestoreCustomFields, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RESTORECUSTOMFIELDS"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.RestoreGlobalProject, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RESTOREGLOBALPROJECT"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.RestoreResources, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RESTORERESOURCES"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.RestoreSystemSettings, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RESTORESYSTEMSETTINGS"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.RestoreViews, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RESTOREVIEWS"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.RulesProcessAll, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RULESPROCESSALL"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.RulesProcessAllAutoForManager, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RULESPROCESSALLAUTOFORMANAGER"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.RulesProcessAllForManager, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RULESPROCESSALLFORMANAGER"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.RulesProcessSingleForManager, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RULESPROCESSSINGLEFORMANAGER"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.StatusApproval, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_STATUSAPPROVAL"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.Timer1, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMER1"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.Timer10, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMER10"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.Timer2, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMER2"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.Timer3, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMER3"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.Timer4, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMER4"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.Timer5, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMER5"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.Timer6, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMER6"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.Timer7, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMER7"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.Timer8, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMER8"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.Timer9, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMER9"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.TimerMessage, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMERMESSAGE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.TimerRzNotify, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMERRZNOTIFY"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.TimerRzProj, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMERRZPROJ"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.TimerRzTS, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMERRZTS"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.TimesheetDelete, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMESHEETDELETE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.TimesheetLineApproval, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMESHEETLINEAPPROVAL"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.TimesheetMessage, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMESHEETMESSAGE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.TimesheetRecall, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMESHEETRECALL"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.TimesheetReview, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMESHEETREVIEW"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.TimesheetSubmit, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMESHEETSUBMIT"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.TimesheetUpdate, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMESHEETUPDATE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingSyncGlobalData, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGSYNCGLOBALDATA"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingRefresh, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGREFRESH"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.UpdateProjectSitePath, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_UPDATEPROJECTSITEPATH"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.WorkflowStartWorkflow, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_WORKFLOW_START"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.PlannerSolutionCreate, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PLANNER_SOLUTION_CREATE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.PlannerSolutionDelete, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PLANNER_SOLUTION_DELETE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.OptimizerSolutionCreate, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_OPTIMIZERSOLUTIONCREATE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.OptimizerSolutionDelete, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_OPTIMIZERSOLUTIONDELETE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ProjectPublishSummary, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTPUBLISHSUMMARY"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.PDPUpdateProjectImpacts, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PDPUPDATEPROJECTIMPACTS"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ExchangeSyncTasks, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_EXCHANGESYNCTASKS"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingAttributeCubeDepartmentSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGATTRIBUTECUBEDEPARTMENTSSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.WorkflowCheckinNotify, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_WORKFLOW_CHECKIN"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.WorkflowChangeWorkflow, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_WORKFLOW_CHANGE_WORKFLOW"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingOlapDatabaseSettingsSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGOLAPDATABASESETTINGSSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingWorkflowMetadataSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGWORKFLOWMETADATASYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportWorkflowProjectDataSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGPROJECTWORKFLOWSTATUSSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportEptSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGEPTSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingSummaryPublish, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGPROJECTPUBLISHSUMMARY"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingSolutionCommitedDecisionSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_REPORTINGSOLUTIONCOMMITEDDECISIONSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.WorkflowCommitNotify, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_WORKFLOW_COMMIT"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.TimeSheetUpdateResourceNonWorkingTime, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_TIMESHEETUPDATERESOURCENONWORKINGTIME"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ExchangeCalOofSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_EXCHANGE_CAL_OOF_SYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.PreparePSPermissionSynchronization, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PREPAREPSPERMISSIONSYNCHRONIZATION"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.PSPermissionSynchronizePWASite, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PSPERMISSIONSYNCHRONIZEPWASITE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.PSPermissionSynchronizeProjectSite, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PSPERMISSIONSYNCHRONIZEPROJECTSITE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.PreparePSProjectPermissionSynchronization, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PREPAREPSPROJECTPERMISSIONSYNCHRONIZATION"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ScheduleWebPartSave, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_SCHEDULE_WEBPART_SAVE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ProjectImportTaskList, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTIMPORTTASKLIST"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ActiveMonitorCheck, PJUtility.GetLocalizedString("ADMIN_QUEUE_ACTIVEMONITORING_CHECK"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ManagedModeTaskSynchronization, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_PROJECTTASKLISTSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ResourcePlanMigrate, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RESOURCEPLANMIGRATE"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingWSSIssueSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RDSWSSISSUESYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingWSSRiskSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RDSWSSRISKSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingWSSDocSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RDSWSSDOCSYNC"));
		dataTable.Rows.Add(QueueConstants.QueueMsgType.ReportingWSSDeliverableSync, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_RDSWSSDELIVERABLESYNC"));
		return dataTable;
	}

	private static DataTable GetColumnsTableA()
	{
		DataTable dataTable = CreateTable(isSorted: true, typeof(int));
		dataTable.Rows.Add(GridColumns.CorrelationGUID, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_CORRELATION_ID"));
		dataTable.Rows.Add(GridColumns.WaitTime, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_WAIT_TIME"));
		dataTable.Rows.Add(GridColumns.StrGroupPriority, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_PRIORITY"));
		dataTable.Rows.Add(GridColumns.StrCorrelationPriority, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_CORRELATION_PRIORITY"));
		dataTable.Rows.Add(GridColumns.JobInfoGUID, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_JOB_INFO_ID"));
		dataTable.Rows.Add(GridColumns.JobGUID, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_JOB_ID"));
		dataTable.Rows.Add(GridColumns.StrLastAdminAction, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_LAST_ADMIN_ACTION"));
		dataTable.Rows.Add(GridColumns.JobGroupGUID, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_JOB_GROUP_ID"));
		dataTable.Rows.Add(GridColumns.QueueWakeupTime, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_WAKEUP_TIME"));
		return dataTable;
	}

	private static DataTable GetColumnsTableB()
	{
		DataTable dataTable = CreateTable(isSorted: false, typeof(int));
		dataTable.Rows.Add(GridColumns.QueuePosition, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_QUEUE_POSITION"));
		dataTable.Rows.Add(GridColumns.QueueEntryTime, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_QUEUE_ENTRY_TIME"));
		dataTable.Rows.Add(GridColumns.QueueCompletedTime, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_QUEUE_COMPLETED_TIME"));
		dataTable.Rows.Add(GridColumns.JobName, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_JOB_NAME"));
		dataTable.Rows.Add(GridColumns.StrMessageType, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_JOB_TYPE"));
		dataTable.Rows.Add(GridColumns.StrJobCompletionState, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_JOB_STATE"));
		dataTable.Rows.Add(GridColumns.PercentComplete, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_PERCENT_COMPLETE"));
		dataTable.Rows.Add(GridColumns.Owner, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_OWNER"));
		dataTable.Rows.Add(GridColumns.StrErrorInfo, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_ERROR"));
		return dataTable;
	}

	private static DataTable GetColumnsTableBforWebPart()
	{
		DataTable dataTable = CreateTable(isSorted: false, typeof(int));
		dataTable.Rows.Add(GridColumns.QueueEntryTime, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_QUEUE_ENTRY_TIME"));
		dataTable.Rows.Add(GridColumns.QueueCompletedTime, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_QUEUE_COMPLETED_TIME"));
		dataTable.Rows.Add(GridColumns.JobName, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_JOB_NAME"));
		dataTable.Rows.Add(GridColumns.StrMessageType, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_JOB_TYPE"));
		dataTable.Rows.Add(GridColumns.StrJobCompletionState, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_JOB_STATE"));
		dataTable.Rows.Add(GridColumns.PercentComplete, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_PERCENT_COMPLETE"));
		dataTable.Rows.Add(GridColumns.QueuePosition, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_QUEUE_POSITION"));
		dataTable.Rows.Add(GridColumns.StrErrorInfo, PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_ERROR"));
		return dataTable;
	}

	private static void CreateItemSwapperTables(DataTable sourceTable, string[] alphaSelection, string[] betaSelection, Type keyType, bool sortBetaTable, out DataTable dtA, out DataTable dtB)
	{
		dtA = CreateTable(isSorted: true, keyType);
		dtB = CreateTable(sortBetaTable, keyType);
		if (keyType == typeof(int))
		{
			foreach (string s in alphaSelection)
			{
				int num = int.Parse(s, CultureInfo.InvariantCulture);
				DataRow dataRow = sourceTable.Rows.Find(num);
				dtA.Rows.Add(dataRow["Value"], dataRow["Text"]);
			}
			foreach (string s2 in betaSelection)
			{
				int num2 = int.Parse(s2, CultureInfo.InvariantCulture);
				DataRow dataRow2 = sourceTable.Rows.Find(num2);
				dtB.Rows.Add(dataRow2["Value"], dataRow2["Text"]);
			}
		}
		else
		{
			foreach (string g in alphaSelection)
			{
				Guid guid = new Guid(g);
				DataRow dataRow3 = sourceTable.Rows.Find(guid);
				dtA.Rows.Add(dataRow3["Value"], dataRow3["Text"]);
			}
			foreach (string g2 in betaSelection)
			{
				Guid guid2 = new Guid(g2);
				DataRow dataRow4 = sourceTable.Rows.Find(guid2);
				dtB.Rows.Add(dataRow4["Value"], dataRow4["Text"]);
			}
		}
	}

	private static DataTable CreateProjectsTable()
	{
		DataTable dataTable = CreateTable(isSorted: true, typeof(Guid));
		ProjectDataSet.ProjectDataTable projectDataTable = ((!PJContext.Current.IsCentralAdmin) ? PJContext.Current.PSI.PWAWebService.ProjectReadProjectList().Project : PJContext.Current.InProc.PWA.ProjectReadProjectList().Project);
		foreach (ProjectDataSet.ProjectRow item in projectDataTable)
		{
			dataTable.Rows.Add(PSDataTable.GetColumnAsGuid(item, "PROJ_UID"), PSDataTable.GetColumnAsString(item, "PROJ_NAME"));
		}
		return dataTable;
	}

	private static DataTable CreateTable(bool isSorted, Type valueType)
	{
		DataColumn dataColumn = new DataColumn("Value", valueType);
		dataColumn.ReadOnly = true;
		dataColumn.Unique = true;
		DataColumn dataColumn2 = new DataColumn("Text", typeof(string));
		dataColumn2.ReadOnly = true;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(dataColumn);
		dataTable.Columns.Add(dataColumn2);
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["Value"] };
		if (isSorted)
		{
			dataTable.DefaultView.Sort = "Text";
		}
		return dataTable;
	}

	private static void AddGridColumn(XmlGrid JobsGrid, GridColumns pc, string title, int jobNameToolTipOrdinal, int jobGuidOrdinal)
	{
		switch (pc)
		{
		case GridColumns.StrErrorInfo:
		{
			XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn(pc.ToString(), title, pc.ToString(), editable: false, JobsGrid.PjContext);
			string arg = SPHttpUtility.UrlPathEncode(PJUtility.PJEscape(JobsGrid.PjContext.SitePath), true);
			xmlGridLinkColumn.Url = string.Format("javascript:ShowErrorDetails('{{{0}}}', unescape('{1}'), unescape('{2}'))", jobGuidOrdinal, arg, PJUtility.GetLocalizedString("ADMIN_QUEUE_ERROR_DLG_TITLE"));
			xmlGridLinkColumn.OnAfterInitCell += colError_OnAfterInitCell;
			xmlGridLinkColumn.Tooltip = PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_ERROR_ALT");
			JobsGrid.GridStructure.Columns.Add(xmlGridLinkColumn);
			break;
		}
		case GridColumns.QueuePosition:
		{
			XmlGridNumericColumn xmlGridNumericColumn = new XmlGridNumericColumn(pc.ToString(), title, pc.ToString(), editable: false, JobsGrid.PjContext);
			xmlGridNumericColumn.AddTranslation(-1, PJUtility.GetLocalizedString("SHARED_NOT_APPLICABLE_TEXT"));
			JobsGrid.GridStructure.Columns.Add(xmlGridNumericColumn);
			break;
		}
		case GridColumns.WaitTime:
		{
			XmlGridNumericColumn value2 = new XmlGridNumericColumn(pc.ToString(), title, pc.ToString(), editable: false, JobsGrid.PjContext);
			JobsGrid.GridStructure.Columns.Add(value2);
			break;
		}
		case GridColumns.PercentComplete:
			JobsGrid.GridStructure.Columns.Add(new XmlGridNumericColumn(pc.ToString(), title, pc.ToString(), editable: false, ConversionType.Percent, JobsGrid.PjContext));
			break;
		case GridColumns.QueueEntryTime:
		case GridColumns.QueueCompletedTime:
		case GridColumns.QueueWakeupTime:
			JobsGrid.GridStructure.Columns.Add(new XmlGridDateColumn(pc.ToString(), title, pc.ToString(), editable: false, DateFormatType.GeneralLongDateTime, JobsGrid.PjContext));
			break;
		case GridColumns.JobName:
		{
			XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn(pc.ToString(), title, pc.ToString(), editable: false, JobsGrid.PjContext);
			xmlGridTextColumn.Tooltip = "{" + jobNameToolTipOrdinal + "}";
			JobsGrid.GridStructure.Columns.Add(xmlGridTextColumn);
			break;
		}
		case GridColumns.Owner:
		{
			XmlGridTextColumn value = new XmlGridTextColumn(pc.ToString(), title, pc.ToString(), editable: false, JobsGrid.PjContext);
			JobsGrid.GridStructure.Columns.Add(value);
			break;
		}
		default:
			JobsGrid.GridStructure.Columns.Add(new XmlGridTextColumn(pc.ToString(), title, pc.ToString(), editable: false, JobsGrid.PjContext));
			break;
		}
	}

	private static void colError_OnAfterInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		string dataValue = args.DataValue;
		if (string.IsNullOrEmpty(dataValue) && args.Cell.Controls[0] is HtmlAnchor value)
		{
			args.Cell.Controls.Remove(value);
		}
	}

	private static void AddStatusTableColumns(QueueStatusDataSet ds)
	{
		ds.Status.Columns.Add("Value", typeof(string));
		ds.Status.Columns.Add("StrJobCompletionState", typeof(string));
		ds.Status.Columns.Add("StrLastAdminAction", typeof(string));
		ds.Status.Columns.Add("StrGroupPriority", typeof(string));
		ds.Status.Columns.Add("StrCorrelationPriority", typeof(string));
		ds.Status.Columns.Add("StrMessageType", typeof(string));
		ds.Status.Columns.Add("StrErrorInfo", typeof(string));
		ds.Status.Columns.Add("JobNameToolTip", typeof(string));
		int num = 0;
		DataTable jobTypesTable = GetJobTypesTable();
		Hashtable jobStateMap = GetJobStateMap(IncludeSuccess: true);
		Hashtable adminActionMap = GetAdminActionMap();
		Hashtable msgPriorityMap = GetMsgPriorityMap();
		Hashtable correlationPriorityMap = GetCorrelationPriorityMap();
		foreach (QueueStatusDataSet.StatusRow item in ds.Status)
		{
			string value = num.ToString(CultureInfo.InvariantCulture) + "," + item.JobGUID.ToString();
			ds.Status[num]["Value"] = value;
			item["StrJobCompletionState"] = jobStateMap[(QueueConstants.JobState)item.JobCompletionState];
			item["StrLastAdminAction"] = adminActionMap[(QueueConstants.AdminAction)item.LastAdminAction];
			item["StrGroupPriority"] = msgPriorityMap[(QueueConstants.QueueMsgPriority)item.GroupPriority];
			item["StrCorrelationPriority"] = correlationPriorityMap[(QueueConstants.CorrelationPriority)item.CorrelationPriority];
			if (item.JobCompletionState == 5 || item.JobCompletionState == 6 || item.JobCompletionState == 9)
			{
				item["StrErrorInfo"] = PJUtility.GetLocalizedString("ADMIN_QUEUE_GRID_COLUMN_ERROR_ALT");
			}
			DataRow dataRow = jobTypesTable.Rows.Find((QueueConstants.QueueMsgType)item.MessageType);
			item["StrMessageType"] = ((dataRow != null) ? dataRow["Text"] : PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGTYPE_UNKNOWN"));
			string text = (string)(item["JobNameToolTip"] = item["JobName"].ToString());
			if (!string.IsNullOrEmpty(text))
			{
				item["JobName"] = PJUtility.SafeTruncateStringWithElipse(text, 60);
			}
			else
			{
				QueueConstants.QueueMsgType messageType = (QueueConstants.QueueMsgType)item.MessageType;
				if (messageType == QueueConstants.QueueMsgType.ProjectDelete || messageType == QueueConstants.QueueMsgType.ProjectArchiveRetentionDelete || messageType == QueueConstants.QueueMsgType.ProjectRestore)
				{
					item["JobName"] = PJUtility.GetLocalizedString("ADMIN_QUEUE_JOB_NAME_NOT_FOUND");
				}
				else
				{
					item["JobName"] = PJUtility.GetLocalizedString("SHARED_NOT_APPLICABLE_TEXT");
				}
			}
			num++;
		}
	}

	private static Hashtable GetJobStateMap(bool IncludeSuccess)
	{
		Hashtable hashtable = new Hashtable();
		hashtable.Add(QueueConstants.JobState.ReadyForProcessing, PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_READYFORPROCESSING"));
		hashtable.Add(QueueConstants.JobState.SendIncomplete, PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_SENDINCOMPLETE"));
		hashtable.Add(QueueConstants.JobState.Processing, PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_PROCESSING"));
		hashtable.Add(QueueConstants.JobState.Failed, PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_FAILED"));
		hashtable.Add(QueueConstants.JobState.FailedNotBlocking, PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_FAILEDNOTBLOCKING"));
		hashtable.Add(QueueConstants.JobState.ProcessingDeferred, PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_SKIPPED"));
		hashtable.Add(QueueConstants.JobState.CorrelationBlocked, PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_CORRELATIONBLOCKED"));
		hashtable.Add(QueueConstants.JobState.Canceled, PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_CANCELLED"));
		hashtable.Add(QueueConstants.JobState.OnHold, PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_ONHOLD"));
		hashtable.Add(QueueConstants.JobState.Sleeping, PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_SLEEPING"));
		hashtable.Add(QueueConstants.JobState.ReadyForLaunch, PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_READYFORLAUNCH"));
		if (IncludeSuccess)
		{
			hashtable.Add(QueueConstants.JobState.Success, PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_SUCCESS"));
		}
		return hashtable;
	}

	private static Hashtable GetAdminActionMap()
	{
		Hashtable hashtable = new Hashtable();
		hashtable.Add(QueueConstants.AdminAction.None, PJUtility.GetLocalizedString("ADMIN_QUEUE_ADMINACTION_NONE"));
		hashtable.Add(QueueConstants.AdminAction.CancelCorrelation, PJUtility.GetLocalizedString("ADMIN_QUEUE_ADMINACTION_CANCELCORRELATION"));
		hashtable.Add(QueueConstants.AdminAction.RetryCorrelation, PJUtility.GetLocalizedString("ADMIN_QUEUE_ADMINACTION_RETRYCORRELATION"));
		hashtable.Add(QueueConstants.AdminAction.UnblockCorrelation, PJUtility.GetLocalizedString("ADMIN_QUEUE_ADMINACTION_UNBLOCKCORRELATION"));
		hashtable.Add(QueueConstants.AdminAction.CancelJob, PJUtility.GetLocalizedString("ADMIN_QUEUE_ADMINACTION_CANCELJOB"));
		hashtable.Add(QueueConstants.AdminAction.RetryJob, PJUtility.GetLocalizedString("ADMIN_QUEUE_ADMINACTION_RETRYJOB"));
		hashtable.Add(QueueConstants.AdminAction.CanceledByEventHandler, PJUtility.GetLocalizedString("ADMIN_QUEUE_ADMINACTION_CANCELEDBYEVENTHANDLER"));
		return hashtable;
	}

	private static Hashtable GetMsgPriorityMap()
	{
		Hashtable hashtable = new Hashtable();
		hashtable.Add(QueueConstants.QueueMsgPriority.Unknown, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGPRIORITY_UNKNOWN"));
		hashtable.Add(QueueConstants.QueueMsgPriority.RecoverPriority, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGPRIORITY_RECOVERPRIORITY"));
		hashtable.Add(QueueConstants.QueueMsgPriority.HighPriority, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGPRIORITY_HIGHPRIORITY"));
		hashtable.Add(QueueConstants.QueueMsgPriority.MediumHighPriority, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGPRIORITY_MEDIUMHIGHPRIORITY"));
		hashtable.Add(QueueConstants.QueueMsgPriority.StandardPriority, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGPRIORITY_STANDARDPRIORITY"));
		hashtable.Add(QueueConstants.QueueMsgPriority.MediumLowPriority, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGPRIORITY_MEDIUMLOWPRIORITY"));
		hashtable.Add(QueueConstants.QueueMsgPriority.LowPriority, PJUtility.GetLocalizedString("ADMIN_QUEUE_MSGPRIORITY_LOWPRIORITY"));
		return hashtable;
	}

	private static Hashtable GetCorrelationPriorityMap()
	{
		Hashtable hashtable = new Hashtable();
		hashtable.Add(QueueConstants.CorrelationPriority.Unknown, PJUtility.GetLocalizedString("ADMIN_QUEUE_CORRELATIONPRIORITY_UNKNOWN"));
		hashtable.Add(QueueConstants.CorrelationPriority.HighPriority, PJUtility.GetLocalizedString("ADMIN_QUEUE_CORRELATIONPRIORITY_HIGHPRIORITY"));
		hashtable.Add(QueueConstants.CorrelationPriority.StandardPriority, PJUtility.GetLocalizedString("ADMIN_QUEUE_CORRELATIONPRIORITY_STANDARDPRIORITY"));
		hashtable.Add(QueueConstants.CorrelationPriority.LowPriority, PJUtility.GetLocalizedString("ADMIN_QUEUE_CORRELATIONPRIORITY_LOWPRIORITY"));
		return hashtable;
	}
}
