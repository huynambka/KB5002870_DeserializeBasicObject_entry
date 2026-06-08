using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Events;

internal class ServerEventManager : IDisposable
{
	internal class ConfiguredServerEvents
	{
		private const int CacheEvictionHours = 2;

		private const string KeyPrefix = "EventHandlersForSite: ";

		private static CacheItemPolicy s_cacheItemPolicy
		{
			get
			{
				CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
				cacheItemPolicy.AbsoluteExpiration = DateTimeOffset.UtcNow.AddHours(2.0);
				return cacheItemPolicy;
			}
		}

		internal static Func<Guid, EventHandlersDataSet> EventHandlerReader { get; set; }

		private static MemoryCache EventHandlersMemoryCache => PSMemoryCache.Default;

		static ConfiguredServerEvents()
		{
			EventHandlerReader = ReadEventHandlersFromDB;
		}

		private static string ComputeCacheKey(Guid siteUid)
		{
			return "EventHandlersForSite: " + siteUid.ToString();
		}

		private static EventHandlersDataSet ReadEventHandlersFromDB(Guid siteUid)
		{
			using IPlatformContext context = ContextFactory.CreatePlatformContextAsSystemAccount(siteUid, (SPUrlZone)0);
			Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(context);
			return admin.ReadEventHandlerAssociations();
		}

		internal static HashSet<PSEventID> GetEventHandlersConfiguration(Guid siteUid)
		{
			Lazy<HashSet<PSEventID>> lazy = new Lazy<HashSet<PSEventID>>(delegate
			{
				EventHandlersDataSet eventHandlersDataSet = EventHandlerReader(siteUid);
				HashSet<PSEventID> hashSet = new HashSet<PSEventID>();
				if (eventHandlersDataSet == null)
				{
					return hashSet;
				}
				foreach (EventHandlersDataSet.EventHandlersRow item in eventHandlersDataSet.EventHandlers.OfType<EventHandlersDataSet.EventHandlersRow>())
				{
					PSEventID eventId = (PSEventID)item.EventId;
					if (!hashSet.Contains(eventId))
					{
						hashSet.Add(eventId);
					}
				}
				return hashSet;
			});
			Lazy<HashSet<PSEventID>> lazy2 = EventHandlersMemoryCache.AddOrGetExisting(ComputeCacheKey(siteUid), lazy, s_cacheItemPolicy) as Lazy<HashSet<PSEventID>>;
			return (lazy2 ?? lazy).Value;
		}

		public static bool IsEventConfigured(PSEventID eventId, Guid siteId)
		{
			return GetEventHandlersConfiguration(siteId)?.Contains(eventId) ?? false;
		}
	}

	internal const string EventServerErrorMessage = "Action canceled because there was a Server Event Service problem.";

	private static EventsDataSet _eventList;

	private ServerEventProvider _eventServiceProxy;

	private AdminEventManager _admin;

	private AssignmentEventManager _assignment;

	private CalendarEventManager _calendar;

	private CustomFieldsEventManager _customFields;

	private LookupTableEventManager _lookupTable;

	private ObjectLinkProviderEventManager _objectLinkProvider;

	private ProgramEventManager _program;

	private ProjectEventManager _project;

	private QueueEventManager _queue;

	private ReportingEventManager _reporting;

	private ResourceEventManager _resource;

	private SecurityEventManager _security;

	private StatusReportsEventManager _statusReports;

	private StatusingEventManager _statusing;

	private ConfigEventManager _config;

	private CurrencyEventManager _currency;

	private NotificationsEventManager _notifications;

	private RulesEventManager _rules;

	private ViewEventManager _view;

	private TaskEventManager _task;

	private TimesheetEventManager _timeSheet;

	private WebProjEventManager _webProj;

	private WinProjEventManager _winProj;

	private CubeAdminEventManager _cubeAdmin;

	private WssInteropEventManager _wssInterop;

	private OptimizerEventManager _optimizer;

	private WorkflowEventManager _workflow;

	private UserDelegationEventManager _userDelegation;

	private ResourcePlanEventManager _resourcePlan;

	private Guid _siteUid;

	private Guid _pssaUid;

	private static ConcurrentDictionary<IPlatformContext, ServerEventManager> _instanceMap = new ConcurrentDictionary<IPlatformContext, ServerEventManager>();

