using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "62B130E5-37AF-4E26-854C-BB2FEB846795", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(TimeSheetWorkObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods('{periodid}')/TimeSheet/Lines('{lineid}')/Work('{yyyy-MM-dd}')")]
public class TimeSheetWork : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods('{periodid}')/TimeSheet/Lines('{lineid}')/Work('{yyyy-MM-dd}')";

	private Lazy<Uri> _urlPath;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(8)
	{
		{ "TS_ACT_START_DATE", "Start" },
		{ "TS_ACT_FINISH_DATE", "End" },
		{ "TS_ACT_COMMENT", "Comment" },
		{ "TS_ACT_VALUE", "ActualWork" },
		{ "TS_ACT_NON_BILLABLE_VALUE", "NonBillableWork" },
		{ "TS_ACT_NON_BILLABLE_OVT_VALUE", "NonBillableOvertimeWork" },
		{ "TS_ACT_OVT_VALUE", "OvertimeWork" },
		{ "TS_ACT_PLAN_VALUE", "PlannedWork" }
	});

	internal TimeSheetWorkCollection WorkCollection { get; set; }

	internal TimesheetDataSet.ActualsRow WorkRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(WorkCollection.Line.ObjectId, Start);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public DateTime Start
	{
		get
		{
			return WorkRow.TS_ACT_START_DATE;
		}
		set
		{
			WorkRow.TS_ACT_START_DATE = value;
		}
	}

	[ClientCallableProperty]
	public DateTime End
	{
		get
		{
			return WorkRow.TS_ACT_FINISH_DATE;
		}
		set
		{
			WorkRow.TS_ACT_FINISH_DATE = value;
		}
	}

	[ClientCallableProperty]
	public string Comment
	{
		get
		{
			if (!WorkRow.IsTS_ACT_COMMENTNull())
			{
				return WorkRow.TS_ACT_COMMENT;
			}
			return null;
		}
		set
		{
			WorkRow.TS_ACT_COMMENT = value;
		}
	}

	protected IWork ActualWorkBase
	{
		get
		{
			if (WorkRow.IsTS_ACT_VALUENull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)WorkRow.TS_ACT_VALUE;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				WorkRow.SetTS_ACT_VALUENull();
			}
			else
			{
				WorkRow.TS_ACT_VALUE = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualWorkTimeSpan
	{
		get
		{
			IWork actualWorkBase = ActualWorkBase;
			if (actualWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * actualWorkBase.Value);
		}
		set
		{
			IWork actualWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				actualWorkBase = work;
			}
			ActualWorkBase = actualWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualWorkMilliseconds
	{
		get
		{
			TimeSpan actualWorkTimeSpan = ActualWorkTimeSpan;
			if (actualWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)actualWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan actualWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				actualWorkTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			ActualWorkTimeSpan = actualWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string ActualWork
	{
		get
		{
			return FormatWork(ActualWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			ActualWorkBase = work;
		}
	}

	protected IWork NonBillableWorkBase
	{
		get
		{
			if (WorkRow.IsTS_ACT_NON_BILLABLE_VALUENull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)WorkRow.TS_ACT_NON_BILLABLE_VALUE;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				WorkRow.SetTS_ACT_NON_BILLABLE_VALUENull();
			}
			else
			{
				WorkRow.TS_ACT_NON_BILLABLE_VALUE = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan NonBillableWorkTimeSpan
	{
		get
		{
			IWork nonBillableWorkBase = NonBillableWorkBase;
			if (nonBillableWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * nonBillableWorkBase.Value);
		}
		set
		{
			IWork nonBillableWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				nonBillableWorkBase = work;
			}
			NonBillableWorkBase = nonBillableWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int NonBillableWorkMilliseconds
	{
		get
		{
			TimeSpan nonBillableWorkTimeSpan = NonBillableWorkTimeSpan;
			if (nonBillableWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)nonBillableWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan nonBillableWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				nonBillableWorkTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			NonBillableWorkTimeSpan = nonBillableWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string NonBillableWork
	{
		get
		{
			return FormatWork(NonBillableWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			NonBillableWorkBase = work;
		}
	}

	protected IWork NonBillableOvertimeWorkBase
	{
		get
		{
			if (WorkRow.IsTS_ACT_NON_BILLABLE_OVT_VALUENull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)WorkRow.TS_ACT_NON_BILLABLE_OVT_VALUE;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				WorkRow.SetTS_ACT_NON_BILLABLE_OVT_VALUENull();
			}
			else
			{
				WorkRow.TS_ACT_NON_BILLABLE_OVT_VALUE = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan NonBillableOvertimeWorkTimeSpan
	{
		get
		{
			IWork nonBillableOvertimeWorkBase = NonBillableOvertimeWorkBase;
			if (nonBillableOvertimeWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * nonBillableOvertimeWorkBase.Value);
		}
		set
		{
			IWork nonBillableOvertimeWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				nonBillableOvertimeWorkBase = work;
			}
			NonBillableOvertimeWorkBase = nonBillableOvertimeWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int NonBillableOvertimeWorkMilliseconds
	{
		get
		{
			TimeSpan nonBillableOvertimeWorkTimeSpan = NonBillableOvertimeWorkTimeSpan;
			if (nonBillableOvertimeWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)nonBillableOvertimeWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan nonBillableOvertimeWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				nonBillableOvertimeWorkTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			NonBillableOvertimeWorkTimeSpan = nonBillableOvertimeWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string NonBillableOvertimeWork
	{
		get
		{
			return FormatWork(NonBillableOvertimeWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			NonBillableOvertimeWorkBase = work;
		}
	}

	protected IWork OvertimeWorkBase
	{
		get
		{
			if (WorkRow.IsTS_ACT_OVT_VALUENull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)WorkRow.TS_ACT_OVT_VALUE;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				WorkRow.SetTS_ACT_OVT_VALUENull();
			}
			else
			{
				WorkRow.TS_ACT_OVT_VALUE = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan OvertimeWorkTimeSpan
	{
		get
		{
			IWork overtimeWorkBase = OvertimeWorkBase;
			if (overtimeWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * overtimeWorkBase.Value);
		}
		set
		{
			IWork overtimeWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				overtimeWorkBase = work;
			}
			OvertimeWorkBase = overtimeWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int OvertimeWorkMilliseconds
	{
		get
		{
			TimeSpan overtimeWorkTimeSpan = OvertimeWorkTimeSpan;
			if (overtimeWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)overtimeWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan overtimeWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				overtimeWorkTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			OvertimeWorkTimeSpan = overtimeWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string OvertimeWork
	{
		get
		{
			return FormatWork(OvertimeWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			OvertimeWorkBase = work;
		}
	}

	protected IWork PlannedWorkBase
	{
		get
		{
			if (WorkRow.IsTS_ACT_PLAN_VALUENull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)WorkRow.TS_ACT_PLAN_VALUE;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				WorkRow.SetTS_ACT_PLAN_VALUENull();
			}
			else
			{
				WorkRow.TS_ACT_PLAN_VALUE = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan PlannedWorkTimeSpan
	{
		get
		{
			IWork plannedWorkBase = PlannedWorkBase;
			if (plannedWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * plannedWorkBase.Value);
		}
		set
		{
			IWork plannedWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				plannedWorkBase = work;
			}
			PlannedWorkBase = plannedWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int PlannedWorkMilliseconds
	{
		get
		{
			TimeSpan plannedWorkTimeSpan = PlannedWorkTimeSpan;
			if (plannedWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)plannedWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan plannedWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				plannedWorkTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			PlannedWorkTimeSpan = plannedWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string PlannedWork
	{
		get
		{
			return FormatWork(PlannedWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			PlannedWorkBase = work;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal TimeSheetWork()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2]
		{
			WorkCollection.UrlPath,
			PJClientCallable<UpdateTracker>.DateToString(Start)
		}), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void Update()
	{
		WorkCollection.Line.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (WorkCollection.Remove(this))
		{
			Update();
		}
	}
}
