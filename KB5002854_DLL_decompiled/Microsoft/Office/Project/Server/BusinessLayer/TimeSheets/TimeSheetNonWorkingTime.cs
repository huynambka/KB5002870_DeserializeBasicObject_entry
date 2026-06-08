using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer.TimeSheets;

internal class TimeSheetNonWorkingTime
{
	internal struct TimesheetTimePeriod
	{
		public DateTime Start;

		public DateTime Finish;

		public decimal Value;

		public decimal ActualValue;

		public decimal PlanedValue;

		public TimesheetTimePeriod(DateTime start, DateTime finish, decimal value, decimal actualValue, decimal planedValue)
		{
			Start = start;
			Finish = finish;
			Value = value;
			ActualValue = actualValue;
			PlanedValue = planedValue;
		}
	}

	private static int PendingNonWorkingTimeMessageRetryWait = 300;

	protected IPlatformContext _context { get; set; }

	protected TimesheetDataSet timesheetDS { get; set; }

	internal static TimeSheetNonWorkingTime GetInstance(IPlatformContext context, TimesheetDataSet timesheetDS)
	{
		return new TimeSheetNonWorkingTime(context, timesheetDS);
	}

	protected TimeSheetNonWorkingTime(IPlatformContext context, TimesheetDataSet timesheetDS)
	{
		_context = context;
		this.timesheetDS = timesheetDS;
	}