	public static EventsDataSet EventList
	{
		get
		{
			if (_eventList == null)
			{
				InitializeEventList();
			}
			return _eventList;
		}
	}

	public AdminEventManager Admin => _admin;

	public AssignmentEventManager Assignment => _assignment;

	public CalendarEventManager Calendar => _calendar;

	public CustomFieldsEventManager CustomFields => _customFields;

	public LookupTableEventManager LookupTable => _lookupTable;

	public ObjectLinkProviderEventManager ObjectLinkProvider => _objectLinkProvider;

	public ProgramEventManager Program => _program;

	public ProjectEventManager Project => _project;

	public QueueEventManager Queue => _queue;

	public ReportingEventManager Reporting => _reporting;

	public ResourceEventManager Resource => _resource;

	public SecurityEventManager Security => _security;

	public StatusReportsEventManager StatusReports => _statusReports;

	public StatusingEventManager Statusing => _statusing;

	public ConfigEventManager Config => _config;

	public CurrencyEventManager Currency => _currency;

	public NotificationsEventManager Notifications => _notifications;

	public RulesEventManager Rules => _rules;

	public ViewEventManager View => _view;

	public TaskEventManager Task => _task;

	public TimesheetEventManager Timesheet => _timeSheet;

	public WebProjEventManager WebProj => _webProj;

	public WinProjEventManager WinProj => _winProj;

	public CubeAdminEventManager CubeAdmin => _cubeAdmin;

	public WssInteropEventManager WssInterop => _wssInterop;

	public OptimizerEventManager Optimizer => _optimizer;

	public WorkflowEventManager Workflow => _workflow;

	public UserDelegationEventManager UserDelegation => _userDelegation;

	public ResourcePlanEventManager ResourcePlan => _resourcePlan;

	private IServerEventRemote EventServiceProxy
	{
		get
		{
			try
			{
				if (_eventServiceProxy == null)
				{
					_eventServiceProxy = ServerEventProvider.GetInstance(_pssaUid);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7878494u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Monitorable, "Failed to connect to the Event Service.  {0}", ex);
			}
			return _eventServiceProxy;
		}
	}

