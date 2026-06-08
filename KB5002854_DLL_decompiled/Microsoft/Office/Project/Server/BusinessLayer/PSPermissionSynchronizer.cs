using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.SharepointWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PSPermissionSynchronizer
{
	internal struct NameDescriptionPair
	{
		public string Name;

		public string Description;
	}

	internal struct RoleDefinitionInfo
	{
		public string Name;

		public string Description;

		public SPBasePermissions PermissionMask;
	}

	private class SyncConfigurations
	{
		private DataRow _syncConfigRow;

		private Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings? _syncSettings;

		private int _fullSyncThreshold = int.MinValue;

		private int _offPeakSyncThreshold = int.MinValue;

		private int _disabledSyncThreshold = int.MinValue;

		public Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings SyncSettings
		{
			get
			{
				if (!_syncSettings.HasValue)
				{
					_syncSettings = (Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings)(short)_syncConfigRow["WADMIN_USER_SYNC_SETTING"];
				}
				return _syncSettings.Value;
			}
		}

		public int FullSyncThreshold
		{
			get
			{
				if (_fullSyncThreshold == int.MinValue)
				{
					if (!_syncConfigRow.IsNull("WADMIN_FULL_SYNC_THRESHOLD") && (int)_syncConfigRow["WADMIN_FULL_SYNC_THRESHOLD"] >= 0)
					{
						_fullSyncThreshold = (int)_syncConfigRow["WADMIN_FULL_SYNC_THRESHOLD"];
					}
					else
					{
						_fullSyncThreshold = 232380000;
					}
				}
				return _fullSyncThreshold;
			}
		}

		public int OffPeakSyncThreshold
		{
			get
			{
				if (_offPeakSyncThreshold == int.MinValue)
				{
					if (!_syncConfigRow.IsNull("WADMIN_OFF_PEAK_SYNC_THRESHOLD") && (int)_syncConfigRow["WADMIN_OFF_PEAK_SYNC_THRESHOLD"] >= 0)
					{
						_offPeakSyncThreshold = (int)_syncConfigRow["WADMIN_OFF_PEAK_SYNC_THRESHOLD"];
					}
					else
					{
						_offPeakSyncThreshold = int.MaxValue;
					}
				}
				return _offPeakSyncThreshold;
			}
		}

		public int DisabledSyncThreshold
		{
			get
			{
				if (_disabledSyncThreshold == int.MinValue)
				{
					if (!_syncConfigRow.IsNull("WADMIN_DISABLED_SYNC_THRESHOLD") && (int)_syncConfigRow["WADMIN_DISABLED_SYNC_THRESHOLD"] >= 0)
					{
						_disabledSyncThreshold = (int)_syncConfigRow["WADMIN_DISABLED_SYNC_THRESHOLD"];
					}
					else
					{
						_disabledSyncThreshold = int.MaxValue;
					}
				}
				return _disabledSyncThreshold;
			}
		}

		public Guid OffPeakSyncJobUID
		{
			get
			{
				if (!_syncConfigRow.IsNull("WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID"))
				{
					return (Guid)_syncConfigRow["WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID"];
				}
				return Guid.Empty;
			}
		}

		public SyncConfigurations(IPlatformContext _context)
		{
			_syncConfigRow = _context.Dal.Operational.Admin.PSPermSyncGetSyncConfigurations().Tables[0].Rows[0];
		}
	}

	public const int DefaultFullSyncThreshold = 232380000;

	public const int DefaultOffPeakSyncThreshold = int.MaxValue;

	public const int DefaultDisabledSyncThreshold = int.MaxValue;

	protected IPlatformContext _context;

	private PSPermissionSyncState _affectedUserGlobalPermissionsBaseline;

	protected PSPermissionSyncState _affectedUserCategoryPermissionsBaseline;

	private SharePointSecurityHelper _sharepointHelper;

	private bool _inTimerJob;

	private static ResourceDataSet.ResourcesDataTable dtResourceSummary;

	private bool _shouldSyncPWA;

	private bool _shouldSyncProjectSitesHint;

	private ISet<Guid> _shouldSyncProjectSitesList;

	private Guid _preparationJobUid;

	public static readonly ISet<Guid> SensitiveGlobalPermissions = new HashSet<Guid>
	{
		PSSecurityGlobalPermission.ManageWindowsSharePointServices,
		PSSecurityGlobalPermission.ManageListsInProjectWebAccess,
		PSSecurityGlobalPermission.ContributeToProjectWebAccess,
		PSSecurityGlobalPermission.LogOn,
		PSSecurityGlobalPermission.ManageWorkflow
	};

	public static readonly ISet<Guid> SensitiveCategoryPermissions = new HashSet<Guid>
	{
		PSSecurityCategoryPermission.SaveProject,
		PSSecurityCategoryPermission.CreateNewTaskOrAssignment,
		PSSecurityCategoryPermission.ViewProjectWorkspace
	};

	private static readonly IDictionary<Guid, NameDescriptionPair> _sensitivePermissionGroupNameMap = new Dictionary<Guid, NameDescriptionPair>
	{
		{
			PSSecurityGlobalPermission.ManageWindowsSharePointServices,
			new NameDescriptionPair
			{
				Name = "ADMIN_WSS_PWA_ADMIN_GROUP_NAME",
				Description = "ADMIN_WSS_PWA_ADMIN_GROUP_DESCRIPTION"
			}
		},
		{
			PSSecurityGlobalPermission.ManageListsInProjectWebAccess,
			new NameDescriptionPair
			{
				Name = "ADMIN_WSS_PWA_PROJECT_MANAGER_GROUP_NAME",
				Description = "ADMIN_WSS_PWA_PROJECT_MANAGER_GROUP_DESCRIPTION"
			}
		},
		{
			PSSecurityGlobalPermission.ContributeToProjectWebAccess,
			new NameDescriptionPair
			{
				Name = "ADMIN_WSS_PWA_TEAM_MEMBER_GROUP_NAME",
				Description = "ADMIN_WSS_PWA_TEAM_MEMBER_GROUP_DESCRIPTION"
			}
		},
		{
			PSSecurityGlobalPermission.LogOn,
			new NameDescriptionPair
			{
				Name = "ADMIN_WSS_PWA_READER_GROUP_NAME",
				Description = "ADMIN_WSS_PWA_READER_GROUP_DESCRIPTION"
			}
		},
		{
			PSSecurityCategoryPermission.ViewProjectWorkspace,
			new NameDescriptionPair
			{
				Name = "ADMIN_WSS_PROJECT_SITE_READERS_GROUP_NAME",
				Description = "ADMIN_WSS_PWA_READER_GROUP_DESCRIPTION"
			}
		},
		{
			PSSecurityGlobalPermission.ManageWorkflow,
			new NameDescriptionPair
			{
				Name = "ADMIN_WSS_PWA_WORKFLOW_PDP_GROUP_NAME",
				Description = "ADMIN_WSS_PWA_WORKFLOW_PDP_GROUP_DESCRIPTION"
			}
		},
		{
			PSSecurityCategoryPermission.SaveProject,
			new NameDescriptionPair
			{
				Name = "ADMIN_WSS_PROJECT_SITE_PROJECT_MANAGER_GROUP_NAME",
				Description = "ADMIN_WSS_PWA_PROJECT_MANAGER_GROUP_DESCRIPTION"
			}
		},
		{
			PSSecurityCategoryPermission.CreateNewTaskOrAssignment,
			new NameDescriptionPair
			{
				Name = "ADMIN_WSS_PROJECT_SITE_TEAM_MEMBER_GROUP_NAME",
				Description = "ADMIN_WSS_PWA_TEAM_MEMBER_GROUP_DESCRIPTION"
			}
		}
	};

	private static readonly IDictionary<Guid, RoleDefinitionInfo> _sensitivePermissionRoleMap = new Dictionary<Guid, RoleDefinitionInfo>
	{
		{
			PSSecurityGlobalPermission.ManageWindowsSharePointServices,
			new RoleDefinitionInfo
			{
				Name = "ADMIN_WSS_PWA_ADMIN_ROLE_NAME",
				Description = "ADMIN_WSS_PWA_ADMIN_ROLE_DESCRIPTION",
				PermissionMask = (SPBasePermissions)long.MaxValue
			}
		},
		{
			PSSecurityGlobalPermission.ManageListsInProjectWebAccess,
			new RoleDefinitionInfo
			{
				Name = "ADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_NAME",
				Description = "ADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_DESCRIPTION",
				PermissionMask = (SPBasePermissions)1856489069567L
			}
		},
		{
			PSSecurityGlobalPermission.ContributeToProjectWebAccess,
			new RoleDefinitionInfo
			{
				Name = "ADMIN_WSS_TEAM_MEMBER_ROLE_NAME",
				Description = "ADMIN_WSS_PWA_TEAM_MEMBER_ROLE_DESCRIPTION",
				PermissionMask = (SPBasePermissions)1856432706303L
			}
		},
		{
			PSSecurityCategoryPermission.ViewProjectWorkspace,
			new RoleDefinitionInfo
			{
				Name = "ADMIN_WSS_PWA_READER_ROLE_NAME",
				Description = "ADMIN_WSS_PWA_READER_ROLE_DESCRIPTION",
				PermissionMask = (SPBasePermissions)756048662625L
			}
		},
		{
			PSSecurityGlobalPermission.ManageWorkflow,
			new RoleDefinitionInfo
			{
				Name = "ADMIN_WSS_PWA_ADMIN_ROLE_NAME",
				Description = "ADMIN_WSS_PWA_ADMIN_ROLE_DESCRIPTION",
				PermissionMask = (SPBasePermissions)long.MaxValue
			}
		},
		{
			PSSecurityCategoryPermission.SaveProject,
			new RoleDefinitionInfo
			{
				Name = "ADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_NAME",
				Description = "ADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_DESCRIPTION",
				PermissionMask = (SPBasePermissions)1856489069567L
			}
		},
		{
			PSSecurityCategoryPermission.CreateNewTaskOrAssignment,
			new RoleDefinitionInfo
			{
				Name = "ADMIN_WSS_TEAM_MEMBER_ROLE_NAME",
				Description = "ADMIN_WSS_PWA_TEAM_MEMBER_ROLE_DESCRIPTION",
				PermissionMask = (SPBasePermissions)1856432706303L
			}
		}
	};

	private int _projectCount = int.MinValue;

	private int _resourceCount = int.MinValue;

	private SyncConfigurations _configurations;

	private int _deltaSyncVolume = -1;

	private static Guid ElevatedPrivilegesVariable_KillSwitch = new Guid("676364dd-c0bf-4a24-9fc9-88acfdc02930");

	protected ISet<Guid> ProjectFilter { get; set; }

	internal bool InPermissionSyncQueueHandler { get; set; }

	public bool ShouldSyncPWA
	{
		get
		{
			if (_shouldSyncPWA)
			{
				return ComparePSPermissionSyncSettings(Configurations.SyncSettings, Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.DisablePWA);
			}
			return false;
		}
	}

	public bool ShouldSyncAnyProjectSites
	{
		get
		{
			bool flag = false;
			if (_shouldSyncProjectSitesList == null)
			{
				FillProjectSiteSyncDictionary();
			}
			flag = _shouldSyncProjectSitesList.Count > 0;
			if (_shouldSyncProjectSitesHint)
			{
				return flag;
			}
			return false;
		}
	}

	public bool ClearExistingPermissions { get; private set; }

	public Guid PreparationJobUid
	{
		get
		{
			if (_preparationJobUid == Guid.Empty)
			{
				_preparationJobUid = PSUtility.NewSequentialUid();
			}
			return _preparationJobUid;
		}
		private set
		{
			_preparationJobUid = value;
		}
	}

	public static Guid PreparationCorrelationId => QueueSystem.AdSyncMessageCorelationUid;

	internal static IDictionary<Guid, NameDescriptionPair> PermissionSyncGroupMap => _sensitivePermissionGroupNameMap;

	internal static IDictionary<Guid, RoleDefinitionInfo> PermissionRoleMap => _sensitivePermissionRoleMap;

	private int ProjectCount
	{
		get
		{
			if (_projectCount == int.MinValue)
			{
				_projectCount = _context.Dal.Project.ReadProjectCount();
			}
			return _projectCount;
		}
	}

	private int ResourceCount
	{
		get
		{
			if (_resourceCount == int.MinValue)
			{
				_resourceCount = _context.Dal.Resource.ReadUserListActive().Resources.Count;
			}
			return _resourceCount;
		}
	}

	private SyncConfigurations Configurations
	{
		get
		{
			if (_configurations == null)
			{
				_configurations = new SyncConfigurations(_context);
			}
			return _configurations;
		}
	}

	public int DeltaSyncVolume
	{
		get
		{
			if (_deltaSyncVolume < 0)
			{
				if (PSPermissionSyncState.IsEmpty(_affectedUserGlobalPermissionsBaseline) && PSPermissionSyncState.IsEmpty(_affectedUserCategoryPermissionsBaseline) && ProjectFilter == null)
				{
					throw new ArgumentException("estimated delta sync volume must be set before accessed.");
				}
				if (ProjectFilter != null)
				{
					int num = 0;
					if (!PSPermissionSyncState.IsEmpty(_affectedUserCategoryPermissionsBaseline))
					{
						num = _affectedUserCategoryPermissionsBaseline.AffectedResources.Count;
					}
					else if (!PSPermissionSyncState.IsEmpty(_affectedUserGlobalPermissionsBaseline))
					{
						num = _affectedUserGlobalPermissionsBaseline.AffectedResources.Count;
					}
					else
					{
						_context.Error.SendTraceTag(2213569u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Monitorable, "DeltaSyncVolume: neither baseline permissions or clearExistingPermissions flags are set, this means the constructor is not invoked properly.");
					}
					_deltaSyncVolume = ProjectFilter.Count * num;
				}
				else
				{
					_deltaSyncVolume = 0;
				}
			}
			return _deltaSyncVolume;
		}
		set
		{
			_deltaSyncVolume = value;
		}
	}

	private bool OffPeakSyncThresholdExceeded => (ClearExistingPermissions ? (ProjectCount * ResourceCount) : DeltaSyncVolume) > Configurations.OffPeakSyncThreshold;

	private bool DisabledSyncThresholdExceeded => (ClearExistingPermissions ? (ProjectCount * ResourceCount) : DeltaSyncVolume) > Configurations.DisabledSyncThreshold;

	public bool ShouldSyncProjectSite(Guid projectUid)
	{
		bool flag = false;
		if (_shouldSyncProjectSitesList == null)
		{
			FillProjectSiteSyncDictionary();
		}
		int num = ((ProjectFilter == null || ProjectFilter.Count == 0) ? ProjectCount : ProjectFilter.Count);
		flag = num > 0 && _shouldSyncProjectSitesList.Contains(projectUid);
		if (_shouldSyncProjectSitesHint)
		{
			return flag;
		}
		return false;
	}

	private void FillProjectSiteSyncDictionary()
	{
		ULS.SendTraceTag(22378626u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "FillProjectSiteSyncDictionary: Filling ProjectSiteSync with projUids that should sync");
		ISet<Guid> projUids = ((ProjectFilter == null) ? new HashSet<Guid>() : ProjectFilter);
		DataSet projectSiteUserSync = _context.Dal.Operational.Project.GetProjectSiteUserSync(projUids);
		_shouldSyncProjectSitesList = (from r in projectSiteUserSync.Tables[0].AsEnumerable()
			select r.Field<Guid>(0)).ToSet();
	}

	private PSPermissionSynchronizer(IPlatformContext context, bool shouldSyncPWA, bool shouldSyncProjectSites)
	{
		_context = context;
		_shouldSyncPWA = shouldSyncPWA;
		_shouldSyncProjectSitesHint = shouldSyncProjectSites;
		_sharepointHelper = new SharePointSecurityHelper(context);
		_context.Error.SendTraceTag(811800u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "PSPermissionSynchronizer: Created with shouldSyncPWA ({0}), shouldSyncProjectSites ({1})", _shouldSyncPWA, _shouldSyncProjectSitesHint);
	}

	public PSPermissionSynchronizer(IPlatformContext context, bool shouldSyncPWA, bool shouldSyncProjectSites, bool clearExistingPermissions)
		: this(context, shouldSyncPWA, shouldSyncProjectSites)
	{
		_context.Error.SendTraceTag(1979872u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "PSPermissionSynchronizer: Deliberately setting clear permissions flag to {0}.", clearExistingPermissions);
		ClearExistingPermissions = clearExistingPermissions;
	}

	protected PSPermissionSynchronizer(IPlatformContext context, bool shouldSyncPWA, bool shouldSyncProjectSites, ISet<Guid> affectedUsers, ISet<Guid> projectFilter)
		: this(context, shouldSyncPWA, shouldSyncProjectSites)
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected O, but got Unknown
		if (affectedUsers.Count == 0)
		{
			_context.Error.SendTraceTag(811801u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "PSPermissionSynchronizer: With 0 affected users, synchronization is unnecessary");
			_shouldSyncPWA = (_shouldSyncProjectSitesHint = false);
		}
		ProjectFilter = projectFilter;
		int num = ((ProjectFilter == null || ProjectFilter.Count == 0) ? ProjectCount : ProjectFilter.Count);
		DeltaSyncVolume = affectedUsers.Count * num;
		_context.Error.SendTraceTag(3286618u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "PSPermissionSynchronizer: Estimated sync volume (Project Count:{0} x Resource Count:{1}= Delta Sync Volume:{2}).", num, ResourceCount, DeltaSyncVolume);
		if (ShouldSyncAnyProjectSites && Configurations.FullSyncThreshold < DeltaSyncVolume)
		{
			_context.Error.SendTraceTag(1979873u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "PSPermissionSynchronizer: Estimated sync volume ({0}x{1}={2}) will exceed full sync threshold, triggering full sync instead", num, ResourceCount, DeltaSyncVolume);
			ClearExistingPermissions = true;
		}
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "PSPermissionSynchronizer: syncPWA ({0}); syncProjectSites ({1}); clearExistingPermissions({2})", new object[3] { ShouldSyncPWA, ShouldSyncAnyProjectSites, ClearExistingPermissions }));
		try
		{
			if (!ClearExistingPermissions)
			{
				if (ShouldSyncPWA)
				{
					CaptureAffectedUsersGlobalPermissionState(affectedUsers);
				}
				if (ShouldSyncAnyProjectSites)
				{
					CaptureAffectedUsersCategoryPermissionState(affectedUsers);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public PSPermissionSynchronizer(IPlatformContext context, bool shouldSyncPWA, bool shouldSyncProjectSites, ISet<Guid> affectedUsers)
		: this(context, shouldSyncPWA, shouldSyncProjectSites, affectedUsers, null)
	{
	}

	public PSPermissionSynchronizer(IPlatformContext context, bool shouldSyncPWA, bool shouldSyncProjectSites, PSPermissionSyncState globalBaseline, PSPermissionSyncState categoryBaseline)
		: this(context, shouldSyncPWA, shouldSyncProjectSites)
	{
		_context.Error.SendTraceTag(1979874u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "PSPermissionSynchronizer: Triggered from permission sync queue handler");
		InPermissionSyncQueueHandler = true;
		_affectedUserGlobalPermissionsBaseline = globalBaseline;
		_affectedUserCategoryPermissionsBaseline = categoryBaseline;
		if ((globalBaseline == null || globalBaseline.StateUid == Guid.Empty) && (categoryBaseline == null || categoryBaseline.StateUid == Guid.Empty))
		{
			ClearExistingPermissions = true;
		}
	}

	internal PSPermissionSynchronizer(IPlatformContext context, bool shouldSyncPWA, bool shouldSyncProjectSites, bool clearExistingPermissions, bool inTimerJob)
		: this(context, shouldSyncPWA, shouldSyncProjectSites, clearExistingPermissions)
	{
		_context.Error.SendTraceTag(1979875u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "PSPermissionSynchronizer: Triggered from SP Timer job");
		_inTimerJob = inTimerJob;
	}

	public void SynchronizeUsers(bool async)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		_context.Error.SendTraceTag(811802u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeUsers: Synchronization started (asynchronous={0}, InQueue={1})", async, InPermissionSyncQueueHandler);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Expected O, but got Unknown
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SynchronizeUsers: (async={0}, _inTimerJob={1}, OffPeakSyncThresholdExceeded={2}, OffPeakSyncJobUID={3})", async, _inTimerJob, OffPeakSyncThresholdExceeded, Configurations.OffPeakSyncJobUID));
			try
			{
				SPSite val2 = _context.Site;
				if (!SPKillSwitch.IsActivated(ElevatedPrivilegesVariable_KillSwitch, "18/7/2018", "Elevated privileges variable inside RunWithElevatedPrivileges block"))
				{
					val2 = new SPSite(_context.Site.ID, _context.UrlZone);
				}
				SPSite val3 = val2;
				try
				{
					if (Admin.IsContentDBReadOnly(val3))
					{
						_context.Error.SendTraceTag(811803u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeUsers: SharePoint Content DB is in Read-Only mode; permission synchronization terminated");
					}
					else if (!ShouldSyncPWA && !ShouldSyncAnyProjectSites)
					{
						_context.Error.SendTraceTag(811804u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeUsers: Sync settings is disabled or unnecessary; permission synchronization terminated");
					}
					else if (DisabledSyncThresholdExceeded)
					{
						_context.Error.SendTraceTag(1979904u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeUsers: Synchronization will not proceed because the expected sync volume has exceeded the disabled threshold");
						ClearOffPeakSyncFlag();
					}
					else if (_inTimerJob)
					{
						SendPreparePSPermissionSynchronizationMessage();
						_context.Error.SendTraceTag(1979905u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "SynchronizeUsers: Synchronization jobs spawned from scheduled timer job, check queue for additional details");
					}
					else if (InPermissionSyncQueueHandler || !async)
					{
						if (ClearExistingPermissions)
						{
							_context.Error.SendTraceTag(1716315u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeUsers: Clearing existing permission sync states due to pending full sync");
							ClearExistingPermissionStates();
						}
						SPWeb val4 = null;
						val4 = (SPKillSwitch.IsActivated(ElevatedPrivilegesVariable_KillSwitch, "18/7/2018", "Elevated privileges variable inside RunWithElevatedPrivileges block") ? _context.Site.OpenWeb(_context.PWAWebId) : val3.OpenWeb(_context.PWAWebId));
						SPWeb val5 = val4;
						try
						{
							SynchronizePWASite(val5, async);
							SynchronizeProjectSites(val5, async);
							_context.Error.SendTraceTag(811805u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeUsers: Synchronization finished");
						}
						finally
						{
							((IDisposable)val5)?.Dispose();
						}
						ClearOffPeakSyncFlag();
					}
					else if (Configurations.OffPeakSyncJobUID == Guid.Empty)
					{
						if (OffPeakSyncThresholdExceeded)
						{
							Guid pSPermModeOffPeakSyncJobId = PSUtility.NewSequentialUid();
							new Admin(_context).SetPSPermModeOffPeakSyncJobId(pSPermModeOffPeakSyncJobId);
							_context.Error.SendTraceTag(1979906u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeUsers: Off-peak synchronization threshold exceeded, sync operation scheduled to execute in off-peak hours");
						}
						else
						{
							SendPreparePSPermissionSynchronizationMessage();
							_context.Error.SendTraceTag(811856u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "SynchronizeUsers: Synchronization jobs spawned, check queue for additional details");
						}
					}
					else
					{
						_context.Error.SendTraceTag(1979907u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeUsers: Synchronization has already been scheduled to execute at off-peak hours, no operations needed");
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	public virtual void QueueSynchronizeUsers()
	{
		_context.Error.SendTraceTag(1595107u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "QueueSynchronizeUsers: Entering with default preparation job id = {0}, (InQueue={1})", PreparationJobUid, _context.InQueue);
		SynchronizeUsers(async: true);
	}

	public virtual void QueueSynchronizeUsers(Guid prepJobUid)
	{
		_context.Error.SendTraceTag(1595136u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "QueueSynchronizeUsers: Entering with a specific preparation job id = {0}, (InQueue={1})", prepJobUid, _context.InQueue);
		PreparationJobUid = prepJobUid;
		SynchronizeUsers(async: true);
	}

	public static void ApplyGlobalPermissionState(IPlatformContext context, SharePointSecurityHelper sharepointHelper, PSPermissionSyncState deltaState, bool deltaIsCompleteNewState)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		context.Error.SendTraceTag(811806u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "ApplyGlobalPermissionState: Synchronize permissions to PWA Site");
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(context.Site.ID);
			try
			{
				SPWeb pwaWeb = val.OpenWeb(context.PWAWebId);
				try
				{
					ApplyDeltaPermissionsToSPWeb(context, pwaWeb, deltaState.GlobalPermissions, deltaIsCompleteNewState, isPwaWeb: true, (Guid feaActUid) => sharepointHelper.EnsureSiteGroup(pwaWeb, sharepointHelper.GetGroupNameByPermissionUID(pwaWeb, feaActUid), pwaWeb.AssociatedOwnerGroup, PermissionSyncGroupMap[feaActUid].Description).ToISPGroup());
					SyncDefaultSiteCollectionIfNeeded(context, sharepointHelper, deltaState, deltaIsCompleteNewState, pwaWeb);
				}
				finally
				{
					if (pwaWeb != null)
					{
						((IDisposable)pwaWeb).Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		context.Error.SendTraceTag(811857u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "ApplyGlobalPermissionState: Permission changes applied to PWA Site");
	}

	private static void SyncDefaultSiteCollectionIfNeeded(IPlatformContext context, SharePointSecurityHelper sharepointHelper, PSPermissionSyncState deltaState, bool deltaIsCompleteNewState, SPWeb pwaWeb)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		WssSettingsDataSet wssSettingsDataSet = new Admin(context).ReadWssSettings();
		if (wssSettingsDataSet == null || wssSettingsDataSet.WssAdmin.Count <= 0)
		{
			return;
		}
		WssSettingsDataSet.WssAdminRow wssAdminRow = wssSettingsDataSet.WssAdmin[0];
		string text = wssAdminRow.WADMIN_DEFAULT_SITE_COLLECTION.Trim('/');
		string strB = pwaWeb.Site.ServerRelativeUrl.Trim('/');
		if (text == null || string.Compare(text, strB, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return;
		}
		string leftPart = pwaWeb.Site.PrimaryUri.GetLeftPart(UriPartial.Authority);
		string text2 = SPUtility.ConcatUrls(leftPart, text);
		try
		{
			SPSite val = new SPSite(text2);
			try
			{
				SPWeb defaultSiteWeb = val.OpenWeb();
				try
				{
					sharepointHelper.CheckAndFixSecurityConfiguration(defaultSiteWeb.Site, defaultSiteWeb);
					if (deltaIsCompleteNewState)
					{
						foreach (Guid sensitiveGlobalPermission in SensitiveGlobalPermissions)
						{
							sharepointHelper.TruncateSPGroupByPermissionUID(defaultSiteWeb, sensitiveGlobalPermission);
						}
					}
					ApplyDeltaPermissionsToSPWeb(context, defaultSiteWeb, deltaState.GlobalPermissions, deltaIsCompleteNewState, isPwaWeb: true, (Guid feaActUid) => sharepointHelper.EnsureSiteGroup(defaultSiteWeb, sharepointHelper.GetGroupNameByPermissionUID(defaultSiteWeb, feaActUid), defaultSiteWeb.AssociatedOwnerGroup, PermissionSyncGroupMap[feaActUid].Description).ToISPGroup());
				}
				finally
				{
					if (defaultSiteWeb != null)
					{
						((IDisposable)defaultSiteWeb).Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException exception)
		{
			context.Error.SendExceptionTag(18970388u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, exception, "Unable to open root web for default project site collection {0}. Exception {1}", text2);
			throw;
		}
	}

	public static void ApplyCategoryPermissionState(IPlatformContext context, SharePointSecurityHelper sharepointHelper, PSPermissionSyncState deltaState, Guid projUid, bool deltaIsCompleteNewState)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		context.Error.SendTraceTag(811840u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "ApplyCategoryPermissionState: Synchronize permissions to project site associated to project ({0})", projUid);
		string projectSiteUrl = GetProjectSiteUrl(context, projUid);
		try
		{
			if (string.IsNullOrEmpty(projectSiteUrl))
			{
				context.Error.SendTraceTag(811841u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "ApplyCategoryPermissionState: Could not apply permissions because projectSiteUrl is empty for project ({0})", projUid);
				return;
			}
			SPGroup adminGroup;
			SPGroup pmGroup;
			SPGroup tmGroup;
			SPGroup roGroup;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0013: Expected O, but got Unknown
				SPSite val = new SPSite(projectSiteUrl);
				try
				{
					SPWeb val2 = val.OpenWeb();
					try
					{
						if (val2.Exists)
						{
							if (!((SPSecurableObject)val2).HasUniqueRoleAssignments)
							{
								string message = PSResourceManager.PSI.GetString("WSS_USER_SYNC_INHERITANCE_ERROR_CANCELLATION_MESSAGE", context.LanguageCulture);
								throw new WSSUserSyncException(message);
							}
							EnsureProjectSiteGroupAssociation(context, val2, sharepointHelper, out adminGroup, out pmGroup, out tmGroup, out roGroup);
							ApplyDeltaPermissionsToSPWeb(context, val2, deltaState.GetCategoryPermissions(projUid), deltaIsCompleteNewState, isPwaWeb: false, (Guid feaActUid) => GetGroupByFeaActUid(feaActUid, pmGroup, tmGroup, roGroup).ToISPGroup());
						}
						else
						{
							context.Error.SendTraceTag(1966366u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "ApplyCategoryPermissionState: No project site associated with project ({0}) with URL={1}", projUid, projectSiteUrl);
						}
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
			});
		}
		catch (UriFormatException ex)
		{
			context.Error.SendTraceTag(1595105u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "ApplyCategoryPermissionState: Could not open SPSite with URL = {0} due to Exception: {1}", projectSiteUrl, ex);
		}
		context.Error.SendTraceTag(811842u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "ApplyCategoryPermissionState: Permission changes applied to project site associated to project ({0})", projUid);
	}

	private static SPGroup GetGroupByFeaActUid(Guid feaActUid, SPGroup pmGroup, SPGroup tmGroup, SPGroup roGroup)
	{
		if (feaActUid == PSSecurityCategoryPermission.SaveProject)
		{
			return pmGroup;
		}
		if (feaActUid == PSSecurityCategoryPermission.CreateNewTaskOrAssignment)
		{
			return tmGroup;
		}
		return roGroup;
	}

	private static void ApplyDeltaPermissionsToSPWeb(IPlatformContext context, SPWeb web, IEnumerable<PSPermissionSyncState.SyncStateRow> syncState, bool deltaIsCompleteNewState, bool isPwaWeb, Func<Guid, ISPGroup> getAssociatedGroup)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		string piiValue = (string.IsNullOrEmpty(web.Name) ? "<rootweb>" : web.Name);
		context.Error.SendTraceTag(833692u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ApplyDeltaPermissionsToSPWeb: Applying permissions to site ({0})", PIIUtility.FormatForPIIScrub(piiValue));
		IDictionary<Guid, IList<SPUserInfo>> dictionary = new Dictionary<Guid, IList<SPUserInfo>>();
		IDictionary<Guid, IList<string>> dictionary2 = new Dictionary<Guid, IList<string>>();
		foreach (PSPermissionSyncState.SyncStateRow item in syncState)
		{
			if (!TryGetUserInfoFromPermissionState(context, web, item, out var userInfo))
			{
				continue;
			}
			switch (item.State)
			{
			case PSPermissionSyncState.RowState.Added:
				if (!dictionary.ContainsKey(item.FeaActUid))
				{
					dictionary.Add(item.FeaActUid, new List<SPUserInfo>());
				}
				dictionary[item.FeaActUid].Add(userInfo);
				context.Error.SendTraceTag(811807u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ApplyDeltaPermissionsToSPWeb: Scheduled to add user ({0}) to site group associated with permission ({1}) on site ({2})", PIIUtility.FormatForPIIScrub(item.LoginName), item.FeaActUid, PIIUtility.FormatForPIIScrub(piiValue));
				break;
			case PSPermissionSyncState.RowState.Deleted:
				if (!dictionary2.ContainsKey(item.FeaActUid))
				{
					dictionary2.Add(item.FeaActUid, new List<string>());
				}
				dictionary2[item.FeaActUid].Add(userInfo.LoginName);
				context.Error.SendTraceTag(811808u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ApplyDeltaPermissionsToSPWeb: Scheduled to delete user ({0}) from site group associated with permission ({1}) on site ({2})", PIIUtility.FormatForPIIScrub(item.LoginName), item.FeaActUid, PIIUtility.FormatForPIIScrub(piiValue));
				break;
			default:
				ULS.ShipAssertTag(833693u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, item.State == PSPermissionSyncState.RowState.Unchanged, "ApplyDeltaPermissionsToSPWeb: Delta permission state should not contain unchanged entries on site ({0})", PIIUtility.FormatForPIIScrub(piiValue));
				break;
			}
		}
		foreach (Guid item2 in dictionary.Keys.Union(dictionary2.Keys))
		{
			ISPGroup iSPGroup = getAssociatedGroup(item2);
			if (dictionary.ContainsKey(item2))
			{
				SharePointSecurityHelper.AddSPUsersToSPGroup(dictionary[item2], iSPGroup);
				num += dictionary[item2].Count;
			}
			if (dictionary2.ContainsKey(item2))
			{
				SharePointSecurityHelper.RemoveSPUsersFromSPGroup(dictionary2[item2], iSPGroup);
				num += dictionary2[item2].Count;
			}
		}
		context.Error.SendTraceTag(811810u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "ApplyDeltaPermissionsToSPWeb: Successfully applied {0} permission changes to site ({1})", num, PIIUtility.FormatForPIIScrub(piiValue));
	}

	private void CaptureAffectedUsersGlobalPermissionState(ISet<Guid> affectedUsers)
	{
		Guid guid = _context.Dal.Security.PSPermSyncCaptureGlobalPermissionState(affectedUsers);
		_context.Error.SendTraceTag(811843u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CaptureAffectedUsersGlobalPermissionState: Permission state captured; UID = {0}", guid);
		_affectedUserGlobalPermissionsBaseline = new PSPermissionSyncState(_context, guid);
	}

	private void CaptureAffectedUsersCategoryPermissionState(ISet<Guid> affectedUsers)
	{
		ISet<Guid> projUids = ((ProjectFilter == null) ? new HashSet<Guid>() : ProjectFilter);
		Guid empty = Guid.Empty;
		empty = ((!ApplyReaderCategoryPermissionDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.ProjectReaderPermissionKillSwitch_IsActivated) ? _context.Dal.Security.PSPermSyncCaptureCategoryPermissionState_Obsolete(affectedUsers, projUids) : _context.Dal.Security.PSPermSyncCaptureCategoryPermissionState3(affectedUsers, projUids));
		_context.Error.SendTraceTag(811844u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "CaptureAffectedUsersCategoryPermissionState: Permission state ({0}) captured", empty);
		_affectedUserCategoryPermissionsBaseline = new PSPermissionSyncState(_context, empty);
	}

	private void EnsurePWASiteConfiguration(SPWeb pwaWeb)
	{
		_context.Error.SendTraceTag(811845u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsurePWASiteConfiguration: Make sure the default groups and role definitions exist on site collection ({0})", _context.Site.ID);
		_sharepointHelper.CheckAndFixSecurityConfiguration(_context.Site, pwaWeb);
	}

	private static void EnsureProjectSiteGroupAssociation(IPlatformContext context, SPWeb psWeb, SharePointSecurityHelper sharepointHelper, out SPGroup adminGroup, out SPGroup pmGroup, out SPGroup tmGroup, out SPGroup roGroup)
	{
		bool flag = false;
		context.Error.SendTraceTag(833694u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureProjectSiteGroupAssociation: Make sure the default groups and role definitions exist on project site ({0})", PIIUtility.FormatForPIIScrub(psWeb.Name));
		adminGroup = psWeb.AssociatedOwnerGroup;
		pmGroup = FindProjectManagerGroup(psWeb, sharepointHelper);
		tmGroup = psWeb.AssociatedMemberGroup;
		roGroup = psWeb.AssociatedVisitorGroup;
		if (EnsureGroupAssociationByPermissionUID(context, psWeb, sharepointHelper, ref adminGroup, PSSecurityGlobalPermission.ManageWindowsSharePointServices))
		{
			flag = true;
			psWeb.AssociatedOwnerGroup = adminGroup;
			context.Error.SendTraceTag(833695u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureProjectSiteGroupAssociation: Associated admin group on project site ({0}) has been updated", PIIUtility.FormatForPIIScrub(psWeb.Name));
		}
		if (EnsureGroupAssociationByPermissionUID(context, psWeb, sharepointHelper, ref pmGroup, PSSecurityCategoryPermission.SaveProject))
		{
			flag = true;
			psWeb.AssociatedGroups.Add(pmGroup);
			context.Error.SendTraceTag(833696u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureProjectSiteGroupAssociation: Associated project manager group on project site ({0}) has been updated", PIIUtility.FormatForPIIScrub(psWeb.Name));
		}
		if (EnsureGroupAssociationByPermissionUID(context, psWeb, sharepointHelper, ref tmGroup, PSSecurityCategoryPermission.CreateNewTaskOrAssignment))
		{
			flag = true;
			psWeb.AssociatedMemberGroup = tmGroup;
			context.Error.SendTraceTag(833697u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureProjectSiteGroupAssociation: Associated team member group on project site ({0}) has been updated", PIIUtility.FormatForPIIScrub(psWeb.Name));
		}
		if (EnsureGroupAssociationByPermissionUID(context, psWeb, sharepointHelper, ref roGroup, PSSecurityCategoryPermission.ViewProjectWorkspace))
		{
			flag = true;
			psWeb.AssociatedVisitorGroup = roGroup;
			context.Error.SendTraceTag(7448204u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureProjectSiteGroupAssociation: Associated readers group on project site ({0}) has been updated", PIIUtility.FormatForPIIScrub(psWeb.Name));
		}
		if (flag)
		{
			psWeb.Update();
		}
	}

	private static bool EnsureGroupAssociationByPermissionUID(IPlatformContext context, SPWeb web, SharePointSecurityHelper sharepointHelper, ref SPGroup group, Guid feaActUid)
	{
		context.Error.SendTraceTag(833698u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureGroupAssociationByPermissionUID: Ensure proper group association on project site ({0}) for ({1}) permission", PIIUtility.FormatForPIIScrub(web.Name), feaActUid);
		string groupNameByPermissionUID = sharepointHelper.GetGroupNameByPermissionUID(web, feaActUid);
		bool result = false;
		if (group == null || ((SPPrincipal)group).Name != groupNameByPermissionUID)
		{
			context.Error.SendTraceTag(833699u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureGroupAssociationByPermissionUID: Group association mismatch or does not exist, retrieving the proper association");
			group = sharepointHelper.EnsureSiteGroup(web, groupNameByPermissionUID, web.AssociatedOwnerGroup, PSResourceManager.PSI.GetString(PermissionSyncGroupMap[feaActUid].Description));
			result = true;
		}
		SPRoleDefinition val = sharepointHelper.EnsureSPRoleDefinitionByPermissionUID(web, feaActUid);
		sharepointHelper.EnsureRoleAssignment(web, (SPPrincipal)(object)group, val);
		context.Error.SendTraceTag(833728u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "EnsureGroupAssociationByPermissionUID: Group ({0}) should have proper association and role assignment ({1})", PIIUtility.FormatForPIIScrub(((SPPrincipal)group).Name), val.Name);
		return result;
	}

	private static SPGroup FindProjectManagerGroup(SPWeb web, SharePointSecurityHelper sharepointHelper)
	{
		return web.AssociatedGroups.FirstOrDefault((SPGroup g) => ((SPPrincipal)g).Name == sharepointHelper.GetGroupNameByPermissionUID(web, PSSecurityCategoryPermission.SaveProject));
	}

	private static string GetProjectSiteUrl(IPlatformContext context, Guid projUid)
	{
		ProjectWSSInfoDataSet projectWSSInfoDataSet = new Admin(context).ReadWssData(projUid);
		if (projectWSSInfoDataSet == null || projectWSSInfoDataSet.ProjWssInfo.Rows.Count == 0 || projectWSSInfoDataSet.ProjWssInfo[0].IsPROJECT_WORKSPACE_URLNull() || string.IsNullOrEmpty(projectWSSInfoDataSet.ProjWssInfo[0].PROJECT_WORKSPACE_URL))
		{
			context.Error.SendTraceTag(811811u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "GetProjectSiteUrl: Project site url is null or empty for project ({0})", projUid);
			return null;
		}
		context.Error.SendTraceTag(1595106u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "GetProjectSiteUrl: Project site url ({0}) for project UID ({1})", projectWSSInfoDataSet.ProjWssInfo[0].PROJECT_WORKSPACE_URL, projUid);
		return projectWSSInfoDataSet.ProjWssInfo[0].PROJECT_WORKSPACE_URL;
	}

	private void TruncateSyncSensitiveGroups(IEnumerable<Guid> permissions, Guid projUid, string projSiteName, SPWeb pwaWeb, Guid projSiteId)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		_context.Error.SendTraceTag(906316u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "TruncateSyncSensitiveGroups: Removing {0} sync sensitive groups associated with {1} site ({2})", permissions.Count(), PIIUtility.FormatForPIIScrub(projSiteName), projUid);
		if (projSiteId == _context.Site.ID)
		{
			foreach (Guid permission in permissions)
			{
				_sharepointHelper.TruncateSPGroupByPermissionUID(pwaWeb, permission, projSiteName);
			}
		}
		else
		{
			try
			{
				SPSite val = new SPSite(projSiteId, _context.UrlZone);
				try
				{
					foreach (Guid permission2 in permissions)
					{
						_sharepointHelper.TruncateSPGroupByPermissionUID(val.RootWeb, permission2, projSiteName);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (FileNotFoundException exception)
			{
				_context.Error.SendExceptionTag(5843160u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, exception, "Unable to find top level site associated with project site {0}.", PIIUtility.FormatForPIIScrub(projSiteName));
				throw;
			}
		}
		_context.Error.SendTraceTag(906317u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "TruncateSyncSensitiveGroups: Sync sensitive groups remove completed");
	}

	private void SynchronizePWASite(SPWeb pwaWeb, bool async)
	{
		if (!ShouldSyncPWA)
		{
			_context.Error.SendTraceTag(811846u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizePWASite: No global permission change or PWA sync disabled; PWA site synchronization terminated");
			return;
		}
		PSPermissionSyncState pSPermissionSyncState = ComputeGlobalPermissionDifferenceWithBaselineState();
		if (pSPermissionSyncState == null)
		{
			_context.Error.SendTraceTag(811847u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizePWASite: No change in the delta permission state; PWA site synchronization terminated");
			return;
		}
		if (ClearExistingPermissions)
		{
			_context.Error.SendTraceTag(906315u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizePWASite: Full Sync, removing all corresponding SPGroups for PWA Site");
			TruncateSyncSensitiveGroups(SensitiveGlobalPermissions, Guid.Empty, pwaWeb.Name, pwaWeb, _context.Site.ID);
		}
		EnsurePWASiteConfiguration(pwaWeb);
		if (async)
		{
			SendPSPermissionSynchronizePWASiteMessage(pSPermissionSyncState.StateUid);
			return;
		}
		try
		{
			ApplyGlobalPermissionState(_context, _sharepointHelper, pSPermissionSyncState, ClearExistingPermissions);
		}
		catch
		{
			_context.Error.SendTraceTag(811848u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Unexpected, "SynchronizePWASite: Unexpected error occurred during PWA synchronization, please see logs further for exception details");
			throw;
		}
		finally
		{
			pSPermissionSyncState.DeletePermissionState(Guid.Empty);
		}
	}

	private void SynchronizeProjectSites(SPWeb pwaWeb, bool async)
	{
		if (!ShouldSyncAnyProjectSites)
		{
			_context.Error.SendTraceTag(811849u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeProjectSites: No category permission change or Project sites sync disabled; project sites synchronization terminated");
			return;
		}
		if (ClearExistingPermissions && DisabledSyncThresholdExceeded)
		{
			_context.Error.SendTraceTag(1979908u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "SynchronizeUsers: Synchronization is disabled because the sync volume exceeded the disabled sync threshold. Adjust the threshold or remove obsolete resources or projects.");
			return;
		}
		PSPermissionSyncState pSPermissionSyncState = ComputeCategoryPermissionDifference();
		if (pSPermissionSyncState == null)
		{
			_context.Error.SendTraceTag(811850u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeProjectSites: No change in the delta permission state; project sites synchronization terminated");
			return;
		}
		if (!ShouldSyncPWA)
		{
			EnsurePWASiteConfiguration(pwaWeb);
		}
		if (ClearExistingPermissions)
		{
			TruncateAffectedProjectSites(pwaWeb, pSPermissionSyncState);
		}
		if (async)
		{
			if (pSPermissionSyncState.GlobalPermissions.Any())
			{
				if (!ShouldSyncPWA)
				{
					_context.Error.SendTraceTag(1115747u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeProjectSites: Admin permission has been changed without synchronizing PWA; sending PWA sync message");
					SendPSPermissionSynchronizePWASiteMessage(pSPermissionSyncState.StateUid, deltaIsCompleteNewState: false);
				}
				else
				{
					pSPermissionSyncState.DeletePermissionState(Guid.Empty);
				}
			}
			{
				foreach (Guid affectedProjectSite in pSPermissionSyncState.AffectedProjectSites)
				{
					if (!ShouldSyncProjectSite(affectedProjectSite))
					{
						_context.Error.SendTraceTag(22378627u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "SynchronizeProjectSites: Skipping project site sync for project ({0}) because site sync is disabled for this project", affectedProjectSite);
						pSPermissionSyncState.DeletePermissionState(affectedProjectSite);
					}
					else
					{
						SendPSPermissionSynchronizeProjectSiteMessage(pSPermissionSyncState.StateUid, affectedProjectSite);
					}
				}
				return;
			}
		}
		if (pSPermissionSyncState.GlobalPermissions.Any())
		{
			try
			{
				if (!ShouldSyncPWA)
				{
					_context.Error.SendTraceTag(1115776u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeProjectSites: Admin permission has been changed without synchronizing PWA; synchronizing PWA Admin group");
					ApplyGlobalPermissionState(_context, _sharepointHelper, pSPermissionSyncState, deltaIsCompleteNewState: false);
				}
			}
			catch
			{
				_context.Error.SendTraceTag(1115777u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Unexpected, "SynchronizeProjectSites: Unexpected error occurred during PWA synchronization");
				throw;
			}
			finally
			{
				pSPermissionSyncState.DeletePermissionState(Guid.Empty);
			}
		}
		foreach (Guid affectedProjectSite2 in pSPermissionSyncState.AffectedProjectSites)
		{
			try
			{
				if (!ShouldSyncProjectSite(affectedProjectSite2))
				{
					_context.Error.SendTraceTag(22378628u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "SynchronizeProjectSites: Skipping project site sync for project ({0}) because site sync is disabled for this project", affectedProjectSite2);
				}
				else
				{
					ApplyCategoryPermissionState(_context, _sharepointHelper, pSPermissionSyncState, affectedProjectSite2, ClearExistingPermissions);
				}
			}
			catch
			{
				_context.Error.SendTraceTag(811851u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Unexpected, "SynchronizeProjectSites: Unexpected error occurred during project site synchronization ({0})", affectedProjectSite2);
				throw;
			}
			finally
			{
				pSPermissionSyncState.DeletePermissionState(affectedProjectSite2);
			}
		}
	}

	protected void TruncateAffectedProjectSites(SPWeb pwaWeb, PSPermissionSyncState delta)
	{
		_context.Error.SendTraceTag(17666957u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SynchronizeProjectSites: Full Sync, removing all corresponding SPGroups for Project Sites");
		DataSet dsProjectWssSiteInfo = _context.Dal.Operational.Project.ReadAllProjectWssSiteInfo();
		foreach (Guid affectedProjectSite in delta.AffectedProjectSites)
		{
			if (!ShouldSyncProjectSite(affectedProjectSite))
			{
				_context.Error.SendTraceTag(22378629u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "SynchronizeProjectSites: Skipping TruncateAffectedProjectSites for project ({0}) because site sync is disabled for this project", affectedProjectSite);
			}
			else
			{
				TruncateSyncSensitiveGroups(SensitiveCategoryPermissions, affectedProjectSite, ExtractProjectSiteName(dsProjectWssSiteInfo, affectedProjectSite), pwaWeb, GetProjectParentSiteId(dsProjectWssSiteInfo, affectedProjectSite));
			}
		}
	}

	private string ExtractProjectSiteName(DataSet dsProjectWssSiteInfo, Guid projUid)
	{
		if (dsProjectWssSiteInfo == null)
		{
			return null;
		}
		DataRow dataRowForProject = GetDataRowForProject(dsProjectWssSiteInfo, projUid);
		string columnAsString = PSDataTable.GetColumnAsString(dataRowForProject, "WPROJ_STS_SUBWEB_NAME");
		if (!string.IsNullOrEmpty(columnAsString))
		{
			int num = columnAsString.LastIndexOf('/');
			return columnAsString.Substring(num + 1);
		}
		return null;
	}

	private Guid GetProjectParentSiteId(DataSet dsProjectWssSiteInfo, Guid projUid)
	{
		if (dsProjectWssSiteInfo == null)
		{
			throw new ArgumentNullException("dsProjectWssSiteInfo");
		}
		DataRow dataRowForProject = GetDataRowForProject(dsProjectWssSiteInfo, projUid);
		return dataRowForProject.Field<Guid>("WSTS_SERVER_UID");
	}

	private DataRow GetDataRowForProject(DataSet dsProjectWssSiteInfo, Guid projUid)
	{
		DataRow[] array = (from r in dsProjectWssSiteInfo.Tables[0].Rows.OfType<DataRow>()
			where PSDataTable.GetColumnAsGuid(r, "PROJ_UID") == projUid
			select r).ToArray();
		if (array.Length == 0)
		{
			ArgumentException ex = new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Searching for project ID '{0}' without valid data.", new object[1] { projUid }), "dsProjectWssSiteInfo");
			_context.Error.SendExceptionTag(5843161u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex);
			throw ex;
		}
		return array[0];
	}

	private PSPermissionSyncState ComputeGlobalPermissionDifferenceWithBaselineState()
	{
		Guid guid = (PSPermissionSyncState.IsEmpty(_affectedUserGlobalPermissionsBaseline) ? Guid.Empty : _affectedUserGlobalPermissionsBaseline.StateUid);
		_context.Error.SendTraceTag(811852u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ComputeGlobalPermissionDifferenceWithBaselineState: Baseline state ({0})", guid);
		guid = _context.Dal.Security.PSPermSyncComputeGlobalPermissionDifferenceWithBaselineState(guid);
		if (!(guid == Guid.Empty))
		{
			return new PSPermissionSyncState(_context, guid);
		}
		return null;
	}

	protected virtual PSPermissionSyncState ComputeCategoryPermissionDifference()
	{
		return ComputeCategoryPermissionDifferenceWithBaselineState();
	}

	private PSPermissionSyncState ComputeCategoryPermissionDifferenceWithBaselineState()
	{
		Guid guid = (PSPermissionSyncState.IsEmpty(_affectedUserCategoryPermissionsBaseline) ? Guid.Empty : _affectedUserCategoryPermissionsBaseline.StateUid);
		_context.Error.SendTraceTag(811853u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ComputeCategoryPermissionDifferenceWithBaselineState: Baseline state = {0}", guid);
		guid = ((!ApplyReaderCategoryPermissionDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.ProjectReaderPermissionKillSwitch_IsActivated) ? _context.Dal.Security.PSPermSyncComputeCategoryPermissionDifferenceWithBaselineState_Obsolete(guid) : _context.Dal.Security.PSPermSyncComputeCategoryPermissionDifferenceWithBaselineState3(guid));
		if (!(guid == Guid.Empty))
		{
			return new PSPermissionSyncState(_context, guid);
		}
		return null;
	}

	private static bool TryGetUserInfoFromPermissionState(IPlatformContext context, SPWeb web, PSPermissionSyncState.SyncStateRow s, out SPUserInfo userInfo)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		string empty2 = string.Empty;
		ResourceDataSet.ResourcesRow resourcesRow;
		if (dtResourceSummary == null || ((resourcesRow = dtResourceSummary.FindByRES_UID(s.ResUid)) == null && s.State == PSPermissionSyncState.RowState.Added))
		{
			context.Error.SendTraceTag(811854u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "TryGetUserInfoFromPermissionState: Resource information summary is uninitialized or stale; getting a new copy of it");
			dtResourceSummary = context.Dal.Resource.ReadUserListActive().Resources;
			resourcesRow = dtResourceSummary.FindByRES_UID(s.ResUid);
		}
		if (resourcesRow == null)
		{
			context.Error.SendTraceTag(811855u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "TryGetUserInfoFromPermissionState: Could not lookup user information from Project Server");
			userInfo = default(SPUserInfo);
			return false;
		}
		empty = resourcesRow.RES_NAME;
		empty2 = (resourcesRow.IsWRES_EMAILNull() ? string.Empty : resourcesRow.WRES_EMAIL);
		bool useClaimsAuthentication = web.Site.WebApplication.UseClaimsAuthentication;
		return SharePointSecurityHelper.TryGetSPUserInfo(s.LoginName, empty, empty2, useClaimsAuthentication, out userInfo);
	}

	private void ClearOffPeakSyncFlag()
	{
		if (Configurations.OffPeakSyncJobUID != Guid.Empty && ClearExistingPermissions)
		{
			new Admin(_context).SetPSPermModeOffPeakSyncJobId(Guid.Empty);
			_context.Error.SendTraceTag(1979909u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "ClearOffPeakSyncFlag: flag for project permission sync has been set to false");
		}
	}

	private void ClearExistingPermissionStates()
	{
		if (ProjectFilter != null && ProjectFilter.Count > 0)
		{
			_context.Error.SendTraceTag(7448205u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Clearing existing permission states for projects:{0}", string.Join(",", ProjectFilter));
			_context.Dal.Security.PSPermSyncDeleteAllPermissionStatesForProjects(ProjectFilter);
		}
		else
		{
			_context.Dal.Security.PSPermSyncDeleteAllPermissionStates();
		}
	}

	protected virtual void SendPreparePSPermissionSynchronizationMessage()
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		try
		{
			Guid guid = ((ClearExistingPermissions || PSPermissionSyncState.IsEmpty(_affectedUserGlobalPermissionsBaseline)) ? Guid.Empty : _affectedUserGlobalPermissionsBaseline.StateUid);
			Guid guid2 = ((ClearExistingPermissions || PSPermissionSyncState.IsEmpty(_affectedUserCategoryPermissionsBaseline)) ? Guid.Empty : _affectedUserCategoryPermissionsBaseline.StateUid);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.PreparePSPermissionSynchronization, QueueConstants.QueueMsgPriority.StandardPriority, PreparationCorrelationId, PreparationJobUid);
			queueSender.Send(new PreparePSPermissionSynchronizationMessage(guid, guid2, ShouldSyncPWA, ShouldSyncAnyProjectSites));
			queueSender.EndMessageGroup();
			_context.Error.SendTraceTag(833729u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "SendPreparePSPermissionSynchronizationMessage: Permission sync preparation job enqueued (globalBaseline={0}, categoryBaseline={1}, syncPWA={2}, syncProjectSites={3})", guid, guid2, ShouldSyncPWA, ShouldSyncAnyProjectSites);
		}
		catch (CorrelationBlockedException ex)
		{
			ULS.SendTraceTag(3445893u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "SendPreparePSPermissionSynchronizationMessage: Ran into a blocking correlation, {0}", ex);
		}
	}

	private void SendPSPermissionSynchronizePWASiteMessage(Guid deltaStateUid)
	{
		SendPSPermissionSynchronizePWASiteMessage(deltaStateUid, ClearExistingPermissions);
	}

	private void SendPSPermissionSynchronizePWASiteMessage(Guid deltaStateUid, bool deltaIsCompleteNewState)
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		try
		{
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.PSPermissionSynchronizePWASite, QueueConstants.QueueMsgPriority.StandardPriority, _context.PWAWebId);
			queueSender.Send(new PSPermissionSynchronizePWASiteMessage(deltaStateUid, deltaIsCompleteNewState));
			queueSender.EndMessageGroup();
			_context.Error.SendTraceTag(833731u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "SendPSPermissionSynchronizePWASiteMessage: PWA site sync job enqueued (deltaState={0})", deltaStateUid);
		}
		catch (CorrelationBlockedException ex)
		{
			ULS.SendTraceTag(3445894u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "SendPSPermissionSynchronizePWASiteMessage: Ran into a blocking correlation, {0}", ex);
		}
	}

	private void SendPSPermissionSynchronizeProjectSiteMessage(Guid deltaStateUid, Guid projUid)
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		try
		{
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.PSPermissionSynchronizeProjectSite, QueueConstants.QueueMsgPriority.LowPriority, projUid, useDerivedCorrelation: true);
			queueSender.Send(new PSPermissionSynchronizeProjectSiteMessage(deltaStateUid, projUid, ClearExistingPermissions));
			queueSender.EndMessageGroup();
			_context.Error.SendTraceTag(833733u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "SendPSPermissionSynchronizeProjectSiteMessage: Project site sync job enqueued (deltaState={0}, projUid={1})", deltaStateUid, projUid);
		}
		catch (CorrelationBlockedException ex)
		{
			ULS.SendTraceTag(3445895u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "SendPSPermissionSynchronizeProjectSiteMessage: Ran into a blocking correlation, {0}", ex);
		}
	}

	public static bool ComparePSPermissionSyncSettings(Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings settings, Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings mask)
	{
		return 0 == (settings & (Microsoft.Office.Project.Server.Library.Admin.UserSyncSettings.DisableAll | mask));
	}
}
