using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "F5C870DF-3A46-4F7E-B38B-0F8F21F0ECFF")]
public abstract class CalendarException : PJClientCallable
{
	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(19)
	{
		{ "Finish", "Finish" },
		{ "Name", "Name" },
		{ "RecurrenceDays", "RecurrenceDays" },
		{ "RecurrenceFrequency", "RecurrenceFrequency" },
		{ "RecurrenceMonth", "RecurrenceMonth" },
		{ "RecurrenceMonthDay", "RecurrenceMonthDay" },
		{ "RecurrencePosition", "RecurrenceWeek" },
		{ "RecurrenceType", "RecurrenceType" },
		{ "Shift1Finish", "Shift1Finish" },
		{ "Shift1Start", "Shift1Start" },
		{ "Shift2Finish", "Shift2Finish" },
		{ "Shift2Start", "Shift2Start" },
		{ "Shift3Finish", "Shift3Finish" },
		{ "Shift3Start", "Shift3Start" },
		{ "Shift4Finish", "Shift4Finish" },
		{ "Shift4Start", "Shift4Start" },
		{ "Shift5Finish", "Shift5Finish" },
		{ "Shift5Start", "Shift5Start" },
		{ "Start", "Start" }
	});

	internal abstract Uri UrlPath { get; }

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(EntityId, Id);

	protected abstract Guid EntityId { get; }

	[ClientCallableProperty]
	public int Id { get; set; }

	[ClientCallableProperty]
	public abstract Calendar Calendar { get; }

	[ClientCallableProperty]
	public abstract DateTime Finish { get; }

	[ClientCallableProperty]
	public abstract string Name { get; }

	[ClientCallableProperty]
	public abstract CalendarRecurrenceDays RecurrenceDays { get; }

	[ClientCallableProperty]
	public abstract int RecurrenceFrequency { get; }

	[ClientCallableProperty]
	public abstract int RecurrenceMonth { get; }

	[ClientCallableProperty]
	public abstract int RecurrenceMonthDay { get; }

	[ClientCallableProperty]
	public abstract CalendarRecurrenceWeek RecurrenceWeek { get; }

	[ClientCallableProperty]
	public abstract CalendarConstants.CalendarRecurrenceType RecurrenceType { get; }

	[ClientCallableProperty]
	public abstract int Shift1Finish { get; }

	[ClientCallableProperty]
	public abstract int Shift1Start { get; }

	[ClientCallableProperty]
	public abstract int Shift2Finish { get; }

	[ClientCallableProperty]
	public abstract int Shift2Start { get; }

	[ClientCallableProperty]
	public abstract int Shift3Finish { get; }

	[ClientCallableProperty]
	public abstract int Shift3Start { get; }

	[ClientCallableProperty]
	public abstract int Shift4Finish { get; }

	[ClientCallableProperty]
	public abstract int Shift4Start { get; }

	[ClientCallableProperty]
	public abstract int Shift5Finish { get; }

	[ClientCallableProperty]
	public abstract int Shift5Start { get; }

	[ClientCallableProperty]
	public abstract DateTime Start { get; }

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal abstract void DeleteExceptionRow();

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify calendars.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal abstract void Update();

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify calendars.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public abstract void DeleteObject();
}
