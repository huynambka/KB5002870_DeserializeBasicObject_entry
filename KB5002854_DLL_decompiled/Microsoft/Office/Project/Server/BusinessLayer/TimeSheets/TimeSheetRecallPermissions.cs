using System;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.TimeSheets;

internal class TimeSheetRecallPermissions
{
	public delegate TimesheetDataSet.ActionsDataTable ActionsDataTableDelegate();

	internal class RecallExplanations
	{
		public const string ApproverCannotRecallActiveTimeSheet = "The timesheet user is in the process of editing the timesheet.";

		public const string ApproverCannotRecallSubmission = "Only the owner of a timesheet can recall its submission.";

		public const string CannotRecallAcceptedAndProcessedTimesheets = "The timesheet has been accepted and processed.";

		public const string CannotRecallTimeSheetPendingSumbit = "The timesheet submit is still pending.";

		public const string OnlyOwnersAndPreviousApproverCanRecall = "Only owner or previous approvers can recall the timesheet.";

		public const string TimesheetAlreadyInProgress = "The timesheet has not been submitted.";
	}

	public bool IsRecallAllowed { get; private set; }

	public bool IsResourceOwner { get; private set; }

	public PSErrorID LastError { get; private set; }

	public string ErrorExplanation { get; private set; }

	public object[] ErrorParams { get; private set; }

	public static TimeSheetRecallPermissions GetInstance(Guid resourceUid, DataRow timesheetHeaderRow, ActionsDataTableDelegate actionDataTableDelegate)
	{
		TimeSheetRecallPermissions timeSheetRecallPermissions = new TimeSheetRecallPermissions();
		timeSheetRecallPermissions.InitializeForResource(resourceUid, timesheetHeaderRow, actionDataTableDelegate);
		return timeSheetRecallPermissions;
	}

	protected TimeSheetRecallPermissions()
	{
	}

	private void InitializeForResource(Guid resourceUid, DataRow timesheetHeaderRow, ActionsDataTableDelegate actionDataTableDelegate)
	{
		IsResourceOwner = resourceUid == (Guid)timesheetHeaderRow["RES_UID"];
		TimesheetEnum.Status status = (TimesheetEnum.Status)(byte)timesheetHeaderRow["TS_STATUS_ENUM"];
		if (status == TimesheetEnum.Status.Approved && (bool?)timesheetHeaderRow["TS_IS_PROCESSED"] == true)
		{
			IsRecallAllowed = false;
			SetLastError(PSErrorID.TimesheetIncorrectMode, (int)status);
			ErrorExplanation = "The timesheet has been accepted and processed.";
		}
		else if (IsResourceOwner)
		{
			InitializeForOwner(status);
		}
		else
		{
			InitializeForApprover(resourceUid, status, actionDataTableDelegate);
		}
	}

	private void InitializeForOwner(TimesheetEnum.Status timesheetStatus)
	{
		if (timesheetStatus == TimesheetEnum.Status.InProgress)
		{
			DenyRecallForIncorrectMode(timesheetStatus, "The timesheet has not been submitted.");
		}
		else
		{
			IsRecallAllowed = true;
		}
	}

	private void InitializeForApprover(Guid resourceUid, TimesheetEnum.Status timesheetStatus, ActionsDataTableDelegate actionDataTableDelegate)
	{
		switch (timesheetStatus)
		{
		case TimesheetEnum.Status.InProgress:
			DenyRecallForIncorrectMode(timesheetStatus, "The timesheet user is in the process of editing the timesheet.");
			return;
		case TimesheetEnum.Status.PendingSubmit:
			DenyRecallForIncorrectMode(timesheetStatus, "The timesheet submit is still pending.");
			return;
		case TimesheetEnum.Status.Submitted:
			DenyRecallForIncorrectMode(timesheetStatus, "Only the owner of a timesheet can recall its submission.");
			return;
		}
		if (IsResourceAPreviousApprover(resourceUid, actionDataTableDelegate()))
		{
			IsRecallAllowed = true;
			return;
		}
		IsRecallAllowed = false;
		SetLastError(PSErrorID.GeneralSecurityAccessDenied);
		ErrorExplanation = "Only owner or previous approvers can recall the timesheet.";
	}

	private bool IsResourceAPreviousApprover(Guid resourceUid, TimesheetDataSet.ActionsDataTable actionsDataTable)
	{
		return (from actionRow in actionsDataTable.OfType<TimesheetDataSet.ActionsRow>()
			where IsActionAnApprovalByResource(actionRow, resourceUid)
			select actionRow).Any();
	}

	private bool IsActionAnApprovalByResource(TimesheetDataSet.ActionsRow actionRow, Guid resourceUid)
	{
		if (resourceUid != actionRow.RES_UID)
		{
			return false;
		}
		TimesheetEnum.Action tS_ACTION_ENUM = (TimesheetEnum.Action)actionRow.TS_ACTION_ENUM;
		if (tS_ACTION_ENUM != TimesheetEnum.Action.Approve)
		{
			return tS_ACTION_ENUM == TimesheetEnum.Action.Reject;
		}
		return true;
	}

	private void DenyRecallForIncorrectMode(TimesheetEnum.Status timesheetStatus, string explanation)
	{
		IsRecallAllowed = false;
		SetLastError(PSErrorID.TimesheetIncorrectMode, (int)timesheetStatus);
		ErrorExplanation = explanation;
	}

	private void SetLastError(PSErrorID error, params object[] errorParams)
	{
		LastError = error;
		ErrorParams = errorParams;
	}
}
