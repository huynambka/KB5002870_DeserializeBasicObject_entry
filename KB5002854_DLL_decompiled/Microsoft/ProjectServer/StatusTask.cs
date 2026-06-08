using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "CFADBEF1-75E7-4A58-A7C8-9D5FD7DE8EBF", ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(StatusTaskObjectFactory), ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Assignments('{assignmentid}')/Task")]
public class StatusTask : PJClientCallable
{
	internal const string UrlSegment = "Task";

	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Assignments('{assignmentid}')/Task";

	private Lazy<Uri> _urlPath;

	private Lazy<StatusTaskCustomFieldProvider> _customFieldsProvider;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(17)
	{
		{ "TASK_ACT_WORK", "ActualWork" },
		{ "TASK_PUBLISHED_UID", "ProjectTaskId" },
		{ "TASK_DEADLINE", "Deadline" },
		{ "TASK_DUR", "Duration" },
		{ "TASK_FINISH_DATE", "Finish" },
		{ "TASK_NAME", "Name" },
		{ "TASK_OVT_WORK", "Overtime" },
		{ "TASK_PCT_COMP", "PercentComplete" },
		{ "TASK_PCT_WORK_COMP", "PercentWorkComplete" },
		{ "TASK_PHY_PCT_COMP", "PhysicalPercentComplete" },
		{ "TASK_REG_WORK", "RegularWork" },
		{ "TASK_REM_DUR", "RemainingDuration" },
		{ "TASK_REM_OVT_WORK", "RemainingOvertime" },
		{ "TASK_REM_WORK", "RemainingWork" },
		{ "TASK_RESUME_DATE", "Resume" },
		{ "TASK_START_DATE", "Start" },
		{ "TASK_WORK", "Work" }
	});

	internal StatusAssignment Assignment { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => Assignment.ObjectId;

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	protected override DurationFormatType DurFmt
	{
		get
		{
			if (!Assignment.TaskRow.IsTASK_DUR_FMTNull())
			{
				return (DurationFormatType)Assignment.TaskRow.TASK_DUR_FMT;
			}
			return base.DurFmt;
		}
	}

	[ClientCallableProperty]
	public SPUser StatusManager
	{
		get
		{
			if (!Assignment.TaskRow.IsSTATUS_MANAGERNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(Assignment.TaskRow.STATUS_MANAGER);
			}
			return null;
		}
	}

	public string[] CustomFieldNames => _customFieldsProvider.Value.FieldNames.ToArray();

	[ClientCallableProperty]
	public CustomFieldCollection CustomFields => _customFieldsProvider.Value.FieldCollection;

	protected IWork ActualWorkBase
	{
		get
		{
			if (Assignment.TaskRow.IsTASK_ACT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)Assignment.TaskRow.TASK_ACT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				Assignment.TaskRow.SetTASK_ACT_WORKNull();
			}
			else
			{
				Assignment.TaskRow.TASK_ACT_WORK = (decimal)value.Value;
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

	[ClientCallableProperty]
	public Guid ProjectTaskId => Assignment.TaskRow.TASK_PUBLISHED_UID;

	[ClientCallableProperty]
	public DateTime Deadline
	{
		get
		{
			if (!Assignment.TaskRow.IsTASK_DEADLINENull())
			{
				return Assignment.TaskRow.TASK_DEADLINE;
			}
			return default(DateTime);
		}
		set
		{
			Assignment.TaskRow.TASK_DEADLINE = value;
		}
	}

	protected IDuration DurationBase
	{
		get
		{
			if (Assignment.TaskRow.IsTASK_DURNull())
			{
				return null;
			}
			return CreateDuration(Assignment.TaskRow.TASK_DUR, clearEstimated: true);
		}
		set
		{
			if (value == null)
			{
				Assignment.TaskRow.SetTASK_DURNull();
			}
			else
			{
				Assignment.TaskRow.TASK_DUR = value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan DurationTimeSpan
	{
		get
		{
			IDuration durationBase = DurationBase;
			if (durationBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * durationBase.Value);
		}
		set
		{
			IDuration duration = null;
			if (value != default(TimeSpan))
			{
				int value2 = (int)(value.TotalSeconds / 6.0);
				duration = DurationBase;
				if (duration == null)
				{
					duration = CreateDuration(value2, clearEstimated: true);
				}
				else
				{
					duration.Value = value2;
				}
			}
			DurationBase = duration;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int DurationMilliseconds
	{
		get
		{
			TimeSpan durationTimeSpan = DurationTimeSpan;
			if (durationTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)durationTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan durationTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				durationTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			DurationTimeSpan = durationTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string Duration
	{
		get
		{
			return FormatDuration(DurationBase);
		}
		set
		{
			TryParseDuration(value, out var duration);
			DurationBase = duration;
		}
	}

	[ClientCallableProperty]
	public DateTime Finish
	{
		get
		{
			if (!Assignment.TaskRow.IsTASK_FINISH_DATENull())
			{
				return Assignment.TaskRow.TASK_FINISH_DATE;
			}
			return default(DateTime);
		}
		set
		{
			Assignment.TaskRow.TASK_FINISH_DATE = value;
		}
	}

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			if (!Assignment.TaskRow.IsTASK_NAMENull())
			{
				return Assignment.TaskRow.TASK_NAME;
			}
			return null;
		}
		set
		{
			Assignment.TaskRow.TASK_NAME = value;
		}
	}

	protected IWork OvertimeBase
	{
		get
		{
			if (Assignment.TaskRow.IsTASK_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)Assignment.TaskRow.TASK_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				Assignment.TaskRow.SetTASK_OVT_WORKNull();
			}
			else
			{
				Assignment.TaskRow.TASK_OVT_WORK = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan OvertimeTimeSpan
	{
		get
		{
			IWork overtimeBase = OvertimeBase;
			if (overtimeBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * overtimeBase.Value);
		}
		set
		{
			IWork overtimeBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				overtimeBase = work;
			}
			OvertimeBase = overtimeBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int OvertimeMilliseconds
	{
		get
		{
			TimeSpan overtimeTimeSpan = OvertimeTimeSpan;
			if (overtimeTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)overtimeTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan overtimeTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				overtimeTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			OvertimeTimeSpan = overtimeTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string Overtime
	{
		get
		{
			return FormatWork(OvertimeBase);
		}
		set
		{
			TryParseWork(value, out var work);
			OvertimeBase = work;
		}
	}

	[ClientCallableProperty]
	public short PercentComplete
	{
		get
		{
			if (!Assignment.TaskRow.IsTASK_PCT_COMPNull())
			{
				return Assignment.TaskRow.TASK_PCT_COMP;
			}
			return 0;
		}
		set
		{
			Assignment.TaskRow.TASK_PCT_COMP = value;
		}
	}

	[ClientCallableProperty]
	public short PercentWorkComplete
	{
		get
		{
			if (!Assignment.TaskRow.IsTASK_PCT_WORK_COMPNull())
			{
				return Assignment.TaskRow.TASK_PCT_WORK_COMP;
			}
			return 0;
		}
		set
		{
			Assignment.TaskRow.TASK_PCT_WORK_COMP = value;
		}
	}

	[ClientCallableProperty]
	public short PhysicalPercentComplete
	{
		get
		{
			if (!Assignment.TaskRow.IsTASK_PHY_PCT_COMPNull())
			{
				return Assignment.TaskRow.TASK_PHY_PCT_COMP;
			}
			return 0;
		}
		set
		{
			Assignment.TaskRow.TASK_PHY_PCT_COMP = value;
		}
	}

	protected IWork RegularWorkBase
	{
		get
		{
			if (Assignment.TaskRow.IsTASK_REG_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)Assignment.TaskRow.TASK_REG_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				Assignment.TaskRow.SetTASK_REG_WORKNull();
			}
			else
			{
				Assignment.TaskRow.TASK_REG_WORK = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RegularWorkTimeSpan
	{
		get
		{
			IWork regularWorkBase = RegularWorkBase;
			if (regularWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * regularWorkBase.Value);
		}
		set
		{
			IWork regularWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				regularWorkBase = work;
			}
			RegularWorkBase = regularWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RegularWorkMilliseconds
	{
		get
		{
			TimeSpan regularWorkTimeSpan = RegularWorkTimeSpan;
			if (regularWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)regularWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan regularWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				regularWorkTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			RegularWorkTimeSpan = regularWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string RegularWork
	{
		get
		{
			return FormatWork(RegularWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			RegularWorkBase = work;
		}
	}

	protected IDuration RemainingDurationBase
	{
		get
		{
			if (Assignment.TaskRow.IsTASK_REM_DURNull())
			{
				return null;
			}
			return CreateDuration(Assignment.TaskRow.TASK_REM_DUR, clearEstimated: true);
		}
		set
		{
			if (value == null)
			{
				Assignment.TaskRow.SetTASK_REM_DURNull();
			}
			else
			{
				Assignment.TaskRow.TASK_REM_DUR = value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingDurationTimeSpan
	{
		get
		{
			IDuration remainingDurationBase = RemainingDurationBase;
			if (remainingDurationBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * remainingDurationBase.Value);
		}
		set
		{
			IDuration duration = null;
			if (value != default(TimeSpan))
			{
				int value2 = (int)(value.TotalSeconds / 6.0);
				duration = RemainingDurationBase;
				if (duration == null)
				{
					duration = CreateDuration(value2, clearEstimated: true);
				}
				else
				{
					duration.Value = value2;
				}
			}
			RemainingDurationBase = duration;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingDurationMilliseconds
	{
		get
		{
			TimeSpan remainingDurationTimeSpan = RemainingDurationTimeSpan;
			if (remainingDurationTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)remainingDurationTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan remainingDurationTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				remainingDurationTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			RemainingDurationTimeSpan = remainingDurationTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string RemainingDuration
	{
		get
		{
			return FormatDuration(RemainingDurationBase);
		}
		set
		{
			TryParseDuration(value, out var duration);
			RemainingDurationBase = duration;
		}
	}

	protected IWork RemainingOvertimeBase
	{
		get
		{
			if (Assignment.TaskRow.IsTASK_REM_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)Assignment.TaskRow.TASK_REM_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				Assignment.TaskRow.SetTASK_REM_OVT_WORKNull();
			}
			else
			{
				Assignment.TaskRow.TASK_REM_OVT_WORK = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingOvertimeTimeSpan
	{
		get
		{
			IWork remainingOvertimeBase = RemainingOvertimeBase;
			if (remainingOvertimeBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * remainingOvertimeBase.Value);
		}
		set
		{
			IWork remainingOvertimeBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				remainingOvertimeBase = work;
			}
			RemainingOvertimeBase = remainingOvertimeBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingOvertimeMilliseconds
	{
		get
		{
			TimeSpan remainingOvertimeTimeSpan = RemainingOvertimeTimeSpan;
			if (remainingOvertimeTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)remainingOvertimeTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan remainingOvertimeTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				remainingOvertimeTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			RemainingOvertimeTimeSpan = remainingOvertimeTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string RemainingOvertime
	{
		get
		{
			return FormatWork(RemainingOvertimeBase);
		}
		set
		{
			TryParseWork(value, out var work);
			RemainingOvertimeBase = work;
		}
	}

	protected IWork RemainingWorkBase
	{
		get
		{
			if (Assignment.TaskRow.IsTASK_REM_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)Assignment.TaskRow.TASK_REM_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				Assignment.TaskRow.SetTASK_REM_WORKNull();
			}
			else
			{
				Assignment.TaskRow.TASK_REM_WORK = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RemainingWorkTimeSpan
	{
		get
		{
			IWork remainingWorkBase = RemainingWorkBase;
			if (remainingWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * remainingWorkBase.Value);
		}
		set
		{
			IWork remainingWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				remainingWorkBase = work;
			}
			RemainingWorkBase = remainingWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int RemainingWorkMilliseconds
	{
		get
		{
			TimeSpan remainingWorkTimeSpan = RemainingWorkTimeSpan;
			if (remainingWorkTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)remainingWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan remainingWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				remainingWorkTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			RemainingWorkTimeSpan = remainingWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string RemainingWork
	{
		get
		{
			return FormatWork(RemainingWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			RemainingWorkBase = work;
		}
	}

	[ClientCallableProperty]
	public DateTime Resume
	{
		get
		{
			if (!Assignment.TaskRow.IsTASK_RESUME_DATENull())
			{
				return Assignment.TaskRow.TASK_RESUME_DATE;
			}
			return default(DateTime);
		}
		set
		{
			Assignment.TaskRow.TASK_RESUME_DATE = value;
		}
	}

	[ClientCallableProperty]
	public DateTime Start
	{
		get
		{
			if (!Assignment.TaskRow.IsTASK_START_DATENull())
			{
				return Assignment.TaskRow.TASK_START_DATE;
			}
			return default(DateTime);
		}
		set
		{
			Assignment.TaskRow.TASK_START_DATE = value;
		}
	}

	protected IWork WorkBase
	{
		get
		{
			if (Assignment.TaskRow.IsTASK_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)Assignment.TaskRow.TASK_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				Assignment.TaskRow.SetTASK_WORKNull();
			}
			else
			{
				Assignment.TaskRow.TASK_WORK = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan WorkTimeSpan
	{
		get
		{
			IWork workBase = WorkBase;
			if (workBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * workBase.Value);
		}
		set
		{
			IWork workBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				workBase = work;
			}
			WorkBase = workBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int WorkMilliseconds
	{
		get
		{
			TimeSpan workTimeSpan = WorkTimeSpan;
			if (workTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)workTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan workTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				workTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			WorkTimeSpan = workTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string Work
	{
		get
		{
			return FormatWork(WorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			WorkBase = work;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal StatusTask()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { Assignment.UrlPath, "Task" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_customFieldsProvider = new Lazy<StatusTaskCustomFieldProvider>(() => new StatusTaskCustomFieldProvider(Assignment.TaskRow.TASK_UID, Assignment.TaskRow.PROJ_UID, Assignment.EntityCollection.StatusingData));
	}

	public object GetCustomFieldValue(string fieldName)
	{
		object result = null;
		if (CustomField.TryParseName(fieldName, out var id))
		{
			result = GetCustomFieldById(id);
		}
		return result;
	}

	public object GetCustomFieldById(Guid fieldId)
	{
		return _customFieldsProvider.Value[fieldId]?.Value;
	}
}