	private static void InitializeEventList()
	{
		_eventList = new EventsDataSet();
		_eventList.Event.AddEventRow(0, "Admin", "ReportingPeriodUpdated");
		_eventList.Event.AddEventRow(1, "Admin", "ReportingPeriodUpdating");
		_eventList.Event.AddEventRow(2, "Admin", "LineClassUpdated");
		_eventList.Event.AddEventRow(3, "Admin", "LineClassUpdating");
		_eventList.Event.AddEventRow(4, "Admin", "StatusReportsDeleted");
		_eventList.Event.AddEventRow(5, "Admin", "StatusReportsDeleting");
		_eventList.Event.AddEventRow(10, "Admin", "AdSyncERPSynchronized");
		_eventList.Event.AddEventRow(11, "Admin", "AdSyncERPSynchronizing");
		_eventList.Event.AddEventRow(12, "Admin", "AdSyncGroupSynchronized");
		_eventList.Event.AddEventRow(13, "Admin", "AdSyncGroupSynchronizing");
		_eventList.Event.AddEventRow(14, "Admin", "AdSyncGroupsSynchronized");
		_eventList.Event.AddEventRow(15, "Admin", "AdSyncGroupsSynchronizing");
		_eventList.Event.AddEventRow(16, "Calendar", "Created");
		_eventList.Event.AddEventRow(17, "Calendar", "Creating");
		_eventList.Event.AddEventRow(18, "Calendar", "Deleted");
		_eventList.Event.AddEventRow(19, "Calendar", "Deleting");
		_eventList.Event.AddEventRow(20, "Calendar", "Changed");
		_eventList.Event.AddEventRow(21, "Calendar", "Changing");
		_eventList.Event.AddEventRow(22, "Calendar", "CheckedOut");
		_eventList.Event.AddEventRow(23, "Calendar", "CheckingOut");
		_eventList.Event.AddEventRow(24, "Calendar", "CheckedIn");
		_eventList.Event.AddEventRow(25, "Calendar", "CheckingIn");
		_eventList.Event.AddEventRow(26, "CustomFields", "Created");
		_eventList.Event.AddEventRow(27, "CustomFields", "Creating");
		_eventList.Event.AddEventRow(28, "CustomFields", "Deleted");
		_eventList.Event.AddEventRow(29, "CustomFields", "Deleting");
		_eventList.Event.AddEventRow(30, "CustomFields", "Updated");
		_eventList.Event.AddEventRow(31, "CustomFields", "Updating");
		_eventList.Event.AddEventRow(32, "CustomFields", "CheckedOut");
		_eventList.Event.AddEventRow(33, "CustomFields", "CheckingOut");
		_eventList.Event.AddEventRow(34, "CustomFields", "CheckedIn");
		_eventList.Event.AddEventRow(35, "CustomFields", "CheckingIn");
		_eventList.Event.AddEventRow(36, "LookupTable", "Created");
		_eventList.Event.AddEventRow(37, "LookupTable", "Creating");
		_eventList.Event.AddEventRow(38, "LookupTable", "Deleted");
		_eventList.Event.AddEventRow(39, "LookupTable", "Deleting");
		_eventList.Event.AddEventRow(40, "LookupTable", "Updated");
		_eventList.Event.AddEventRow(41, "LookupTable", "Updating");
		_eventList.Event.AddEventRow(42, "LookupTable", "CheckedOut");
		_eventList.Event.AddEventRow(43, "LookupTable", "CheckingOut");
		_eventList.Event.AddEventRow(44, "LookupTable", "CheckedIn");
		_eventList.Event.AddEventRow(45, "LookupTable", "CheckingIn");
		_eventList.Event.AddEventRow(46, "Project", "Created");
		_eventList.Event.AddEventRow(47, "Project", "Creating");
		_eventList.Event.AddEventRow(48, "Project", "Deleted");
		_eventList.Event.AddEventRow(49, "Project", "Deleting");
		_eventList.Event.AddEventRow(50, "Project", "Saved");
		_eventList.Event.AddEventRow(51, "Project", "CheckIn");
		_eventList.Event.AddEventRow(52, "Project", "SaveFailed");
		_eventList.Event.AddEventRow(53, "Project", "Published");
		_eventList.Event.AddEventRow(54, "Project", "Publishing");
		_eventList.Event.AddEventRow(55, "Project", "WssWorkspaceAddressUpdated");
		_eventList.Event.AddEventRow(56, "Project", "WssWorkspaceAddressUpdating");
		_eventList.Event.AddEventRow(57, "Project", "WssWorkspaceAddressDeleted");
		_eventList.Event.AddEventRow(58, "Project", "WssWorkspaceAddressDeleting");
		_eventList.Event.AddEventRow(59, "Project", "ActivityUpgraded");
		_eventList.Event.AddEventRow(60, "Project", "ActivityUpgrading");
		_eventList.Event.AddEventRow(177, "Project", "Updated");
		_eventList.Event.AddEventRow(178, "Project", "Updating");
		_eventList.Event.AddEventRow(179, "Project", "Added");
		_eventList.Event.AddEventRow(180, "Project", "Adding");
		_eventList.Event.AddEventRow(181, "Project", "EntitiesDeleted");
		_eventList.Event.AddEventRow(182, "Project", "EntitiesDeleting");
		_eventList.Event.AddEventRow(190, "Project", "UpdatedScheduledProject");
		_eventList.Event.AddEventRow(191, "Project", "UpdatingScheduledProject");
		_eventList.Event.AddEventRow(206, "Project", "SummaryPublished");
		_eventList.Event.AddEventRow(207, "Project", "SummaryPublishing");
		_eventList.Event.AddEventRow(224, "Project", "SyncedProjectEnterpriseEntities");
		_eventList.Event.AddEventRow(225, "Project", "SyncingProjectEnterpriseEntities");
		_eventList.Event.AddEventRow(226, "Project", "UpdatedPwaProject");
		_eventList.Event.AddEventRow(227, "Project", "UpdatingPwaProject");
		_eventList.Event.AddEventRow(61, "Reporting", "ResourceCapacitiesChanged");
		_eventList.Event.AddEventRow(62, "Reporting", "CustomFieldCreated");
		_eventList.Event.AddEventRow(63, "Reporting", "CustomFieldChanged");
		_eventList.Event.AddEventRow(64, "Reporting", "CustomFieldDeleted");
		_eventList.Event.AddEventRow(65, "Reporting", "UserViewChanged");
		_eventList.Event.AddEventRow(66, "Reporting", "FiscalPeriodChanged");
		_eventList.Event.AddEventRow(67, "Reporting", "FiscalPeriodDeleted");
		_eventList.Event.AddEventRow(68, "Reporting", "LookupTableCreated");
		_eventList.Event.AddEventRow(69, "Reporting", "LookupTableChanged");
		_eventList.Event.AddEventRow(70, "Reporting", "LookupTableDeleted");
		_eventList.Event.AddEventRow(71, "Reporting", "ProjectCreated");
		_eventList.Event.AddEventRow(72, "Reporting", "ProjectChanged");
		_eventList.Event.AddEventRow(73, "Reporting", "ProjectDeleted");
		_eventList.Event.AddEventRow(74, "Reporting", "ResourceCapacityTimeRangeChanged");
		_eventList.Event.AddEventRow(75, "Reporting", "ResourceCreated");
		_eventList.Event.AddEventRow(76, "Reporting", "ResourceChanged");
		_eventList.Event.AddEventRow(77, "Reporting", "ResourceDeleted");
		_eventList.Event.AddEventRow(78, "Reporting", "TimesheetSaved");
		_eventList.Event.AddEventRow(79, "Reporting", "TimesheetAdjusted");
		_eventList.Event.AddEventRow(80, "Reporting", "TimesheetDeleted");
		_eventList.Event.AddEventRow(81, "Reporting", "TimesheetClassChanged");
		_eventList.Event.AddEventRow(82, "Reporting", "TimesheetPeriodCreated");
		_eventList.Event.AddEventRow(83, "Reporting", "TimesheetPeriodChanged");
		_eventList.Event.AddEventRow(84, "Reporting", "TimesheetPeriodDeleted");
		_eventList.Event.AddEventRow(85, "Reporting", "TimesheetStatusChanged");
		_eventList.Event.AddEventRow(86, "Reporting", "ProjectWorkspaceCreated");
		_eventList.Event.AddEventRow(87, "Reporting", "ProjectWorkspaceChanged");
		_eventList.Event.AddEventRow(88, "Reporting", "ProjectWorkspaceDeleted");
		_eventList.Event.AddEventRow(194, "Reporting", "TimesheetProjectAggregated");
		_eventList.Event.AddEventRow(208, "Reporting", "WorkflowPhaseUpdated");
		_eventList.Event.AddEventRow(209, "Reporting", "WorkflowPhaseDeleted");
		_eventList.Event.AddEventRow(210, "Reporting", "WorkflowStageUpdated");
		_eventList.Event.AddEventRow(211, "Reporting", "WorkflowStageDeleted");
		_eventList.Event.AddEventRow(212, "Reporting", "EnterpriseProjectTypeUpdated");
		_eventList.Event.AddEventRow(213, "Reporting", "EnterpriseProjectTypeDeleted");
		_eventList.Event.AddEventRow(214, "Reporting", "ProjectWorkflowInformationChanged");
		_eventList.Event.AddEventRow(215, "Reporting", "ProjectSummaryChanged");
		_eventList.Event.AddEventRow(216, "Reporting", "CommittedSolutionDecisionChanged");
		_eventList.Event.AddEventRow(89, "Resource", "Created");
		_eventList.Event.AddEventRow(90, "Resource", "Creating");
		_eventList.Event.AddEventRow(91, "Resource", "Deleted");
		_eventList.Event.AddEventRow(92, "Resource", "Deleting");
		_eventList.Event.AddEventRow(93, "Resource", "Deactivated");
		_eventList.Event.AddEventRow(94, "Resource", "Deactivating");
		_eventList.Event.AddEventRow(95, "Resource", "Changed");
		_eventList.Event.AddEventRow(96, "Resource", "Changing");
		_eventList.Event.AddEventRow(97, "Resource", "Activated");
		_eventList.Event.AddEventRow(98, "Resource", "Activating");
		_eventList.Event.AddEventRow(99, "Resource", "CheckedOut");
		_eventList.Event.AddEventRow(100, "Resource", "CheckingOut");
		_eventList.Event.AddEventRow(101, "Resource", "CheckedIn");
		_eventList.Event.AddEventRow(102, "Resource", "CheckingIn");
		_eventList.Event.AddEventRow(103, "Resource", "SetAuthorization");
		_eventList.Event.AddEventRow(104, "Resource", "SettingAuthorization");
		_eventList.Event.AddEventRow(105, "Security", "OrganizationalPermissionsUpdated");
		_eventList.Event.AddEventRow(106, "Security", "OrganizationalPermissionsUpdating");
		_eventList.Event.AddEventRow(107, "Security", "GroupDeleted");
		_eventList.Event.AddEventRow(108, "Security", "GroupDeleting");
		_eventList.Event.AddEventRow(109, "Security", "GroupCreated");
		_eventList.Event.AddEventRow(110, "Security", "GroupCreating");
		_eventList.Event.AddEventRow(111, "Security", "GroupUpdated");
		_eventList.Event.AddEventRow(112, "Security", "GroupUpdating");
		_eventList.Event.AddEventRow(113, "Security", "CategoryDeleted");
		_eventList.Event.AddEventRow(114, "Security", "CategoryDeleting");
		_eventList.Event.AddEventRow(115, "Security", "CategoryCreated");
		_eventList.Event.AddEventRow(116, "Security", "CategoryCreating");
		_eventList.Event.AddEventRow(117, "Security", "CategoryUpdated");
		_eventList.Event.AddEventRow(118, "Security", "CategoryUpdating");
		_eventList.Event.AddEventRow(119, "Security", "TemplateCreated");
		_eventList.Event.AddEventRow(120, "Security", "TemplateCreating");
		_eventList.Event.AddEventRow(121, "Security", "TemplateUpdated");
		_eventList.Event.AddEventRow(122, "Security", "TemplateUpdating");
		_eventList.Event.AddEventRow(123, "Security", "TemplateDeleted");
		_eventList.Event.AddEventRow(124, "Security", "TemplateDeleting");
		_eventList.Event.AddEventRow(184, "Security", "ProjectCategoryCreated");
		_eventList.Event.AddEventRow(185, "Security", "ProjectCategoryCreating");
		_eventList.Event.AddEventRow(186, "Security", "ProjectCategoryUpdated");
		_eventList.Event.AddEventRow(187, "Security", "ProjectCategoryUpdating");
		_eventList.Event.AddEventRow(188, "Security", "ProjectCategoryDeleted");
		_eventList.Event.AddEventRow(189, "Security", "ProjectCategoryDeleting");
		_eventList.Event.AddEventRow(125, "StatusReports", "RequestCreated");
		_eventList.Event.AddEventRow(126, "StatusReports", "RequestCreating");
		_eventList.Event.AddEventRow(127, "StatusReports", "RequestUpdated");
		_eventList.Event.AddEventRow(128, "StatusReports", "RequestUpdating");
		_eventList.Event.AddEventRow(129, "StatusReports", "ResponseCreated");
		_eventList.Event.AddEventRow(130, "StatusReports", "ResponseCreating");
		_eventList.Event.AddEventRow(131, "StatusReports", "ResponseUpdated");
		_eventList.Event.AddEventRow(132, "StatusReports", "ResponseUpdating");
		_eventList.Event.AddEventRow(133, "Statusing", "Applied");
		_eventList.Event.AddEventRow(134, "Statusing", "Applying");
		_eventList.Event.AddEventRow(135, "Statusing", "HistoryDeleted");
		_eventList.Event.AddEventRow(136, "Statusing", "HistoryDeleting");
		_eventList.Event.AddEventRow(137, "Statusing", "StatusUpdated");
		_eventList.Event.AddEventRow(138, "Statusing", "StatusUpdating");
		_eventList.Event.AddEventRow(139, "Statusing", "StatusSubmitted");
		_eventList.Event.AddEventRow(140, "Statusing", "StatusSubmiting");
		_eventList.Event.AddEventRow(141, "Statusing", "AssignmentDeleted");
		_eventList.Event.AddEventRow(142, "Statusing", "AssignmentDeleting");
		_eventList.Event.AddEventRow(143, "Statusing", "AssignmentDelegated");
		_eventList.Event.AddEventRow(144, "Statusing", "AssignmentDelegating");
		_eventList.Event.AddEventRow(145, "Statusing", "TaskCreated");
		_eventList.Event.AddEventRow(146, "Statusing", "TaskCreating");
		_eventList.Event.AddEventRow(147, "Statusing", "AssignmentWorkDataSet");
		_eventList.Event.AddEventRow(148, "Statusing", "AssignmentWorkDataSetting");
		_eventList.Event.AddEventRow(149, "Statusing", "ApprovalsUpdated");
		_eventList.Event.AddEventRow(150, "Statusing", "ApprovalsUpdating");
		_eventList.Event.AddEventRow(151, "Notifications", "Sent");
		_eventList.Event.AddEventRow(152, "Notifications", "Sending");
		_eventList.Event.AddEventRow(153, "Rules", "Created");
		_eventList.Event.AddEventRow(154, "Rules", "Creating");
		_eventList.Event.AddEventRow(155, "Rules", "Deleted");
		_eventList.Event.AddEventRow(156, "Rules", "Deleting");
		_eventList.Event.AddEventRow(157, "Rules", "Copied");
		_eventList.Event.AddEventRow(158, "Rules", "Copying");
		_eventList.Event.AddEventRow(159, "Rules", "Processed");
		_eventList.Event.AddEventRow(160, "Rules", "Processing");
		_eventList.Event.AddEventRow(161, "Timesheet", "Created");
		_eventList.Event.AddEventRow(162, "Timesheet", "Creating");
		_eventList.Event.AddEventRow(163, "Timesheet", "Deleted");
		_eventList.Event.AddEventRow(164, "Timesheet", "Deleting");
		_eventList.Event.AddEventRow(165, "Timesheet", "Updated");
		_eventList.Event.AddEventRow(166, "Timesheet", "Updating");
		_eventList.Event.AddEventRow(167, "Timesheet", "Submitted");
		_eventList.Event.AddEventRow(168, "Timesheet", "Submitting");
		_eventList.Event.AddEventRow(169, "Timesheet", "Recalled");
		_eventList.Event.AddEventRow(170, "Timesheet", "Recalling");
		_eventList.Event.AddEventRow(171, "Timesheet", "Reviewed");
		_eventList.Event.AddEventRow(172, "Timesheet", "Reviewing");
		_eventList.Event.AddEventRow(173, "Timesheet", "LineApproved");
		_eventList.Event.AddEventRow(174, "Timesheet", "LineApproving");
		_eventList.Event.AddEventRow(175, "CubeAdmin", "CubeBuilt");
		_eventList.Event.AddEventRow(176, "CubeAdmin", "CubeBuilding");
		_eventList.Event.AddEventRow(183, "CubeAdmin", "CubeProcessed");
		_eventList.Event.AddEventRow(222, "ResourcePlan", "ResourcePlanPublished");
		_eventList.Event.AddEventRow(223, "ResourcePlan", "ResourcePlanPublishing");
		_eventList.Event.AddEventRow(6, "WssInterop", "WssWorkspaceCreated");
		_eventList.Event.AddEventRow(7, "WssInterop", "WssWorkspaceCreating");
		_eventList.Event.AddEventRow(193, "Optimizer", "OptimizerSolutionCommitted");
		_eventList.Event.AddEventRow(192, "Optimizer", "PlannerSolutionCommitted");
		_eventList.Event.AddEventRow(195, "Workflow", "Running");
		_eventList.Event.AddEventRow(218, "Workflow", "ProjectTypeChanged");
		_eventList.Event.AddEventRow(217, "Workflow", "ProjectTypeChanging");
		_eventList.Event.AddEventRow(219, "Workflow", "StageEntered");
		_eventList.Event.AddEventRow(220, "Workflow", "Started");
		_eventList.Event.AddEventRow(221, "Workflow", "Completed");
		_eventList.Event.AddEventRow(202, "UserDelegation", "Created");
		_eventList.Event.AddEventRow(203, "UserDelegation", "Creating");
		_eventList.Event.AddEventRow(204, "UserDelegation", "Deleted");
		_eventList.Event.AddEventRow(205, "UserDelegation", "Deleting");
		_eventList.Event.AddEventRow(196, "UserDelegation", "Activated");
		_eventList.Event.AddEventRow(197, "UserDelegation", "Activating");
		_eventList.Event.AddEventRow(198, "UserDelegation", "Changed");
		_eventList.Event.AddEventRow(199, "UserDelegation", "Changing");
		_eventList.Event.AddEventRow(200, "UserDelegation", "Deactivated");
		_eventList.Event.AddEventRow(201, "UserDelegation", "Deactivating");
	}

