using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "533000BC-B31E-43A1-ABD9-D5E7710CC641")]
public abstract class Project : PJClientCallable, IClientCallable
{
	internal const string DraftProperty = "Draft";

	internal const string IncludeCustomFieldsProperty = "IncludeCustomFields";

	internal const string DeletedPlaceholderMessage = "This project either does not exist, or has been deleted.  Only QueueJobs can be accessed from a deleted project.";

	internal Lazy<ProjectCustomFieldProvider> _customFieldsProvider;

	private Lazy<Uri> _urlPath;

	protected ProjectDataSet.ProjectRow _statusRow;

	private Lazy<ProjectDataSet> _projectDataSet;

	private Lazy<QueueJobCollection> _jobs;

	private Lazy<bool> _hasMppPendingImport;

	private Lazy<Guid> _taskListId;

	private Lazy<ProjectSummaryTask> _summaryTask;

	protected bool _isDeletedPlaceholder;

	private Lazy<UserPermissionCollection> _permissions;

	private string _sessionDescription;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(62)
	{
		{ "PROJ_UID", "Id" },
		{ "PROJ_SESSION_UID", "CheckOutId" },
		{ "PROJ_SESSION_DESCRIPTION", "CheckOutDescription" },
		{ "PROJ_NAME", "Name" },
		{ "PROJ_IDENTIFIER", "ProjectIdentifier" },
		{ "CREATED_DATE", "CreatedDate" },
		{ "OPTIMIZER_DECISION", "OptimizerDecision" },
		{ "PLANNER_DECISION", "PlannerDecision" },
		{ "PLANNER_START_DATE", "ApprovedStart" },
		{ "PLANNER_END_DATE", "ApprovedEnd" },
		{ "PROJ_CHECKOUTDATE", "CheckedOutDate" },
		{ "PROJ_INFO_CURRENT_DATE", "CurrentDate" },
		{ "PROJ_INFO_SCHED_FROM", "ScheduledFromStart" },
		{ "PROJ_INFO_START_DATE", "StartDate" },
		{ "PROJ_INFO_STATUS_DATE", "StatusDate" },
		{ "PROJ_INFO_FINISH_DATE", "FinishDate" },
		{ "PROJ_LAST_SAVED", "LastSavedDate" },
		{ "PROJ_NEW_TASKS_ARE_MANUAL", "NewTasksAreManual" },
		{ "PROJ_OPT_CALC_ACT_COSTS", "CalculatesActualCosts" },
		{ "PROJ_OPT_CRITICAL_SLACK_LIMIT", "CriticalSlackLimit" },
		{ "PROJ_OPT_CURRENCY_CODE", "CurrencyCode" },
		{ "PROJ_OPT_CURRENCY_DIGITS", "CurrencyDigits" },
		{ "PROJ_OPT_CURRENCY_POSITION", "CurrencyPosition" },
		{ "PROJ_OPT_CURRENCY_SYMBOL", "CurrencySymbol" },
		{ "PROJ_OPT_DAYS_PER_MONTH", "DaysPerMonth" },
		{ "PROJ_OPT_DEF_FINISH_TIME", "DefaultFinishTime" },
		{ "PROJ_OPT_DEF_FIX_COST_ACCRUAL", "DefaultFixedCostAccrual" },
		{ "PROJ_OPT_DEF_OVT_RATE", "DefaultOvertimeRate" },
		{ "PROJ_OPT_DEF_START_TIME", "DefaultStartTime" },
		{ "PROJ_OPT_DEF_STD_RATE", "DefaultStandardRate" },
		{ "PROJ_OPT_DEF_TASK_TYPE", "DefaultTaskType" },
		{ "PROJ_OPT_FY_START_MONTH", "FiscalYearStartMonth" },
		{ "PROJ_OPT_FY_USE_START_YR", "NumberFiscalYearFromStart" },
		{ "PROJ_OPT_HONOR_CONSTRAINTS", "HonorConstraints" },
		{ "PROJ_OPT_MINUTES_PER_DAY", "MinutesPerDay" },
		{ "PROJ_OPT_MINUTES_PER_WEEK", "MinutesPerWeek" },
		{ "PROJ_OPT_MOVE_ACTUAL_IF_LATER", "MoveActualIfLater" },
		{ "PROJ_OPT_MOVE_ACTUAL_TO_STATUS", "MoveActualToStatus" },
		{ "PROJ_OPT_MOVE_REMAINING_IF_EARLIER", "MoveRemainingIfEarlier" },
		{ "PROJ_OPT_MOVE_REMAINING_TO_STATUS", "MoveRemainingToStatus" },
		{ "PROJ_OPT_MULT_CRITICAL_PATHS", "MultipleCriticalPaths" },
		{ "PROJ_OPT_NEW_TASK_EST", "DefaultEstimatedDuration" },
		{ "PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN", "DefaultEffortDriven" },
		{ "PROJ_OPT_SHOW_EST_DUR", "ShowEstimatedDurations" },
		{ "PROJ_OPT_SPLIT_IN_PROGRESS", "SplitInProgress" },
		{ "PROJ_OPT_SPREAD_ACT_COSTS", "SpreadActualCostsToStatus" },
		{ "PROJ_OPT_SPREAD_PCT_COMP", "SpreadPercentCompleteToStatus" },
		{ "PROJ_OPT_TASK_UPDATES_RES", "CalculateActualCosts" },
		{ "PROJ_OPT_WEEK_START_DAY", "WeekStartDay" },
		{ "PROJ_OPT_WORK_ENTRY_FMT", "DefaultWorkFormat" },
		{ "PROJ_PROTECTED_ACTUALS_SYNCH", "ProtectedActualsSynch" },
		{ "PROJ_WINPROJ_VERSION_NUMBER", "WinprojVersion" },
		{ "PROJ_TYPE", "ProjectType" },
		{ "ProjectOptionDefaultOvertimeRateFormat", "DefaultOvertimeRateUnits" },
		{ "ProjectOptionDefaultStandardRateFormat", "DefaultStandardRateUnits" },
		{ "WPROJ_DESCRIPTION", "Description" },
		{ "WPROJ_LAST_PUB", "LastPublishedDate" },
		{ "WPROJ_TRACKING_METHOD", "TrackingMode" },
		{ "PROJ_UTILIZATION_TYPE", "UtilizationType" },
		{ "PROJ_UTILIZATION_DATE", "UtilizationDate" },
		{ "TASK_PCT_COMP", "PercentComplete" },
		{ "PROJ_SUMMARY_TASK_UID", "SummaryTaskId" }
	});

	internal ProjectDataSet.ProjectRow StatusRow
	{
		get
		{
			if (_projectDataSet.IsValueCreated || _statusRow == null)
			{
				return ProjectRow;
			}
			return _statusRow;
		}
		set
		{
			_statusRow = value;
		}
	}

	internal abstract ProjectDataSet.ProjectRow DraftRow { get; }

	internal abstract PublishedProject Published { get; }

	internal Lazy<ProjectDataSet> LazyProjectData
	{
		get
		{
			return _projectDataSet;
		}
		set
		{
			_projectDataSet = value;
		}
	}

	internal ProjectDataSet.ProjectDataTable ProjectTable => _projectDataSet.Value.Project;

	internal ProjectDataSet.ProjectRow ProjectRow => ProjectTable.FindByPROJ_UID(base.ClientId);

	protected abstract TaskCollection TaskCollectionForSummaryTask { get; }

	protected virtual string DraftUrlSegment => string.Empty;

	private string IncludeCustomFieldsUrlSegment
	{
		get
		{
			if (!LoadCustomFields)
			{
				return string.Empty;
			}
			return string.Format("/{0}", "IncludeCustomFields");
		}
	}

	private string CachePrefix => string.Format(CultureInfo.InvariantCulture, "Project_{0}_", new object[1] { base.ClientId });

	internal bool IsDeletedPlaceholder => _isDeletedPlaceholder;

	protected abstract DataStoreEnum DataStore { get; }

	internal static IReadOnlyList<string> IndexedOrderedFields
	{
		get
		{
			List<string> list = new List<string>();
			list.Add("PROJ_NAME");
			list.Add("CREATED_DATE");
			return list;
		}
	}

	public Uri UrlPath => _urlPath.Value;

	public string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(base.ClientId, SessionId, WebId, ListId, LoadCustomFields);

	internal string ObjectVersion => CheckOutId.ToString(null, CultureInfo.InvariantCulture);

	[ClientCallableProperty]
	public virtual Guid Id => base.ClientId;

	protected SPUser OwnerImpl
	{
		get
		{
			SPUser result = null;
			if (!StatusRow.IsProjectOwnerIDNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(StatusRow.ProjectOwnerID);
			}
			return result;
		}
		set
		{
			EnterpriseResource byLoginName = EnterpriseResourceCollection.Instance.GetByLoginName(value, Id);
			if (byLoginName != null)
			{
				ProjectRow.ProjectOwnerID = byLoginName.Id;
			}
		}
	}

	internal Calendar CalendarImpl
	{
		get
		{
			if (!StatusRow.IsCAL_UIDNull())
			{
				return CalendarCollection.Instance.GetByGuid(StatusRow.CAL_UID);
			}
			return null;
		}
		set
		{
			if (value == null || value.Id == default(Guid))
			{
				ProjectRow.SetCAL_UIDNull();
			}
			else
			{
				ProjectRow.CAL_UID = value.Id;
			}
		}
	}

	private ProjectDataSet.TaskRow SummaryTaskRow => _projectDataSet.Value.Task.OfType<ProjectDataSet.TaskRow>().FirstOrDefault((ProjectDataSet.TaskRow r) => !r.IsTASK_PARENT_UIDNull() && r.TASK_UID == r.TASK_PARENT_UID);

	[ClientCallableProperty]
	public virtual bool IsCheckedOut => !DraftRow.IsPROJ_CHECKOUTBYNull();

	internal Guid SessionId { get; set; }

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal Guid WebId { get; set; }

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal Guid ListId { get; set; }

	internal bool IsImportedPlaceholder
	{
		get
		{
			if (WebId != default(Guid))
			{
				return ListId != default(Guid);
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public Guid CheckOutId
	{
		get
		{
			if (!IsCheckedOut)
			{
				return SessionId;
			}
			return DraftRow.PROJ_SESSION_UID;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	[FilterMapping("ThrowNotSupportedForFiltering")]
	public string CheckOutDescription
	{
		get
		{
			if (!DraftRow.IsPROJ_SESSION_DESCRIPTIONNull())
			{
				return DraftRow.PROJ_SESSION_DESCRIPTION;
			}
			return _sessionDescription;
		}
		internal set
		{
			_sessionDescription = value;
		}
	}

	internal Guid CheckedOutById
	{
		get
		{
			if (!DraftRow.IsPROJ_CHECKOUTBYNull())
			{
				return DraftRow.PROJ_CHECKOUTBY;
			}
			return default(Guid);
		}
	}

	[ClientCallableProperty]
	[FilterMapping("ThrowNotSupportedForFiltering")]
	public SPUser CheckedOutBy
	{
		get
		{
			SPUser result = null;
			if (!DraftRow.IsPROJ_CHECKOUTBYNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(DraftRow.PROJ_CHECKOUTBY);
			}
			return result;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public virtual string ProjectSiteUrl
	{
		get
		{
			if (StatusRow.Table.Columns.Contains("PROJ_WORKSPACE_FULL_URL"))
			{
				return StatusRow.Field<string>("PROJ_WORKSPACE_FULL_URL");
			}
			return string.Empty;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	[FilterMapping("ThrowNotSupportedForFiltering")]
	public bool HasMppPendingImport => _hasMppPendingImport.Value;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public Guid TaskListId => _taskListId.Value;

	[ClientCallableProperty(Name = "Engagements")]
	public abstract ProjectEngagementCollection Engagements { get; }

	[ClientCallableProperty(Name = "UserPermissions", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public UserPermissionCollection Permissions => _permissions.Value;

	[ClientCallableProperty(Name = "ProjectSummaryTask")]
	public ProjectSummaryTask ProjectSummaryTask => _summaryTask.Value;

	protected bool LoadCustomFields { get; set; }

	public string[] CustomFieldNames
	{
		get
		{
			if (!LoadCustomFields)
			{
				return new string[0];
			}
			return _customFieldsProvider.Value.FieldNames.ToArray();
		}
	}

	[ClientCallableProperty]
	public CustomFieldCollection CustomFields => _customFieldsProvider.Value.FieldCollection;

	[ClientCallableProperty(Name = "QueueJobs")]
	public QueueJobCollection QueueJobs => _jobs.Value;

	[ClientCallableProperty]
	public EnterpriseProjectType EnterpriseProjectType
	{
		get
		{
			if (!StatusRow.IsENTERPRISE_PROJECT_TYPE_UIDNull())
			{
				return EnterpriseProjectTypeCollection.Instance.GetByGuid(StatusRow.ENTERPRISE_PROJECT_TYPE_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public Phase Phase
	{
		get
		{
			if (!StatusRow.IsPHASE_UIDNull())
			{
				return PhaseCollection.Instance.GetByGuid(StatusRow.PHASE_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public Stage Stage
	{
		get
		{
			if (!StatusRow.IsSTAGE_UIDNull())
			{
				return StageCollection.Instance.GetByGuid(StatusRow.STAGE_UID);
			}
			return null;
		}
	}

	protected string NameImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_NAMENull())
			{
				return StatusRow.PROJ_NAME;
			}
			return null;
		}
		set
		{
			ProjectRow.PROJ_NAME = value;
		}
	}

	protected string ProjectIdentifierImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_IDENTIFIERNull())
			{
				return StatusRow.PROJ_IDENTIFIER;
			}
			return null;
		}
		set
		{
			ProjectRow.PROJ_IDENTIFIER = value;
		}
	}

	[ClientCallableProperty]
	public DateTime CreatedDate
	{
		get
		{
			if (!StatusRow.IsCREATED_DATENull())
			{
				return StatusRow.CREATED_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public CommittedDecisionResult OptimizerDecision
	{
		get
		{
			if (!StatusRow.IsOPTIMIZER_DECISIONNull())
			{
				return EnumConverter.ToEnumValue<CommittedDecisionResult>(StatusRow.OPTIMIZER_DECISION);
			}
			return CommittedDecisionResult.NotSpecified;
		}
	}

	[ClientCallableProperty]
	public CommittedDecisionResult PlannerDecision
	{
		get
		{
			if (!StatusRow.IsPLANNER_DECISIONNull())
			{
				return EnumConverter.ToEnumValue<CommittedDecisionResult>(StatusRow.PLANNER_DECISION);
			}
			return CommittedDecisionResult.NotSpecified;
		}
	}

	[ClientCallableProperty]
	public DateTime ApprovedStart
	{
		get
		{
			if (!StatusRow.IsPLANNER_START_DATENull())
			{
				return StatusRow.PLANNER_START_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime ApprovedEnd
	{
		get
		{
			if (!StatusRow.IsPLANNER_END_DATENull())
			{
				return StatusRow.PLANNER_END_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public DateTime CheckedOutDate
	{
		get
		{
			if (!StatusRow.IsPROJ_CHECKOUTDATENull())
			{
				return StatusRow.PROJ_CHECKOUTDATE;
			}
			return default(DateTime);
		}
	}

	protected DateTime CurrentDateImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_INFO_CURRENT_DATENull())
			{
				return StatusRow.PROJ_INFO_CURRENT_DATE;
			}
			return default(DateTime);
		}
		set
		{
			ProjectRow.PROJ_INFO_CURRENT_DATE = value;
		}
	}

	protected bool ScheduledFromStartImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_INFO_SCHED_FROMNull())
			{
				return StatusRow.PROJ_INFO_SCHED_FROM;
			}
			return true;
		}
		set
		{
			ProjectRow.PROJ_INFO_SCHED_FROM = value;
		}
	}

	protected DateTime StartDateImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_INFO_START_DATENull())
			{
				return StatusRow.PROJ_INFO_START_DATE;
			}
			return default(DateTime);
		}
		set
		{
			ProjectRow.PROJ_INFO_START_DATE = value;
		}
	}

	protected DateTime StatusDateImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_INFO_STATUS_DATENull())
			{
				return StatusRow.PROJ_INFO_STATUS_DATE;
			}
			return default(DateTime);
		}
		set
		{
			ProjectRow.PROJ_INFO_STATUS_DATE = value;
		}
	}

	protected DateTime FinishDateImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_INFO_FINISH_DATENull())
			{
				return StatusRow.PROJ_INFO_FINISH_DATE;
			}
			return default(DateTime);
		}
		set
		{
			ProjectRow.PROJ_INFO_FINISH_DATE = value;
		}
	}

	[ClientCallableProperty]
	public DateTime LastSavedDate
	{
		get
		{
			if (!StatusRow.IsPROJ_LAST_SAVEDNull())
			{
				return StatusRow.PROJ_LAST_SAVED;
			}
			return default(DateTime);
		}
	}

	protected bool NewTasksAreManualImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_NEW_TASKS_ARE_MANUALNull())
			{
				return StatusRow.PROJ_NEW_TASKS_ARE_MANUAL;
			}
			return true;
		}
		set
		{
			ProjectRow.PROJ_NEW_TASKS_ARE_MANUAL = value;
		}
	}

	[ClientCallableProperty]
	public bool CalculatesActualCosts
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_CALC_ACT_COSTSNull())
			{
				return StatusRow.PROJ_OPT_CALC_ACT_COSTS;
			}
			return true;
		}
	}

	[ClientCallableProperty]
	public int CriticalSlackLimit
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_CRITICAL_SLACK_LIMITNull())
			{
				return StatusRow.PROJ_OPT_CRITICAL_SLACK_LIMIT;
			}
			return 0;
		}
	}

	protected string CurrencyCodeImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_CURRENCY_CODENull())
			{
				return StatusRow.PROJ_OPT_CURRENCY_CODE;
			}
			return null;
		}
		set
		{
			ProjectRow.PROJ_OPT_CURRENCY_CODE = value;
		}
	}

	protected int CurrencyDigitsImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_CURRENCY_DIGITSNull())
			{
				return StatusRow.PROJ_OPT_CURRENCY_DIGITS;
			}
			return 0;
		}
		set
		{
			ProjectRow.PROJ_OPT_CURRENCY_DIGITS = value;
		}
	}

	protected CurrencySymbolPosition CurrencyPositionImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_CURRENCY_POSITIONNull())
			{
				return EnumConverter.ToEnumValue<CurrencySymbolPosition>(StatusRow.PROJ_OPT_CURRENCY_POSITION);
			}
			return CurrencySymbolPosition.NotSpecified;
		}
		set
		{
			if (value == CurrencySymbolPosition.NotSpecified)
			{
				ProjectRow.SetPROJ_OPT_CURRENCY_POSITIONNull();
			}
			else
			{
				ProjectRow.PROJ_OPT_CURRENCY_POSITION = EnumConverter.ToInt(value);
			}
		}
	}

	protected string CurrencySymbolImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_CURRENCY_SYMBOLNull())
			{
				return StatusRow.PROJ_OPT_CURRENCY_SYMBOL;
			}
			return null;
		}
		set
		{
			ProjectRow.PROJ_OPT_CURRENCY_SYMBOL = value;
		}
	}

	protected short DaysPerMonthImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_DAYS_PER_MONTHNull())
			{
				return StatusRow.PROJ_OPT_DAYS_PER_MONTH;
			}
			return 20;
		}
		set
		{
			ProjectRow.PROJ_OPT_DAYS_PER_MONTH = value;
		}
	}

	[ClientCallableProperty]
	public DateTime DefaultFinishTime
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_DEF_FINISH_TIMENull())
			{
				return StatusRow.PROJ_OPT_DEF_FINISH_TIME;
			}
			return default(DateTime);
		}
	}

	protected FixedCostAccrual DefaultFixedCostAccrualImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_DEF_FIX_COST_ACCRUALNull())
			{
				return (FixedCostAccrual)StatusRow.PROJ_OPT_DEF_FIX_COST_ACCRUAL;
			}
			return FixedCostAccrual.Prorated;
		}
		set
		{
			if (value == FixedCostAccrual.Prorated)
			{
				ProjectRow.SetPROJ_OPT_DEF_FIX_COST_ACCRUALNull();
			}
			else
			{
				ProjectRow.PROJ_OPT_DEF_FIX_COST_ACCRUAL = (int)value;
			}
		}
	}

	protected double DefaultOvertimeRateImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_DEF_OVT_RATENull())
			{
				return StatusRow.PROJ_OPT_DEF_OVT_RATE;
			}
			return 0.0;
		}
		set
		{
			ProjectRow.PROJ_OPT_DEF_OVT_RATE = value;
		}
	}

	[ClientCallableProperty]
	public DateTime DefaultStartTime
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_DEF_START_TIMENull())
			{
				return StatusRow.PROJ_OPT_DEF_START_TIME;
			}
			return default(DateTime);
		}
	}

	protected double DefaultStandardRateImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_DEF_STD_RATENull())
			{
				return StatusRow.PROJ_OPT_DEF_STD_RATE;
			}
			return 0.0;
		}
		set
		{
			ProjectRow.PROJ_OPT_DEF_STD_RATE = value;
		}
	}

	protected TaskType DefaultTaskTypeImpl
	{
		get
		{
			if (StatusRow.IsPROJ_OPT_DEF_TASK_TYPENull())
			{
				return (TaskType)0;
			}
			return (TaskType)StatusRow.PROJ_OPT_DEF_TASK_TYPE;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected I4, but got Unknown
			if ((int)value == 0)
			{
				ProjectRow.SetPROJ_OPT_DEF_TASK_TYPENull();
			}
			else
			{
				ProjectRow.PROJ_OPT_DEF_TASK_TYPE = (int)value;
			}
		}
	}

	protected short FiscalYearStartMonthImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_FY_START_MONTHNull())
			{
				return StatusRow.PROJ_OPT_FY_START_MONTH;
			}
			return 1;
		}
		set
		{
			ProjectRow.PROJ_OPT_FY_START_MONTH = value;
		}
	}

	protected bool NumberFiscalYearFromStartImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_FY_USE_START_YRNull())
			{
				return StatusRow.PROJ_OPT_FY_USE_START_YR;
			}
			return false;
		}
		set
		{
			ProjectRow.PROJ_OPT_FY_USE_START_YR = value;
		}
	}

	[ClientCallableProperty]
	public bool HonorConstraints
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_HONOR_CONSTRAINTSNull())
			{
				return StatusRow.PROJ_OPT_HONOR_CONSTRAINTS;
			}
			return true;
		}
	}

	protected int MinutesPerDayImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_MINUTES_PER_DAYNull())
			{
				return StatusRow.PROJ_OPT_MINUTES_PER_DAY;
			}
			return 480;
		}
		set
		{
			ProjectRow.PROJ_OPT_MINUTES_PER_DAY = value;
		}
	}

	protected int MinutesPerWeekImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_MINUTES_PER_WEEKNull())
			{
				return StatusRow.PROJ_OPT_MINUTES_PER_WEEK;
			}
			return 2400;
		}
		set
		{
			ProjectRow.PROJ_OPT_MINUTES_PER_WEEK = value;
		}
	}

	[ClientCallableProperty]
	public bool MoveActualIfLater
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_MOVE_ACTUAL_IF_LATERNull())
			{
				return StatusRow.PROJ_OPT_MOVE_ACTUAL_IF_LATER;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool MoveActualToStatus
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_MOVE_ACTUAL_TO_STATUSNull())
			{
				return StatusRow.PROJ_OPT_MOVE_ACTUAL_TO_STATUS;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool MoveRemainingIfEarlier
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_MOVE_REMAINING_IF_EARLIERNull())
			{
				return StatusRow.PROJ_OPT_MOVE_REMAINING_IF_EARLIER;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool MoveRemainingToStatus
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_MOVE_REMAINING_TO_STATUSNull())
			{
				return StatusRow.PROJ_OPT_MOVE_REMAINING_TO_STATUS;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool MultipleCriticalPaths
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_MULT_CRITICAL_PATHSNull())
			{
				return StatusRow.PROJ_OPT_MULT_CRITICAL_PATHS;
			}
			return false;
		}
	}

	protected bool DefaultEstimatedDurationImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_NEW_TASK_ESTNull())
			{
				return StatusRow.PROJ_OPT_NEW_TASK_EST;
			}
			return true;
		}
		set
		{
			ProjectRow.PROJ_OPT_NEW_TASK_EST = value;
		}
	}

	protected bool DefaultEffortDrivenImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVENNull())
			{
				return StatusRow.PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN;
			}
			return true;
		}
		set
		{
			ProjectRow.PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN = value;
		}
	}

	protected bool ShowEstimatedDurationsImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_SHOW_EST_DURNull())
			{
				return StatusRow.PROJ_OPT_SHOW_EST_DUR;
			}
			return true;
		}
		set
		{
			ProjectRow.PROJ_OPT_SHOW_EST_DUR = value;
		}
	}

	[ClientCallableProperty]
	public bool SplitInProgress
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_SPLIT_IN_PROGRESSNull())
			{
				return StatusRow.PROJ_OPT_SPLIT_IN_PROGRESS;
			}
			return true;
		}
	}

	[ClientCallableProperty]
	public bool SpreadActualCostsToStatus
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_SPREAD_ACT_COSTSNull())
			{
				return StatusRow.PROJ_OPT_SPREAD_ACT_COSTS;
			}
			return true;
		}
	}

	[ClientCallableProperty]
	public bool SpreadPercentCompleteToStatus
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_SPREAD_PCT_COMPNull())
			{
				return StatusRow.PROJ_OPT_SPREAD_PCT_COMP;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool CalculateActualCosts
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_TASK_UPDATES_RESNull())
			{
				return StatusRow.PROJ_OPT_TASK_UPDATES_RES;
			}
			return true;
		}
	}

	protected short WeekStartDayImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_WEEK_START_DAYNull())
			{
				return StatusRow.PROJ_OPT_WEEK_START_DAY;
			}
			return 0;
		}
		set
		{
			ProjectRow.PROJ_OPT_WEEK_START_DAY = value;
		}
	}

	protected Microsoft.Office.Project.Server.Library.Project.WorkFormat DefaultWorkFormatImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_OPT_WORK_ENTRY_FMTNull())
			{
				return (Microsoft.Office.Project.Server.Library.Project.WorkFormat)StatusRow.PROJ_OPT_WORK_ENTRY_FMT;
			}
			return Microsoft.Office.Project.Server.Library.Project.WorkFormat.Hour;
		}
		set
		{
			if (value == Microsoft.Office.Project.Server.Library.Project.WorkFormat.Hour)
			{
				ProjectRow.SetPROJ_OPT_WORK_ENTRY_FMTNull();
			}
			else
			{
				ProjectRow.PROJ_OPT_WORK_ENTRY_FMT = (int)value;
			}
		}
	}

	protected bool ProtectedActualsSynchImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_PROTECTED_ACTUALS_SYNCHNull())
			{
				return StatusRow.PROJ_PROTECTED_ACTUALS_SYNCH;
			}
			return false;
		}
		set
		{
			ProjectRow.PROJ_PROTECTED_ACTUALS_SYNCH = value;
		}
	}

	protected decimal WinprojVersionImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_WINPROJ_VERSION_NUMBERNull())
			{
				return StatusRow.PROJ_WINPROJ_VERSION_NUMBER;
			}
			return 0m;
		}
		set
		{
			ProjectRow.PROJ_WINPROJ_VERSION_NUMBER = value;
		}
	}

	[ClientCallableProperty]
	public Microsoft.Office.Project.Server.Library.Project.ProjectType ProjectType
	{
		get
		{
			if (!StatusRow.IsPROJ_TYPENull())
			{
				return (Microsoft.Office.Project.Server.Library.Project.ProjectType)StatusRow.PROJ_TYPE;
			}
			return Microsoft.Office.Project.Server.Library.Project.ProjectType.Void;
		}
	}

	[ClientCallableProperty]
	public Resource.OvertimeRateFormat DefaultOvertimeRateUnits
	{
		get
		{
			if (!StatusRow.IsProjectOptionDefaultOvertimeRateFormatNull())
			{
				return (Resource.OvertimeRateFormat)StatusRow.ProjectOptionDefaultOvertimeRateFormat;
			}
			return Resource.OvertimeRateFormat.Hour;
		}
	}

	[ClientCallableProperty]
	public Resource.StandardRateFormat DefaultStandardRateUnits
	{
		get
		{
			if (!StatusRow.IsProjectOptionDefaultStandardRateFormatNull())
			{
				return (Resource.StandardRateFormat)StatusRow.ProjectOptionDefaultStandardRateFormat;
			}
			return Resource.StandardRateFormat.Hour;
		}
	}

	protected string DescriptionImpl
	{
		get
		{
			if (!StatusRow.IsWPROJ_DESCRIPTIONNull())
			{
				return StatusRow.WPROJ_DESCRIPTION;
			}
			return null;
		}
		set
		{
			ProjectRow.WPROJ_DESCRIPTION = value;
		}
	}

	[ClientCallableProperty]
	public DateTime LastPublishedDate
	{
		get
		{
			if (!StatusRow.IsWPROJ_LAST_PUBNull())
			{
				return StatusRow.WPROJ_LAST_PUB;
			}
			return default(DateTime);
		}
	}

	protected PSTrackingModeEnum TrackingModeImpl
	{
		get
		{
			if (!StatusRow.IsWPROJ_TRACKING_METHODNull())
			{
				return (PSTrackingModeEnum)StatusRow.WPROJ_TRACKING_METHOD;
			}
			return PSTrackingModeEnum.PercentComplete;
		}
		set
		{
			if (value == PSTrackingModeEnum.PercentComplete)
			{
				ProjectRow.SetWPROJ_TRACKING_METHODNull();
			}
			else
			{
				ProjectRow.WPROJ_TRACKING_METHOD = (int)value;
			}
		}
	}

	protected Microsoft.Office.Project.Server.Library.Project.UtilizationType UtilizationTypeImpl
	{
		get
		{
			return (Microsoft.Office.Project.Server.Library.Project.UtilizationType)StatusRow.PROJ_UTILIZATION_TYPE;
		}
		set
		{
			ProjectRow.PROJ_UTILIZATION_TYPE = (int)value;
		}
	}

	protected DateTime UtilizationDateImpl
	{
		get
		{
			if (!StatusRow.IsPROJ_UTILIZATION_DATENull())
			{
				return StatusRow.PROJ_UTILIZATION_DATE;
			}
			return default(DateTime);
		}
		set
		{
			ProjectRow.PROJ_UTILIZATION_DATE = value;
		}
	}

	[ClientCallableProperty]
	public int PercentComplete
	{
		get
		{
			if (!StatusRow.IsTASK_PCT_COMPNull())
			{
				return StatusRow.TASK_PCT_COMP;
			}
			return 0;
		}
	}

	[ClientCallableProperty]
	public Guid SummaryTaskId
	{
		get
		{
			if (!StatusRow.IsPROJ_SUMMARY_TASK_UIDNull())
			{
				return StatusRow.PROJ_SUMMARY_TASK_UID;
			}
			return default(Guid);
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	protected Project(bool isDeletedPlaceholder)
	{
		_isDeletedPlaceholder = isDeletedPlaceholder;
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}'){2}{3}", "ProjectServer/Projects", base.ClientId, DraftUrlSegment, IncludeCustomFieldsUrlSegment), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		if (isDeletedPlaceholder)
		{
			InitializeDeletedPlaceholder();
		}
		else
		{
			Initialize(PJClientCallable<UpdateTracker>.CurrentMethod);
		}
		_jobs = new Lazy<QueueJobCollection>(() => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(CachePrefix, () => new QueueJobCollection
		{
			ProjectEntity = Published
		}).Value);
	}

	private void Initialize(string caller)
	{
		_projectDataSet = new Lazy<ProjectDataSet>(delegate
		{
			ProjectDataSet projectDataSet = CallPSITag(1667269u, caller, (PSI psi) => DataSetProvider.ProjectReadProject(psi, base.ClientId, DataStore));
			if (projectDataSet != null)
			{
				List<ProjectDataSet.ProjectResourceRow> list = (from r in projectDataSet.ProjectResource.OfType<ProjectDataSet.ProjectResourceRow>()
					where !r.IsRES_MAX_UNITSNull()
					select r).ToList();
				if (list.Any())
				{
					list.Apply(delegate(ProjectDataSet.ProjectResourceRow r)
					{
						r.RES_MAX_UNITS *= 10000.0;
					});
					projectDataSet.AcceptChanges();
				}
				return projectDataSet;
			}
			throw new PJClientCallableException(PSErrorID.ProjectNotFound);
		});
		_customFieldsProvider = new Lazy<ProjectCustomFieldProvider>(() => new ProjectCustomFieldProvider(base.ClientId, _projectDataSet, this is DraftProject));
		_hasMppPendingImport = new Lazy<bool>(() => TryUseProjectWorkspaceWeb((SPWeb web) => web.HasMppInDocLib()));
		_taskListId = new Lazy<Guid>(() => TryUseProjectWorkspaceWeb(delegate(SPWeb web)
		{
			SPList taskList = web.GetTaskList();
			return (taskList != null) ? taskList.ID : default(Guid);
		}));
		_summaryTask = new Lazy<ProjectSummaryTask>(delegate
		{
			ProjectDataSet.TaskRow taskRow = LazyProjectData.Value.Task.OfType<ProjectDataSet.TaskRow>().FirstOrDefault((ProjectDataSet.TaskRow r) => !r.IsTASK_PARENT_UIDNull() && r.TASK_PARENT_UID == r.TASK_UID);
			return new ProjectSummaryTask(this)
			{
				ClientId = taskRow.TASK_UID,
				Collection = TaskCollectionForSummaryTask,
				ProjectData = LazyProjectData.Value,
				TaskRow = taskRow
			};
		});
		_permissions = new Lazy<UserPermissionCollection>(() => new UserPermissionCollection(this)
		{
			Type = PermissionMapping.PermissionType.Project
		});
	}

	private void InitializeDeletedPlaceholder()
	{
		_projectDataSet = new Lazy<ProjectDataSet>(delegate
		{
			throw new PJClientCallableException(PSErrorID.ProjectNotFound, "This project either does not exist, or has been deleted.  Only QueueJobs can be accessed from a deleted project.");
		});
		_customFieldsProvider = new Lazy<ProjectCustomFieldProvider>(delegate
		{
			throw new PJClientCallableException(PSErrorID.ProjectNotFound, "This project either does not exist, or has been deleted.  Only QueueJobs can be accessed from a deleted project.");
		});
		_hasMppPendingImport = new Lazy<bool>(delegate
		{
			throw new PJClientCallableException(PSErrorID.ProjectNotFound, "This project either does not exist, or has been deleted.  Only QueueJobs can be accessed from a deleted project.");
		});
		_taskListId = new Lazy<Guid>(delegate
		{
			throw new PJClientCallableException(PSErrorID.ProjectNotFound, "This project either does not exist, or has been deleted.  Only QueueJobs can be accessed from a deleted project.");
		});
		_summaryTask = new Lazy<ProjectSummaryTask>(delegate
		{
			throw new PJClientCallableException(PSErrorID.ProjectNotFound, "This project either does not exist, or has been deleted.  Only QueueJobs can be accessed from a deleted project.");
		});
	}

	protected void TryUseProjectWorkspaceWeb(Action<SPWeb> user)
	{
		//IL_0049: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		string text = _statusRow.Field<string>("PROJ_WORKSPACE_FULL_URL");
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		try
		{
			SPSite val = new SPSite(text);
			try
			{
				SPWeb val2 = val.PJOpenWeb();
				try
				{
					user(val2);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendExceptionTag(1909911u, ULSCat.msoulscat_PS_ProjectWebAccess, (Exception)(object)ex2, "Caught an exception while trying to open the workspace web for project {0} with workspace <{1}>", Id, text);
		}
	}

	protected TResult TryUseProjectWorkspaceWeb<TResult>(Func<SPWeb, TResult> user)
	{
		TResult result = default(TResult);
		TryUseProjectWorkspaceWeb(delegate(SPWeb web)
		{
			result = user(web);
		});
		return result;
	}

	protected override void ConfigureConverter(TextConverter converter)
	{
		base.ConfigureConverter(converter);
		OverrideCurrency(converter);
	}

	internal void OverrideCurrency(TextConverter converter)
	{
		string currencyCodeImpl = CurrencyCodeImpl;
		if (!string.IsNullOrEmpty(currencyCodeImpl))
		{
			converter.SetCurrency(currencyCodeImpl);
		}
	}

	protected string GetOwnerId()
	{
		SPUser ownerImpl = OwnerImpl;
		if (ownerImpl != null)
		{
			return ((SPMember)ownerImpl).ID.ToInvariantString();
		}
		return null;
	}

	public object GetCustomFieldValue(string fieldName)
	{
		object result = null;
		if (CustomField.TryParseName(fieldName, out var id) || LocalCustomField.TryParseName(fieldName, out id))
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
		if (CustomField.TryParseName(fieldName, out var id) || LocalCustomField.TryParseName(fieldName, out id))
		{
			SetCustomFieldById(id, value);
		}
	}

	public virtual void SetCustomFieldById(Guid fieldId, object value)
	{
		_customFieldsProvider.Value[fieldId].Value = value;
	}

	[ClientCallableMethod]
	public void UpdateIdeaListItemStatus(string status)
	{
		WorkflowActivities.Instance.UpdateIdeaListItemStatus(base.ClientId, status);
	}

	[ClientCallableMethod]
	public void UpdateProjectStageStatus(Stage stage, string statusInformation, UpdateProjectStageStatusFieldValue stageStatusValue, bool append)
	{
		WorkflowActivities.Instance.UpdateProjectStageStatus(base.ClientId, stage.ClientId, statusInformation, stageStatusValue, append);
	}

	[ClientCallableMethod]
	public void EnterProjectStage(Stage stage)
	{
		WorkflowActivities.Instance.EnterProjectStage(base.ClientId, stage.ClientId);
	}

	[ClientCallableMethod]
	public void LeaveProjectStage()
	{
		WorkflowActivities.Instance.LeaveProjectStage(base.ClientId);
	}

	[ClientCallableMethod]
	public ReadyToLeaveProjectStageValue ReadyToLeaveProjectStage()
	{
		return WorkflowActivities.Instance.ReadyToLeaveProjectStage(base.ClientId);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The start and end parameters must match the format: yyyy-MM-dd", ErrorType = typeof(PJClientCallableException), ErrorCode = 69)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The scale parameter must be a value from the TimeScale enumeration.", ErrorType = typeof(PJClientCallableException), ErrorCode = 30008)]
	[ClientCallableMethod(Name = "GetResourcePlanByUrl", OperationType = Microsoft.SharePoint.Client.OperationType.Read, ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public ResourcePlan GetResourcePlan([ClientCallableParameter(Name = "start", RESTfulParameterSource = RESTfulParameterSource.Path)] string start, [ClientCallableParameter(Name = "end", RESTfulParameterSource = RESTfulParameterSource.Path)] string end, [ClientCallableParameter(Name = "scale", RESTfulParameterSource = RESTfulParameterSource.Path)] string scale)
	{
		if (!PJClientCallable<UpdateTracker>.TryParseDate(start, out var result) || !PJClientCallable<UpdateTracker>.TryParseDate(end, out var result2))
		{
			throw new PJClientCallableException(PSErrorID.GeneralDateNotValid);
		}
		if (!Enum.TryParse<TimeScaleClass.TimeScale>(scale, ignoreCase: true, out var result3))
		{
			throw new PJClientCallableException(PSErrorID.ResourcePlanInvalidTimescale);
		}
		return GetResourcePlan(result, result2, result3);
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ResourcePlan GetResourcePlan(DateTime start, DateTime end, TimeScaleClass.TimeScale timeScale)
	{
		Dictionary<string, ResourcePlan> value = PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(CachePrefix, () => new Dictionary<string, ResourcePlan>()).Value;
		ResourcePlan resourcePlan = new ResourcePlan();
		resourcePlan.ClientId = base.ClientId;
		resourcePlan.ProjectEntity = Published;
		resourcePlan.StartParam = start;
		resourcePlan.EndParam = end;
		resourcePlan.TimeScaleParam = timeScale;
		ResourcePlan resourcePlan2 = resourcePlan;
		string objectId = resourcePlan2.ObjectId;
		if (value.TryGetValue(objectId, out var value2))
		{
			resourcePlan2 = value2;
		}
		else
		{
			value.Add(objectId, resourcePlan2);
		}
		return resourcePlan2;
	}
}
