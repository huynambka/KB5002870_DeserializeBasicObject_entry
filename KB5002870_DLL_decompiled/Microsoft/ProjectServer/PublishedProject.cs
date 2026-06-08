using System;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "94083BD1-9D58-40B3-BECF-C4703547D63C", ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", ObjectVersionPropertyName = "ObjectVersion", FactoryType = typeof(PublishedProjectObjectFactory), ExpandoFieldsPropertyName = "CustomFieldNames", GetExpandoFieldValueMethodName = "GetCustomFieldValue", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')")]
public class PublishedProject : Project, IEntityLinkable, IClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')";

	private Lazy<PublishedProjectResourceCollection> _resources;

	private Lazy<PublishedTaskCollection> _tasks;

	private Lazy<PublishedTaskLinkCollection> _taskLinks;

	private Lazy<PublishedAssignmentCollection> _assignments;

	private Lazy<DraftProject> _draft;

	private Lazy<ProjectEngagementCollection> _engagements;

	private Lazy<EntityLinksCollection> _entityLinks;

	private Lazy<ProjectWorkflowInstance> _workflowInstance;

	internal bool IsUnpublished { get; set; }

	internal Lazy<ProjectDataSet.ProjectRow> LazyDraftRow { get; set; }

	internal override ProjectDataSet.ProjectRow DraftRow => LazyDraftRow.Value;

	internal override PublishedProject Published => this;

	protected override TaskCollection TaskCollectionForSummaryTask => _tasks.Value;

	public override ProjectEngagementCollection Engagements => _engagements.Value;

	[ClientCallableProperty(Name = "EntityLinks", ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public EntityLinksCollection EntityLinks => _entityLinks.Value;

	protected override DataStoreEnum DataStore
	{
		get
		{
			if (!IsUnpublished)
			{
				return DataStoreEnum.PublishedStore;
			}
			return DataStoreEnum.WorkingStore;
		}
	}

	[ClientCallableProperty]
	[FilterMapping("GetFieldMappingForId")]
	public override Guid Id => base.Id;

	[ClientCallableProperty]
	[FilterMapping("GetFieldMappingForIsCheckedOut")]
	public override bool IsCheckedOut => base.IsCheckedOut;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	[FilterMapping("ThrowNotSupportedForFiltering")]
	public override string ProjectSiteUrl => base.ProjectSiteUrl;

	[ClientCallableProperty]
	public SPUser Owner
	{
		get
		{
			return base.OwnerImpl;
		}
		set
		{
			if (value == null)
			{
				return;
			}
			if (!IsEnterpriseProject)
			{
				TryUseProjectWorkspaceWeb(delegate(SPWeb web)
				{
					web.Author = value;
					web.Update();
				});
			}
			else
			{
				Draft.Owner = value;
			}
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	public string OwnerId
	{
		get
		{
			return GetOwnerId();
		}
		set
		{
			Owner = UsersCollection.Instance.GetSPUserById(value);
		}
	}

	[ClientCallableProperty]
	public Calendar Calendar => base.CalendarImpl;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	[FilterMapping("GetFieldMappingForIsEnterpriseProject")]
	public bool IsEnterpriseProject
	{
		get
		{
			if (!base.IsImportedPlaceholder)
			{
				return !TryUseProjectWorkspaceWeb((SPWeb web) => web.Features[WSS.PWSVisibilityFeatureUid] != null);
			}
			return false;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The project site must be configured to disable Enterprise Project features.", ErrorType = typeof(PJClientCallableException), ErrorCode = 32501)]
		[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The project's state does not allow disabling Enterprise Project features at this time.", ErrorType = typeof(PJClientCallableException), ErrorCode = 32502)]
		[ClientCallableExceptionConstraint(FixedId = "d", Condition = "The project is currently being imported as a SharePoint Task List Project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
		set
		{
			ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
			if (base.IsImportedPlaceholder)
			{
				if (value)
				{
					throw new PJClientCallableException(PSErrorID.ProjectDoesNotExist);
				}
				return;
			}
			Guid oldFeatureUid = (value ? WSS.PWSVisibilityFeatureUid : WSS.PWSManagedFeatureUid);
			Guid newFeatureUid = (value ? WSS.PWSManagedFeatureUid : WSS.PWSVisibilityFeatureUid);
			if (TryUseProjectWorkspaceWeb(delegate(SPWeb web)
			{
				if (web.Features[oldFeatureUid] != null || web.Features[newFeatureUid] == null)
				{
					if (!VisibilityModeHelper.ValidateSwitchingAllowed(web, value, out var message))
					{
						throw new PJClientCallableException(PSErrorID.CSOMCannotEnableVisibilityMode, message);
					}
					if (web.Features[oldFeatureUid] != null)
					{
						web.Features.Remove(oldFeatureUid);
					}
					if (web.Features[newFeatureUid] == null)
					{
						web.Features.Add(newFeatureUid);
					}
				}
				return true;
			}) || value)
			{
				return;
			}
			throw new PJClientCallableException(PSErrorID.CSOMProjectSiteDoesNotExist);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredForHttpPutRequest = false, ExcludeFromDefaultRetrieve = true)]
	internal Guid EnterpriseProjectTypeId => default(Guid);

	[ClientCallableProperty(Name = "IncludeCustomFields")]
	public PublishedProject IncludeCustomFields
	{
		get
		{
			base.LoadCustomFields = true;
			return this;
		}
	}

	[ClientCallableProperty(Name = "ProjectResources")]
	public PublishedProjectResourceCollection ProjectResources => _resources.Value;

	[ClientCallableProperty(Name = "Tasks")]
	public PublishedTaskCollection Tasks => _tasks.Value;

	[ClientCallableProperty(Name = "TaskLinks")]
	public PublishedTaskLinkCollection TaskLinks => _taskLinks.Value;

	[ClientCallableProperty(Name = "Assignments")]
	public PublishedAssignmentCollection Assignments => _assignments.Value;

	[ClientCallableProperty(Name = "Draft")]
	public DraftProject Draft
	{
		get
		{
			if (!base.LoadCustomFields)
			{
				return _draft.Value;
			}
			return _draft.Value.IncludeCustomFields;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public ProjectWorkflowInstance ProjectWorkflowInstance => _workflowInstance.Value;

	[ClientCallableProperty]
	public string Name => base.NameImpl;

	[ClientCallableProperty]
	public string ProjectIdentifier => base.ProjectIdentifierImpl;

	[ClientCallableProperty]
	public DateTime CurrentDate => base.CurrentDateImpl;

	[ClientCallableProperty]
	public bool ScheduledFromStart => base.ScheduledFromStartImpl;

	[ClientCallableProperty]
	public DateTime StartDate => base.StartDateImpl;

	[ClientCallableProperty]
	public DateTime StatusDate => base.StatusDateImpl;

	[ClientCallableProperty]
	public DateTime FinishDate => base.FinishDateImpl;

	[ClientCallableProperty]
	public bool NewTasksAreManual => base.NewTasksAreManualImpl;

	[ClientCallableProperty]
	public string CurrencyCode => base.CurrencyCodeImpl;

	[ClientCallableProperty]
	public int CurrencyDigits => base.CurrencyDigitsImpl;

	[ClientCallableProperty]
	public CurrencySymbolPosition CurrencyPosition => base.CurrencyPositionImpl;

	[ClientCallableProperty]
	public string CurrencySymbol => base.CurrencySymbolImpl;

	[ClientCallableProperty]
	public short DaysPerMonth => base.DaysPerMonthImpl;

	[ClientCallableProperty]
	public FixedCostAccrual DefaultFixedCostAccrual => base.DefaultFixedCostAccrualImpl;

	[ClientCallableProperty]
	public double DefaultOvertimeRate => base.DefaultOvertimeRateImpl;

	[ClientCallableProperty]
	public double DefaultStandardRate => base.DefaultStandardRateImpl;

	[ClientCallableProperty]
	public TaskType DefaultTaskType => base.DefaultTaskTypeImpl;

	[ClientCallableProperty]
	public short FiscalYearStartMonth => base.FiscalYearStartMonthImpl;

	[ClientCallableProperty]
	public bool NumberFiscalYearFromStart => base.NumberFiscalYearFromStartImpl;

	[ClientCallableProperty]
	public int MinutesPerDay => base.MinutesPerDayImpl;

	[ClientCallableProperty]
	public int MinutesPerWeek => base.MinutesPerWeekImpl;

	[ClientCallableProperty]
	public bool DefaultEstimatedDuration => base.DefaultEstimatedDurationImpl;

	[ClientCallableProperty]
	public bool DefaultEffortDriven => base.DefaultEffortDrivenImpl;

	[ClientCallableProperty]
	public bool ShowEstimatedDurations => base.ShowEstimatedDurationsImpl;

	[ClientCallableProperty]
	public short WeekStartDay => base.WeekStartDayImpl;

	[ClientCallableProperty]
	public Microsoft.Office.Project.Server.Library.Project.WorkFormat DefaultWorkFormat => base.DefaultWorkFormatImpl;

	[ClientCallableProperty]
	public bool ProtectedActualsSynch => base.ProtectedActualsSynchImpl;

	[ClientCallableProperty]
	public decimal WinprojVersion => base.WinprojVersionImpl;

	[ClientCallableProperty]
	public string Description => base.DescriptionImpl;

	[ClientCallableProperty]
	public PSTrackingModeEnum TrackingMode => base.TrackingModeImpl;

	[ClientCallableProperty]
	public Microsoft.Office.Project.Server.Library.Project.UtilizationType UtilizationType => base.UtilizationTypeImpl;

	[ClientCallableProperty]
	public DateTime UtilizationDate => base.UtilizationDateImpl;

	internal PublishedProject()
		: this(isDeletedPlaceholder: false)
	{
	}

	internal PublishedProject(bool isDeletedPlaceholder)
		: base(isDeletedPlaceholder)
	{
		PublishedProject publishedProject = this;
		Func<PublishedProjectResourceCollection> valueFactory = () => new PublishedProjectResourceCollection
		{
			ProjectEntity = this,
			ProjectData = base.LazyProjectData.Value
		};
		_resources = new Lazy<PublishedProjectResourceCollection>(valueFactory);
		_tasks = new Lazy<PublishedTaskCollection>(() => new PublishedTaskCollection
		{
			ProjectEntity = this,
			ProjectData = base.LazyProjectData.Value
		});
		_taskLinks = new Lazy<PublishedTaskLinkCollection>(() => new PublishedTaskLinkCollection
		{
			ProjectEntity = this,
			ProjectData = base.LazyProjectData.Value
		});
		_assignments = new Lazy<PublishedAssignmentCollection>(() => new PublishedAssignmentCollection
		{
			ProjectEntity = this,
			ProjectData = base.LazyProjectData.Value
		});
		_engagements = new Lazy<ProjectEngagementCollection>(delegate
		{
			if (isDeletedPlaceholder)
			{
				throw new PJClientCallableException(PSErrorID.ProjectNotFound, "This project either does not exist, or has been deleted.  Only QueueJobs can be accessed from a deleted project.");
			}
			return new ProjectEngagementCollection
			{
				ProjectEntity = publishedProject
			};
		});
		_entityLinks = new Lazy<EntityLinksCollection>(delegate
		{
			if (isDeletedPlaceholder)
			{
				throw new PJClientCallableException(PSErrorID.ProjectNotFound, "This project either does not exist, or has been deleted.  Only QueueJobs can be accessed from a deleted project.");
			}
			return new ProjectEntityLinksCollection(publishedProject);
		});
		_draft = new Lazy<DraftProject>(delegate
		{
			if (isDeletedPlaceholder)
			{
				throw new PJClientCallableException(PSErrorID.ProjectNotFound, "This project either does not exist, or has been deleted.  Only QueueJobs can be accessed from a deleted project.");
			}
			DraftProject draftProject = new DraftProject
			{
				ClientId = publishedProject.ClientId,
				SessionId = publishedProject.SessionId,
				WebId = publishedProject.WebId,
				ListId = publishedProject.ListId,
				StatusRow = publishedProject.DraftRow
			};
			if (publishedProject.IsUnpublished)
			{
				if (publishedProject.IsImportedPlaceholder)
				{
					draftProject.State = DraftProject.DraftState.Imported;
				}
				else if (publishedProject.StatusRow.RowState == DataRowState.Added)
				{
					draftProject.State = DraftProject.DraftState.Added;
				}
				else
				{
					draftProject.State = DraftProject.DraftState.Unpublished;
				}
				draftProject.LazyProjectData = publishedProject.LazyProjectData;
			}
			return draftProject;
		});
		_workflowInstance = new Lazy<ProjectWorkflowInstance>(() => ProjectWorkflowInstanceCollection.Instance.GetByProject(this));
	}

	public static Filter.FieldOperator ThrowNotSupportedForFiltering(Filter.FieldOperationType operation, object operand)
	{
		throw new NotSupportedException("Filtering by this field is currently not supported.");
	}

	public static Filter.FieldOperator GetFieldMappingForIsCheckedOut(Filter.FieldOperationType operation, object operand)
	{
		bool operandValueForBooleanOperation = QueryTranslator.GetOperandValueForBooleanOperation(operation, operand);
		if (operation == Filter.FieldOperationType.Equal == operandValueForBooleanOperation)
		{
			return new Filter.FieldOperator(Filter.FieldOperationType.IsNotNull, "PROJ_CHECKOUTBY");
		}
		return new Filter.FieldOperator(Filter.FieldOperationType.IsNull, "PROJ_CHECKOUTBY");
	}

	public static Filter.FieldOperator GetFieldMappingForId(Filter.FieldOperationType operation, object operand)
	{
		if (operation != Filter.FieldOperationType.Equal && operation != Filter.FieldOperationType.NotEqual)
		{
			throw new ArgumentException($"Invalid operation type {operation}");
		}
		Guid result = Guid.Empty;
		if (!Guid.TryParse(operand.ToString(), out result))
		{
			throw new ArgumentException($"Invalid Guid value {operand}");
		}
		return new Filter.FieldOperator(operation, "PROJ_UID", result);
	}

	public static Filter.FieldOperator GetFieldMappingForSummaryTaskId(Filter.FieldOperationType operation, object operand)
	{
		if (operation != Filter.FieldOperationType.Equal && operation != Filter.FieldOperationType.NotEqual)
		{
			throw new ArgumentException($"Invalid operation type {operation}");
		}
		Guid result = Guid.Empty;
		if (!Guid.TryParse(operand.ToString(), out result))
		{
			throw new ArgumentException($"Invalid Guid value {operand}");
		}
		return new Filter.FieldOperator(operation, "PROJ_UID", result);
	}

	public static Filter.IOperator GetFieldMappingForProjectSiteUrl(Filter.FieldOperationType operation, object operand)
	{
		return new Filter.FieldOperator(operation, "PROJ_WORKSPACE_FULL_URL", operand);
	}

	public static Filter.FieldOperator GetFieldMappingForIsEnterpriseProject(Filter.FieldOperationType operation, object operand)
	{
		if (operation != Filter.FieldOperationType.Equal && operation != Filter.FieldOperationType.NotEqual)
		{
			throw new ArgumentException($"Invalid operation type {operation}");
		}
		bool result = false;
		if (!bool.TryParse(operand.ToString(), out result))
		{
			throw new ArgumentException($"Invalid bool value {operand}");
		}
		return new Filter.FieldOperator(operation, "PROJ_IS_VISIBILITY_MODE", !result);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The project is already checked out to another user.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1002)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The project is already checked out to the user in another session.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10103)]
	[ClientCallableExceptionConstraint(FixedId = "d", Condition = "The project has been deleted or it is currently being imported as a Visibility mode project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
	[ClientCallableMethod(ReturnThisObjectIdentity = true, ReturnObjectIdentity = true, CheckObjectVersion = true)]
	public DraftProject CheckOut()
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		if (SPAppRequestContext.Current != null && SPAppRequestContext.Current.AppIdentifier != null && SPAppRequestContext.Current.AppIdentifier == AppPermissionCollection.Instance.WorkFlowAppId)
		{
			try
			{
				return CheckoutProject();
			}
			catch (PJClientCallableException ex)
			{
				switch (ex.PSErrorCode)
				{
				case 1028:
					throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectDoesNotExist, "WORKFLOW_CSOM_PROJECT_NOT_FOUND", base.ClientId);
				case 10103:
					throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.CICOCheckedOutInOtherSession, "WORKFLOW_CSOM_PROJECT_CHECKED_OUT_IN_ANOTHER_SESSION", base.ClientId);
				case 1002:
				case 10100:
					throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.CICOCheckedOutToOtherUser, "WORKFLOW_CSOM_PROJECT_CHECKED_OUT_TO_ANOTHER_USER", base.ClientId);
				case 20022:
					throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralCategoryPermissionDenied, "WORKFLOW_CSOM_MISSING_OPEN_PROJECT_PERMISSION", base.ClientId);
				default:
					ULS.SendTraceTag(25268496u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "CheckOut: The following PSErrorCode does not have a custom error message: {0} - {1}", ex.PSErrorCode, ex.PSErrorName);
					throw;
				}
			}
		}
		return CheckoutProject();
	}

	private DraftProject CheckoutProject()
	{
		DraftProject value = _draft.Value;
		if (value.State == DraftProject.DraftState.Deleted || value.State == DraftProject.DraftState.Imported)
		{
			throw new PJClientCallableException(PSErrorID.ProjectDoesNotExist);
		}
		if (value.IsCheckedOut)
		{
			Guid checkedOutById = value.CheckedOutById;
			EnterpriseResource self = EnterpriseResource.Self;
			if (checkedOutById == default(Guid) || self == null || checkedOutById != self.Id)
			{
				throw new PJClientCallableException(PSErrorID.ProjectCheckedoutToOtherUser);
			}
			if (value.SessionId != value.CheckOutId)
			{
				throw new PJClientCallableException(PSErrorID.CICOCheckedOutInOtherSession);
			}
		}
		if (value.State == DraftProject.DraftState.Loaded || value.State == DraftProject.DraftState.Unpublished)
		{
			Guid sessionId = PSUtility.NewSequentialUid();
			string sessionDescription = "CSOM update";
			CallPSITag(1667270u, delegate(PSI psi)
			{
				psi.CSOMWebService.ProjectCheckOutProject(base.ClientId, sessionId, sessionDescription);
			});
			value.SessionId = sessionId;
			value.CheckOutDescription = sessionDescription;
			value.State = DraftProject.DraftState.CheckedOut;
			base.SessionId = sessionId;
		}
		return value;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "There is no Workflow instance running for this project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10000)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The project must be checked in.", ErrorType = typeof(PJClientCallableException), ErrorCode = 35106)]
	[ClientCallableExceptionConstraint(FixedId = "d", Condition = "The project does not have all of the required fields filled in for the current stage.", ErrorType = typeof(PJClientCallableException), ErrorCode = 35107)]
	[ClientCallableExceptionConstraint(FixedId = "e", Condition = "The SharePoint Content DB is currently read-only.", ErrorType = typeof(PJClientCallableException), ErrorCode = 26030)]
	[ClientCallableMethod(CheckObjectVersion = true)]
	public void SubmitToWorkflow()
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		CallPSITag(1667271u, delegate(PSI psi)
		{
			psi.CSOMWebService.RunProjectWorkflow(base.ClientId);
		});
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public QueueJob DeleteObject()
	{
		if (ProjectCollection.Instance.Remove(this))
		{
			return ProjectCollection.Instance.Update();
		}
		return base.QueueJobs.DemandByGuid(Guid.Empty, addToCollection: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The project is currently being imported as a Visibility mode project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 1028)]
	[ClientCallableMethod(CheckObjectVersion = true)]
	public QueueJob UpdateVisibilityCustomFields()
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		if (base.IsImportedPlaceholder)
		{
			throw new PJClientCallableException(PSErrorID.ProjectDoesNotExist);
		}
		Guid jobUid = PSUtility.NewSequentialUid();
		CallPSITag(1667272u, delegate(PSI psi)
		{
			psi.CSOMWebService.QueueUpdatePDPProjectVisibilityMode(jobUid, base.ClientId, base.LazyProjectData.Value);
		});
		return base.QueueJobs.OnJobQueued(jobUid);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "Project Site Creation operation did not succeed. There is already a web with this URL.", ErrorType = typeof(PJClientCallableException), ErrorCode = 16402)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "Project Site Creation operation did not succeed. Look at the actual error to find the root cause of the failure.", ErrorType = typeof(PJClientCallableException), ErrorCode = 16400)]
	[ClientCallableMethod(CheckObjectVersion = true)]
	public void CreateProjectSite(string siteName)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		CallPSITag(7197638u, delegate(PSI psi)
		{
			ProjectDataSet.ProjectRow projectRow = base.LazyProjectData.Value.Project[0];
			ProjectUsageLogging.ProjectUsageLogTag(7197639u, ULSCat.msoulscat_PS_ProjectOperations, PJContext.Current, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.ProjectSite, "CSOM", projectRow.PROJ_UID, "EptUID", projectRow.Field<Guid?>("ENTERPRISE_PROJECT_TYPE_UID"), "CreateProjectSite", false, "ProjectType", "EPT");
			if (string.IsNullOrEmpty(siteName))
			{
				siteName = base.LazyProjectData.Value.Project[0].PROJ_NAME;
			}
			psi.CSOMWebService.CreateWssSite2(base.LazyProjectData.Value.Project[0].PROJ_UID, siteName);
			string value = (from r in CallPSITag(1668352u, (PSI pSI) => pSI.CSOMWebService.ReadWssData(base.ClientId)).ProjWssInfo.OfType<ProjectWSSInfoDataSet.ProjWssInfoRow>()
				where !r.IsPROJECT_WORKSPACE_URLNull()
				select r.PROJECT_WORKSPACE_URL).FirstOrDefault();
			base.StatusRow["PROJ_WORKSPACE_FULL_URL"] = value;
			base.StatusRow.AcceptChanges();
			if (base.StatusRow != _statusRow)
			{
				_statusRow["PROJ_WORKSPACE_FULL_URL"] = value;
				_statusRow.AcceptChanges();
			}
		});
	}
}
