using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class QueueStatusPage : PJWebPage
{
	protected XmlGrid JobsGrid;

	protected ItemSwapper itemSwapperJobTypes;

	protected ItemSwapper itemSwapperJobStates;

	protected ItemSwapper itemSwapperColumns;

	protected ItemSwapper itemSwapperProjects;

	protected DropDownList mnuChooseFilter;

	protected HtmlInputText idStart;

	protected HtmlInputText idEnd;

	protected TextBox idMaxRows;

	protected InputFormSection HowFarBack;

	protected InputFormSection ChooseProjects;

	protected InputFormSection ChooseJobTypes;

	protected InputFormSection ChooseJobStates;

	protected InputFormSection ChooseIDs;

	protected HtmlInputHidden ColumnsBetaValues;

	protected HtmlInputHidden JobStatesBetaValues;

	protected HtmlInputHidden JobTypesBetaValues;

	protected HtmlInputHidden ProjectsBetaValues;

	protected HtmlInputHidden ColumnsAlphaValues;

	protected HtmlInputHidden JobStatesAlphaValues;

	protected HtmlInputHidden JobTypesAlphaValues;

	protected HtmlInputHidden ProjectsAlphaValues;

	protected HtmlInputHidden Caller;

	protected HtmlInputHidden SelectedRows;

	protected RadioButton rbJobID;

	protected RadioButton rbJobGroupID;

	protected TextBox txtJobID;

	protected TextBox txtJobGroupID;

	protected CheckBox cbCancelJobsGettingQueued;

	protected Toolbar toolbar;

	protected int NumberOfRows;

	protected bool sortByPosition;

	protected ToolbarButton retry;

	protected ToolbarButton cancel;

	protected ToolbarButton refresh;

	protected ToolbarButton filter;

	protected HtmlInputHidden SelectedCorrelation;

	protected HtmlInputHidden SelectedQueueId;

	protected QueueConstants.JobState[] defaultBlockedStates = new QueueConstants.JobState[7]
	{
		QueueConstants.JobState.ReadyForProcessing,
		QueueConstants.JobState.SendIncomplete,
		QueueConstants.JobState.Failed,
		QueueConstants.JobState.CorrelationBlocked,
		QueueConstants.JobState.OnHold,
		QueueConstants.JobState.Sleeping,
		QueueConstants.JobState.ReadyForLaunch
	};

	protected TextConverter _tc;

	private DateTime _today;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.Queue;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		QueueStatusDataSet queueStatusDataSet = CreateDataSet(JobsGrid);
		NumberOfRows = queueStatusDataSet.Status.Count;
		if (sortByPosition)
		{
			QueueUI.InitGrid(JobsGrid, queueStatusDataSet, isWebPart: false, isPostBack: false, string.Empty);
			JobsGrid.GridStructure.SortColumns.Clear();
			JobsGrid.GridStructure.AddSortColumn("StrQueueId", ListSortDirection.Ascending);
			JobsGrid.GridStructure.AddSortColumn("QueuePosition", ListSortDirection.Ascending);
			sortByPosition = false;
		}
		else
		{
			QueueUI.InitGrid(JobsGrid, queueStatusDataSet, isWebPart: false, ((Control)(object)this).Page.IsPostBack, ColumnsBetaValues.Value);
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		_today = PJUtility.GetTodaysLocalDate();
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_QUEUE");
		SPPageContentManager.RegisterOnSubmitStatement((Page)(object)this, typeof(Page), "savevalues", "SaveItemSwapperValues()");
		AddClientIDReferences();
		if (((Control)(object)this).Page.IsPostBack)
		{
			ProcessCommand();
		}
		else
		{
			idEnd.Value = base.PjTextConverter.Date.ToString(_today, DateFormatType.ShortDate);
			idStart.Value = base.PjTextConverter.Date.ToString(_today.AddDays(-7.0), DateFormatType.ShortDate);
		}
		InitItemSwapperControls();
		InitToolbar();
		LogUserEngagement("Queue");
	}

	private void InitToolbar()
	{
		string sTitle = string.Format("{0}: {1}.", PJUtility.GetLocalizedString("ADMIN_QUEUE_RETRY_JOBS_BTN_TOOLTIP_PREFIX"), PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_FAILED"));
		string sTitle2 = string.Format("{0}: {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}.", PJUtility.GetLocalizedString("ADMIN_QUEUE_CANCEL_JOBS_BTN_TOOLTIP_PREFIX"), PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_READYFORPROCESSING"), PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_ONHOLD"), PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_READYFORLAUNCH"), PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_SLEEPING"), PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_SENDINCOMPLETE"), PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_PROCESSING"), PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_CORRELATIONBLOCKED"), PJUtility.GetLocalizedString("ADMIN_QUEUE_JOBSTATE_FAILED"));
		retry = new ToolbarButton("tbRetry", PJUtility.GetLocalizedString("ADMIN_QUEUE_RETRY_JOBS_BTN"), sTitle, "T", PJUtility.WSSImagePath("Redo.Gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		cancel = new ToolbarButton("tbCancel", PJUtility.GetLocalizedString("ADMIN_QUEUE_CANCEL_JOBS_BTN"), sTitle2, "C", PJUtility.WSSImagePath("Delete.Gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		refresh = new ToolbarButton("tbRefresh", PJUtility.GetLocalizedString("ADMIN_QUEUE_REFRESH_STATUS_BTN"), null, "R", PJUtility.WSSImagePath("Refresh.Gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None, isReadOnlySafe: true);
		if (string.IsNullOrEmpty(SelectedCorrelation.Value))
		{
			filter = new ToolbarButton("tbFilter", PJUtility.GetLocalizedString("ADMIN_QUEUE_VIEW_RELATED_JOBS"), null, "V", PJUtility.PWAImagePath("VO_Filter.Gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None, isReadOnlySafe: true);
		}
		else
		{
			filter = new ToolbarButton("tbFilter", PJUtility.GetLocalizedString("ADMIN_QUEUE_VIEW_RELATED_JOBS_OFF"), null, "V", PJUtility.WSSImagePath("FilterOff.Gif"), null, null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		}
		toolbar.PjContext = base.PjContext;
		toolbar.Add(retry);
		toolbar.Add(cancel);
		toolbar.Add(filter);
		toolbar.Add(refresh);
		retry.OnClientClick = "Button_OnClick(PJUnescape('" + PJUtility.PJEscape(PJUtility.GetLocalizedString("ADMIN_QUEUE_RETRY_JOBS_BTN")) + "'));";
		cancel.OnClientClick = "Button_OnClick(PJUnescape('" + PJUtility.PJEscape(PJUtility.GetLocalizedString("ADMIN_QUEUE_CANCEL_JOBS_BTN")) + "'));";
		refresh.OnClientClick = "Button_OnClick('');";
		filter.OnClientClick = "Button_OnClick('Filter');";
		retry.Enabled = false;
		cancel.Enabled = false;
		filter.Enabled = !string.IsNullOrEmpty(SelectedCorrelation.Value);
	}

	private void GetHistoryRangeInput(out DateTime start, out DateTime now, out int maxRows)
	{
		try
		{
			start = base.PjTextConverter.Date.Parse(idStart.Value, MissingTimeAction.None);
			now = base.PjTextConverter.Date.Parse(idEnd.Value, MissingTimeAction.None);
			maxRows = int.Parse(idMaxRows.Text, Thread.CurrentThread.CurrentCulture);
		}
		catch (FormatException)
		{
			start = (now = _today);
			maxRows = 500;
		}
		DateTime currentLocalDateTime = PJUtility.GetCurrentLocalDateTime();
		if (start > currentLocalDateTime || now > currentLocalDateTime || start > now)
		{
			start = (now = _today);
		}
		if (maxRows < 1)
		{
			maxRows = 500;
		}
		idStart.Value = base.PjTextConverter.Date.ToString(start, DateFormatType.ShortDate);
		idEnd.Value = base.PjTextConverter.Date.ToString(now, DateFormatType.ShortDate);
		idMaxRows.Text = maxRows.ToString(Thread.CurrentThread.CurrentCulture);
		now += new TimeSpan(1, 0, 0, 0);
	}

	private QueueStatusDataSet CreateDataSet(XmlGrid JobsGrid)
	{
		QueueStatusDataSet ds = null;
		QueueStatusDataSet oldBlockedJobs = null;
		bool includeWaitTime = QueueUI.IncludeWaitTime(ColumnsBetaValues.Value);
		GetBetaValues(out var SelectedJobStates, out var SelectedJobTypes, out var SelectedProjects);
		List<QueueConstants.JobState> blockedStates = new List<QueueConstants.JobState>();
		QueueConstants.JobState[] array = SelectedJobStates;
		foreach (QueueConstants.JobState jobState in array)
		{
			QueueConstants.JobState[] array2 = defaultBlockedStates;
			foreach (QueueConstants.JobState jobState2 in array2)
			{
				if (jobState == jobState2)
				{
					blockedStates.Add(jobState);
				}
			}
		}
		DateTime start = PJUtility.GetCurrentLocalDateTime();
		DateTime now = start;
		int maxRows = 0;
		GetHistoryRangeInput(out start, out now, out maxRows);
		QueueConstants.SortColumn sortColumn = QueueConstants.SortColumn.Undefined;
		QueueConstants.SortOrder sortOrder = QueueConstants.SortOrder.Undefined;
		if (((Control)(object)this).Page.IsPostBack)
		{
			QueueUI.GetSortParams(JobsGrid, out sortColumn, out sortOrder);
		}
		base.PjContext.TryPSITag(926487u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (!string.IsNullOrEmpty(SelectedCorrelation.Value))
			{
				Guid correlationUid = new Guid(SelectedCorrelation.Value);
				if (base.PjContext.IsCentralAdmin)
				{
					ds = base.PjContext.InProc.PWA.ElevatedQueueSystemReadAllJobStatusForCorrelation(correlationUid);
				}
				else
				{
					ds = psi.PWAWebService.QueueSystemReadAllJobStatusForCorrelation(correlationUid);
				}
			}
			else
			{
				switch (mnuChooseFilter.SelectedIndex)
				{
				case 0:
					if (!((Control)(object)this).Page.IsPostBack || (SelectedJobStates.Length != 0 && SelectedJobTypes.Length != 0))
					{
						if (base.PjContext.IsCentralAdmin)
						{
							ds = base.PjContext.InProc.PWA.ElevatedQueueSystemReadAllJobStatusUI(SelectedJobStates, SelectedJobTypes, start, now, maxRows, includeWaitTime, "", "", sortColumn, sortOrder);
						}
						else
						{
							ds = psi.PWAWebService.QueueSystemReadAllJobStatusUI(SelectedJobStates, SelectedJobTypes, start, now, maxRows, includeWaitTime, "", "", sortColumn, sortOrder);
						}
						if (blockedStates.Count > 0)
						{
							if (base.PjContext.IsCentralAdmin)
							{
								oldBlockedJobs = base.PjContext.InProc.PWA.ElevatedQueueSystemReadAllJobStatusUI(blockedStates.ToArray(), SelectedJobTypes, new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", sortColumn, sortOrder);
							}
							else
							{
								oldBlockedJobs = psi.PWAWebService.QueueSystemReadAllJobStatusUI(blockedStates.ToArray(), SelectedJobTypes, new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", sortColumn, sortOrder);
							}
							MergeQueueStatusDataSets(ds, oldBlockedJobs);
						}
					}
					break;
				case 1:
					if (!((Control)(object)this).Page.IsPostBack || (SelectedJobStates.Length != 0 && SelectedJobTypes.Length != 0))
					{
						if (base.PjContext.IsCentralAdmin)
						{
							ds = base.PjContext.InProc.PWA.ElevatedQueueSystemReadMyJobStatusUI(SelectedJobTypes, SelectedJobStates, start, now, maxRows, includeWaitTime, "", "", sortColumn, sortOrder);
						}
						else
						{
							ds = psi.PWAWebService.QueueSystemReadMyJobStatusUI(SelectedJobTypes, SelectedJobStates, start, now, maxRows, includeWaitTime, "", "", sortColumn, sortOrder);
						}
						if (blockedStates.Count > 0)
						{
							if (base.PjContext.IsCentralAdmin)
							{
								oldBlockedJobs = base.PjContext.InProc.PWA.ElevatedQueueSystemReadMyJobStatusUI(SelectedJobTypes, blockedStates.ToArray(), new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", sortColumn, sortOrder);
							}
							else
							{
								oldBlockedJobs = psi.PWAWebService.QueueSystemReadMyJobStatusUI(SelectedJobTypes, blockedStates.ToArray(), new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", sortColumn, sortOrder);
							}
							MergeQueueStatusDataSets(ds, oldBlockedJobs);
						}
					}
					break;
				case 2:
					if (!((Control)(object)this).Page.IsPostBack || (SelectedJobStates.Length != 0 && SelectedJobTypes.Length != 0 && SelectedProjects.Length != 0))
					{
						if (base.PjContext.IsCentralAdmin)
						{
							ds = base.PjContext.InProc.PWA.ElevatedQueueSystemReadProjectJobStatusUI(SelectedProjects, SelectedJobTypes, SelectedJobStates, start, now, maxRows, includeWaitTime, "", "", sortColumn, sortOrder);
						}
						else
						{
							ds = psi.PWAWebService.QueueSystemReadProjectJobStatusUI(SelectedProjects, SelectedJobTypes, SelectedJobStates, start, now, maxRows, includeWaitTime, "", "", sortColumn, sortOrder);
						}
						if (blockedStates.Count > 0)
						{
							if (base.PjContext.IsCentralAdmin)
							{
								oldBlockedJobs = base.PjContext.InProc.PWA.ElevatedQueueSystemReadProjectJobStatusUI(SelectedProjects, SelectedJobTypes, blockedStates.ToArray(), new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", sortColumn, sortOrder);
							}
							else
							{
								oldBlockedJobs = psi.PWAWebService.QueueSystemReadProjectJobStatusUI(SelectedProjects, SelectedJobTypes, blockedStates.ToArray(), new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", sortColumn, sortOrder);
							}
							MergeQueueStatusDataSets(ds, oldBlockedJobs);
						}
					}
					break;
				case 3:
				{
					QueueStatusRequestDataSet queueStatusRequestDataSet = new QueueStatusRequestDataSet();
					if (rbJobID.Checked)
					{
						Guid jobGUID;
						try
						{
							jobGUID = new Guid(txtJobID.Text);
						}
						catch (FormatException)
						{
							if (base.PjContext.IsCentralAdmin)
							{
								ds = base.PjContext.InProc.PWA.ElevatedQueueSystemReadAllJobStatusUI(SelectedJobStates, SelectedJobTypes, start, now, maxRows, includeWaitTime, "", "", sortColumn, sortOrder);
							}
							else
							{
								ds = psi.PWAWebService.QueueSystemReadAllJobStatusUI(SelectedJobStates, SelectedJobTypes, start, now, maxRows, includeWaitTime, "", "", sortColumn, sortOrder);
							}
							if (blockedStates.Count > 0)
							{
								if (base.PjContext.IsCentralAdmin)
								{
									oldBlockedJobs = base.PjContext.InProc.PWA.ElevatedQueueSystemReadAllJobStatusUI(blockedStates.ToArray(), SelectedJobTypes, new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", sortColumn, sortOrder);
								}
								else
								{
									oldBlockedJobs = psi.PWAWebService.QueueSystemReadAllJobStatusUI(blockedStates.ToArray(), SelectedJobTypes, new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", sortColumn, sortOrder);
								}
								MergeQueueStatusDataSets(ds, oldBlockedJobs);
							}
							break;
						}
						queueStatusRequestDataSet.StatusRequest.AddStatusRequestRow(Guid.Empty, jobGUID, -1, -1);
					}
					else if (rbJobGroupID.Checked)
					{
						Guid jobGroupGUID;
						try
						{
							jobGroupGUID = new Guid(txtJobGroupID.Text);
						}
						catch (FormatException)
						{
							if (base.PjContext.IsCentralAdmin)
							{
								ds = base.PjContext.InProc.PWA.ElevatedQueueSystemReadAllJobStatusUI(SelectedJobStates, SelectedJobTypes, start, now, maxRows, includeWaitTime, "", "", sortColumn, sortOrder);
							}
							else
							{
								ds = psi.PWAWebService.QueueSystemReadAllJobStatusUI(SelectedJobStates, SelectedJobTypes, start, now, maxRows, includeWaitTime, "", "", sortColumn, sortOrder);
							}
							if (blockedStates.Count > 0)
							{
								if (base.PjContext.IsCentralAdmin)
								{
									oldBlockedJobs = base.PjContext.InProc.PWA.ElevatedQueueSystemReadAllJobStatusUI(blockedStates.ToArray(), SelectedJobTypes, new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", sortColumn, sortOrder);
								}
								else
								{
									oldBlockedJobs = psi.PWAWebService.QueueSystemReadAllJobStatusUI(blockedStates.ToArray(), SelectedJobTypes, new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", sortColumn, sortOrder);
								}
								MergeQueueStatusDataSets(ds, oldBlockedJobs);
							}
							break;
						}
						queueStatusRequestDataSet.StatusRequest.AddStatusRequestRow(jobGroupGUID, Guid.Empty, -1, -1);
					}
					if (base.PjContext.IsCentralAdmin)
					{
						ds = base.PjContext.InProc.PWA.ElevatedQueueSystemReadJobStatusUI(queueStatusRequestDataSet, includeWaitTime: false, "", "", sortColumn, sortOrder);
					}
					else
					{
						ds = psi.PWAWebService.QueueSystemReadJobStatusUI(queueStatusRequestDataSet, includeWaitTime: false, "", "", sortColumn, sortOrder);
					}
					break;
				}
				case 4:
				{
					QueueConstants.JobState[] jobStates2 = new QueueConstants.JobState[8]
					{
						QueueConstants.JobState.Processing,
						QueueConstants.JobState.ReadyForProcessing,
						QueueConstants.JobState.SendIncomplete,
						QueueConstants.JobState.Failed,
						QueueConstants.JobState.CorrelationBlocked,
						QueueConstants.JobState.OnHold,
						QueueConstants.JobState.ReadyForLaunch,
						QueueConstants.JobState.Sleeping
					};
					if (base.PjContext.IsCentralAdmin)
					{
						ds = base.PjContext.InProc.PWA.ElevatedQueueSystemReadAllJobStatusUI(jobStates2, null, new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", QueueConstants.SortColumn.QueuePosition, QueueConstants.SortOrder.Ascending);
					}
					else
					{
						ds = psi.PWAWebService.QueueSystemReadAllJobStatusUI(jobStates2, null, new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", QueueConstants.SortColumn.QueuePosition, QueueConstants.SortOrder.Ascending);
					}
					break;
				}
				case 5:
				{
					QueueConstants.JobState[] jobStates = new QueueConstants.JobState[3]
					{
						QueueConstants.JobState.SendIncomplete,
						QueueConstants.JobState.Failed,
						QueueConstants.JobState.CorrelationBlocked
					};
					if (base.PjContext.IsCentralAdmin)
					{
						ds = base.PjContext.InProc.PWA.ElevatedQueueSystemReadAllJobStatusUI(jobStates, null, new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", QueueConstants.SortColumn.QueuePosition, QueueConstants.SortOrder.Ascending);
					}
					else
					{
						ds = psi.PWAWebService.QueueSystemReadAllJobStatusUI(jobStates, null, new DateTime(1753, 1, 1), now, 500, includeWaitTime, "", "", QueueConstants.SortColumn.QueuePosition, QueueConstants.SortOrder.Ascending);
					}
					break;
				}
				}
			}
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
		if (ds == null)
		{
			ds = new QueueStatusDataSet();
		}
		return ds;
	}

	private void GetBetaValues(out QueueConstants.JobState[] SelectedJobStates, out QueueConstants.QueueMsgType[] SelectedJobTypes, out Guid[] SelectedProjects)
	{
		SelectedJobStates = null;
		SelectedJobTypes = null;
		SelectedProjects = null;
		if (((Control)(object)this).Page.IsPostBack)
		{
			string[] array = JobTypesBetaValues.Value.Split(QueueUIConstants.Separator, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = JobStatesBetaValues.Value.Split(QueueUIConstants.Separator, StringSplitOptions.RemoveEmptyEntries);
			string[] array3 = ProjectsBetaValues.Value.Split(QueueUIConstants.Separator, StringSplitOptions.RemoveEmptyEntries);
			SelectedJobStates = new QueueConstants.JobState[array2.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				SelectedJobStates[i] = (QueueConstants.JobState)int.Parse(array2[i], Thread.CurrentThread.CurrentCulture);
			}
			SelectedJobTypes = new QueueConstants.QueueMsgType[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				SelectedJobTypes[j] = (QueueConstants.QueueMsgType)int.Parse(array[j], Thread.CurrentThread.CurrentCulture);
			}
			if (mnuChooseFilter.SelectedIndex == 2)
			{
				SelectedProjects = new Guid[array3.Length];
				for (int k = 0; k < array3.Length; k++)
				{
					ref Guid reference = ref SelectedProjects[k];
					reference = new Guid(array3[k]);
				}
			}
			return;
		}
		SelectedJobStates = QueueUI.GetNonSuccessfulJobStates();
		ProjectDataSet.ProjectDataTable dt = null;
		base.PjContext.TryPSITag(926488u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (base.PjContext.IsCentralAdmin)
			{
				dt = base.PjContext.InProc.PWA.ElevatedProjectReadProjectList().Project;
			}
			else
			{
				dt = psi.PWAWebService.ProjectReadProjectList().Project;
			}
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
		StringBuilder stringBuilder = new StringBuilder(dt.Count);
		foreach (ProjectDataSet.ProjectRow item in dt)
		{
			stringBuilder.Append(PSDataTable.GetColumnAsGuid(item, "PROJ_UID").ToString() + ",");
		}
		ProjectsBetaValues.Value = stringBuilder.ToString();
	}

	private void ProcessCommand()
	{
		string[] JobGuidStrings = SelectedRows.Value.Split(QueueUIConstants.Separator, StringSplitOptions.RemoveEmptyEntries);
		if (JobGuidStrings.Length == 0 && string.IsNullOrEmpty(SelectedCorrelation.Value))
		{
			return;
		}
		base.PjContext.TryPSITag(926489u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (Caller.Value == PJUtility.GetLocalizedString("ADMIN_QUEUE_RETRY_JOBS_BTN"))
			{
				string[] array = JobGuidStrings;
				foreach (string g in array)
				{
					if (base.PjContext.IsCentralAdmin)
					{
						base.PjContext.InProc.QueueSystem.ElevatedRetryJob(new Guid(g));
					}
					else
					{
						psi.QueueSystemWebService.RetryJob(new Guid(g));
					}
				}
			}
			else if (Caller.Value == PJUtility.GetLocalizedString("ADMIN_QUEUE_CANCEL_JOBS_BTN"))
			{
				string[] array2 = JobGuidStrings;
				foreach (string g2 in array2)
				{
					if (base.PjContext.IsCentralAdmin)
					{
						base.PjContext.InProc.QueueSystem.ElevatedCancelJobAndCorrelation(new Guid(g2), cbCancelJobsGettingQueued.Checked);
					}
					else
					{
						psi.QueueSystemWebService.CancelJobAndCorrelation(new Guid(g2), cbCancelJobsGettingQueued.Checked);
					}
				}
			}
			else if (Caller.Value == "Filter")
			{
				if (string.IsNullOrEmpty(SelectedCorrelation.Value))
				{
					Guid[] jobUIDs = new Guid[1]
					{
						new Guid(JobGuidStrings[0])
					};
					QueueStatusDataSet queueStatusDataSet = null;
					queueStatusDataSet = ((!base.PjContext.IsCentralAdmin) ? psi.QueueSystemWebService.ReadJobStatusSimple(jobUIDs, includeWaitTime: false) : base.PjContext.InProc.QueueSystem.ElevatedReadJobStatusSimple(jobUIDs, includeWaitTime: false));
					SelectedCorrelation.Value = ((QueueStatusDataSet.StatusRow)queueStatusDataSet.Status.Rows[0]).CorrelationGUID.ToString();
					SelectedQueueId.Value = ((QueueStatusDataSet.StatusRow)queueStatusDataSet.Status.Rows[0]).QueueID.ToString(NumberFormatInfo.InvariantInfo);
				}
				else
				{
					HtmlInputHidden selectedQueueId = SelectedQueueId;
					string value = (SelectedCorrelation.Value = null);
					selectedQueueId.Value = value;
				}
			}
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
		Caller.Value = string.Empty;
	}

	protected void MnuChooseFilterSelectedIndexChanged(object sender, EventArgs e)
	{
		((Control)(object)ChooseProjects).Visible = false;
		((Control)(object)HowFarBack).Visible = false;
		((Control)(object)ChooseJobTypes).Visible = false;
		((Control)(object)ChooseJobStates).Visible = false;
		((Control)(object)ChooseIDs).Visible = false;
		HtmlInputHidden selectedQueueId = SelectedQueueId;
		string value = (SelectedCorrelation.Value = null);
		selectedQueueId.Value = value;
		switch (mnuChooseFilter.SelectedIndex)
		{
		case 0:
		case 1:
			((Control)(object)HowFarBack).Visible = true;
			((Control)(object)ChooseJobTypes).Visible = true;
			((Control)(object)ChooseJobStates).Visible = true;
			break;
		case 2:
			((Control)(object)ChooseProjects).Visible = true;
			((Control)(object)HowFarBack).Visible = true;
			((Control)(object)ChooseJobTypes).Visible = true;
			((Control)(object)ChooseJobStates).Visible = true;
			break;
		case 3:
			((Control)(object)ChooseIDs).Visible = true;
			break;
		case 4:
		case 5:
			sortByPosition = true;
			QueueUI.InitItemSwapper(ref itemSwapperColumns, ColumnsAlphaValues.Value, ColumnsBetaValues.Value, isPostBack: false);
			break;
		}
	}

	private void InitItemSwapperControls()
	{
		QueueUI.InitItemSwapper(ref itemSwapperColumns, ColumnsAlphaValues.Value, ColumnsBetaValues.Value, ((Control)(object)this).Page.IsPostBack);
		QueueUI.InitItemSwapper(ref itemSwapperJobTypes, JobTypesAlphaValues.Value, JobTypesBetaValues.Value, ((Control)(object)this).Page.IsPostBack);
		QueueUI.InitItemSwapper(ref itemSwapperJobStates, JobStatesAlphaValues.Value, JobStatesBetaValues.Value, ((Control)(object)this).Page.IsPostBack);
		if (mnuChooseFilter.SelectedIndex == 2)
		{
			QueueUI.InitItemSwapper(ref itemSwapperProjects, ProjectsAlphaValues.Value, ProjectsBetaValues.Value, ((Control)(object)this).Page.IsPostBack);
		}
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(cbCancelJobsGettingQueued);
		AddClientIDReference(mnuChooseFilter);
		AddClientIDReference(idEnd);
		AddClientIDReference(idStart);
		AddClientIDReference(idMaxRows);
		AddClientIDReference(rbJobID);
		AddClientIDReference(rbJobGroupID);
		AddClientIDReference(txtJobID);
		AddClientIDReference(txtJobGroupID);
		AddClientIDReference(SelectedCorrelation);
		AddClientIDReference(SelectedQueueId);
	}

	private static void MergeQueueStatusDataSets(QueueStatusDataSet mainDs, QueueStatusDataSet secondaryDs)
	{
		if (mainDs == null || secondaryDs == null || secondaryDs.Status.Count < 1)
		{
			return;
		}
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		if (!KillSwitch.QueueStatusDataSetHashCheckKillSwitch_IsActivated)
		{
			foreach (QueueStatusDataSet.StatusRow item in mainDs.Status)
			{
				int key = CreateQueueStatusRowHashCode(item);
				if (dictionary.ContainsKey(key))
				{
					PJUtility.SendTraceTag(36238679u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "Duplicate hash encountered while trying to add row with JobGuid {0}, CorrelationGUID {1} and JobGroupGUID {2} to dictionary", item.JobGUID, item.CorrelationGUID, item.JobGroupGUID);
				}
				else
				{
					dictionary.Add(key, value: true);
				}
			}
		}
		else
		{
			foreach (QueueStatusDataSet.StatusRow item2 in mainDs.Status)
			{
				dictionary.Add(CreateQueueStatusRowHashCode(item2), value: true);
			}
		}
		for (int num = secondaryDs.Status.Rows.Count - 1; num >= 0; num--)
		{
			QueueStatusDataSet.StatusRow statusRow2 = (QueueStatusDataSet.StatusRow)secondaryDs.Status.Rows[num];
			int key2 = CreateQueueStatusRowHashCode(statusRow2);
			if (dictionary.ContainsKey(key2))
			{
				statusRow2.Delete();
			}
			else
			{
				dictionary.Add(key2, value: true);
			}
		}
		secondaryDs.AcceptChanges();
		mainDs.Merge(secondaryDs.Status);
	}

	private static int CreateQueueStatusRowHashCode(QueueStatusDataSet.StatusRow row)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(row.QueueID);
		stringBuilder.Append(row.MessageType);
		stringBuilder.Append(row.QueueEntryTime);
		stringBuilder.Append(row.GroupPriority);
		stringBuilder.Append(row.CorrelationPriority);
		stringBuilder.Append(row.CorrelationGUID);
		stringBuilder.Append(row.JobGUID);
		stringBuilder.Append(row.JobGroupGUID);
		stringBuilder.Append(row.JobInfoGUID);
		stringBuilder.Append(row.ResourceGUID);
		stringBuilder.Append(row.MachineName);
		stringBuilder.Append(row.ServiceName);
		return stringBuilder.ToString().GetHashCode();
	}
}
