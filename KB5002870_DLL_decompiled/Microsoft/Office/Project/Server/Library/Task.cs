using System;

namespace Microsoft.Office.Project.Server.Library;

public class Task
{
	public enum ConstraintType
	{
		AsSoonAsPossible,
		AsLateAsPossible,
		MustStartOn,
		MustFinishOn,
		StartNoEarlierThan,
		StartNoLaterThan,
		FinishNoEarlierThan,
		FinishNoLaterThan
	}

	public enum DurationFormat
	{
		Minute = 3,
		EMinute = 4,
		Hour = 5,
		EHour = 6,
		Day = 7,
		EDay = 8,
		Week = 9,
		EWeek = 10,
		Month = 11,
		EMonth = 12,
		Percent = 19,
		EPercent = 20,
		Null = 21,
		EstMinute = 35,
		EEstMinute = 36,
		EstHour = 37,
		EEstHour = 38,
		EstDay = 39,
		EEstDay = 40,
		EstWeek = 41,
		EEstWeek = 42,
		EstMonth = 43,
		EEstMonth = 44,
		EstPercent = 51,
		EEstPercent = 52,
		None = 53
	}

	public enum FixedCostAccrual
	{
		Start = 1,
		End,
		Prorated
	}

	public enum AddPositionType
	{
		First,
		Middle,
		Last,
		Dummy,
		Summary
	}

	public enum EarnedValueMethod
	{
		PercentComplete,
		PhysicalPercentComplete
	}

	public const int WinProjScratchTaskUniqueId = -65536;

	public const int WinProjUnassignedTaskUniqueId = -65535;

	public const int WinProjUnknownTaskUniqueId = -65534;

	public const short WinProjNullTaskType = 1000;

	public const string OutlineNumberSeparator = ".";

	public const string DefaultWBSSeparator = ".";

	public static readonly int MIN_TASK_PRIORITY = 0;

	public static readonly int MAX_TASK_PRIORITY = 1000;

	public static readonly int MIN_PERCENT = 0;

	public static readonly int MAX_PERCENT = 100;

	public static readonly int MAX_TASK_NAME_LEN = 255;

	public static readonly Guid WinProjScratchTask = new Guid("A0CB8B77-2A8C-436D-0000-0000000000FF");

	public static readonly Guid WinProjUnassignedTask = new Guid("A0CB8B78-2A8C-436D-0000-0000000000FF");

	public static readonly Guid WinProjUnknownTask = new Guid("A0CB8B79-2A8C-436D-0000-0000000000FF");
}
