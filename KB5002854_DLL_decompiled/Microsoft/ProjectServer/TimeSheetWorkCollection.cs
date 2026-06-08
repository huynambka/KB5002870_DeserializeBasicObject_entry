using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "C6F3588A-58A7-4B05-8A52-785F57A11188", CollectionChildItemType = typeof(TimeSheetWork), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods('{periodid}')/TimeSheet/Lines('{lineid}')/Work")]
public class TimeSheetWorkCollection : PJClientCallable, IEnumerable<TimeSheetWork>, IEnumerable
{
	internal const string UrlSegment = "Work";

	internal const string SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods('{periodid}')/TimeSheet/Lines('{lineid}')/Work";

	private Lazy<Uri> _urlPath;

	private Lazy<Dictionary<DateTime, TimeSheetWork>> _work;

	internal TimeSheetLine Line { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal TimeSheetWorkCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { Line.UrlPath, "Work" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_work = new Lazy<Dictionary<DateTime, TimeSheetWork>>(() => (from r in Line.LineCollection.TimeSheet.TimeSheetData.Actuals.OfType<TimesheetDataSet.ActualsRow>()
			where r.RowState != DataRowState.Deleted && r.TS_LINE_UID == base.ClientId
			select r).ToDictionary((TimesheetDataSet.ActualsRow r) => r.TS_ACT_START_DATE, (TimesheetDataSet.ActualsRow r) => CreateWork(r)));
	}

	private TimeSheetWork CreateWork(TimesheetDataSet.ActualsRow row)
	{
		TimeSheetWork timeSheetWork = new TimeSheetWork();
		timeSheetWork.ClientId = row.TS_LINE_UID;
		timeSheetWork.WorkCollection = this;
		timeSheetWork.WorkRow = row;
		return timeSheetWork;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The objectId parameter must match the format: yyyy-MM-dd", ErrorType = typeof(PJClientCallableException), ErrorCode = 69)]
	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public TimeSheetWork GetById(string objectId)
	{
		if (!PJClientCallable<UpdateTracker>.TryParseDate(objectId, out var result))
		{
			throw new PJClientCallableException(PSErrorID.GeneralDateNotValid);
		}
		return GetByStartDate(result);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public TimeSheetWork GetByStartDate(DateTime start)
	{
		TimeSheetWork value = null;
		_work.Value.TryGetValue(start, out value);
		return value;
	}

	public IEnumerator<TimeSheetWork> GetEnumerator()
	{
		return _work.Value.Values.OrderBy((TimeSheetWork w) => w.Start).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "You must specify a valid date for parameters.Start.", ErrorType = typeof(PJClientCallableException), ErrorCode = 69)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public TimeSheetWork Add(TimeSheetWorkCreationInformation parameters)
	{
		if (parameters == null || parameters.Start == default(DateTime))
		{
			throw new PJClientCallableException(PSErrorID.GeneralDateNotValid);
		}
		TimeSheetPeriodCollection.CheckTimeSheetAppPermission(submit: true);
		TimeSheetWork timeSheetWork = null;
		TimesheetDataSet timeSheetData = Line.LineCollection.TimeSheet.TimeSheetData;
		TimesheetDataSet.ActualsRow actualsRow = timeSheetData.Actuals.FindByTS_LINE_UIDTS_ACT_START_DATE(Line.ClientId, parameters.Start);
		if (actualsRow == null)
		{
			actualsRow = timeSheetData.Actuals.NewActualsRow();
			actualsRow.TS_LINE_UID = Line.ClientId;
			actualsRow.TS_ACT_START_DATE = parameters.Start;
			actualsRow.TS_ACT_FINISH_DATE = parameters.End;
			if (!string.IsNullOrEmpty(parameters.Comment))
			{
				actualsRow.TS_ACT_COMMENT = parameters.Comment;
			}
			timeSheetData.Actuals.AddActualsRow(actualsRow);
			timeSheetWork = CreateWork(actualsRow);
			timeSheetWork.ActualWork = parameters.ActualWork;
			timeSheetWork.NonBillableWork = parameters.NonBillableWork;
			timeSheetWork.NonBillableOvertimeWork = parameters.NonBillableOvertimeWork;
			timeSheetWork.OvertimeWork = parameters.OvertimeWork;
			timeSheetWork.PlannedWork = parameters.PlannedWork;
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(timeSheetWork);
			}
			if (RESTfulOperationContext.Current != null)
			{
				timeSheetWork.Update();
			}
			if (_work.IsValueCreated)
			{
				_work.Value.Add(parameters.Start, timeSheetWork);
			}
		}
		return timeSheetWork;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(TimeSheetWork work)
	{
		TimeSheetPeriodCollection.CheckTimeSheetAppPermission(submit: true);
		bool flag = false;
		DateTime start = work.Start;
		flag = _work.Value.Remove(start);
		if (flag)
		{
			TimesheetDataSet timeSheetData = Line.LineCollection.TimeSheet.TimeSheetData;
			TimesheetDataSet.ActualsRow actualsRow = timeSheetData.Actuals.FindByTS_LINE_UIDTS_ACT_START_DATE(Line.ClientId, start);
			if (actualsRow != null)
			{
				actualsRow.Delete();
				flag = true;
			}
		}
		return flag;
	}
}