	public static ServerEventManager GetServerEventManager(IPlatformContext platformContext)
	{
		return _instanceMap.GetOrAdd(platformContext, delegate(IPlatformContext context)
		{
			ServerEventManager serverEventManager = new ServerEventManager(context);
			ULS.SendTraceTag(1860376u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "ServerEventManager instance {0}, added to instance map for context ({1}), site id {2})", serverEventManager.GetHashCode(), context.GetHashCode(), context.Site.ID);
			context.OnDispose += RemoveServerEventManagerFromInstanceMap;
			return serverEventManager;
		});
	}

	private static void RemoveServerEventManagerFromInstanceMap(IPlatformContext context)
	{
		if (_instanceMap.TryRemove(context, out var value))
		{
			ULS.SendTraceTag(1860377u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "ServerEventManager instance {0}, removed from instance map for context ({1}), site id {2})", value.GetHashCode(), context.GetHashCode(), context.Site.ID);
			PSUtility.SafeDispose(ref value);
		}
		else
		{
			ULS.SendTraceTag(1860378u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Medium, "ServerEventManager instance not found when attempting to remove from instance map for context ({0}), site id {1})", context.GetHashCode(), context.Site.ID);
		}
	}

	private ServerEventManager(IPlatformContext context)
	{
		_siteUid = context.Site.ID;
		_pssaUid = ((SPPersistedObject)context.SharedApplication).Id;
		_admin = new AdminEventManager(this);
		_assignment = new AssignmentEventManager(this);
		_calendar = new CalendarEventManager(this);
		_customFields = new CustomFieldsEventManager(this);
		_lookupTable = new LookupTableEventManager(this);
		_objectLinkProvider = new ObjectLinkProviderEventManager(this);
		_program = new ProgramEventManager(this);
		_project = new ProjectEventManager(this);
		_queue = new QueueEventManager(this);
		_reporting = new ReportingEventManager(this);
		_resource = new ResourceEventManager(this);
		_security = new SecurityEventManager(this);
		_statusReports = new StatusReportsEventManager(this);
		_statusing = new StatusingEventManager(this);
		_config = new ConfigEventManager(this);
		_currency = new CurrencyEventManager(this);
		_notifications = new NotificationsEventManager(this);
		_rules = new RulesEventManager(this);
		_view = new ViewEventManager(this);
		_task = new TaskEventManager(this);
		_timeSheet = new TimesheetEventManager(this);
		_webProj = new WebProjEventManager(this);
		_winProj = new WinProjEventManager(this);
		_cubeAdmin = new CubeAdminEventManager(this);
		_wssInterop = new WssInteropEventManager(this);
		_optimizer = new OptimizerEventManager(this);
		_workflow = new WorkflowEventManager(this);
		_userDelegation = new UserDelegationEventManager(this);
		_resourcePlan = new ResourcePlanEventManager(this);
	}

