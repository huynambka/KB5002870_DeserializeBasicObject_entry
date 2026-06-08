using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.TimeSheets;

internal class TimeSheetState
{
	internal class TimeSheetOperations
	{
		public bool IsUpdateAllowed { get; private set; }

		public string UpdateExplanation { get; private set; }

		internal static TimeSheetOperations GetOwnerInstance(TimesheetEnum.Status status, bool isPeriodOpen)
		{
			if (!isPeriodOpen)
			{
				if (status == TimesheetEnum.Status.InProgress || status == TimesheetEnum.Status.Rejected)
				{
					return new TimeSheetOperations(canUpdate: false, "TIMESHEET_NO_UPDATE_PERIOD_CLOSED");
				}
				return new TimeSheetOperations(canUpdate: false, "TIMESHEET_NO_UPDATE_PERIOD_CLOSED");
			}
			if (status == TimesheetEnum.Status.InProgress || status == TimesheetEnum.Status.Rejected)
			{
				return new TimeSheetOperations(canUpdate: true, string.Empty);
			}
			return new TimeSheetOperations(canUpdate: false, "TIMESHEET_NO_UPDATE_PENDING_REVIEW");
		}

		internal static TimeSheetOperations GetAdjustersInstance(TimesheetEnum.Status status, bool isPeriodOpen)
		{
			if (status == TimesheetEnum.Status.InProgress || status == TimesheetEnum.Status.PendingSubmit)
			{
				return new TimeSheetOperations(canUpdate: false, "TIMESHEET_NO_UPDATE_OWNER_MODIFYING");
			}
			return new TimeSheetOperations(canUpdate: true, string.Empty);
		}

		internal static TimeSheetOperations GetApproverAccepterInstance(TimesheetEnum.Status status, bool isPeriodOpen)
		{
			if (status == TimesheetEnum.Status.InProgress || status == TimesheetEnum.Status.Rejected)
			{
				return new TimeSheetOperations(canUpdate: false, "TIMESHEET_NO_UPDATE_OWNER_MODIFYING");
			}
			return new TimeSheetOperations(canUpdate: true, string.Empty);
		}

		internal static TimeSheetOperations GetFinalApproverInstance(TimesheetEnum.Status status, bool isPeriodOpen)
		{
			switch (status)
			{
			case TimesheetEnum.Status.InProgress:
			case TimesheetEnum.Status.Approved:
			case TimesheetEnum.Status.Rejected:
				return new TimeSheetOperations(canUpdate: false, "TIMESHEET_NO_UPDATE_OWNER_MODIFYING");
			default:
				return new TimeSheetOperations(canUpdate: true, string.Empty);
			}
		}

		protected TimeSheetOperations(bool canUpdate, string updateExplaination)
		{
			IsUpdateAllowed = canUpdate;
			UpdateExplanation = updateExplaination;
		}
	}

	public TimeSheetOperations Adjuster { get; set; }

	public TimeSheetOperations Owner { get; private set; }

	public TimeSheetOperations Accepter { get; private set; }

	public TimeSheetOperations FinalApprover { get; private set; }

	public static TimeSheetState GetInstance(Timesheet timesheet)
	{
		return GetInstance(timesheet.Status, timesheet.Period.PeriodState);
	}

	public static TimeSheetState GetInstance(TimesheetEnum.Status status, TimesheetEnum.PeriodState periodState)
	{
		bool isPeriodOpen = TimesheetEnum.PeriodState.Open == periodState;
		return new TimeSheetState(TimeSheetOperations.GetOwnerInstance(status, isPeriodOpen), TimeSheetOperations.GetAdjustersInstance(status, isPeriodOpen), TimeSheetOperations.GetApproverAccepterInstance(status, isPeriodOpen), TimeSheetOperations.GetFinalApproverInstance(status, isPeriodOpen));
	}

	protected TimeSheetState(TimeSheetOperations owner, TimeSheetOperations adjuster, TimeSheetOperations accepter, TimeSheetOperations finalApprover)
	{
		Owner = owner;
		Adjuster = adjuster;
		Accepter = accepter;
		FinalApprover = finalApprover;
	}

	public TimeSheetOperations PermissionsByResType(TimesheetEnum.AuditResType resourceType)
	{
		switch (resourceType)
		{
		case TimesheetEnum.AuditResType.Owner:
		case TimesheetEnum.AuditResType.Surrogate:
			return Owner;
		case TimesheetEnum.AuditResType.FinalApprover:
			return FinalApprover;
		case TimesheetEnum.AuditResType.Adjuster:
			return Adjuster;
		case TimesheetEnum.AuditResType.FinalApproverAdjuster:
		case TimesheetEnum.AuditResType.AccepterAdjuster:
			return Accepter;
		default:
			throw new ArgumentException("Invalid resourceType", "resourceType");
		}
	}
}