	public bool UpdateExceptions()
	{
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		Guid rES_UID = timesheetDS.Headers[0].RES_UID;
		_context.Error.SendTraceTag(1701393720u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start Update Timesheet Exceptions(tsUID='{0}', resUID='{1}') by resource '{2}'.", new object[3]
		{
			timesheetDS.Headers[0].TS_UID,
			rES_UID,
			_context.ResId
		}));
		Admin admin = new Admin(_context);
		TimesheetLineClassDataSet timesheetLineClassDataSet = admin.ReadLineClasses(TimesheetEnum.LineClassType.AllNonProject, TimesheetEnum.LineClassState.All);
		List<TimesheetTimePeriod> list = new List<TimesheetTimePeriod>();
		List<TimesheetTimePeriod> list2 = new List<TimesheetTimePeriod>();
		foreach (TimesheetDataSet.LinesRow line in timesheetDS.Lines)
		{
			if (line.RowState == DataRowState.Deleted)
			{
				continue;
			}
			TimesheetLineClassDataSet.LineClassesRow lineClassesRow = timesheetLineClassDataSet.LineClasses.FindByTS_LINE_CLASS_UID(line.TS_LINE_CLASS_UID);
			if (lineClassesRow == null || line.TS_LINE_STATUS != 1)
			{
				continue;
			}
			switch ((TimesheetEnum.LineClassType)lineClassesRow.TS_LINE_CLASS_TYPE)
			{
			case TimesheetEnum.LineClassType.NonWork:
			{
				TimesheetDataSet.ActualsRow[] actualsRows2 = line.GetActualsRows();
				foreach (TimesheetDataSet.ActualsRow actualsRow2 in actualsRows2)
				{
					decimal num2 = ((actualsRow2.TS_ACT_VALUE > 0m) ? actualsRow2.TS_ACT_VALUE : actualsRow2.TS_ACT_PLAN_VALUE);
					if (!(num2 <= 0m))
					{
						TimesheetTimePeriod timePeriod2 = new TimesheetTimePeriod(actualsRow2.TS_ACT_START_DATE, actualsRow2.TS_ACT_FINISH_DATE, num2, actualsRow2.TS_ACT_VALUE, actualsRow2.TS_ACT_PLAN_VALUE);
						MergeTimesheetTimePeriods(list, timePeriod2);
					}
				}
				break;
			}
			case TimesheetEnum.LineClassType.NonProject:
			{
				TimesheetDataSet.ActualsRow[] actualsRows = line.GetActualsRows();
				foreach (TimesheetDataSet.ActualsRow actualsRow in actualsRows)
				{
					decimal num = ((actualsRow.TS_ACT_VALUE > 0m) ? actualsRow.TS_ACT_VALUE : actualsRow.TS_ACT_PLAN_VALUE);
					if (!(num <= 0m))
					{
						TimesheetTimePeriod timePeriod = new TimesheetTimePeriod(actualsRow.TS_ACT_START_DATE, actualsRow.TS_ACT_FINISH_DATE, num, actualsRow.TS_ACT_VALUE, actualsRow.TS_ACT_PLAN_VALUE);
						MergeTimesheetTimePeriods(list2, timePeriod);
					}
				}
				break;
			}
			}
		}
		DataSet onePeriod = admin.GetOnePeriod(timesheetDS.Headers[0].WPRD_UID);
		DateTime wprdStart = (DateTime)onePeriod.Tables[0].Rows[0]["WPRD_START_DATE"];
		DateTime wprdFinish = (DateTime)onePeriod.Tables[0].Rows[0]["WPRD_FINISH_DATE"];
		FillEmptyNonWorkTimePeriods(list, wprdStart, wprdFinish);
		_context.Error.SendTraceTag(1701393721u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start Update Timesheet Calendar Exceptions(tsUID='{0}', resUID='{1}') by resource '{2}'.", new object[3]
		{
			timesheetDS.Headers[0].TS_UID,
			rES_UID,
			_context.ResId
		}));
		if (list.Count > 0)
		{
			NonWorkingTime[] array = new NonWorkingTime[list.Count];
			for (int k = 0; k < list.Count; k++)
			{
				string tS_NAME = timesheetDS.Headers[0].TS_NAME;
				array[k] = new NonWorkingTime(tS_NAME, list[k].Start, list[k].Finish, CommonFunc.ComputeDuration((double)list[k].Value, 10000.0));
			}
			if (!UpdateNonWorkingTimeForResource(rES_UID, array))
			{
				return false;
			}
		}
		_context.Error.SendTraceTag(1701393761u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End Update Timesheet Calendar Exceptions(tsUID='{0}', resUID='{1}') by resource '{2}'.", new object[3]
		{
			timesheetDS.Headers[0].TS_UID,
			rES_UID,
			_context.ResId
		}));
		_context.Error.SendTraceTag(1701393762u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Start Update Timesheet SRA Exceptions(tsUID='{0}', resUID='{1}') by resource '{2}'.", new object[3]
		{
			timesheetDS.Headers[0].TS_UID,
			rES_UID,
			_context.ResId
		}));
		List<TimephasedValue> list3 = new List<TimephasedValue>();
		List<TimephasedValue> list4 = new List<TimephasedValue>();
		for (int l = 0; l < list2.Count; l++)
		{
			list3.Add(new TimephasedValue
			{
				dtStart = list2[l].Start,
				dtFinish = list2[l].Finish.Date.AddDays(1.0),
				value = (double)list2[l].ActualValue
			});
			list4.Add(new TimephasedValue
			{
				dtStart = list2[l].Start,
				dtFinish = list2[l].Finish.Date.AddDays(1.0),
				value = (double)list2[l].Value
			});
		}
		SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(_context, DataStoreEnum.PublishedStore);
		SRATimephasedData sraTimePhasedData = new SRATimephasedData(timesheetDS.Headers[0].TS_NAME, list4.ToArray(), list3.ToArray());
		svrDataEditSRA.UpdateSummaryResourceAssignments(timesheetDS.Headers[0].TS_UID, rES_UID, sraTimePhasedData, list2.Count == 0);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		QueueSystem.SendReportingResourceChanged(_context, timesheetDS.Headers[0].RES_UID, ReportingResourceChangeType.All, ReportingChangeType.Alter);
		_context.Error.SendTraceTag(1701393763u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End Update Timesheet SRA Exceptions(tsUID='{0}', resUID='{1}') by resource '{2}'.", new object[3]
		{
			timesheetDS.Headers[0].TS_UID,
			rES_UID,
			_context.ResId
		}));
		_context.Error.SendTraceTag(1701393764u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End Update Timesheet Exceptions(tsUID='{0}', resUID='{1}') by resource '{2}'.", new object[3]
		{
			timesheetDS.Headers[0].TS_UID,
			rES_UID,
			_context.ResId
		}));
		return !_context.Error.HasErrors;
	}

	private void MergeTimesheetTimePeriods(List<TimesheetTimePeriod> timeList, TimesheetTimePeriod timePeriod)
	{
		for (int i = 0; i < timeList.Count; i++)
		{
			if ((timePeriod.Start <= timeList[i].Start && timePeriod.Finish > timeList[i].Start && timePeriod.Finish <= timeList[i].Finish) || (timePeriod.Start >= timeList[i].Start && timePeriod.Finish <= timeList[i].Finish) || (timePeriod.Start >= timeList[i].Start && timePeriod.Start < timeList[i].Finish && timePeriod.Finish >= timeList[i].Finish) || (timePeriod.Start <= timeList[i].Start && timePeriod.Finish >= timeList[i].Finish))
			{
				if (timeList[i].Start < timePeriod.Start)
				{
					timePeriod.Start = timeList[i].Start;
				}
				if (timeList[i].Finish > timePeriod.Finish)
				{
					timePeriod.Finish = timeList[i].Finish;
				}
				timePeriod.Value += timeList[i].Value;
				timePeriod.ActualValue += timeList[i].ActualValue;
				timePeriod.PlanedValue += timeList[i].PlanedValue;
				timeList.RemoveAt(i);
				MergeTimesheetTimePeriods(timeList, timePeriod);
				return;
			}
			if (timePeriod.Finish < timeList[i].Start)
			{
				timeList.Insert(i, timePeriod);
				return;
			}
		}
		timeList.Add(timePeriod);
	}

	private static void FillEmptyNonWorkTimePeriods(List<TimesheetTimePeriod> timeList, DateTime wprdStart, DateTime wprdFinish)
	{
		for (int i = 0; i < timeList.Count; i++)
		{
			for (; wprdStart < timeList[i].Start; i++)
			{
				TimesheetTimePeriod item = new TimesheetTimePeriod(wprdStart, timeList[i].Start.Date.AddSeconds(-1.0), 0m, 0m, 0m);
				wprdStart = wprdStart.AddDays(1.0);
				timeList.Insert(i, item);
			}
			wprdStart = timeList[i].Finish.Date.AddDays(1.0);
		}
		while (wprdStart < wprdFinish)
		{
			TimesheetTimePeriod item2 = new TimesheetTimePeriod(wprdStart, wprdStart.AddDays(1.0).AddSeconds(-1.0), 0m, 0m, 0m);
			wprdStart = wprdStart.AddDays(1.0);
			timeList.Add(item2);
		}
	}

	public void RemoveExceptions()
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		Guid rES_UID = timesheetDS.Headers[0].RES_UID;
		List<TimesheetTimePeriod> list = new List<TimesheetTimePeriod>();
		List<TimesheetTimePeriod> list2 = new List<TimesheetTimePeriod>();
		Admin admin = new Admin(_context);
		DataSet onePeriod = admin.GetOnePeriod(timesheetDS.Headers[0].WPRD_UID);
		DateTime wprdStart = (DateTime)onePeriod.Tables[0].Rows[0]["WPRD_START_DATE"];
		DateTime wprdFinish = (DateTime)onePeriod.Tables[0].Rows[0]["WPRD_FINISH_DATE"];
		FillEmptyNonWorkTimePeriods(list, wprdStart, wprdFinish);
		if (list.Count > 0)
		{
			NonWorkingTime[] array = new NonWorkingTime[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				string tS_NAME = timesheetDS.Headers[0].TS_NAME;
				array[i] = new NonWorkingTime(tS_NAME, list[i].Start, list[i].Finish, CommonFunc.ComputeDuration((double)list[i].Value, 10000.0));
			}
			if (!UpdateNonWorkingTimeForResource(rES_UID, array))
			{
				_context.Error.SendTraceTag(1701393765u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Delete Timesheet (Timesheet UID='{0}') Resource UID='{1}') - Failed to update non-working time when deleting the timesheet.", new object[2]
				{
					timesheetDS.Headers[0].TS_UID,
					_context.ResId
				}));
				_context.Error.ClearAllErrors();
			}
		}
		TimephasedValue[] array2 = new TimephasedValue[list2.Count];
		for (int j = 0; j < list2.Count; j++)
		{
			array2[j] = default(TimephasedValue);
			array2[j].dtStart = list2[j].Start;
			array2[j].dtFinish = list2[j].Finish.Date.AddDays(1.0);
			array2[j].value = (double)list2[j].Value;
		}
		SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(_context, DataStoreEnum.PublishedStore);
		SRATimephasedData sraTimePhasedData = new SRATimephasedData(timesheetDS.Headers[0].TS_NAME, array2, new TimephasedValue[0]);
		svrDataEditSRA.UpdateSummaryResourceAssignments(timesheetDS.Headers[0].TS_UID, rES_UID, sraTimePhasedData, list2.Count == 0);
		_ = _context.Error.HasErrors;
	}

	private bool UpdateNonWorkingTimeForResource(Guid resUID, NonWorkingTime[] nonworkTimes)
	{
		if (_context.Error.HasErrors)
		{
			return false;
		}
		Resource resource = new Resource(_context);
		resource.UpdateNonWorkingTime(resUID, nonworkTimes, (TimeOffSource)0, timesheetDS.Headers[0].TS_ENTRY_MODE_ENUM == 1);
		if (DidUpdateFailBecauseResourceIsCheckedOut(_context.Error))
		{
			_context.Error.ClearAllErrors();
			Guid tS_UID = timesheetDS.Headers[0].TS_UID;
			TimeSheetQueueSender.SendTimeSheetMessageGroup(_context, resUID, tS_UID, QueueConstants.QueueMsgType.TimeSheetUpdateResourceNonWorkingTime, new PendingNonWorkingTimeUpdate(resUID, nonworkTimes, timesheetDS.Headers[0].TS_ENTRY_MODE_ENUM == 1, tS_UID));
		}
		return !_context.Error.HasErrors;
	}

	private static bool DidUpdateFailBecauseResourceIsCheckedOut(IPSError contextErrors)
	{
		if (contextErrors.LastError != PSErrorID.CICOCheckedOutToOtherUser && contextErrors.LastError != PSErrorID.CICOAlreadyCheckedOutToYou && contextErrors.LastError != PSErrorID.CICOAlreadyCheckedOutInSameSession)
		{
			return contextErrors.LastError == PSErrorID.CICOCheckedOutInOtherSession;
		}
		return true;
	}

	internal static bool ProcessPendingNonWorkingTimeMesage(IPlatformContext context, MessageContext mContext, PendingNonWorkingTimeUpdate pendingNonWorkingTime, bool checkForDuplicates)
	{
		if (checkForDuplicates && pendingNonWorkingTime.TimesheetUid != Guid.Empty)
		{
			QueueSystem queueSystem = new QueueSystem(context);
			QueueStatusDataSet queueStatusDataSet = queueSystem.ReadJobStatusForCorrelation(new Guid[1] { pendingNonWorkingTime.ResoureUid });
			if (queueStatusDataSet.Tables[0].Rows.OfType<QueueStatusDataSet.StatusRow>().Count((QueueStatusDataSet.StatusRow row) => row.JobGUID == pendingNonWorkingTime.TimesheetUid) > 1)
			{
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
				return true;
			}
		}
		new Resource(context).UpdateNonWorkingTime(pendingNonWorkingTime.ResoureUid, pendingNonWorkingTime.PendingNonWorkingTime, (TimeOffSource)0, pendingNonWorkingTime.WeeklyMode);
		if (context.Error.HasErrors)
		{
			if (DidUpdateFailBecauseResourceIsCheckedOut(context.Error))
			{
				context.Error.ClearAllErrors();
				mContext.ReturnValue = QueueProcReturnType.Retry;
				mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
				mContext.WakeupTime = new TimeSpan(0, 0, PendingNonWorkingTimeMessageRetryWait);
				return false;
			}
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return false;
		}
		mContext.ReturnValue = QueueProcReturnType.Success;
		return true;
	}
}