	public bool HasEventHandlerFor(PSEventID eventId)
	{
		return ConfiguredServerEvents.IsEventConfigured(eventId, _siteUid);
	}

	public T FireServerSidePreEvent<T>(IPlatformContext context, T eventArgs, PSEventID eventId, string eventName) where T : IPreEventArgs
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.Error == null)
		{
			throw new ArgumentException("The Error property of context must not be null", "context");
		}
		if (eventArgs == null)
		{
			throw new ArgumentNullException("eventArgs");
		}
		if (eventName == null)
		{
			throw new ArgumentNullException("eventName");
		}
		ULS.SendTraceTag(1860379u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: {0} Site:{1} ServiceApp:{2} User: {3}", eventName, (context.Site == null || context.Site.Url == null) ? string.Empty : context.Site.Url, ((SPPersistedObject)(object)context.SharedApplication == (SPPersistedObject)null || ((SPPersistedObject)context.SharedApplication).Name == null) ? string.Empty : ((SPPersistedObject)context.SharedApplication).Name, context.ResId);
		if (HasEventHandlerFor(eventId))
		{
			if (EventServiceProxy == null)
			{
				ULS.SendTraceTag(1860380u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Monitorable, "Failed to obtain an IServerEventRemote instance for Pre-Event firing.");
				context.Error.AddGeneralErrorTag(1860381u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because there was a Server Event Service problem.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, eventName);
				eventArgs.Cancel = true;
			}
			else
			{
				try
				{
					eventArgs = (T)EventServiceProxy.FirePreDelegate(context.ContextInfo.ConvertToPublicPSContextInfo(), eventName, eventArgs);
					if (eventArgs.Cancel)
					{
						context.Error.AddGeneralErrorTag(2172512u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled by Event Handler.", PSErrorID.GeneralActionCanceledByEventHandler, eventArgs.CancelReason, eventName);
					}
				}
				catch (TimeoutException ex)
				{
					context.Error.SendTraceTag(2151192u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Monitorable, "An attempt to Pre-Fire an event: {0} timed out with exception: {1}.", eventName, ex.ToString());
					eventArgs.Cancel = true;
					context.Error.AddGeneralErrorTag(2151193u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because there was a Server Event Service problem.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, eventName);
				}
				catch (SoapException ex2)
				{
					context.Error.SendTraceTag(2402332u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Monitorable, "An attempt to Pre-Fire an event: {0} errored out with soap exception: {1}. Possibly timed out.", eventName, ex2.ToString());
					eventArgs.Cancel = true;
					context.Error.AddGeneralErrorTag(2402333u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because there was a Server Event Service problem.", eventArgs.Cancel ? PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem : PSErrorID.GeneralActionProceedWithServerEventServiceProblem, eventName);
				}
				catch (Exception ex3)
				{
					ULS.SendExceptionTag(1860385u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ex3);
					eventArgs.Cancel = true;
					context.Error.AddGeneralErrorTag(1860386u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because there was a Server Event Service problem.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, eventName);
				}
			}
		}
		return eventArgs;
	}

	public void FireServerSidePostEvent<T>(IPlatformContext context, T eventArgs, PSEventID eventId, string eventName) where T : IPostEventArgs
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.Error == null)
		{
			throw new ArgumentException("The Error property of context must not be null", "context");
		}
		if (eventArgs == null)
		{
			throw new ArgumentNullException("eventArgs");
		}
		if (eventName == null)
		{
			throw new ArgumentNullException("eventName");
		}
		ULS.SendTraceTag(1860387u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: {0} Site:{1} ServiceApp:{2} User: {3}", eventName, (context.Site == null || context.Site.Url == null) ? string.Empty : context.Site.Url, ((SPPersistedObject)(object)context.SharedApplication == (SPPersistedObject)null || ((SPPersistedObject)context.SharedApplication).Name == null) ? string.Empty : ((SPPersistedObject)context.SharedApplication).Name, context.ResId);
		if (!HasEventHandlerFor(eventId))
		{
			return;
		}
		if (EventServiceProxy == null)
		{
			ULS.SendTraceTag(7878495u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Monitorable, "Failed to obtain an IServerEventRemote instance for Post-Event firing.");
			return;
		}
		try
		{
			EventServiceProxy.FirePostDelegate(context.ContextInfo.ConvertToPublicPSContextInfo(), eventName, eventArgs);
		}
		catch (TimeoutException ex)
		{
			context.Error.SendTraceTag(2151194u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Monitorable, "An attempt to Post-Fire an event: {0} timed out with exception: {1}.", eventName, ex);
		}
		catch (SoapException ex2)
		{
			context.Error.SendTraceTag(2402334u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Monitorable, "An attempt to Post-Fire an event: {0} errored out with soap exception: {1}. Possibly timed out.", eventName, ex2);
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(1860418u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ex3);
			ULSEvent.eventPsServerEventManagerCouldNotReachRemote.Send(ex3.Message);
		}
	}

	public void Dispose()
	{
		PSUtility.SafeDispose(ref _eventServiceProxy);
	}
}
