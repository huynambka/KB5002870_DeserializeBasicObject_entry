using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "E4ECF863-DF42-46DD-B72A-D8C813969224", ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", ObjectVersionPropertyName = "ObjectVersion", FactoryType = typeof(DraftProjectObjectFactory), ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", PutUpdateMethodClientName = "RESTfulUpdate", PatchUpdateMethodClientName = "RESTfulUpdate", ETagPropertyName = "ETag", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft")]
public class DraftProject : Project, IDraftProject
{
	internal enum DraftState
	{
		Loaded,
		Added,
		Imported,
		Unpublished,
		Deleted,
		CheckedOut,
		Published,
		CheckedIn
	}

	internal enum SnapshotType
	{
		Update,
		UpdateProjectTeam,
		AddProject,
		AddProjectResource,
		AddTask,
		AddTaskLink,
		AddAssignment,
		DeleteProject,
		DeleteProjectResource,
		DeleteTask,
		DeleteTaskLink,
		DeleteAssignment
	}

	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Draft";

	internal const string SessionDescription = "CSOM update";

	private static readonly Guid DraftPublishCallsInvokeIncrementalPublish = new Guid("eced2055-a100-4c47-8ed8-6dc4d5760c68");

	private Lazy<DraftProjectResourceCollection> _resources;

	private Lazy<DraftTaskCollection> _tasks;

	private Lazy<DraftTaskLinkCollection> _taskLinks;

	private Lazy<DraftAssignmentCollection> _assignments;

	private ProjectDataSet _initialAdd;

	private bool _pendingDelete;

	private DraftState _state;

	internal override ProjectDataSet.ProjectRow DraftRow => base.StatusRow;

	internal override PublishedProject Published => ProjectCollection.Instance.GetByGuid(base.ClientId) ?? ProjectCollection.Instance.GetDeletedPlaceholder(base.ClientId);

	protected override TaskCollection TaskCollectionForSummaryTask => _tasks.Value;

	public override ProjectEngagementCollection Engagements => Published.Engagements;

	internal string ETag => EncodeEtag("", "dontCare:0");

	protected override string DraftUrlSegment => string.Format("/{0}", "Draft");

	protected override DataStoreEnum DataStore => DataStoreEnum.WorkingStore;

	internal DraftState State
	{
		get
		{
			if ((_state == DraftState.Loaded || _state == DraftState.Unpublished) && IsCheckedOut)
			{
				return DraftState.CheckedOut;
			}
			return _state;
		}
		set
		{
			_state = value;
		}
	}

