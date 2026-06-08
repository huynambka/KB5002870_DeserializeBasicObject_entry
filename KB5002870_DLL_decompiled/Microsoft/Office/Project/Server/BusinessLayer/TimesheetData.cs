using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.TimeSheets;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetData : IBatchableEdit
{
	protected class TaskData
	{
		private DataRow TaskRow { get; set; }

		internal Guid TaskUid => TaskRow.Field<Guid>("TASK_UID");

		internal bool TaskIsManual => TaskRow.Field<bool?>("TASK_IS_MANUAL") ?? false;

		internal DateTime? SummaryTaskStartDate => TaskRow.Field<DateTime?>("SUMMARY_TASK_START_DATE");

		internal DateTime? SummaryTaskFinishDate => TaskRow.Field<DateTime?>("SUMMARY_TASK_FINISH_DATE");

		internal DateTime? PinnedTaskStartDate => TaskRow.Field<DateTime?>("PIN_TASK_START_DATE");

		internal DateTime? PinnedTaskFinishDate => TaskRow.Field<DateTime?>("PIN_TASK_FINISH_DATE");

		internal string TaskHierarchy => TaskRow.Field<string>("TASK_HIERARCHY");

		internal TaskData(DataRow taskRow)
		{
			TaskRow = taskRow;
		}
	}

	protected class AssignmentData
	{
		internal DataRow AssignmentRow { get; private set; }

		internal bool SendUpdateNeeded => AssignmentRow.Field<bool?>("WASSN_SEND_UPDATE_NEEDED") == true;

		internal TaskManagement.StatusApprovalType ApprovalStatus => (TaskManagement.StatusApprovalType)AssignmentRow.Field<byte>("ASSN_TRANS_ACTION_ENUM");

		internal bool RejectedByManager => AssignmentRow.Field<byte?>("ASSN_TRANS_ACTION_ENUM") == 2;

		internal bool Submitted => !AssignmentRow.IsNull("SUBMITTED");

		internal Guid AssignmentUid => AssignmentRow.Field<Guid>("ASSN_UID");

		internal Guid TaskUid => AssignmentRow.Field<Guid>("TASK_UID");

		internal Guid ProjectUid => AssignmentRow.Field<Guid>("PROJ_UID");

		internal AssignmentData(DataRow assignmentRow)
		{
			AssignmentRow = assignmentRow;
		}
	}

	private TimesheetDataSet.HeadersRow _header;

	private TimesheetDataSet _tsDs;

	private Dictionary<Guid, AssignmentData> _uidToAssignment;

	private Dictionary<Guid, TaskData> _uidToRow;

	public bool IsTimesheetInProgress
	{
		get
		{
			if (Status != TimesheetEnum.Status.InProgress)
			{
				return Status == TimesheetEnum.Status.Rejected;
			}
			return true;
		}
	}

	public TimesheetEnum.Status Status
	{
		get
		{
			return (TimesheetEnum.Status)_header.TS_STATUS_ENUM;
		}
		set
		{
			_header.TS_STATUS_ENUM = (byte)value;
		}
	}

	public Guid CreatorUid => _header.TS_CREATOR_RES_UID;

	protected TimesheetEnum.PreloadType PreloadType => (TimesheetEnum.PreloadType)_header.TS_PRELOAD_TYPE;

	public int StartDayOfWeek => _header.TS_WEEK_STARTS_ON;

	public string CreatorName => _header.TS_CACHED_CREATOR_RES_NAME;

	public string ResourceName => _header.TS_CACHED_RES_NAME;

	public Guid TimesheetUid => _header.TS_UID;

	public bool ControlledByOwner => _header.TS_IS_CONTROLLED_BY_OWNER;

	public Guid ResourceUid => _header.RES_UID;

	public Guid ManagerUid
	{
		get
		{
			if (_header.IsRES_TIMESHEET_MGR_UIDNull())
			{
				return _header.RES_UID;
			}
			return _header.RES_TIMESHEET_MGR_UID;
		}
	}

	public string ManagerName => _header.Field<string>("TimesheetManagerName");

	public virtual bool ExceptionsNeedUpdate => _header.Field<bool?>("TS_NEED_EXCEPTIONS") == true;

	public Guid PeriodUid => _header.WPRD_UID;

	public TimesheetEnum.EntryMode EntryMode => (TimesheetEnum.EntryMode)_header.TS_ENTRY_MODE_ENUM;

	public string Name
	{
		get
		{
			return _header.TS_NAME;
		}
		set
		{
			_header.TS_NAME = value;
		}
	}

	public string Comment
	{
		get
		{
			if (!_header.IsTS_COMMENTSNull())
			{
				return _header.TS_COMMENTS;
			}
			return string.Empty;
		}
		set
		{
			_header.TS_COMMENTS = value;
		}
	}

	internal TimesheetData(TimesheetDataSet tsDs)
	{
		if (tsDs == null || tsDs.Headers == null || tsDs.Headers.Count != 1)
		{
			throw new ArgumentException("tsDs is not valid");
		}
		_tsDs = tsDs;
		_header = tsDs.Headers[0];
	}

	void IBatchableEdit.BeginEdit()
	{
		_tsDs.Lines.BeginLoadData();
		_tsDs.Actuals.BeginLoadData();
	}

	void IBatchableEdit.EndEdit()
	{
		_tsDs.Lines.EndLoadData();
		_tsDs.Actuals.EndLoadData();
	}

	protected virtual TimesheetDataSet.LinesRow AddTimesheetLine(Guid assignmentUid, Guid taskUid, Guid projectUid, Guid lineClassUid, string projectName, string assignmentName, TimesheetEnum.ValidationType validationType, TimesheetEnum.LineStatus lineStatus)
	{
		bool flag = false;
		Guid tS_LINE_UID = MakeGuid(TimesheetUid, assignmentUid);
		TimesheetDataSet.LinesRow linesRow = _tsDs.Lines.FindByTS_LINE_UID(tS_LINE_UID);
		if (linesRow == null || linesRow.TS_LINE_CLASS_UID != lineClassUid)
		{
			linesRow = _tsDs.Lines.NewLinesRow();
			linesRow.TS_UID = TimesheetUid;
			linesRow.TS_LINE_UID = tS_LINE_UID;
			linesRow.ASSN_UID = assignmentUid;
			flag = true;
		}
		linesRow.PROJ_UID = projectUid;
		linesRow.TASK_UID = taskUid;
		linesRow.TS_LINE_CLASS_UID = lineClassUid;
		linesRow.TS_LINE_CACHED_PROJ_NAME = projectName;
		linesRow.TS_LINE_CACHED_ASSIGN_NAME = assignmentName;
		linesRow.TS_LINE_VALIDATION_TYPE = (byte)validationType;
		linesRow.TS_LINE_STATUS = (byte)lineStatus;
		if (flag)
		{
			ULS.SendTraceTag(19800069u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "Adding new timesheet line {0} for the timesheet {1}", linesRow.TS_LINE_UID, linesRow.TS_UID);
			_tsDs.Lines.AddLinesRow(linesRow);
		}
		return linesRow;
	}

	protected void UpdateAssignmentTransInTimeSheetLines(IPlatformContext context)
	{
		IDictionary<Guid, Guid> assignmentTransactionsInSavedOrSubmittedState = GetAssignmentTransactionsInSavedOrSubmittedState(context, (from row in _tsDs.Lines.OfType<TimesheetDataSet.LinesRow>()
			select row.ASSN_UID).ToSet(), new List<int> { 0 });
		foreach (TimesheetDataSet.LinesRow item in _tsDs.Lines.OfType<TimesheetDataSet.LinesRow>())
		{
			if (assignmentTransactionsInSavedOrSubmittedState.ContainsKey(item.ASSN_UID) && (item.IsASSN_TRANS_UIDNull() || assignmentTransactionsInSavedOrSubmittedState[item.ASSN_UID] != item.ASSN_TRANS_UID))
			{
				item.ASSN_TRANS_UID = assignmentTransactionsInSavedOrSubmittedState[item.ASSN_UID];
			}
		}
	}

	protected void SaveData(IPlatformContext context, ISet<Guid> removedLineUids, ISet<Guid> removedAssignmentUids)
	{
		context.Dal.Operational.Timesheet.SaveTimesheet(TimesheetUid, context.ContextInfo.UserGuid, _tsDs, removedLineUids, removedAssignmentUids);
	}

	protected IDictionary<Guid, Guid> GetAssignmentTransactionsInSavedOrSubmittedState(IPlatformContext context, ISet<Guid> assignmentUids, IEnumerable<int> assignmentTransState)
	{
		IDictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
		if (assignmentTransState.All((int state) => state == 0 || state == 1) && assignmentUids != null && assignmentUids.Count > 0)
		{
			StatusTransactionDataSet statusTransactionDataSet = context.Dal.Operational.Statusing.ReadTransactionsByAssnUids(assignmentUids, assignmentTransState);
			if (statusTransactionDataSet.Tables != null && statusTransactionDataSet.Tables.Count > 0)
			{
				foreach (DataRow row in statusTransactionDataSet.Tables["StatusTransactions"].Rows)
				{
					Guid key = row.Field<Guid>("ASSN_UID");
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, row.Field<Guid>("ASSN_TRANS_UID"));
					}
				}
			}
			else
			{
				context.Error.SendTraceTag(19801032u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Medium, "There are no Assignment transactions for the set of AssignmentUids: {0}", PSDBUtility.GuidArrayToCommaDelimitedString(assignmentUids.ToArray()));
			}
		}
		return dictionary;
	}

	protected Guid GetNextApproverUid()
	{
		Guid result = Guid.Empty;
		TimesheetDataSet.ActionsRow actionsRow = _tsDs.Actions.OfType<TimesheetDataSet.ActionsRow>().FirstOrDefault();
		if (actionsRow != null)
		{
			result = actionsRow.RES_UID;
		}
		return result;
	}

	protected bool UpdateExceptions(IPlatformContext context)
	{
		return TimeSheetNonWorkingTime.GetInstance(context, _tsDs).UpdateExceptions();
	}

	protected void ClearAudits()
	{
		_tsDs.Audits.Clear();
	}

	private bool IsAuditableWorkPresent(ActualsData actuals)
	{
		if (!(actuals.ActualWork != 0m) && !(actuals.OvertimeWork != 0m) && !(actuals.NonbillableWork != 0m) && !(actuals.NonbillableOvertimeWork != 0m))
		{
			return actuals.Planned != 0m;
		}
		return true;
	}

	protected void AuditNewActuals(Guid auditUid, Actuals actuals)
	{
		if (IsAuditableWorkPresent(actuals))
		{
			TimesheetDataSet.AuditsRow auditsRow = CreateNewAuditRow(auditUid, actuals);
			auditsRow.TS_ACT_AUD_DELTA_VALUE = actuals.ActualWork;
			auditsRow.TS_ACT_AUD_OVT_DELTA_VALUE = actuals.OvertimeWork;
			auditsRow.TS_ACT_AUD_NONBILL_DELTA_VALUE = actuals.NonbillableWork;
			auditsRow.TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE = actuals.NonbillableOvertimeWork;
			auditsRow.TS_ACT_AUD_PLAN_DELTA_VALUE = actuals.Planned;
			auditsRow.TS_ACT_AUD_OPERATION_ENUM = 1;
			_tsDs.Audits.AddAuditsRow(auditsRow);
		}
	}

	protected void AuditRemoveActuals(Guid auditUid, Actuals actuals)
	{
		if (actuals.ParentLine.State != DataRowState.Deleted && IsAuditableWorkPresent(actuals.OriginalValues))
		{
			TimesheetDataSet.AuditsRow auditsRow = CreateNewAuditRow(auditUid, (actuals.State != DataRowState.Deleted) ? actuals : actuals.OriginalValues);
			auditsRow.TS_ACT_AUD_DELTA_VALUE = -actuals.OriginalValues.ActualWork;
			auditsRow.TS_ACT_AUD_OVT_DELTA_VALUE = -actuals.OriginalValues.OvertimeWork;
			auditsRow.TS_ACT_AUD_NONBILL_DELTA_VALUE = -actuals.OriginalValues.NonbillableWork;
			auditsRow.TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE = -actuals.OriginalValues.NonbillableOvertimeWork;
			auditsRow.TS_ACT_AUD_PLAN_DELTA_VALUE = -actuals.OriginalValues.Planned;
			auditsRow.TS_ACT_AUD_OPERATION_ENUM = 0;
			_tsDs.Audits.AddAuditsRow(auditsRow);
		}
	}

	protected IList<TimeSheet.NewTask> GetNewTasks(IEnumerable<Guid> userAddedAssignments, TimesheetLineClass newLineClass, DateTime periodStart, string tableName)
	{
		List<TimeSheet.NewTask> newTasks = new List<TimeSheet.NewTask>();
		DataTable dataTable = _tsDs.Tables[tableName];
		if (dataTable != null)
		{
			HashSet<Guid> existingAssignments = (from row in _tsDs.Lines.Rows.OfType<TimesheetDataSet.LinesRow>()
				select row.ASSN_UID).Concat(userAddedAssignments).ToSet();
			(from row in dataTable.Rows.OfType<DataRow>()
				where !existingAssignments.Contains(row.Field<Guid>("ASSN_UID"))
				select row).Apply(delegate(DataRow row)
			{
				if (!(DateTime.UtcNow < periodStart) || (!(row.Field<DateTime>("ASSN_FINISH_DATE") < periodStart) && !(row.Field<decimal>("ASSN_REM_WORK") == 0m)))
				{
					if (row.Table.Columns.Contains("WASSN_REMOVED_BY_RES") && row.Table.Columns.Contains("ASSN_TRANS_ACTION_ENUM"))
					{
						byte? b = row.Field<byte?>("WASSN_REMOVED_BY_RES");
						if (b == 1 && b.HasValue && row.Field<byte>("ASSN_TRANS_ACTION_ENUM") != 2)
						{
							return;
						}
					}
					if (!row.Table.Columns.Contains("PROJ_IS_VISIBILITY_MODE") || row.Field<bool?>("PROJ_IS_VISIBILITY_MODE") != true)
					{
						newTasks.Add(new TimeSheet.NewTask
						{
							assnUid = row.Field<Guid>("ASSN_UID"),
							taskUid = row.Field<Guid>("TASK_UID"),
							lineUid = MakeGuid(TimesheetUid, row.Field<Guid>("ASSN_UID")),
							projUid = row.Field<Guid>("PROJ_UID"),
							catUid = newLineClass.LineUid,
							catName = newLineClass.Name,
							catType = (int)newLineClass.ClassType,
							validationType = 1,
							taskName = row.Field<string>("TASK_NAME"),
							projName = row.Field<string>("PROJ_NAME"),
							comment = string.Empty
						});
					}
				}
			});
		}
		return newTasks;
	}

	internal static Guid MakeGuid(Guid guid1, Guid guid2)
	{
		byte[] buffer = guid1.ToByteArray().Concat(guid2.ToByteArray()).ToArray();
		using SHA256 sHA = SHA256.Create();
		byte[] b = sHA.ComputeHash(buffer).Take(16).ToArray();
		return new Guid(b);
	}

	public DataRow GetCustomFieldDefinition(Guid mdPropUid)
	{
		return _tsDs.Tables["CFDefinition"].Rows.OfType<DataRow>().FirstOrDefault((DataRow row) => row.Field<Guid>("MD_PROP_UID") == mdPropUid || row.Field<Guid>("MD_PROP_UID_SECONDARY") == mdPropUid);
	}

	protected TimesheetDataSet.CustomFieldsRow CreateNewCustomFieldRow(Guid mdPropUid)
	{
		DataRow customFieldDefinition = GetCustomFieldDefinition(mdPropUid);
		if (customFieldDefinition == null)
		{
			return null;
		}
		TimesheetDataSet.CustomFieldsRow customFieldsRow = _tsDs.CustomFields.NewCustomFieldsRow();
		customFieldsRow.TS_UID = TimesheetUid;
		customFieldsRow.MD_PROP_UID = customFieldDefinition.Field<Guid>("MD_PROP_UID_SECONDARY");
		customFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
		customFieldsRow.TS_LINE_UID = Guid.Empty;
		customFieldsRow.MD_PROP_ID = customFieldDefinition.Field<int>("MD_PROP_ID_SECONDARY");
		customFieldsRow.FIELD_TYPE_ENUM = customFieldDefinition.Field<byte>("MD_PROP_TYPE_ENUM");
		_tsDs.CustomFields.AddCustomFieldsRow(customFieldsRow);
		return customFieldsRow;
	}

	protected TimesheetDataSet.AuditsRow CreateNewAuditRow(Guid auditUid, ActualsData actuals)
	{
		TimesheetDataSet.AuditsRow auditsRow = _tsDs.Audits.NewAuditsRow();
		auditsRow.TS_LINE_UID = actuals.ParentLine.LineUid;
		auditsRow.TS_ACT_START_DATE = actuals.StartDate;
		auditsRow.TS_ACT_FINISH_DATE = actuals.FinishDate;
		auditsRow.TS_ACT_AUD_UID = auditUid;
		auditsRow.RES_UID = actuals.ParentLine.ParentTimesheet.AuditorUid;
		auditsRow.TS_ACT_AUD_CACHED_RES_NAME = actuals.ParentLine.ParentTimesheet.AuditorName;
		auditsRow.TS_ACT_AUD_RES_ROLE = (byte)actuals.ParentLine.ParentTimesheet.AuditorType;
		return auditsRow;
	}

	protected TimesheetDataSet.ActualsRow NewActualsRow(Guid lineUid, DateTime startDate, DateTime finishDate)
	{
		TimesheetDataSet.ActualsRow actualsRow = _tsDs.Actuals.NewActualsRow();
		actualsRow.TS_LINE_UID = lineUid;
		actualsRow.TS_ACT_START_DATE = startDate;
		actualsRow.TS_ACT_FINISH_DATE = finishDate;
		actualsRow.TS_ACT_PLAN_VALUE = 0m;
		actualsRow.TS_ACT_VALUE = 0m;
		actualsRow.TS_ACT_OVT_VALUE = 0m;
		actualsRow.TS_ACT_NON_BILLABLE_VALUE = 0m;
		actualsRow.TS_ACT_NON_BILLABLE_OVT_VALUE = 0m;
		_tsDs.Actuals.AddActualsRow(actualsRow);
		return actualsRow;
	}

	protected void DeleteTimesheetLine(Guid lineUid)
	{
		_tsDs.Lines.OfType<TimesheetDataSet.LinesRow>().FirstOrDefault((TimesheetDataSet.LinesRow line) => line.RowState != DataRowState.Deleted && line.TS_LINE_UID == lineUid)?.Delete();
	}

	public bool HasCustomFieldDefinition(Guid mdPropUid)
	{
		if (_tsDs.Tables["CFDefinition"] == null)
		{
			return false;
		}
		return _tsDs.Tables["CFDefinition"].Rows.OfType<DataRow>().Any((DataRow row) => row.Field<Guid>("MD_PROP_UID") == mdPropUid || row.Field<Guid>("MD_PROP_UID_SECONDARY") == mdPropUid);
	}

	protected TimesheetDataSet GetDataSet()
	{
		return _tsDs;
	}

	protected AssignmentData FindAssignment(Guid assignmentUid)
	{
		if (_tsDs.Tables["Assignments"] == null)
		{
			return null;
		}
		if (_uidToAssignment == null)
		{
			_uidToAssignment = (from row in _tsDs.Tables["Assignments"].Rows.OfType<DataRow>()
				select new AssignmentData(row)).ToDictionary((AssignmentData row) => row.AssignmentUid);
		}
		AssignmentData value = null;
		_uidToAssignment.TryGetValue(assignmentUid, out value);
		return value;
	}

	protected TaskData FindTask(Guid taskUid)
	{
		if (_tsDs.Tables["Tasks"] == null)
		{
			return null;
		}
		if (_uidToRow == null)
		{
			_uidToRow = (from row in _tsDs.Tables["Tasks"].Rows.OfType<DataRow>()
				select new TaskData(row)).ToDictionary((TaskData tr) => tr.TaskUid);
		}
		TaskData value = null;
		_uidToRow.TryGetValue(taskUid, out value);
		return value;
	}
}
