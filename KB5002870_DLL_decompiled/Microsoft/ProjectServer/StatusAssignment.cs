using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "756F4346-380D-4951-AED0-A3EBFE083888", ObjectIdentityPropertyName = "ObjectId", ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", FactoryType = typeof(StatusAssignmentObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Assignments('{assignmentid}')")]
public class StatusAssignment : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Assignments('{assignmentid}')";

	private Lazy<Uri> _urlPath;

	private Lazy<StatusTask> _task;

	private Lazy<StatusAssignmentCustomFieldProvider> _customFieldsProvider;

	private Lazy<StatusAssignmentHistoryLineCollection> _historyLines;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(17)
	{
		{ "TASK_NAME", "Name" },
		{ "ASSN_ACT_FINISH", "ActualFinish" },
		{ "ASSN_ACT_OVT_WORK", "ActualOvertime" },
		{ "ASSN_ACT_START", "ActualStart" },
		{ "ASSN_ACT_WORK", "ActualWork" },
		{ "ASSN_FINISH_DATE", "Finish" },
		{ "ASSN_IS_CONFIRMED", "IsConfirmed" },
		{ "ASSN_OVT_WORK", "Overtime" },
		{ "ASSN_PCT_WORK_COMPLETE", "PercentComplete" },
		{ "ASSN_REG_WORK", "RegularWork" },
		{ "ASSN_REM_OVT_WORK", "RemainingOvertime" },
		{ "ASSN_REM_WORK", "RemainingWork" },
		{ "ASSN_START_DATE", "Start" },
		{ "ASSN_WORK", "Work" },
		{ "WASSN_COMMENTS", "Comments" },
		{ "MOD_DATE", "Modified" },
		{ "WASSN_ACTUALS_PENDING", "ApprovalStatus" }
	});

	internal StatusAssignmentCollection EntityCollection { get; set; }

	internal StatusingDataSet.AssignmentsRow AssignmentRow { get; set; }

	internal StatusingDataSet.TasksRow TaskRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(EntityCollection.ObjectId, base.ClientId);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty(Name = "Task")]
	public StatusTask Task => _task.Value;

	[ClientCallableProperty]
	public EnterpriseResource Resource => EntityCollection.ResourceEntity;

	[ClientCallableProperty]
	public StatusAssignmentHistoryLineCollection History => _historyLines.Value;

	[ClientCallableProperty]
	public PublishedProject Project => ProjectCollection.Instance.GetByGuid(AssignmentRow.PROJ_UID);

	public string[] CustomFieldNames => _customFieldsProvider.Value.FieldNames.ToArray();

	[ClientCallableProperty]
	public CustomFieldCollection CustomFields => _customFieldsProvider.Value.FieldCollection;

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			if (!TaskRow.IsTASK_NAMENull())
			{
				return TaskRow.TASK_NAME;
			}
			return null;
		}
		set
		{
			TaskRow.TASK_NAME = value;
		}
	}

	[ClientCallableProperty]
	public DateTime ActualFinish
	{
		get
		{
			if (!AssignmentRow.IsASSN_ACT_FINISHNull())
			{
				return AssignmentRow.ASSN_ACT_FINISH;
			}
			return default(DateTime);
		}
		set
		{
			AssignmentRow.ASSN_ACT_FINISH = value;
		}
	}

	protected IWork ActualOvertimeBase
	{
		get
		{
			if (AssignmentRow.IsASSN_ACT_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)AssignmentRow.ASSN_ACT_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_ACT_OVT_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_ACT_OVT_WORK = (decimal)value.Value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ActualOvertimeTimeSpan
	{
		get
		{
			IWork actualOvertimeBase = ActualOvertimeBase;
			if (actualOvertimeBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * actualOvertimeBase.Value);
		}
		set
		{
			IWork actualOvertimeBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				actualOvertimeBase = work;
			}
			ActualOvertimeBase = actualOvertimeBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int ActualOvertimeMilliseconds
	{
		get
		{
			TimeSpan actualOvertimeTimeSpan = ActualOvertimeTimeSpan;
			if (actualOvertimeTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)actualOvertimeTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan actualOvertimeTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				actualOvertimeTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			ActualOvertimeTimeSpan = actualOvertimeTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string ActualOvertime
	{
		get
		{
			return FormatWork(ActualOvertimeBase);
		}
		set
		{
			TryParseWork(value, out var work);
			ActualOvertimeBase = work;
		}
	}

	[ClientCallableProperty]
	public DateTime ActualStart
	{
		get
		{
			if (!AssignmentRow.IsASSN_ACT_STARTNull())
			{
				return AssignmentRow.ASSN_ACT_START;
			}
			return default(DateTime);
		}
		set
		{
			AssignmentRow.ASSN_ACT_START = value;
		}
	}

	protected IWork ActualWorkBase
	{
		get
		{
			if (AssignmentRow.IsASSN_ACT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)AssignmentRow.ASSN_ACT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_ACT_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_ACT_WORK = (decimal)value.Value;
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
	public DateTime Finish
	{
		get
		{
			if (!AssignmentRow.IsASSN_FINISH_DATENull())
			{
				return AssignmentRow.ASSN_FINISH_DATE;
			}
			return default(DateTime);
		}
		set
		{
			AssignmentRow.ASSN_FINISH_DATE = value;
		}
	}

	[ClientCallableProperty]
	public bool IsConfirmed
	{
		get
		{
			if (!AssignmentRow.IsASSN_IS_CONFIRMEDNull())
			{
				return AssignmentRow.ASSN_IS_CONFIRMED;
			}
			return false;
		}
		set
		{
			AssignmentRow.ASSN_IS_CONFIRMED = value;
		}
	}

	protected IWork OvertimeBase
	{
		get
		{
			if (AssignmentRow.IsASSN_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)AssignmentRow.ASSN_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_OVT_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_OVT_WORK = (decimal)value.Value;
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
			if (!AssignmentRow.IsASSN_PCT_WORK_COMPLETENull())
			{
				return AssignmentRow.ASSN_PCT_WORK_COMPLETE;
			}
			return 0;
		}
		set
		{
			AssignmentRow.ASSN_PCT_WORK_COMPLETE = value;
		}
	}

	protected IWork RegularWorkBase
	{
		get
		{
			if (AssignmentRow.IsASSN_REG_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)AssignmentRow.ASSN_REG_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_REG_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_REG_WORK = (decimal)value.Value;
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

	protected IWork RemainingOvertimeBase
	{
		get
		{
			if (AssignmentRow.IsASSN_REM_OVT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)AssignmentRow.ASSN_REM_OVT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_REM_OVT_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_REM_OVT_WORK = (decimal)value.Value;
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
			if (AssignmentRow.IsASSN_REM_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)AssignmentRow.ASSN_REM_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_REM_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_REM_WORK = (decimal)value.Value;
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
	public DateTime Start
	{
		get
		{
			if (!AssignmentRow.IsASSN_START_DATENull())
			{
				return AssignmentRow.ASSN_START_DATE;
			}
			return default(DateTime);
		}
		set
		{
			AssignmentRow.ASSN_START_DATE = value;
		}
	}

	protected IWork WorkBase
	{
		get
		{
			if (AssignmentRow.IsASSN_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)AssignmentRow.ASSN_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				AssignmentRow.SetASSN_WORKNull();
			}
			else
			{
				AssignmentRow.ASSN_WORK = (decimal)value.Value;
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

	[ClientCallableProperty]
	public string Comments
	{
		get
		{
			if (!AssignmentRow.IsWASSN_COMMENTSNull())
			{
				return AssignmentRow.WASSN_COMMENTS;
			}
			return null;
		}
		set
		{
			AssignmentRow.WASSN_COMMENTS = value;
		}
	}

	[ClientCallableProperty]
	public DateTime Modified => AssignmentRow.MOD_DATE;

	[ClientCallableProperty]
	public TaskManagement.StatusApprovalType ApprovalStatus
	{
		get
		{
			if (!AssignmentRow.IsWASSN_ACTUALS_PENDINGNull())
			{
				return (TaskManagement.StatusApprovalType)AssignmentRow.WASSN_ACTUALS_PENDING;
			}
			return TaskManagement.StatusApprovalType.None;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal StatusAssignment()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { EntityCollection.UrlPath, base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_task = new Lazy<StatusTask>(() => new StatusTask
		{
			Assignment = this,
			ClientId = TaskRow.TASK_UID
		});
		_customFieldsProvider = new Lazy<StatusAssignmentCustomFieldProvider>(() => new StatusAssignmentCustomFieldProvider(base.ClientId, AssignmentRow.PROJ_UID, EntityCollection.StatusingData));
		_historyLines = new Lazy<StatusAssignmentHistoryLineCollection>(() => new StatusAssignmentHistoryLineCollection
		{
			Assignment = this
		});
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

	[ClientCallableMethod(SetExpandoFieldValueIndexer = true)]
	public void SetCustomFieldValue(string fieldName, object value)
	{
		if (CustomField.TryParseName(fieldName, out var id))
		{
			SetCustomFieldById(id, value);
		}
	}

	public void SetCustomFieldById(Guid fieldId, object value)
	{
		_customFieldsProvider.Value[fieldId].Value = value;
	}

	[ClientCallableMethod]
	public void SubmitStatusUpdates(string comment)
	{
		EntityCollection.Update();
		bool isCurrentUser = EnterpriseResourceCollection.Instance.IsCurrent(EntityCollection.ResourceEntity);
		Guid[] assnIds = new Guid[1] { base.ClientId };
		comment = comment ?? string.Empty;
		CallPSITag(1667287u, delegate(PSI psi)
		{
			if (isCurrentUser)
			{
				psi.CSOMWebService.SubmitStatus(assnIds, comment);
			}
			else
			{
				psi.CSOMWebService.SubmitStatusForResource(EntityCollection.ResourceEntity.Id, assnIds, comment);
			}
		});
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to submit assignment status.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void Update()
	{
		EntityCollection.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to submit assignment status.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		AssignmentRow.ASSN_REM_WORK = 0m;
		if (EntityCollection.Remove(this))
		{
			Update();
		}
	}
}