	[ClientCallableProperty]
	public SPUser Owner
	{
		get
		{
			return base.OwnerImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.OwnerImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	public string OwnerId
	{
		get
		{
			return GetOwnerId();
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			Owner = UsersCollection.Instance.GetSPUserById(value);
		}
	}

	[ClientCallableProperty]
	public Calendar Calendar
	{
		get
		{
			return base.CalendarImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CalendarImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty(Name = "IncludeCustomFields")]
	public DraftProject IncludeCustomFields
	{
		get
		{
			base.LoadCustomFields = true;
			return this;
		}
	}

	[ClientCallableProperty(Name = "ProjectResources")]
	public DraftProjectResourceCollection ProjectResources => _resources.Value;

	[ClientCallableProperty(Name = "Tasks")]
	public DraftTaskCollection Tasks => _tasks.Value;

	[ClientCallableProperty(Name = "TaskLinks")]
	public DraftTaskLinkCollection TaskLinks => _taskLinks.Value;

	[ClientCallableProperty(Name = "Assignments")]
	public DraftAssignmentCollection Assignments => _assignments.Value;

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			return base.NameImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.NameImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string ProjectIdentifier
	{
		get
		{
			return base.ProjectIdentifierImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ProjectIdentifierImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime CurrentDate
	{
		get
		{
			return base.CurrentDateImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CurrentDateImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool ScheduledFromStart
	{
		get
		{
			return base.ScheduledFromStartImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ScheduledFromStartImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime StartDate
	{
		get
		{
			return base.StartDateImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.StartDateImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime StatusDate
	{
		get
		{
			return base.StatusDateImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.StatusDateImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime FinishDate
	{
		get
		{
			return base.FinishDateImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.FinishDateImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool NewTasksAreManual
	{
		get
		{
			return base.NewTasksAreManualImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.NewTasksAreManualImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string CurrencyCode
	{
		get
		{
			return base.CurrencyCodeImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CurrencyCodeImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public int CurrencyDigits
	{
		get
		{
			return base.CurrencyDigitsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CurrencyDigitsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public CurrencySymbolPosition CurrencyPosition
	{
		get
		{
			return base.CurrencyPositionImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CurrencyPositionImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string CurrencySymbol
	{
		get
		{
			return base.CurrencySymbolImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.CurrencySymbolImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public short DaysPerMonth
	{
		get
		{
			return base.DaysPerMonthImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DaysPerMonthImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public FixedCostAccrual DefaultFixedCostAccrual
	{
		get
		{
			return base.DefaultFixedCostAccrualImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DefaultFixedCostAccrualImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public double DefaultOvertimeRate
	{
		get
		{
			return base.DefaultOvertimeRateImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DefaultOvertimeRateImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public double DefaultStandardRate
	{
		get
		{
			return base.DefaultStandardRateImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DefaultStandardRateImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public TaskType DefaultTaskType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return base.DefaultTaskTypeImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			base.DefaultTaskTypeImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public short FiscalYearStartMonth
	{
		get
		{
			return base.FiscalYearStartMonthImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.FiscalYearStartMonthImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool NumberFiscalYearFromStart
	{
		get
		{
			return base.NumberFiscalYearFromStartImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.NumberFiscalYearFromStartImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public int MinutesPerDay
	{
		get
		{
			return base.MinutesPerDayImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.MinutesPerDayImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public int MinutesPerWeek
	{
		get
		{
			return base.MinutesPerWeekImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.MinutesPerWeekImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool DefaultEstimatedDuration
	{
		get
		{
			return base.DefaultEstimatedDurationImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DefaultEstimatedDurationImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool DefaultEffortDriven
	{
		get
		{
			return base.DefaultEffortDrivenImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DefaultEffortDrivenImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool ShowEstimatedDurations
	{
		get
		{
			return base.ShowEstimatedDurationsImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ShowEstimatedDurationsImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public short WeekStartDay
	{
		get
		{
			return base.WeekStartDayImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.WeekStartDayImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public Microsoft.Office.Project.Server.Library.Project.WorkFormat DefaultWorkFormat
	{
		get
		{
			return base.DefaultWorkFormatImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DefaultWorkFormatImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public bool ProtectedActualsSynch
	{
		get
		{
			return base.ProtectedActualsSynchImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.ProtectedActualsSynchImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public decimal WinprojVersion
	{
		get
		{
			return base.WinprojVersionImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.WinprojVersionImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public string Description
	{
		get
		{
			return base.DescriptionImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.DescriptionImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public PSTrackingModeEnum TrackingMode
	{
		get
		{
			return base.TrackingModeImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.TrackingModeImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public Microsoft.Office.Project.Server.Library.Project.UtilizationType UtilizationType
	{
		get
		{
			return base.UtilizationTypeImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.UtilizationTypeImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableProperty]
	public DateTime UtilizationDate
	{
		get
		{
			return base.UtilizationDateImpl;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The project has been deleted.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The draft project has already been checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
		set
		{
			base.UtilizationDateImpl = value;
			SnapshotUpdate();
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = Microsoft.SharePoint.Client.OperationType.Read, IsBeta = true)]
	public ChangedProject GetChanges(string token)
	{
		ChangedProject changedProject = null;
		if (RESTfulOperationContext.Current == null)
		{
			throw NewClientServiceException("This method is only available for REST.", HttpStatusCode.MethodNotAllowed);
		}
		if (!IsCheckedOut)
		{
			throw NewClientServiceException("Project is not checked out.", HttpStatusCode.PreconditionFailed);
		}
		try
		{
			return new ChangedProject(base.ProjectRow.PROJ_UID, token);
		}
		catch (InvalidTokenException)
		{
			throw NewClientServiceException("Invalid change token. Refresh the project.", HttpStatusCode.PreconditionFailed);
		}
	}

	private ClientServiceException NewClientServiceException(string errorMessage, HttpStatusCode statusCode)
	{
		ClientServiceException ex = new ClientServiceException(errorMessage);
		ex.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = statusCode
		};
		return ex;
	}

	internal DraftProject()
		: base(isDeletedPlaceholder: false)
	{
		Func<DraftProjectResourceCollection> valueFactory = () => new DraftProjectResourceCollection
		{
			ProjectEntity = this,
			ProjectData = base.LazyProjectData.Value
		};
		_resources = new Lazy<DraftProjectResourceCollection>(valueFactory);
		_tasks = new Lazy<DraftTaskCollection>(() => new DraftTaskCollection
		{
			ProjectEntity = this,
			ProjectData = base.LazyProjectData.Value
		});
		_taskLinks = new Lazy<DraftTaskLinkCollection>(() => new DraftTaskLinkCollection
		{
			ProjectEntity = this,
			ProjectData = base.LazyProjectData.Value
		});
		_assignments = new Lazy<DraftAssignmentCollection>(() => new DraftAssignmentCollection
		{
			ProjectEntity = this,
			ProjectData = base.LazyProjectData.Value
		});
	}

	void IDraftProject.Snapshot(SnapshotType type)
	{
		if (State == DraftState.Deleted || State == DraftState.Imported)
		{
			throw new PJClientCallableException(PSErrorID.ProjectDoesNotExist);
		}
		if (State == DraftState.CheckedIn)
		{
			throw new PJClientCallableException(PSErrorID.CICONotCheckedOut);
		}
		if (State == DraftState.Added)
		{
			switch (type)
			{
			case SnapshotType.AddProject:
				_initialAdd = base.LazyProjectData.Value.Copy() as ProjectDataSet;
				base.LazyProjectData.Value.AcceptChanges();
				break;
			case SnapshotType.DeleteProject:
				_initialAdd = null;
				State = DraftState.Deleted;
				break;
			default:
				throw new NotImplementedException();
			case SnapshotType.Update:
			case SnapshotType.UpdateProjectTeam:
			case SnapshotType.AddProjectResource:
			case SnapshotType.AddTask:
			case SnapshotType.AddTaskLink:
			case SnapshotType.AddAssignment:
			case SnapshotType.DeleteProjectResource:
			case SnapshotType.DeleteTask:
			case SnapshotType.DeleteTaskLink:
			case SnapshotType.DeleteAssignment:
				break;
			}
		}
		else if (type == SnapshotType.DeleteProject)
		{
			_pendingDelete = true;
		}
		else if (base.LazyProjectData.IsValueCreated)
		{
			switch (type)
			{
			case SnapshotType.Update:
			case SnapshotType.UpdateProjectTeam:
			case SnapshotType.AddProjectResource:
			case SnapshotType.AddTask:
			case SnapshotType.AddTaskLink:
			case SnapshotType.AddAssignment:
			case SnapshotType.DeleteProjectResource:
			case SnapshotType.DeleteTask:
			case SnapshotType.DeleteTaskLink:
			case SnapshotType.DeleteAssignment:
				return;
			}
			throw new NotImplementedException();
		}
	}

	private void SnapshotUpdate()
	{
		((IDraftProject)this).Snapshot(SnapshotType.Update);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void RESTfulUpdate()
	{
		Update();
	}

	public override void SetCustomFieldById(Guid fieldId, object value)
	{
		base.SetCustomFieldById(fieldId, value);
		SnapshotUpdate();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The draft project should be brand new or still checked out when Validate is called.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(CheckObjectVersion = true)]
	public void Validate()
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		if (State != DraftState.Added && State != DraftState.CheckedOut)
		{
			throw new PJClientCallableException(PSErrorID.CICONotCheckedOut);
		}
		if (_pendingDelete || !base.LazyProjectData.IsValueCreated)
		{
			return;
		}
		Guid jobId = PSUtility.NewSequentialUid();
		ProjectDataSet create = _initialAdd;
		ProjectDataSet changes = base.LazyProjectData.Value.GetChanges() as ProjectDataSet;
		if (create != null && changes != null)
		{
			create = create.Copy() as ProjectDataSet;
			create.Merge(changes);
		}
		CallPSITag(3457539u, delegate(PSI psi)
		{
			if (create != null)
			{
				psi.CSOMWebService.ProjectQueueCreateProject(jobId, create, validateOnly: true);
			}
			else if (changes != null)
			{
				psi.CSOMWebService.ProjectQueueUpdateProject2(jobId, base.CheckOutId, changes, validateOnly: true);
			}
		});
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The draft project should be brand new or still checked out when Update is called.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(CheckObjectVersion = true)]
	public QueueJob Update()
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		ProjectCollection.Instance.OnDraftUpdated(this);
		if (State != DraftState.Added && State != DraftState.Imported && State != DraftState.CheckedOut)
		{
			throw new PJClientCallableException(PSErrorID.CICONotCheckedOut);
		}
		QueueJob lastJob = null;
		CallPSITag(1667273u, delegate(PSI psi)
		{
			if (_pendingDelete)
			{
				ProjectUsageLogging.ProjectUsageLogTag(6051529u, ULSCat.msoulscat_PS_ProjectOperations, PJContext.Current, ProjectUsageLogging.Action.Delete, ProjectUsageLogging.Entity.Project, "CSOM", base.ClientId);
				Guid guid = PSUtility.NewSequentialUid();
				psi.CSOMWebService.ProjectQueueDeleteProjects(guid, deleteWSS: true, new Guid[1] { base.ClientId }, deleteBoth: true);
				lastJob = base.QueueJobs.OnJobQueued(guid);
				State = DraftState.Deleted;
				ProjectUsageLogging.ProjectUsageSuccessLogTag(6051530u, ULSCat.msoulscat_PS_ProjectOperations, ProjectUsageLogging.Action.Delete, ProjectUsageLogging.Entity.Project, "CSOM");
			}
			else if (base.IsImportedPlaceholder)
			{
				if (State == DraftState.Imported)
				{
					ProjectUsageLogging.ProjectUsageLogTag(6051531u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, PJContext.Current, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "CSOM", Id, "ProjecType", "TaskList");
					ImportResult[] array = psi.CSOMWebService.QueueImportTaskLists(new TaskListImportInfo[1]
					{
						new TaskListImportInfo
						{
							WebUniqueId = base.WebId,
							ListUniqueId = base.ListId,
							ProjectUniqueId = Id,
							ProjectName = Name
						}
					});
					if (array[0].ErrorList != null && array[0].ErrorList.Any())
					{
						string failureInformation = $"Failed to create project from SP Tasklist. Error: {array[0].ErrorList[0]}";
						ProjectUsageLogging.ProjectUsageFailureLogTag(6051532u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "CSOM", failureInformation);
						throw new PJClientCallableException(array[0].ErrorList[0]);
					}
					Guid guid = array[0].JobUid;
					lastJob = base.QueueJobs.OnJobQueued(guid);
					State = DraftState.Published;
					ProjectUsageLogging.ProjectUsageSuccessLogTag(6051533u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "CSOM");
				}
			}
			else if (base.LazyProjectData.IsValueCreated)
			{
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				ProjectDataSet projectData = (base.LazyProjectData.Value.Copy() as ProjectDataSet).RemoveCustomFieldDataRelationships().GetChanges() as ProjectDataSet;
				if (projectData != null && projectData.Task != null)
				{
					bool flag4 = (from r in projectData.Task.AsEnumerable()
						where r.RowState == DataRowState.Added
						select r.Field<bool?>("TASK_IS_SUBPROJ")).Any((bool? v) => v.HasValue && v.Value);
					bool flag5 = (from t in projectData.Task.AsEnumerable()
						where t.RowState == DataRowState.Modified
						select t.Field<bool?>("TASK_IS_SUBPROJ", DataRowVersion.Original)).Any((bool? v) => v.HasValue && v.Value);
					if (flag4 || flag5)
					{
						throw new PJClientCallableException(PSErrorID.TaskCannotModifyExternalTask);
					}
					if ((from t in projectData.Task.AsEnumerable()
						where t.RowState == DataRowState.Deleted
						select t.Field<bool?>("TASK_IS_SUBPROJ", DataRowVersion.Original)).Any((bool? v) => v.HasValue && v.Value))
					{
						throw new PJClientCallableException(PSErrorID.TaskCannotDeleteExternal);
					}
				}
				base.LazyProjectData.Value.AcceptChanges();
				if (_initialAdd != null)
				{
					Guid guid = PSUtility.NewSequentialUid();
					if (projectData == null)
					{
						ProjectUsageLogging.ProjectUsageLogTag(6051534u, ULSCat.msoulscat_PS_ProjectOperations, PJContext.Current, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "CSOM", _initialAdd.Project[0].PROJ_UID, "JobUID", guid, "EptUID", _initialAdd.Project[0].Field<Guid?>("ENTERPRISE_PROJECT_TYPE_UID"), "UpdateProject", false, "ProjecType", "EPT");
						psi.CSOMWebService.ProjectQueueCreateProject(guid, _initialAdd, validateOnly: false);
						flag3 = true;
					}
					else
					{
						ProjectUsageLogging.ProjectUsageLogTag(6051535u, ULSCat.msoulscat_PS_ProjectOperations, PJContext.Current, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "CSOM", _initialAdd.Project[0].PROJ_UID, "JobUID", guid, "EptUID", _initialAdd.Project[0].Field<Guid?>("ENTERPRISE_PROJECT_TYPE_UID"), "UpdateProject", true, "ProjecType", "EPT");
						Guid guid2 = PSUtility.NewSequentialUid();
						string text = "CSOM update";
						psi.CSOMWebService.ProjectQueueCreateProjectAndCheckOut(guid, guid2, text, _initialAdd, validateOnly: false);
						base.SessionId = guid2;
						base.CheckOutDescription = text;
						flag2 = true;
					}
					lastJob = base.QueueJobs.OnJobQueued(guid);
					flag = true;
					_initialAdd = null;
				}
				if (projectData != null)
				{
					ProjectUsageLogging.ProjectUsageLogTag(6051536u, ULSCat.msoulscat_PS_ProjectOperations, PJContext.Current, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "CSOM", base.LazyProjectData.Value.Project[0].PROJ_UID, "SessionID", base.SessionId, "EptUID", base.LazyProjectData.Value.Project[0].Field<Guid?>("ENTERPRISE_PROJECT_TYPE_UID"));
					FillAndSeparateUnscheduledUpdates(ref projectData, out var projectProps);
					if (projectProps != null)
					{
						ProjectUsageLogging.ProjectUsageLogTag(6051537u, ULSCat.msoulscat_PS_ProjectOperations, PJContext.Current, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "CSOM", base.LazyProjectData.Value.Project[0].PROJ_UID, "SessionID", base.SessionId, "EptUID", base.LazyProjectData.Value.Project[0].Field<Guid?>("ENTERPRISE_PROJECT_TYPE_UID"), "UpdateType", "SSP");
						Guid guid = PSUtility.NewSequentialUid();
						psi.CSOMWebService.QueueUpdateProjectNoScheduling(guid, base.CheckOutId, projectProps);
						lastJob = base.QueueJobs.OnJobQueued(guid);
						ProjectUsageLogging.ProjectUsageSuccessLogTag(6051538u, ULSCat.msoulscat_PS_ProjectOperations, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "CSOM");
					}
				}
				if (projectData != null)
				{
					FillAndSeparateTeamUpdates(ref projectData, out var teamUpdate, out var teamRemove);
					if (teamUpdate != null)
					{
						ProjectUsageLogging.ProjectUsageLogTag(6051539u, ULSCat.msoulscat_PS_ProjectOperations, PJContext.Current, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Team, "CSOM", base.LazyProjectData.Value.Project[0].PROJ_UID, "UpdateType", "Update");
						Guid guid = PSUtility.NewSequentialUid();
						psi.CSOMWebService.ProjectQueueUpdateProjectTeam(guid, base.CheckOutId, base.ClientId, teamUpdate);
						lastJob = base.QueueJobs.OnJobQueued(guid);
						ProjectUsageLogging.ProjectUsageSuccessLogTag(6051540u, ULSCat.msoulscat_PS_ProjectOperations, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Team, "CSOM");
					}
					if (projectData != null)
					{
						ProjectUsageLogging.ProjectUsageLogTag(6051541u, ULSCat.msoulscat_PS_ProjectOperations, PJContext.Current, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "CSOM", base.LazyProjectData.Value.Project[0].PROJ_UID, "SessionID", base.SessionId, "EptUID", base.LazyProjectData.Value.Project[0].Field<Guid?>("ENTERPRISE_PROJECT_TYPE_UID"), "UpdateType", "PCS");
						Guid guid = PSUtility.NewSequentialUid();
						psi.CSOMWebService.ProjectQueueUpdateProject2(guid, base.CheckOutId, projectData, validateOnly: false);
						lastJob = base.QueueJobs.OnJobQueued(guid);
						ProjectUsageLogging.ProjectUsageSuccessLogTag(6051542u, ULSCat.msoulscat_PS_ProjectOperations, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "CSOM");
					}
					if (teamRemove != null)
					{
						ProjectUsageLogging.ProjectUsageLogTag(6051543u, ULSCat.msoulscat_PS_ProjectOperations, PJContext.Current, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Team, "CSOM", base.LazyProjectData.Value.Project[0].PROJ_UID, "UpdateType", "Remove");
						Guid guid = PSUtility.NewSequentialUid();
						psi.CSOMWebService.ProjectQueueUpdateProjectTeam(guid, base.CheckOutId, base.ClientId, teamRemove);
						lastJob = base.QueueJobs.OnJobQueued(guid);
						ProjectUsageLogging.ProjectUsageSuccessLogTag(6051544u, ULSCat.msoulscat_PS_ProjectOperations, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Team, "CSOM");
					}
					ProjectUsageLogging.ProjectUsageSuccessLogTag(6051545u, ULSCat.msoulscat_PS_ProjectOperations, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "CSOM");
				}
				if (flag)
				{
					Guid guid;
					if (flag2)
					{
						guid = PSUtility.NewSequentialUid();
						psi.CSOMWebService.ProjectQueueCheckInProject(guid, base.ClientId, force: false, base.CheckOutId, "CSOM update");
						lastJob = base.QueueJobs.OnJobQueued(guid);
					}
					guid = PSUtility.NewSequentialUid();
					psi.CSOMWebService.ProjectQueuePublish(guid, base.ClientId, fullPublish: true, null);
					lastJob = base.QueueJobs.OnJobQueued(guid);
					State = DraftState.CheckedIn;
					if (flag3)
					{
						ProjectUsageLogging.ProjectUsageSuccessLogTag(6051546u, ULSCat.msoulscat_PS_ProjectOperations, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "CSOM");
					}
					else
					{
						ProjectUsageLogging.ProjectUsageSuccessLogTag(6051547u, ULSCat.msoulscat_PS_ProjectOperations, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "CSOM");
					}
				}
			}
		});
		return lastJob ?? base.QueueJobs.DemandByGuid(Guid.Empty, addToCollection: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The draft project should be brand new or still checked out when Update is called.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "One or more of the types provided in the dictionary is not a valid project custom field type.", ErrorType = typeof(PJClientCallableException), ErrorCode = 11500)]
	[ClientCallableMethod(CheckObjectVersion = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public QueueJob UpdateCustomFields(Dictionary<string, object> customFieldDictionary)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		ProjectCollection.Instance.OnDraftUpdated(this);
		if (State != DraftState.Added && State != DraftState.Imported && State != DraftState.CheckedOut)
		{
			throw new PJClientCallableException(PSErrorID.CICONotCheckedOut);
		}
		string text = ComposeStringFromCustomFieldDictionaryForLogging(customFieldDictionary);
		ULS.SendTraceTag(7468448u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Attempting to update project with the following custom field dictionary: {0}", text);
		foreach (KeyValuePair<string, object> item in customFieldDictionary)
		{
			switch (item.Value.GetType().FullName)
			{
			case "System.Boolean":
			case "System.DateTime":
			case "System.Decimal":
			case "System.Double":
			case "System.Int16":
			case "System.Int32":
			case "System.Int64":
			case "System.String":
				break;
			default:
				ULS.SendTraceTag(8935641u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "UpdateCustomFields: Incorrect data type passed in to the parser: {0}", item.Value.GetType().FullName);
				throw new PJClientCallableException(PSErrorID.CustomFieldInvalidPropertyType);
			}
			SetCustomFieldValue(item.Key, item.Value);
		}
		return Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The draft project should be brand new or still checked out when Update is called.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(CheckObjectVersion = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public void ChangeEnterpriseProjectType(Guid enterpriseProjectTypeUid)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		if (State != DraftState.CheckedOut)
		{
			throw new PJClientCallableException(PSErrorID.CICONotCheckedOut);
		}
		CallPSITag(19207826u, delegate(PSI psi)
		{
			ProjectUsageLogging.ProjectUsageLogTag(19207827u, ULSCat.msoulscat_PS_ProjectOperations, PJContext.Current, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "CSOM", base.LazyProjectData.Value.Project[0].PROJ_UID);
			psi.CSOMWebService.UpdateProjectWorkflow(base.ClientId, enterpriseProjectTypeUid);
			ProjectUsageLogging.ProjectUsageSuccessLogTag(19207828u, ULSCat.msoulscat_PS_ProjectOperations, ProjectUsageLogging.Action.Update, ProjectUsageLogging.Entity.Project, "CSOM");
		});
	}

	internal static string ComposeStringFromCustomFieldDictionaryForLogging(Dictionary<string, object> customFieldDictionary)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (customFieldDictionary == null)
		{
			stringBuilder.Append("null");
		}
		else
		{
			foreach (KeyValuePair<string, object> item in customFieldDictionary)
			{
				object arg = item.Value;
				if (item.Value is string)
				{
					arg = "<pii_scrubbed>";
					if (((string)item.Value).Length >= 38 && ((string)item.Value).StartsWith("Entry_") && Guid.TryParse(item.Value.ToString().Substring(6, 32), out var _))
					{
						arg = item.Value;
					}
				}
				stringBuilder.AppendFormat("{0}={1}:{2}", item.Key, arg, item.Value.GetType().FullName);
				stringBuilder.Append(" | ");
			}
		}
		return stringBuilder.ToString();
	}

	private static bool ProjectColumnChanged(ProjectDataSet.ProjectRow row, DataColumn col)
	{
		if (row.IsNull(col) || (!row.IsNull(col, DataRowVersion.Original) && row[col].Equals(row[col, DataRowVersion.Original])))
		{
			if (row.IsNull(col))
			{
				return !row.IsNull(col, DataRowVersion.Original);
			}
			return false;
		}
		return true;
	}

	private void FillAndSeparateUnscheduledUpdates(ref ProjectDataSet projectData, out ProjectDataSet projectProps)
	{
		Lazy<ProjectDataSet> lazy = new Lazy<ProjectDataSet>();
		ProjectDataSet projectDataSet = projectData;
		List<DataColumn> sspColumns = new List<DataColumn>
		{
			projectDataSet.Project.PROJ_NAMEColumn,
			projectDataSet.Project.PROJ_IDENTIFIERColumn,
			projectDataSet.Project.WPROJ_DESCRIPTIONColumn,
			projectDataSet.Project.PROJ_UTILIZATION_DATEColumn,
			projectDataSet.Project.PROJ_UTILIZATION_TYPEColumn
		};
		ProjectDataSet.ProjectRow changedProj = projectData.Project.OfType<ProjectDataSet.ProjectRow>().FirstOrDefault((ProjectDataSet.ProjectRow r) => r.RowState == DataRowState.Modified && r.PROJ_UID == base.ClientId && sspColumns.Any((DataColumn col) => ProjectColumnChanged(r, col)));
		if (changedProj != null)
		{
			lazy.Value.Project.ImportRow(changedProj);
			ProjectDataSet.ProjectRow newRow = lazy.Value.Project[0];
			newRow.RejectChanges();
			sspColumns.Apply(delegate(DataColumn col)
			{
				if (ProjectColumnChanged(changedProj, col))
				{
					if (newRow.IsNull(col.ColumnName))
					{
						newRow[col.ColumnName] = changedProj[col.ColumnName];
						changedProj[col.ColumnName] = DBNull.Value;
					}
					else
					{
						object value = newRow[col.ColumnName];
						if (changedProj.IsNull(col.ColumnName))
						{
							newRow[col.ColumnName] = DBNull.Value;
						}
						else
						{
							newRow[col.ColumnName] = changedProj[col.ColumnName];
						}
						changedProj[col.ColumnName] = value;
					}
				}
			});
		}
		if (projectData.ProjectCustomFields.GetChanges() is ProjectDataSet.ProjectCustomFieldsDataTable source)
		{
			foreach (ProjectDataSet.ProjectCustomFieldsRow item in source.OfType<ProjectDataSet.ProjectCustomFieldsRow>())
			{
				lazy.Value.ProjectCustomFields.ImportRow(item);
			}
			projectData.ProjectCustomFields.RejectChanges();
		}
		if (lazy.IsValueCreated)
		{
			projectProps = lazy.Value;
			if (!projectData.HasChanges())
			{
				projectData = null;
			}
		}
		else
		{
			projectProps = null;
		}
	}

	private void FillAndSeparateTeamUpdates(ref ProjectDataSet projectData, out ProjectTeamDataSet teamUpdate, out ProjectTeamDataSet teamRemove)
	{
		if (projectData == null)
		{
			throw new ArgumentNullException("projectData");
		}
		teamUpdate = new ProjectTeamDataSet();
		teamRemove = new ProjectTeamDataSet();
		List<ProjectDataSet.ProjectResourceRow> list = (from r in projectData.ProjectResource.OfType<ProjectDataSet.ProjectResourceRow>()
			where WasEnterpriseResource(r) || IsEnterpriseResource(r)
			select r).ToList();
		foreach (ProjectDataSet.ProjectResourceRow item in list)
		{
			ProjectTeamDataSet.ProjectTeamRow projectTeamRow = null;
			switch (item.RowState)
			{
			case DataRowState.Added:
				projectTeamRow = ImportTeamRowFromResourceRow(teamUpdate, item, DataRowVersion.Current);
				projectTeamRow.NEW_RES_UID = item.RES_UID;
				break;
			case DataRowState.Modified:
				projectTeamRow = ImportTeamRowFromResourceRow(teamUpdate, item, DataRowVersion.Original);
				projectTeamRow.AcceptChanges();
				if (!item.IsRES_BOOKING_TYPENull())
				{
					projectTeamRow.RES_BOOKING_TYPE = item.RES_BOOKING_TYPE;
				}
				break;
			case DataRowState.Deleted:
				projectTeamRow = ImportTeamRowFromResourceRow(teamRemove, item, DataRowVersion.Original);
				projectTeamRow.AcceptChanges();
				projectTeamRow.Delete();
				break;
			}
		}
		foreach (ProjectDataSet.ProjectResourceRow item2 in list)
		{
			projectData.ProjectResource.RemoveProjectResourceRow(item2);
		}
		if (!projectData.HasChanges())
		{
			projectData = null;
			teamUpdate.Merge(teamRemove);
			teamRemove = null;
		}
		else if (!teamRemove.HasChanges())
		{
			teamRemove = null;
		}
		if (!teamUpdate.HasChanges())
		{
			teamUpdate = null;
		}
	}

	private ProjectTeamDataSet.ProjectTeamRow ImportTeamRowFromResourceRow(ProjectTeamDataSet teamDataSet, ProjectDataSet.ProjectResourceRow resourceToImport, DataRowVersion version)
	{
		ProjectTeamDataSet.ProjectTeamRow projectTeamRow = teamDataSet.ProjectTeam.NewProjectTeamRow();
		projectTeamRow.PROJ_UID = base.ClientId;
		projectTeamRow.RES_UID = resourceToImport.Field<Guid>("RES_UID", version);
		projectTeamRow.RES_IS_ENTERPRISE_RESOURCE = true;
		int? num = resourceToImport.Field<int?>("RES_BOOKING_TYPE", version);
		if (num.HasValue)
		{
			projectTeamRow.RES_BOOKING_TYPE = num.Value;
		}
		teamDataSet.ProjectTeam.AddProjectTeamRow(projectTeamRow);
		return projectTeamRow;
	}

	private bool WasEnterpriseResource(ProjectDataSet.ProjectResourceRow row)
	{
		ProjectDataSet.ProjectResourceDataTable projectResourceDataTable = row.Table as ProjectDataSet.ProjectResourceDataTable;
		if (row.RowState != DataRowState.Added && !row.IsNull(projectResourceDataTable.RES_IS_ENTERPRISE_RESOURCEColumn, DataRowVersion.Original))
		{
			return (bool)row[projectResourceDataTable.RES_IS_ENTERPRISE_RESOURCEColumn, DataRowVersion.Original];
		}
		return false;
	}

	private bool IsEnterpriseResource(ProjectDataSet.ProjectResourceRow row)
	{
		if (row.RowState != DataRowState.Deleted && !row.IsRES_IS_ENTERPRISE_RESOURCENull())
		{
			return row.RES_IS_ENTERPRISE_RESOURCE;
		}
		return false;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The draft project should already be checked out when Publish is called.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ReturnThisObjectIdentity = true, CheckObjectVersion = true)]
	public QueueJob Publish(bool checkIn)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		if (State != DraftState.CheckedOut)
		{
			throw new PJClientCallableException(PSErrorID.CICONotCheckedOut);
		}
		QueueJob queueJob = Update();
		Guid jobId = PSUtility.NewSequentialUid();
		bool doFullPublish = SPKillSwitch.IsActivated(DraftPublishCallsInvokeIncrementalPublish, "1/4/2017", "ProjectServer_IncrementalPublishOnExplicitPublishFromCSOM");
		CallPSITag(1667274u, (PSI psi) => psi.CSOMWebService.ProjectQueuePublish(jobId, base.ClientId, doFullPublish, null));
		queueJob = base.QueueJobs.OnJobQueued(jobId);
		State = DraftState.Published;
		if (checkIn)
		{
			queueJob = CheckIn(force: false) ?? queueJob;
		}
		return queueJob ?? base.QueueJobs.DemandByGuid(Guid.Empty, addToCollection: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The draft project should already be checked out when Publish is called.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ReturnThisObjectIdentity = true, CheckObjectVersion = true)]
	public QueueJob PublishSummary(bool checkIn)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		if (State != DraftState.CheckedOut)
		{
			throw new PJClientCallableException(PSErrorID.CICONotCheckedOut);
		}
		QueueJob queueJob = Update();
		Guid jobId = PSUtility.NewSequentialUid();
		CallPSITag(0u, (PSI psi) => psi.CSOMWebService.ProjectQueuePublishSummary(jobId, base.ClientId));
		queueJob = base.QueueJobs.OnJobQueued(jobId);
		State = DraftState.Published;
		if (checkIn)
		{
			queueJob = CheckIn(force: false) ?? queueJob;
		}
		return queueJob ?? base.QueueJobs.DemandByGuid(Guid.Empty, addToCollection: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ReturnThisObjectIdentity = true, CheckObjectVersion = true)]
	public QueueJob CheckIn(bool force)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		QueueJob queueJob = null;
		if (State == DraftState.CheckedOut || State == DraftState.Published)
		{
			Guid jobId = PSUtility.NewSequentialUid();
			CallPSITag(1667275u, delegate(PSI psi)
			{
				psi.CSOMWebService.ProjectQueueCheckInProject(jobId, base.ClientId, force, base.CheckOutId, "CSOM update");
			});
			queueJob = base.QueueJobs.OnJobQueued(jobId);
			base.SessionId = default(Guid);
			State = DraftState.CheckedIn;
		}
		return queueJob ?? base.QueueJobs.DemandByGuid(Guid.Empty, addToCollection: false);
	}
}
