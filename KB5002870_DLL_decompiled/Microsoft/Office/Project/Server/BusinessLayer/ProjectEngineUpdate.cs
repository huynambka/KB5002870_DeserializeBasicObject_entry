using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.Text;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectEngineUpdate
{
	private const int UPDATE_PROJECT_MAX_TRY = 3;

	private IPlatformContext _context;

	private Guid _projectUid;

	private ProjectDataSet _dataset;

	private Guid _sessionUid;

	private bool _inVisibilitySyncMode;

	private bool _skipPostSSPUpdate;

	private PSError _psError;

	private string _sessionIdToken = string.Empty;

	private IPCSPipe _pipe;

	private PcsWorkerInfo _workerInfo;

	private ServerEventManager _sem;

	private ProjectOptions _projOptions;

	private Action<ProjectDataSet> _fireUpdating;

	private Action<ProjectDataSet> _fireUpdated;

	private Action<Guid[], string> _fireDeleting;

	private Action<Guid[]> _fireDeleted;

	private Action<ProjectDataSet> _fireAdding;

	private Action<ProjectDataSet> _fireAdded;

	private bool _ignoreErrors;

	private int _changeNumber;

	private Project.LocalCustomFieldDefinitionRetriever _localCustomFieldsDefinitionRetreiver;

	private Dictionary<int, BaseValue> _updateProjCF = new Dictionary<int, BaseValue>();

	private Dictionary<Guid, Dictionary<int, BaseValue>> _updateTaskCF = new Dictionary<Guid, Dictionary<int, BaseValue>>();

	private Dictionary<Guid, Dictionary<int, BaseValue>> _updateResCF = new Dictionary<Guid, Dictionary<int, BaseValue>>();

	private Dictionary<Guid, Dictionary<int, BaseValue>> _updateAssnCF = new Dictionary<Guid, Dictionary<int, BaseValue>>();

	private Lazy<HashSet<Guid>> _unsupportedProjectCFUids;

	private Lazy<CustomFieldDataSet> _customFields;

	internal static ProjectDataSet _unmodifiedProjectDataSet = new ProjectDataSet();

	private static string[] _taskColumnsToSkipUpdate = new string[29]
	{
		"PROJ_UID", "TASK_UID", "TASK_PARENT_UID", "TASK_IS_MANUAL", "AddPosition", "AddAfterTaskUID", "TASK_DUR", "TASK_DUR_TXT", "TASK_DUR_FMT", "TASK_SCHED_DUR",
		"TASK_ACT_DUR", "TASK_REM_DUR", "TASK_PCT_COMP", "TASK_START_DATE", "TASK_START_TXT", "TASK_FINISH_DATE", "TASK_FINISH_TXT", "TASK_OUTLINE_LEVEL", "TASK_PCT_WORK_COMP", "DurationType",
		"TASK_PUBLISHED_UID", "TASK_ACT_COST", "TASK_TYPE", "TASK_IS_EFFORT_DRIVEN", "TASK_CONSTRAINT_TYPE", "TASK_CONSTRAINT_DATE", "TASK_LEVELING_DELAY", "TASK_LEVELING_ADJUSTS_ASSN", "TASK_HAS_LINKED_FIELDS"
	};

	private static string[] _resColumnsToSkipGeneral = new string[4] { "PROJ_UID", "RES_UID", "RES_TYPE", "RES_HAS_LINKED_FIELDS" };

	private static string[] _resColumnsToSkipWork = new string[1] { "RES_MATERIAL_LABEL" };

	private static string[] _resColumnsToSkipMaterial = new string[3] { "RES_MAX_UNITS", "RES_OVT_RATE", "RES_CAN_LEVEL" };

	private static string[] _resColumnsToSkipCost = new string[6] { "RES_MAX_UNITS", "RES_STD_RATE", "RES_OVT_RATE", "RES_COST_PER_USE", "RES_MATERIAL_LABEL", "RES_CAN_LEVEL" };

	private static string[] _assnColumnsToSkipGeneral = new string[20]
	{
		"PROJ_UID", "ASSN_UID", "TASK_UID", "RES_UID", "WASSN_LOCKDOWN_BY_MANAGER", "RES_TYPE", "ASSN_RES_TYPE", "ASSN_OTHER_TYPE", "WRES_UID_MANAGER", "TASK_IS_SUMMARY",
		"WASSN_UPDATE_TRACKING_MODE", "ASSN_BOOKING_TYPE", "ASSN_HAS_LINKED_FIELDS", "ASSN_ACT_OVT_COST", "ASSN_REM_OVT_COST", "ASSN_BUDGET_COST", "ASSN_BUDGET_WORK", "ASSN_UNITS", "ASSN_WORK_CONTOUR", "ASSN_MATERIAL_RATE_FMT"
	};

	private static string[] _assnColumnsToSkipCostResource = new string[7] { "ASSN_DEMAND_REQ", "ASSN_WORK", "ASSN_REM_WORK", "ASSN_REG_WORK", "ASSN_ACT_WORK", "ASSN_ACT_OVT_WORK", "ASSN_REM_OVT_WORK" };

	private static string[] _assnColumnsToSkipGenericResource = new string[1] { "ASSN_DEMAND_REQ" };

	private static string[] _assnColumnsToSkipBudgetResource = new string[9] { "ASSN_COST", "ASSN_ACT_COST", "ASSN_REM_COST", "ASSN_DEMAND_REQ", "ASSN_WORK", "ASSN_ACT_WORK", "ASSN_REM_WORK", "ASSN_ACT_OVT_WORK", "ASSN_REM_OVT_WORK" };

	private static string[] _assnColumnsToSkipInactiveTask = new string[5] { "ASSN_ACT_COST", "ASSN_ACT_WORK", "ASSN_ACT_OVT_WORK", "ASSN_REM_OVT_WORK", "ASSN_PCT_WORK_COMPLETE" };

	private ProjectEngineUpdate()
	{
	}

	internal ProjectEngineUpdate(IPlatformContext context, string sessionIdToken, IPCSPipe pipe, PcsWorkerInfo workerInfo, ProjectDataSet dataset, Guid sessionUid, bool inVisibilitySyncMode, bool skipEventHandlers, bool skipPostSSPUpdate, PSError psError)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (string.IsNullOrEmpty(sessionIdToken))
		{
			throw new ArgumentException("Invalid sessionIdToken", "sessionIdToken");
		}
		if (pipe == null)
		{
			throw new ArgumentNullException("pipe");
		}
		if (workerInfo == null)
		{
			throw new ArgumentNullException("workerInfo");
		}
		if (dataset == null)
		{
			throw new ArgumentNullException("dataset");
		}
		if (sessionUid == Guid.Empty)
		{
			throw new ArgumentException("Invalid sessionUid", "sessionUid");
		}
		if (psError == null)
		{
			throw new ArgumentNullException("psError");
		}
		_context = context;
		_sessionIdToken = sessionIdToken;
		_pipe = pipe;
		_workerInfo = workerInfo;
		_dataset = dataset;
		_sessionUid = sessionUid;
		_inVisibilitySyncMode = inVisibilitySyncMode;
		_skipPostSSPUpdate = skipPostSSPUpdate;
		_psError = psError;
		_projectUid = _workerInfo.ProjGuid;
		_projOptions = _workerInfo.ProjectOptions;
		InitializeEventHandlers(skipEventHandlers);
		InitializeCustomFieldInfo();
		_localCustomFieldsDefinitionRetreiver = new Project.LocalCustomFieldDefinitionRetriever(_context, _projectUid);
		if (Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ProjectEngineUpdateThrowOnError))
		{
			_ignoreErrors = false;
			_psError.SendTraceTag(17077087u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectServer_ProjectEngineUpdateThrowOnError is turned on, will not ignore errors from worker.");
		}
		else
		{
			_ignoreErrors = true;
			_psError.SendTraceTag(17077088u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectServer_ProjectEngineUpdateThrowOnError is turned off, will ignore errors from worker - it will just be logged.");
		}
	}

	private void InitializeEventHandlers(bool skipEventHandlers)
	{
		string projectName = (from r in _dataset.Project.OfType<ProjectDataSet.ProjectRow>()
			select (!r.IsPROJ_NAMENull()) ? r.PROJ_NAME : null).FirstOrDefault() ?? string.Empty;
		if (!skipEventHandlers)
		{
			_sem = ServerEventManager.GetServerEventManager(_context);
			_fireUpdating = delegate(ProjectDataSet dataset)
			{
				ProjectPreEventArgs e = new ProjectPreEventArgs
				{
					ProjectName = projectName,
					ProjectGuid = _projectUid,
					ProjectDataSet = dataset
				};
				e = _sem.Project.FireUpdating(_context, e);
				if (e != null && e.Cancel)
				{
					throw new DeniedByEventHandlerException("Updating entities denied by event handler");
				}
			};
			_fireUpdated = delegate(ProjectDataSet dataset)
			{
				ProjectPostUpdatedEventArgs e = new ProjectPostUpdatedEventArgs
				{
					ProjectName = projectName,
					ProjectGuid = _projectUid,
					ProjectDataSet = dataset
				};
				_sem.Project.FireUpdated(_context, e);
			};
			_fireDeleting = delegate(Guid[] entities, string type)
			{
				ProjectPreEntitiesDeletingEventArgs e = new ProjectPreEntitiesDeletingEventArgs
				{
					ProjectName = projectName,
					ProjectGuid = _projectUid,
					Entities = entities
				};
				e = _sem.Project.FireEntitiesDeleting(_context, e);
				if (e != null && e.Cancel)
				{
					string errorMessage = string.Format(CultureInfo.InvariantCulture, "Deleting {0} entities denied by event handler - {1}", new object[2]
					{
						type,
						string.Join(",", entities)
					});
					throw new DeniedByEventHandlerException(errorMessage);
				}
			};
			_fireDeleted = delegate(Guid[] entities)
			{
				ProjectPostEntitiesDeletedEventArgs e = new ProjectPostEntitiesDeletedEventArgs
				{
					ProjectName = projectName,
					ProjectGuid = _projectUid,
					Entities = entities
				};
				_sem.Project.FireEntitiesDeleted(_context, e);
			};
			_fireAdding = delegate(ProjectDataSet dataset)
			{
				ProjectPreEventArgs e = new ProjectPreEventArgs
				{
					ProjectName = projectName,
					ProjectGuid = _projectUid,
					ProjectDataSet = dataset
				};
				e = _sem.Project.FireAdding(_context, e);
				if (e != null && e.Cancel)
				{
					throw new DeniedByEventHandlerException("Adding entities denied by event handler");
				}
			};
			_fireAdded = delegate(ProjectDataSet dataset)
			{
				ProjectPostUpdatedEventArgs e = new ProjectPostUpdatedEventArgs
				{
					ProjectName = projectName,
					ProjectGuid = _projectUid,
					ProjectDataSet = dataset
				};
				_sem.Project.FireAdded(_context, e);
			};
		}
		if (skipEventHandlers || _sem == null || _sem.Project == null)
		{
			_fireUpdating = delegate
			{
			};
			_fireUpdated = delegate
			{
			};
			_fireDeleting = delegate
			{
			};
			_fireDeleted = delegate
			{
			};
			_fireAdding = delegate
			{
			};
			_fireAdded = delegate
			{
			};
		}
	}

	private void InitializeCustomFieldInfo()
	{
		_customFields = new Lazy<CustomFieldDataSet>(() => _context.Dal.CustomField.ReadAllCustomFields());
		_unsupportedProjectCFUids = new Lazy<HashSet<Guid>>(delegate
		{
			CustomFieldDataSet value = _customFields.Value;
			return (from cf in value.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
				where (!cf.IsMD_PROP_IS_WORKFLOW_CONTROLLEDNull() && cf.MD_PROP_IS_WORKFLOW_CONTROLLED) || (!cf.IsMD_PROP_IS_MULTILINE_TEXTNull() && cf.MD_PROP_IS_MULTILINE_TEXT)
				select cf).ToSet((CustomFieldDataSet.CustomFieldsRow cf) => cf.MD_PROP_UID);
		});
	}

	internal void HandleUpdate(ref ProjectDataSet sspChanges)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		_psError.SendTraceTag(17077089u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Starting ProjectEngineUpdate.UpdateProject");
		if (!_dataset.HasChanges())
		{
			_psError.SendTraceTag(17077090u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Leaving ProjectEngineUpdate.UpdateProject - dataset does not have changes");
			return;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "ProjectEngineUpdate.UpdateProject _projectUid={0} _sessionUid={1} _inVisibilitySyncMode={2}", new object[3] { _projectUid, _sessionUid, _inVisibilitySyncMode });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (!HandleProjectUpdates())
			{
				throw new ProjectEngineUpdateException("Failed to update project level changes");
			}
			if (!HandleDeletes())
			{
				throw new ProjectEngineUpdateException("Failed to delete entities from project");
			}
			if (_inVisibilitySyncMode && !HandleHierarchySync())
			{
				throw new ProjectEngineUpdateException("Failed to sync hierarchy");
			}
			if (!HandleAdds())
			{
				throw new ProjectEngineUpdateException("Failed to add entities");
			}
			if (!HandleModified())
			{
				throw new ProjectEngineUpdateException("Failed to update existing entities");
			}
			if (!HandleCustomFields())
			{
				throw new ProjectEngineUpdateException("Failed to update custom fields");
			}
			if (!_skipPostSSPUpdate && !HandleSSPUpdates(ref sspChanges))
			{
				throw new ProjectEngineUpdateException("Failed to handle SSP updates");
			}
			_psError.SendTraceTag(17077091u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Leaving ProjectEngineUpdate.UpdateProject");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool HandleProjectUpdates()
	{
		if (!(_dataset.GetChanges(DataRowState.Modified) is ProjectDataSet changeData))
		{
			return true;
		}
		return HandleProjModified(changeData);
	}

	private static bool DoesSessionAlreadyExist(IPlatformContext context, CalcServiceProxy proxy, Guid projectUid)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope("ProjectEngineUpdate.CheckForExistingSession");
		try
		{
			string projectActiveSession = proxy.GetProjectActiveSession(projectUid);
			if (string.IsNullOrEmpty(projectActiveSession))
			{
				return false;
			}
			PcsSessionInfo pcsSessionInfo = new PcsSessionInfo(projectActiveSession);
			Guid serverUid = pcsSessionInfo.ServerUid;
			SPServer val2 = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)[serverUid];
			PsiServiceInstance psiServiceInstance = (((SPPersistedObject)(object)val2 == (SPPersistedObject)null) ? null : ((SPPersistedObjectCollection<SPServiceInstance>)(object)val2.ServiceInstances).GetValue<PsiServiceInstance>());
			if ((SPPersistedObject)(object)psiServiceInstance == (SPPersistedObject)null || (int)((SPPersistedObject)psiServiceInstance).Status != 0)
			{
				context.Error.SendTraceTag(17077120u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "The server ({0}) which the worker session is supposed to be running does not exist or not online. Removing the worker session ({1}) for project {2} from the database.", serverUid, projectActiveSession, projectUid);
				context.Dal.Operational.Project.RemovePcsWorker(projectUid);
				context.Error.SendTraceTag(17077121u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Session removed from the database.");
				return false;
			}
			context.Error.SendTraceTag(17077122u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Session exists and the server is online, checking if the session {0} is really valid from server {1}.", projectActiveSession, serverUid);
			using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(context, serverUid);
			if (calcServiceProxy.ClearSessionIfInactive(projectActiveSession))
			{
				context.Error.SendTraceTag(17077123u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Session exists and the server is online, but it was not a valid session, cleared.");
				return false;
			}
			context.Error.SendTraceTag(17077124u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Session exists and the server is online and worker exists.");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return true;
	}

	private bool HandleDeletes()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		if (!(_dataset.GetChanges(DataRowState.Deleted) is ProjectDataSet delData))
		{
			return true;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "ProjectEngineUpdate.HandleProject processing deletes through PCS session: _projectUid = {0}, _sessionIdToken = {1}", new object[2] { _projectUid, _sessionIdToken });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (!HandleLinkDeletes(delData))
			{
				return false;
			}
			if (!HandleAssnDeletes(delData))
			{
				return false;
			}
			if (!HandleResDeletes(delData))
			{
				return false;
			}
			if (!_inVisibilitySyncMode && !HandleTaskDeletes(delData))
			{
				return false;
			}
			if (!HandleProjCFDeletes(delData))
			{
				return false;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return true;
	}

	private bool HandleAssnDeletes(ProjectDataSet delData)
	{
		Guid[] array = (from r in delData.Assignment.OfType<ProjectDataSet.AssignmentRow>()
			select (Guid)r["ASSN_UID", DataRowVersion.Original]).ToArray();
		if (array.Any())
		{
			_psError.SendTraceTag(18121632u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleAssnDeletes : assnIds = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", array), _sessionIdToken);
			_fireDeleting(array, "assignment");
			Guid[] array2 = array;
			foreach (Guid guid in array2)
			{
				DeleteEntityValue baseValue = new DeleteEntityValue(EntityType.Assignment, guid);
				ApplyChange(EntityType.Assignment, guid, new OperationChange(baseValue), ++_changeNumber);
			}
			_fireDeleted(array);
		}
		HashSet<Guid> delAssnSet = array.ToSet();
		IEnumerable<Tuple<Guid, int>> enumerable = from r in delData.AssignmentCustomFields.OfType<ProjectDataSet.AssignmentCustomFieldsRow>()
			where (Guid)r["PROJ_UID", DataRowVersion.Original] == _projectUid && !delAssnSet.Contains((Guid)r["ASSN_UID", DataRowVersion.Original])
			select Tuple.Create((Guid)r["ASSN_UID", DataRowVersion.Original], (int)r["MD_PROP_ID", DataRowVersion.Original]);
		foreach (Tuple<Guid, int> item in enumerable)
		{
			ApplyChange(EntityType.Assignment, item.Item1, new BatchDataChange((uint)item.Item2, null), ++_changeNumber);
		}
		return true;
	}

	private bool HandleResDeletes(ProjectDataSet delData)
	{
		Guid[] array = (from r in delData.ProjectResource.OfType<ProjectDataSet.ProjectResourceRow>()
			where !(bool)r["RES_IS_ENTERPRISE_RESOURCE", DataRowVersion.Original]
			select (Guid)r["RES_UID", DataRowVersion.Original]).ToArray();
		if (array.Any())
		{
			_psError.SendTraceTag(17077125u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleResDeletes : resIds = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", array), _sessionIdToken);
			_fireDeleting(array, "resource");
			Guid[] array2 = array;
			foreach (Guid guid in array2)
			{
				DeleteEntityValue baseValue = new DeleteEntityValue(EntityType.Resource, guid);
				ApplyChange(EntityType.Resource, guid, new OperationChange(baseValue), ++_changeNumber);
			}
			_fireDeleted(array);
		}
		HashSet<Guid> delResSet = array.ToSet();
		IEnumerable<Tuple<Guid, int>> enumerable = from r in delData.ProjectResourceCustomFields.OfType<ProjectDataSet.ProjectResourceCustomFieldsRow>()
			where (Guid)r["PROJ_UID", DataRowVersion.Original] == _projectUid && !delResSet.Contains((Guid)r["RES_UID", DataRowVersion.Original])
			select Tuple.Create((Guid)r["RES_UID", DataRowVersion.Original], (int)r["MD_PROP_ID", DataRowVersion.Original]);
		foreach (Tuple<Guid, int> item in enumerable)
		{
			ApplyChange(EntityType.Resource, item.Item1, new BatchDataChange((uint)item.Item2, null), ++_changeNumber);
		}
		return true;
	}

	private bool HandleTaskDeletes(ProjectDataSet delData)
	{
		Guid[] array = (from r in delData.Task.OfType<ProjectDataSet.TaskRow>()
			select (Guid)r["TASK_UID", DataRowVersion.Original]).ToArray();
		if (array.Any())
		{
			_psError.SendTraceTag(17077126u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleTaskDeletes : taskIds = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", array), _sessionIdToken);
			_fireDeleting(array, "task");
			Guid[] array2 = array;
			foreach (Guid guid in array2)
			{
				DeleteEntityValue baseValue = new DeleteEntityValue(EntityType.Task, guid);
				ApplyChange(EntityType.Task, guid, new OperationChange(baseValue), ++_changeNumber);
			}
			_fireDeleted(array);
		}
		HashSet<Guid> delTaskSet = array.ToSet();
		IEnumerable<Tuple<Guid, int>> enumerable = from r in delData.TaskCustomFields.OfType<ProjectDataSet.TaskCustomFieldsRow>()
			where (Guid)r["PROJ_UID", DataRowVersion.Original] == _projectUid && !delTaskSet.Contains((Guid)r["TASK_UID", DataRowVersion.Original])
			select Tuple.Create((Guid)r["TASK_UID", DataRowVersion.Original], (int)r["MD_PROP_ID", DataRowVersion.Original]);
		foreach (Tuple<Guid, int> item in enumerable)
		{
			ApplyChange(EntityType.Task, item.Item1, new BatchDataChange((uint)item.Item2, null), ++_changeNumber);
		}
		return true;
	}

	private bool HandleLinkDeletes(ProjectDataSet delData)
	{
		Guid[] array = (from r in delData.Dependency.OfType<ProjectDataSet.DependencyRow>()
			select (Guid)r["LINK_UID", DataRowVersion.Original]).ToArray();
		if (array.Any())
		{
			_psError.SendTraceTag(17077127u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleLinkDeletes : linkIds = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", array), _sessionIdToken);
			_fireDeleting(array, "link");
			Guid[] array2 = array;
			foreach (Guid linkId in array2)
			{
				DeleteLink(linkId);
			}
			_fireDeleted(array);
		}
		return true;
	}

	private void DeleteLink(Guid linkId)
	{
		DeleteEntityValue baseValue = new DeleteEntityValue(EntityType.Constraint, linkId);
		ApplyChange(EntityType.Constraint, linkId, new OperationChange(baseValue), ++_changeNumber);
	}

	private bool HandleProjCFDeletes(ProjectDataSet delData)
	{
		IEnumerable<int> enumerable = (from r in delData.ProjectCustomFields.OfType<ProjectDataSet.ProjectCustomFieldsRow>()
			where (Guid)r["PROJ_UID", DataRowVersion.Original] == _projectUid && !IsUnsupportedProjectCF((Guid)r["MD_PROP_UID", DataRowVersion.Original])
			select (int)r["MD_PROP_ID", DataRowVersion.Original]).Distinct();
		if (enumerable.Any())
		{
			_psError.SendTraceTag(18121633u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleProjCFDeletes : PIDs = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", enumerable), _sessionIdToken);
			Dictionary<int, BaseValue> dictionary = new Dictionary<int, BaseValue>();
			foreach (int item in enumerable)
			{
				dictionary[item] = null;
			}
			ApplyCFChanges(EntityType.Project, _projectUid, dictionary, ++_changeNumber);
		}
		return true;
	}

	private bool HandleHierarchySync()
	{
		if (!_dataset.Tables.Contains("WssSyncHierarchy"))
		{
			return true;
		}
		DataTable dataTable = _dataset.Tables["WssSyncHierarchy"];
		List<Guid> list = new List<Guid>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			list.Add(dataTable.Rows[i].GetValue<Guid>("TASK_UID"));
			list2.Add(dataTable.Rows[i].GetValue<int>("TASK_OUTLINE_LEVEL"));
		}
		CalcServiceManager.SyncTaskHierarchy(_pipe, new TaskHierarchyInfo(list, list2, _dataset.Project[0].ProjectOwnerID), ++_changeNumber, _psError);
		return true;
	}

	private bool HandleAdds()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		if (!(_dataset.GetChanges(DataRowState.Added) is ProjectDataSet projectDataSet))
		{
			return true;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "ProjectEngineUpdate.HandleProject processing adds through PCS session: _projectUid = {0}, _sessionIdToken = {1}", new object[2] { _projectUid, _sessionIdToken });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			_fireAdding(projectDataSet);
			if (!HandleProjCFUpdates(projectDataSet))
			{
				return false;
			}
			if (!HandleTaskAdds(projectDataSet))
			{
				return false;
			}
			if (!HandleLinkAdds(projectDataSet))
			{
				return false;
			}
			if (!HandleResUpdates(projectDataSet))
			{
				return false;
			}
			if (!HandleAssnUpdates(projectDataSet))
			{
				return false;
			}
			if (!HandleTaskUpdatesForAddedRows(projectDataSet))
			{
				return false;
			}
			_fireAdded(projectDataSet);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return true;
	}

	private bool IsUnsupportedProjectCF(Guid cfGuid)
	{
		return _unsupportedProjectCFUids.Value.Contains(cfGuid);
	}

	private bool HandleProjCFUpdates(ProjectDataSet updateData)
	{
		IEnumerable<ProjectDataSet.ProjectCustomFieldsRow> enumerable = from r in updateData.ProjectCustomFields.OfType<ProjectDataSet.ProjectCustomFieldsRow>()
			where r.PROJ_UID == _projectUid && !IsUnsupportedProjectCF(r.MD_PROP_UID) && r.RowState != DataRowState.Added
			select r;
		if (enumerable.Any())
		{
			IEnumerable<Guid> values = enumerable.Select((ProjectDataSet.ProjectCustomFieldsRow p) => p.MD_PROP_UID);
			_psError.SendTraceTag(18121634u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleProjCFUpdates : MD_PROP_UIDs = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", values), _sessionIdToken);
			foreach (ProjectDataSet.ProjectCustomFieldsRow item in enumerable)
			{
				UpdateCustomFieldBaseValue(EntityType.Project, _projectUid, item, _updateProjCF);
			}
		}
		return true;
	}

	private bool HandleSSPUpdates(ref ProjectDataSet sspChanges)
	{
		if (!(_dataset.GetChanges(DataRowState.Added | DataRowState.Deleted | DataRowState.Modified) is ProjectDataSet projectDataSet))
		{
			return true;
		}
		IEnumerable<DataRow> first = from r in projectDataSet.Project.OfType<ProjectDataSet.ProjectRow>()
			where r.RowState == DataRowState.Modified && r.PROJ_UID == _projectUid
			select r;
		IEnumerable<ProjectDataSet.ProjectCustomFieldsRow> enumerable = (from r in projectDataSet.ProjectCustomFields.OfType<ProjectDataSet.ProjectCustomFieldsRow>()
			where r.RowState == DataRowState.Added && r.PROJ_UID == _projectUid
			select r).Distinct();
		_psError.SendTraceTag(18170645u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleSSPUpdates: Project {0} has {1} custom field Adds", _projectUid, enumerable.Count());
		IEnumerable<ProjectDataSet.ProjectCustomFieldsRow> enumerable2 = null;
		if (_unsupportedProjectCFUids.Value.Any())
		{
			_psError.SendTraceTag(6624732u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleSSPUpdates: Number of workflow controlled (or multiline text) custom fields : {0}", _unsupportedProjectCFUids.Value.Count);
			enumerable2 = projectDataSet.ProjectCustomFields.OfType<ProjectDataSet.ProjectCustomFieldsRow>().Where(delegate(ProjectDataSet.ProjectCustomFieldsRow r)
			{
				if (r.RowState != DataRowState.Deleted)
				{
					if (r.PROJ_UID == _projectUid)
					{
						return IsUnsupportedProjectCF(r.MD_PROP_UID);
					}
					return false;
				}
				return (Guid)r["PROJ_UID", DataRowVersion.Original] == _projectUid && IsUnsupportedProjectCF((Guid)r["MD_PROP_UID", DataRowVersion.Original]);
			}).Distinct();
			_psError.SendTraceTag(6624733u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleSSPUpdates: Project {0} has {1} workflow controlled (or multiline text) custom field updates", _projectUid, enumerable2.Count());
		}
		IEnumerable<DataRow> enumerable3 = ((enumerable2 == null) ? first.Union(enumerable) : first.Concat(enumerable2).Union(enumerable));
		if (enumerable3.Any())
		{
			bool flag = false;
			List<DataRow> list = new List<DataRow>();
			foreach (DataRow item in enumerable3)
			{
				bool flag2 = false;
				if (item is ProjectDataSet.ProjectCustomFieldsRow)
				{
					try
					{
						if (item.RowState != DataRowState.Modified)
						{
							flag = true;
							flag2 = true;
						}
					}
					catch (Exception ex)
					{
						_psError.SendTraceTag(6624734u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "ProjectEngineUpdate.HandleSSPUpdates: Encountered an exception when trying to add a workflow controlled CF to the list of fields to be updated. Exception is {0}", ex);
						throw;
					}
				}
				if (!flag2 && item.RowState == DataRowState.Modified)
				{
					foreach (DataColumn column in item.Table.Columns)
					{
						if (column.ColumnName == "PROJ_INFO_START_DATE" || column.ColumnName == "PROJ_INFO_FINISH_DATE")
						{
							item[column.ColumnName] = DBNull.Value;
						}
						else if (PSUtility.IsColumnChanged(item, column))
						{
							flag = true;
							flag2 = true;
						}
					}
				}
				if (!flag2 && item is ProjectDataSet.ProjectCustomFieldsRow)
				{
					list.Add(item);
				}
			}
			if (flag)
			{
				IEnumerable<ProjectDataSet.ProjectCustomFieldsRow> collection = projectDataSet.ProjectCustomFields.OfType<ProjectDataSet.ProjectCustomFieldsRow>().Where(delegate(ProjectDataSet.ProjectCustomFieldsRow r)
				{
					if (r.RowState != DataRowState.Deleted)
					{
						if (r.PROJ_UID == _projectUid && !IsUnsupportedProjectCF(r.MD_PROP_UID))
						{
							return r.RowState != DataRowState.Added;
						}
						return false;
					}
					return (Guid)r["PROJ_UID", DataRowVersion.Original] == _projectUid && !IsUnsupportedProjectCF((Guid)r["MD_PROP_UID", DataRowVersion.Original]);
				}).Distinct();
				list.AddRange(collection);
				list.ForEach(delegate(DataRow row)
				{
					row.RejectChanges();
				});
				sspChanges = projectDataSet;
			}
		}
		return true;
	}

	private static TResult GetEntityDataValue<TResult>(Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData entityData) where TResult : BaseValue
	{
		return entityData.values.OfType<TResult>().SingleOrDefault();
	}

	private Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData> GetWorkerTaskData()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "ProjectEngineUpdate.HandleProject reading task data from PCS session: _projectUid = {0}, _sessionIdToken = {1}", new object[2] { _projectUid, _sessionIdToken });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			GetProjectDataInfo getProjectDataInfo = new GetProjectDataInfo();
			GetProjectTableDataInfo item = new GetProjectTableDataInfo(new uint[3] { 188743929u, 188744831u, 188744959u }, EntityType.Task, null, setView: false);
			getProjectDataInfo.data.Add(item);
			ProjectData projectData = CalcServiceManager.ReadProjectData(_pipe, getProjectDataInfo, _psError);
			return projectData.data.SingleOrDefault((ProjectTableData x) => x.tableType == PCSTableType.TaskTable)?.data.ToDictionary((Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData e) => e.row);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData> GetWorkerResourceData()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "ProjectEngineUpdate.HandleProject reading resource data from PCS session: _projectUid = {0}, _sessionIdToken = {1}", new object[2] { _projectUid, _sessionIdToken });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			GetProjectDataInfo getProjectDataInfo = new GetProjectDataInfo();
			GetProjectTableDataInfo item = new GetProjectTableDataInfo(new uint[4] { 205521194u, 205521582u, 205521631u, 205521648u }, EntityType.Resource, null, setView: false);
			getProjectDataInfo.data.Add(item);
			ProjectData projectData = CalcServiceManager.ReadProjectData(_pipe, getProjectDataInfo, _psError);
			return projectData.data.SingleOrDefault((ProjectTableData x) => x.tableType == PCSTableType.ResourceTable)?.data.ToDictionary((Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData e) => e.row);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static Guid GetSummaryTaskId(Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData> workerTaskData)
	{
		if (workerTaskData != null)
		{
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData entityData = workerTaskData.Values.SingleOrDefault(delegate(Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData entityData2)
			{
				GuidValue entityDataValue = GetEntityDataValue<GuidValue>(entityData2);
				return entityDataValue != null && entityDataValue.data == entityData2.row;
			});
			if (entityData != null)
			{
				return entityData.row;
			}
		}
		return default(Guid);
	}

	private bool HandleTaskAdds(ProjectDataSet addData)
	{
		IEnumerable<ProjectDataSet.TaskRow> enumerable = from r in addData.Task.OfType<ProjectDataSet.TaskRow>()
			where r.IsTASK_PARENT_UIDNull() || r.TASK_PARENT_UID != r.TASK_UID
			select r;
		if (enumerable.Any())
		{
			IEnumerable<Guid> values = enumerable.Select((ProjectDataSet.TaskRow t) => t.TASK_UID);
			_psError.SendTraceTag(18121635u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleTaskAdds : TASK_UIDs = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", values), _sessionIdToken);
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			int num = 0;
			Guid empty = Guid.Empty;
			Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
			Lazy<Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData>> workerTaskData = new Lazy<Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData>>(() => GetWorkerTaskData());
			Lazy<Guid> lazy = new Lazy<Guid>(() => GetSummaryTaskId(workerTaskData.Value));
			foreach (ProjectDataSet.TaskRow item in enumerable)
			{
				Guid guid3 = ((item.IsTASK_PARENT_UIDNull() || item.TASK_PARENT_UID == item.TASK_UID) ? Guid.Empty : item.TASK_PARENT_UID);
				int value = (item.IsTASK_OUTLINE_LEVELNull() ? 1 : item.TASK_OUTLINE_LEVEL);
				if (guid3 != Guid.Empty)
				{
					Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData value2;
					if (dictionary.TryGetValue(guid3, out value))
					{
						value++;
					}
					else if (workerTaskData.Value != null && workerTaskData.Value.TryGetValue(guid3, out value2))
					{
						LongValue entityDataValue = GetEntityDataValue<LongValue>(value2);
						if (entityDataValue != null)
						{
							value = (int)entityDataValue.data;
							dictionary.Add(guid3, value);
							value++;
						}
					}
				}
				else if (value == num + 1 && guid != Guid.Empty)
				{
					guid3 = guid;
				}
				dictionary.Add(item.TASK_UID, value);
				int num2 = item.GetValue<int?>("AddPosition") ?? 1;
				Guid taskAfterGuid = Guid.Empty;
				switch (num2)
				{
				case 0:
					taskAfterGuid = lazy.Value;
					break;
				default:
					taskAfterGuid = ((!item.IsAddAfterTaskUIDNull() && num2 == 1) ? item.AddAfterTaskUID : ((guid3 == guid2) ? guid : guid3));
					break;
				case 2:
					break;
				}
				guid2 = guid3;
				guid = item.TASK_UID;
				num = value;
				CreateTaskValue baseValue = new CreateTaskValue(managerUid: (!item.IsStatusManagerNull() && !(item.StatusManager == Guid.Empty)) ? item.StatusManager : _context.ResId, newTaskGuid: item.TASK_UID, taskAfterGuid: taskAfterGuid, outlineLevel: value);
				ApplyChange(EntityType.Task, item.TASK_UID, new OperationChange(baseValue), ++_changeNumber);
				HandleAddedTaskColumnUpdate(item, lateUpdateColumns: false);
			}
		}
		return true;
	}

	private bool HandleTaskUpdatesForAddedRows(ProjectDataSet addData)
	{
		IEnumerable<ProjectDataSet.TaskRow> enumerable = from r in addData.Task.OfType<ProjectDataSet.TaskRow>()
			where r.IsTASK_PARENT_UIDNull() || r.TASK_PARENT_UID != r.TASK_UID
			select r;
		if (enumerable.Any())
		{
			IEnumerable<Guid> values = enumerable.Select((ProjectDataSet.TaskRow t) => t.TASK_UID);
			_psError.SendTraceTag(18121664u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleTaskUpdatesForAddedRows : TASK_UIDs = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", values), _sessionIdToken);
			foreach (ProjectDataSet.TaskRow item in enumerable)
			{
				HandleAddedTaskColumnUpdate(item, lateUpdateColumns: true);
			}
		}
		if (!HandleTaskCFUpdates(addData))
		{
			return false;
		}
		return true;
	}

	private void HandleAddedTaskColumnUpdate(ProjectDataSet.TaskRow row, bool lateUpdateColumns)
	{
		BatchDataChange batch = null;
		batch = (lateUpdateColumns ? UpdateTaskLateUpdateColumns(row, batch) : UpdateTaskColumns(row, batch));
		if (HasChanges(batch))
		{
			ApplyChange(EntityType.Task, row.TASK_UID, batch, ++_changeNumber, lateUpdateColumns);
		}
	}

	private void HandleModifiedTaskColumnUpdates(ProjectDataSet.TaskRow row)
	{
		BatchDataChange batch = null;
		batch = UpdateTaskColumns(row, batch);
		batch = UpdateTaskLateUpdateColumns(row, batch);
		if (HasChanges(batch))
		{
			ApplyChange(EntityType.Task, row.TASK_UID, batch, ++_changeNumber);
		}
	}

	private BatchDataChange UpdateTaskColumns(ProjectDataSet.TaskRow row, BatchDataChange batch)
	{
		AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, row.Table.Columns["TASK_IS_MANUAL"]);
		if (row.Table.Columns.Contains("TASK_SCHED_DUR") && !row.IsTASK_SCHED_DURNull() && PSUtility.IsColumnChanged(row, row.Table.Columns["TASK_SCHED_DUR"]))
		{
			row.TASK_DUR = row.TASK_SCHED_DUR;
		}
		if (PSUtility.IsColumnChanged(row, row.Table.Columns["TASK_DUR_TXT"]))
		{
			AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, row.Table.Columns["TASK_DUR_TXT"]);
		}
		AddDurationUpdateToBatch(ref batch, row, row.Table.Columns["TASK_DUR"]);
		AddDurationUpdateToBatch(ref batch, row, row.Table.Columns["TASK_REM_DUR"]);
		AddDurationUpdateToBatch(ref batch, row, row.Table.Columns["TASK_ACT_DUR"]);
		bool flag = false;
		bool flag2 = _projOptions.PROJ_NEW_TASKS_ARE_MANUAL;
		if (!row.IsTASK_IS_MANUALNull())
		{
			flag2 = row.TASK_IS_MANUAL;
		}
		if (!flag2)
		{
			bool flag3 = false;
			if (!row.IsTASK_TYPENull())
			{
				flag = row.TASK_TYPE == 1;
				flag3 = row.TASK_TYPE == 2;
			}
			AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, row.Table.Columns["TASK_TYPE"]);
			AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, row.Table.Columns["TASK_CONSTRAINT_TYPE"]);
			AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, row.Table.Columns["TASK_CONSTRAINT_DATE"]);
			AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, row.Table.Columns["TASK_LEVELING_DELAY"]);
			if (!flag3)
			{
				AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, row.Table.Columns["TASK_IS_EFFORT_DRIVEN"]);
			}
		}
		AddTaskFreeformColumnUpdatesToBatch(ref batch, row, row.Table.Columns["TASK_START_DATE"], row.Table.Columns["TASK_START_TXT"]);
		AddTaskFreeformColumnUpdatesToBatch(ref batch, row, row.Table.Columns["TASK_FINISH_DATE"], row.Table.Columns["TASK_FINISH_TXT"]);
		if (_projOptions.PROJ_OPT_CALC_ACT_COSTS)
		{
			AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, row.Table.Columns["TASK_ACT_COST"]);
		}
		if (!flag)
		{
			AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, row.Table.Columns["TASK_LEVELING_ADJUSTS_ASSN"]);
		}
		foreach (DataColumn column in row.Table.Columns)
		{
			if (!_taskColumnsToSkipUpdate.Contains(column.ColumnName))
			{
				AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, column);
			}
		}
		return batch;
	}

	private void AddDurationUpdateToBatch(ref BatchDataChange batch, ProjectDataSet.TaskRow row, DataColumn column)
	{
		DataColumn column2 = row.Table.Columns["TASK_DUR_FMT"];
		DataColumn dataColumn = row.Table.Columns["TASK_DUR"];
		object original;
		object current;
		bool flag = column == dataColumn && PSUtility.IsColumnChanged(row, column2, out original, out current);
		if ((!PSUtility.IsColumnChanged(row, column, out var original2, out var current2) && !flag) || (original2 is int && current2 == null && (int)original2 == 0))
		{
			return;
		}
		string text = null;
		long num = 0L;
		DurationFormatType durationFormatType = DurationFormatType.None;
		if (row.IsNull(column))
		{
			text = string.Empty;
			num = 0L;
			durationFormatType = DurationFormatType.None;
		}
		else
		{
			num = row.GetValue<int>(column.ColumnName);
			durationFormatType = (row.IsTASK_DUR_FMTNull() ? DurationFormatType.Days : ((DurationFormatType)row.TASK_DUR_FMT));
		}
		if (!row.IsTASK_DUR_IS_ESTNull() && row.TASK_DUR_IS_EST)
		{
			durationFormatType |= DurationFormatType.EstimatedFlag;
		}
		Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.DurationValue durationValue = new Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.DurationValue(text, num, (short)durationFormatType);
		uint num2 = 0u;
		string columnName = column.ColumnName;
		if (string.CompareOrdinal(columnName, "TASK_DUR") == 0)
		{
			num2 = ((durationValue.text == null) ? 188744968u : 188744967u);
		}
		else if (string.CompareOrdinal(columnName, "TASK_REM_DUR") == 0)
		{
			num2 = 188743711u;
		}
		else
		{
			if (string.CompareOrdinal(columnName, "TASK_ACT_DUR") != 0)
			{
				_psError.SendTraceTag(18121665u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "ProjectEngineUpdate.AddDurationUpdateToBatch unknown duration column name: id = {0}, column name = {1}, _sessionIdToken = {2}", row.TASK_UID, columnName, _sessionIdToken);
				return;
			}
			num2 = 188743708u;
		}
		AddChangeToBatch(ref batch, EntityType.Task, row.TASK_UID, columnName, num2, durationValue);
	}

	private BatchDataChange UpdateTaskLateUpdateColumns(ProjectDataSet.TaskRow row, BatchDataChange batch)
	{
		if (!row.IsNull("TASK_IS_ACTIVE") && !row.TASK_IS_ACTIVE)
		{
			AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, row.Table.Columns["TASK_IS_ACTIVE"]);
		}
		AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, row.Table.Columns["TASK_PCT_COMP"]);
		AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, row, row.Table.Columns["TASK_PCT_WORK_COMP"]);
		return batch;
	}

	private void AddTaskFreeformColumnUpdatesToBatch(ref BatchDataChange batch, ProjectDataSet.TaskRow row, DataColumn dataColumn, DataColumn txtColumn)
	{
		object obj = (row.IsNull(txtColumn) ? null : row[txtColumn]);
		object obj2 = ((!row.HasVersion(DataRowVersion.Original) || row.IsNull(txtColumn, DataRowVersion.Original)) ? null : row[txtColumn, DataRowVersion.Original]);
		object obj3 = (row.IsNull(dataColumn) ? null : row[dataColumn]);
		object obj4 = ((!row.HasVersion(DataRowVersion.Original) || row.IsNull(dataColumn, DataRowVersion.Original)) ? null : row[dataColumn, DataRowVersion.Original]);
		if (obj2 != null && obj == null)
		{
			AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, dataColumn, obj3);
			return;
		}
		if (obj2 == null && obj != null)
		{
			AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, txtColumn, obj);
			return;
		}
		if (obj2 != null && obj != null)
		{
			if (!obj.Equals(obj2))
			{
				AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, txtColumn, obj);
				return;
			}
			_psError.SendTraceTag(2488227u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "ProjectEngineUpdate.AddTaskFreeformColumnUpdatesToBatch unchanged column: id = {0}, column = {1}, _sessionIdToken = {2}", row.TASK_UID, txtColumn.ColumnName, _sessionIdToken);
		}
		if ((obj3 != null || obj4 != null) && (obj3 == null || obj4 == null || !obj3.Equals(obj4)))
		{
			AddColumnUpdateToBatch(ref batch, EntityType.Task, row.TASK_UID, dataColumn, obj3);
			return;
		}
		_psError.SendTraceTag(2488256u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "ProjectEngineUpdate.AddTaskFreeformColumnUpdatesToBatch unchanged column: id = {0}, column = {1}, _sessionIdToken = {2}", row.TASK_UID, dataColumn.ColumnName, _sessionIdToken);
	}

	private bool HandleTaskCFUpdates(ProjectDataSet updateData)
	{
		IEnumerable<ProjectDataSet.TaskCustomFieldsRow> enumerable = from r in updateData.TaskCustomFields.OfType<ProjectDataSet.TaskCustomFieldsRow>()
			where r.PROJ_UID == _projectUid
			select r;
		if (enumerable.Any())
		{
			IEnumerable<Tuple<Guid, Guid>> values = enumerable.Select((ProjectDataSet.TaskCustomFieldsRow t) => new Tuple<Guid, Guid>(t.TASK_UID, t.MD_PROP_UID));
			_psError.SendTraceTag(18121666u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleTaskCFUpdates : TASK_UIDs and MD_PROP_UIDs = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", values), _sessionIdToken);
			foreach (ProjectDataSet.TaskCustomFieldsRow item in enumerable)
			{
				if (!_updateTaskCF.TryGetValue(item.TASK_UID, out var value))
				{
					value = new Dictionary<int, BaseValue>();
					_updateTaskCF[item.TASK_UID] = value;
				}
				UpdateCustomFieldBaseValue(EntityType.Task, item.TASK_UID, item, value);
			}
		}
		return true;
	}

	private bool HandleLinkAdds(ProjectDataSet addData)
	{
		IEnumerable<ProjectDataSet.DependencyRow> enumerable = addData.Dependency.OfType<ProjectDataSet.DependencyRow>();
		if (enumerable.Any())
		{
			IEnumerable<Guid> values = enumerable.Select((ProjectDataSet.DependencyRow l) => l.LINK_UID);
			_psError.SendTraceTag(18121667u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleLinkAdds : LINK_UIDs = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", values), _sessionIdToken);
			foreach (ProjectDataSet.DependencyRow item in enumerable)
			{
				AddLink(item);
			}
		}
		return true;
	}

	private void AddLink(ProjectDataSet.DependencyRow row)
	{
		CreateLinkValue baseValue = new CreateLinkValue(row.LINK_UID, row.LINK_PRED_UID, row.LINK_SUCC_UID);
		ApplyChange(EntityType.Constraint, row.LINK_UID, new OperationChange(baseValue), ++_changeNumber);
		UpdateLinkFields(row, forceUpdate: true);
	}

	private void UpdateLinkFields(ProjectDataSet.DependencyRow row, bool forceUpdate)
	{
		BatchDataChange batch = new BatchDataChange();
		AddColumnUpdateToBatch(ref batch, EntityType.Constraint, row.LINK_UID, row, row.Table.Columns["LINK_TYPE"], forceUpdate: true);
		AddColumnUpdateToBatch(ref batch, EntityType.Constraint, row.LINK_UID, row, row.Table.Columns["LINK_LAG"], forceUpdate: true);
		AddColumnUpdateToBatch(ref batch, EntityType.Constraint, row.LINK_UID, row, row.Table.Columns["LINK_LAG_FMT"], forceUpdate: true);
		ApplyChange(EntityType.Constraint, row.LINK_UID, batch, ++_changeNumber);
	}

	private bool HandleResUpdates(ProjectDataSet updateData)
	{
		IEnumerable<ProjectDataSet.ProjectResourceRow> enumerable = from r in updateData.ProjectResource.OfType<ProjectDataSet.ProjectResourceRow>()
			where r.IsRES_IS_ENTERPRISE_RESOURCENull() || !r.RES_IS_ENTERPRISE_RESOURCE
			select r;
		if (enumerable.Any())
		{
			IEnumerable<Guid> values = enumerable.Select((ProjectDataSet.ProjectResourceRow r) => r.RES_UID);
			_psError.SendTraceTag(18121668u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleResUpdates : RES_UIDs = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", values), _sessionIdToken);
			foreach (ProjectDataSet.ProjectResourceRow item in enumerable)
			{
				BatchDataChange batch = null;
				if (item.RowState == DataRowState.Added)
				{
					CreateResourceValue baseValue = new CreateResourceValue(item.RES_UID);
					ApplyChange(EntityType.Resource, item.RES_UID, new OperationChange(baseValue), ++_changeNumber);
				}
				ResourceType resourceType = ResourceType.Work;
				AddColumnUpdateToBatch(ref batch, EntityType.Resource, item.RES_UID, item, item.Table.Columns["RES_TYPE"]);
				if (!item.IsRES_TYPENull())
				{
					short resType = (short)item.RES_TYPE;
					if (WinProjPropertyValue.IsMaterialResource(resType))
					{
						resourceType = ResourceType.Material;
					}
					else if (WinProjPropertyValue.IsCostResource(resType))
					{
						resourceType = ResourceType.Cost;
					}
				}
				foreach (DataColumn column in item.Table.Columns)
				{
					if (!_resColumnsToSkipGeneral.Contains(column.ColumnName) && (resourceType != ResourceType.Work || !_resColumnsToSkipWork.Contains(column.ColumnName)) && (resourceType != ResourceType.Material || !_resColumnsToSkipMaterial.Contains(column.ColumnName)) && (resourceType != ResourceType.Cost || !_resColumnsToSkipCost.Contains(column.ColumnName)))
					{
						AddColumnUpdateToBatch(ref batch, EntityType.Resource, item.RES_UID, item, column);
					}
				}
				if (HasChanges(batch))
				{
					ApplyChange(EntityType.Resource, item.RES_UID, batch, ++_changeNumber);
				}
			}
		}
		if (!HandleResCFUpdates(updateData))
		{
			return false;
		}
		return true;
	}

	private bool HandleResCFUpdates(ProjectDataSet updateData)
	{
		IEnumerable<ProjectDataSet.ProjectResourceCustomFieldsRow> enumerable = from r in updateData.ProjectResourceCustomFields.OfType<ProjectDataSet.ProjectResourceCustomFieldsRow>()
			where r.PROJ_UID == _projectUid
			select r;
		if (enumerable.Any())
		{
			IEnumerable<Tuple<Guid, Guid>> values = enumerable.Select((ProjectDataSet.ProjectResourceCustomFieldsRow r) => new Tuple<Guid, Guid>(r.RES_UID, r.MD_PROP_UID));
			_psError.SendTraceTag(18121669u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleResCFUpdates : RES_UIDs and MD_PROP_UIDs = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", values), _sessionIdToken);
			foreach (ProjectDataSet.ProjectResourceCustomFieldsRow item in enumerable)
			{
				if (!_updateResCF.TryGetValue(item.RES_UID, out var value))
				{
					value = new Dictionary<int, BaseValue>();
					_updateResCF[item.RES_UID] = value;
				}
				UpdateCustomFieldBaseValue(EntityType.Resource, item.RES_UID, item, value);
			}
		}
		return true;
	}

	private bool HandleAssnUpdates(ProjectDataSet updateData)
	{
		IEnumerable<ProjectDataSet.AssignmentRow> enumerable = updateData.Assignment.OfType<ProjectDataSet.AssignmentRow>();
		if (enumerable.Any())
		{
			IEnumerable<Guid> values = enumerable.Select((ProjectDataSet.AssignmentRow a) => a.ASSN_UID);
			_psError.SendTraceTag(18121670u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleAssnUpdates : ASSN_UIDs = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", values), _sessionIdToken);
			Lazy<Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData>> lazy = new Lazy<Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData>>(() => GetWorkerResourceData());
			Lazy<Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData>> lazy2 = new Lazy<Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData>>(() => GetWorkerTaskData());
			foreach (ProjectDataSet.AssignmentRow item in enumerable)
			{
				BatchDataChange batch = null;
				if (item.RowState == DataRowState.Added)
				{
					CreateAssignmentValue baseValue = new CreateAssignmentValue(item.ASSN_UID, item.TASK_UID, item.RES_UID);
					ApplyChange(EntityType.Assignment, item.ASSN_UID, new OperationChange(baseValue), ++_changeNumber);
				}
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = true;
				if (lazy2.Value.ContainsKey(item.TASK_UID) && lazy2.Value[item.TASK_UID].values.ElementAt(2) is BooleanValue { data: false })
				{
					flag4 = false;
				}
				if (lazy.Value.ContainsKey(item.RES_UID))
				{
					BooleanValue booleanValue2 = lazy.Value[item.RES_UID].values.ElementAt(0) as BooleanValue;
					BooleanValue booleanValue3 = lazy.Value[item.RES_UID].values.ElementAt(1) as BooleanValue;
					BooleanValue booleanValue4 = lazy.Value[item.RES_UID].values.ElementAt(2) as BooleanValue;
					BooleanValue booleanValue5 = lazy.Value[item.RES_UID].values.ElementAt(3) as BooleanValue;
					if ((booleanValue2 == null || !booleanValue2.data) && booleanValue4 != null && booleanValue4.data)
					{
						flag = true;
					}
					if (booleanValue3 != null && booleanValue3.data)
					{
						flag2 = true;
					}
					if (booleanValue5 != null && booleanValue5.data)
					{
						flag3 = true;
					}
				}
				else
				{
					_psError.SendTraceTag(17077128u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "ProjectEngineUpdate.HandleAssnUpdates assignment with unknown resource type: assn_uid = {0}, res_uid = {1}, _sessionIdToken = {2}", item.ASSN_UID, item.RES_UID, _sessionIdToken);
				}
				if (!flag && !flag3)
				{
					AddColumnUpdateToBatch(ref batch, EntityType.Assignment, item.ASSN_UID, item, item.Table.Columns["ASSN_UNITS"]);
				}
				if (flag3)
				{
					if (flag)
					{
						AddColumnUpdateToBatch(ref batch, EntityType.Assignment, item.ASSN_UID, item, item.Table.Columns["ASSN_BUDGET_COST"]);
					}
					else
					{
						AddColumnUpdateToBatch(ref batch, EntityType.Assignment, item.ASSN_UID, item, item.Table.Columns["ASSN_BUDGET_WORK"]);
					}
				}
				foreach (DataColumn column in item.Table.Columns)
				{
					if (!_assnColumnsToSkipGeneral.Contains(column.ColumnName) && (!flag || !_assnColumnsToSkipCostResource.Contains(column.ColumnName)) && (!flag2 || !_assnColumnsToSkipGenericResource.Contains(column.ColumnName)) && (!flag3 || !_assnColumnsToSkipBudgetResource.Contains(column.ColumnName)) && (flag4 || !_assnColumnsToSkipInactiveTask.Contains(column.ColumnName)))
					{
						AddColumnUpdateToBatch(ref batch, EntityType.Assignment, item.ASSN_UID, item, column);
					}
				}
				if (HasChanges(batch))
				{
					ApplyChange(EntityType.Assignment, item.ASSN_UID, batch, ++_changeNumber);
				}
			}
		}
		if (!HandleAssnCFUpdates(updateData))
		{
			return false;
		}
		return true;
	}

	private bool HandleAssnCFUpdates(ProjectDataSet updateData)
	{
		IEnumerable<ProjectDataSet.AssignmentCustomFieldsRow> enumerable = from r in updateData.AssignmentCustomFields.OfType<ProjectDataSet.AssignmentCustomFieldsRow>()
			where r.PROJ_UID == _projectUid
			select r;
		if (enumerable.Any())
		{
			IEnumerable<Tuple<Guid, Guid>> values = enumerable.Select((ProjectDataSet.AssignmentCustomFieldsRow a) => new Tuple<Guid, Guid>(a.ASSN_UID, a.MD_PROP_UID));
			_psError.SendTraceTag(18121671u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleAssnCFUpdates : ASSN_UIDs and MD_PROP_UIDs = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", values), _sessionIdToken);
			foreach (ProjectDataSet.AssignmentCustomFieldsRow item in enumerable)
			{
				if (!_updateAssnCF.TryGetValue(item.ASSN_UID, out var value))
				{
					value = new Dictionary<int, BaseValue>();
					_updateAssnCF[item.ASSN_UID] = value;
				}
				UpdateCustomFieldBaseValue(EntityType.Assignment, item.ASSN_UID, item, value);
			}
		}
		return true;
	}

	private bool HandleModified()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		if (!(_dataset.GetChanges(DataRowState.Modified) is ProjectDataSet projectDataSet))
		{
			return true;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "ProjectEngineUpdate.HandleProject processing updates through PCS session: _projectUid = {0}, _sessionIdToken = {1}", new object[2] { _projectUid, _sessionIdToken });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			_fireUpdating(projectDataSet);
			if (!HandleProjCFUpdates(projectDataSet))
			{
				return false;
			}
			if (!HandleResUpdates(projectDataSet))
			{
				return false;
			}
			if (!HandleAssnUpdates(projectDataSet))
			{
				return false;
			}
			if (!HandleTaskUpdates(projectDataSet))
			{
				return false;
			}
			if (!HandleLinkModified(projectDataSet))
			{
				return false;
			}
			_fireUpdated(projectDataSet);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return true;
	}

	private bool HandleProjModified(ProjectDataSet changeData)
	{
		IEnumerable<ProjectDataSet.ProjectRow> enumerable = from r in changeData.Project.OfType<ProjectDataSet.ProjectRow>()
			where r.PROJ_UID == _projectUid
			select r;
		foreach (ProjectDataSet.ProjectRow item in enumerable)
		{
			BatchDataChange batch = null;
			foreach (DataColumn column in item.Table.Columns)
			{
				if (!(column.ColumnName == "PROJ_UID") && !(column.ColumnName == "PROJ_TYPE"))
				{
					AddColumnUpdateToBatch(ref batch, EntityType.Project, item.PROJ_UID, item, column);
				}
			}
			if (HasChanges(batch))
			{
				ApplyChange(EntityType.Project, item.PROJ_UID, batch, ++_changeNumber);
			}
		}
		return true;
	}

	private bool HandleTaskUpdates(ProjectDataSet changeData)
	{
		IEnumerable<ProjectDataSet.TaskRow> enumerable = from r in changeData.Task.OfType<ProjectDataSet.TaskRow>()
			where r.IsTASK_PARENT_UIDNull() || r.TASK_PARENT_UID != r.TASK_UID
			select r;
		if (enumerable.Any())
		{
			IEnumerable<Guid> values = enumerable.Select((ProjectDataSet.TaskRow t) => t.TASK_UID);
			_psError.SendTraceTag(18121672u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleTaskUpdates : TASK_UIDs = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", values), _sessionIdToken);
			foreach (ProjectDataSet.TaskRow item in enumerable)
			{
				HandleModifiedTaskColumnUpdates(item);
				if (_inVisibilitySyncMode || item.IsTASK_OUTLINE_LEVELNull() || item.IsNull(changeData.Task.TASK_OUTLINE_LEVELColumn, DataRowVersion.Original))
				{
					continue;
				}
				int num = (int)item["TASK_OUTLINE_LEVEL", DataRowVersion.Original];
				if (num != item.TASK_OUTLINE_LEVEL)
				{
					for (; num < item.TASK_OUTLINE_LEVEL; num++)
					{
						MoteTaskValue baseValue = new MoteTaskValue(item.TASK_UID, fDemote: true);
						ApplyChange(EntityType.Task, item.TASK_UID, new OperationChange(baseValue), ++_changeNumber);
					}
					while (num > item.TASK_OUTLINE_LEVEL)
					{
						MoteTaskValue baseValue2 = new MoteTaskValue(item.TASK_UID, fDemote: false);
						ApplyChange(EntityType.Task, item.TASK_UID, new OperationChange(baseValue2), ++_changeNumber);
						num--;
					}
				}
			}
		}
		if (!HandleTaskCFUpdates(changeData))
		{
			return false;
		}
		return true;
	}

	private bool HandleLinkModified(ProjectDataSet changeData)
	{
		IEnumerable<ProjectDataSet.DependencyRow> enumerable = changeData.Dependency.OfType<ProjectDataSet.DependencyRow>();
		if (enumerable.Any())
		{
			IEnumerable<Guid> values = enumerable.Select((ProjectDataSet.DependencyRow l) => l.LINK_UID);
			_psError.SendTraceTag(18121673u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.HandleLinkModified : LINK_UIDs = {{{0}}}, _sessionIdToken = {1}", string.Join(", ", values), _sessionIdToken);
			foreach (ProjectDataSet.DependencyRow item in enumerable)
			{
				Guid guid = (Guid)item["LINK_UID", DataRowVersion.Original];
				if (item.LINK_UID != guid)
				{
					throw new ProjectEngineUpdateException("Cannot update LINK_UID");
				}
				Guid guid2 = (Guid)item["LINK_PRED_UID", DataRowVersion.Original];
				Guid guid3 = (Guid)item["LINK_SUCC_UID", DataRowVersion.Original];
				if (item.LINK_PRED_UID != guid2 || item.LINK_SUCC_UID != guid3)
				{
					DeleteLink(item.LINK_UID);
					AddLink(item);
				}
				else
				{
					UpdateLinkFields(item, forceUpdate: false);
				}
			}
		}
		return true;
	}

	private void ExecuteFormulaRecalculateRequest(UpdateResult updateResult, int changeNumber)
	{
		if (updateResult == null)
		{
			return;
		}
		FormulaRecalcRequest formulaRequest = updateResult.formulaRequest;
		if (formulaRequest != null)
		{
			Action<List<SingleDataChange>> resultsSetter = delegate(List<SingleDataChange> listOfChanges)
			{
				CalcServiceManager.SetFormulaCustomFieldResults(_pipe, listOfChanges, changeNumber, _psError);
			};
			Project.HandleFormulaCalcRequest(_context, formulaRequest, null, null, new Dictionary<string, object>(), resultsSetter);
		}
	}

	private bool HandleCustomFields()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		if (_updateProjCF.Any() || _updateTaskCF.Any() || _updateResCF.Any() || _updateAssnCF.Any())
		{
			string text = string.Format(CultureInfo.InvariantCulture, "ProjectEngineUpdate.HandleCustomFields Updating custom fields through PCS session: _projectUid = {0}, _sessionIdToken = {1}", new object[2] { _projectUid, _sessionIdToken });
			SPMonitoredScope val = new SPMonitoredScope(text);
			try
			{
				ApplyCFChanges(EntityType.Project, _projectUid, _updateProjCF, ++_changeNumber);
				foreach (KeyValuePair<Guid, Dictionary<int, BaseValue>> item in _updateTaskCF)
				{
					ApplyCFChanges(EntityType.Task, item.Key, item.Value, ++_changeNumber);
				}
				foreach (KeyValuePair<Guid, Dictionary<int, BaseValue>> item2 in _updateResCF)
				{
					ApplyCFChanges(EntityType.Resource, item2.Key, item2.Value, ++_changeNumber);
				}
				foreach (KeyValuePair<Guid, Dictionary<int, BaseValue>> item3 in _updateAssnCF)
				{
					ApplyCFChanges(EntityType.Assignment, item3.Key, item3.Value, ++_changeNumber);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return true;
	}

	private void AddColumnUpdateToBatch(ref BatchDataChange batch, EntityType pcsEntity, Guid id, DataRow row, DataColumn column, bool forceUpdate = false)
	{
		DataColumn dataColumn = column;
		DataColumnCollection dataColumnCollection = null;
		switch (pcsEntity)
		{
		case EntityType.Assignment:
			dataColumnCollection = _unmodifiedProjectDataSet.Assignment.Columns;
			break;
		case EntityType.Project:
			dataColumnCollection = _unmodifiedProjectDataSet.Project.Columns;
			break;
		case EntityType.Resource:
			dataColumnCollection = _unmodifiedProjectDataSet.ProjectResource.Columns;
			break;
		case EntityType.Task:
			dataColumnCollection = _unmodifiedProjectDataSet.Task.Columns;
			break;
		}
		if (dataColumnCollection != null && dataColumnCollection.Contains(column.ColumnName))
		{
			dataColumn = dataColumnCollection[column.ColumnName];
		}
		object original;
		object current;
		if (dataColumn.ReadOnly)
		{
			_psError.SendTraceTag(1397701u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "ProjectEngineUpdate.AddColumnUpdateToBatch skipping read-only column: id = {0}, column = {1}, _sessionIdToken = {2}", id, column.ColumnName, _sessionIdToken);
		}
		else if (PSUtility.IsColumnChanged(row, column, out original, out current) || forceUpdate)
		{
			AddColumnUpdateToBatch(ref batch, pcsEntity, id, column, current);
		}
		else
		{
			_psError.SendTraceTag(2431195u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "ProjectEngineUpdate.AddColumnUpdateToBatch unchanged column: id = {0}, column = {1}, _sessionIdToken = {2}", id, column.ColumnName, _sessionIdToken);
		}
	}

	private void AddChangeToBatch(ref BatchDataChange batch, EntityType pcsEntity, Guid id, string columnName, uint pid, BaseValue value)
	{
		if (batch == null)
		{
			batch = new BatchDataChange();
		}
		batch.pids.Add(pid);
		batch.dataValues.Add(value);
		object obj = value?.GetData();
		string piiValue = ((obj == null) ? "[NULL]" : obj.ToInvariantString());
		_psError.SendTraceTag(17077129u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "ProjectEngineUpdate.AddChangeToBatch column: entity = {0}, id = {1}, column = {2}, pid = {3}, type = {4}, value = {5}, _sessionIdToken = {6}", pcsEntity, id, columnName, pid, (value != null) ? value.GetType().ToInvariantString() : "[NULL]", PIIUtility.FormatForPIIScrub(piiValue), _sessionIdToken);
	}

	private void AddColumnUpdateToBatch(ref BatchDataChange batch, EntityType pcsEntity, Guid id, DataColumn column, object value)
	{
		if (!HandleSpecialCases(ref batch, pcsEntity, id, column, value))
		{
			KeyValuePair<uint, BaseValue>? batchableChange = GetBatchableChange(pcsEntity, id, column, value);
			if (batchableChange.HasValue)
			{
				AddChangeToBatch(ref batch, pcsEntity, id, column.ColumnName, batchableChange.Value.Key, batchableChange.Value.Value);
			}
		}
	}

	private bool HandleSpecialCases(ref BatchDataChange batch, EntityType pcsEntity, Guid id, DataColumn column, object value)
	{
		if (pcsEntity == EntityType.Resource && string.CompareOrdinal(column.ColumnName, "RES_TYPE") == 0)
		{
			short resType = (short)(int)value;
			AddChangeToBatch(ref batch, pcsEntity, id, column.ColumnName, 205521194u, new BooleanValue(WinProjPropertyValue.IsWorkResource(resType)));
			AddChangeToBatch(ref batch, pcsEntity, id, column.ColumnName, 205521631u, new BooleanValue(WinProjPropertyValue.IsCostResource(resType)));
			AddChangeToBatch(ref batch, pcsEntity, id, column.ColumnName, 205521582u, new BooleanValue(WinProjPropertyValue.IsGenericResource(resType)));
			AddChangeToBatch(ref batch, pcsEntity, id, column.ColumnName, 205521648u, new BooleanValue(WinProjPropertyValue.IsBudgetResource(resType)));
			return true;
		}
		if (pcsEntity == EntityType.Resource && string.CompareOrdinal(column.ColumnName, "RES_MAX_UNITS") == 0)
		{
			double num = (double)value;
			if (num < 0.0)
			{
				_psError.SendTraceTag(17330754u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "ProjectEngineUpdate.HandleSpecialCases() RES_MAX_UNITS are less than zero, skip applying. : value = {0}, _sessionIdToken = {1}", num, _sessionIdToken);
			}
			else
			{
				AddChangeToBatch(ref batch, pcsEntity, id, column.ColumnName, 205520900u, new DoubleValue(num));
			}
			return true;
		}
		if (pcsEntity == EntityType.Project && string.CompareOrdinal(column.ColumnName, "PROJ_OPT_HONOR_CONSTRAINTS") == 0)
		{
			bool data = !(bool)value;
			AddChangeToBatch(ref batch, pcsEntity, id, column.ColumnName, 37748794u, new BooleanValue(data));
			return true;
		}
		if (pcsEntity == EntityType.Project)
		{
			if (string.CompareOrdinal(column.ColumnName, "PROJ_NEW_TASKS_ARE_MANUAL") == 0)
			{
				_projOptions.PROJ_NEW_TASKS_ARE_MANUAL = (bool)value;
			}
			if (string.CompareOrdinal(column.ColumnName, "PROJ_OPT_CALC_ACT_COSTS") == 0)
			{
				_projOptions.PROJ_OPT_CALC_ACT_COSTS = (bool)value;
			}
			return false;
		}
		return false;
	}

	private KeyValuePair<uint, BaseValue>? GetBatchableChange(EntityType pcsEntity, Guid id, DataColumn column, object value)
	{
		int winProjPid = 0;
		BaseValue workerData = null;
		if (DataConverter.TryConvertToWorkerData(_context, pcsEntity, id, column.ColumnName, value, null, ref winProjPid, ref workerData))
		{
			_psError.SendTraceTag(2431193u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "ProjectEngineUpdate.GetBatchableChange getting changes for updating column: id = {0}, column = {1}, pid = {2}, _sessionIdToken = {3}", id, column.ColumnName, winProjPid, _sessionIdToken);
			return new KeyValuePair<uint, BaseValue>((uint)winProjPid, workerData);
		}
		_psError.SendTraceTag(2431194u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.GetBatchableChange no data for column: id = {0}, column = {1}, _sessionIdToken = {2}", id, column.ColumnName, _sessionIdToken);
		return null;
	}

	private void ApplyCFChanges(EntityType pcsEntity, Guid id, Dictionary<int, BaseValue> changes, int changeNumber)
	{
		int count = changes.Count;
		if (count <= 0)
		{
			return;
		}
		IEnumerable<Tuple<int, object>> values = changes.Select((KeyValuePair<int, BaseValue> kvp) => new Tuple<int, object>(kvp.Key, (kvp.Value == null) ? "[NULL]" : kvp.Value.GetData()));
		_psError.SendTraceTag(18121674u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "ProjectEngineUpdate.ApplyCFChanges : EntityType = {0}, UID = {1}, Changes= = {{{2}}}, _sessionIdToken = {3}", pcsEntity, id, PIIUtility.FormatForPIIScrub(string.Join(", ", values)), _sessionIdToken);
		uint[] array = new uint[count];
		BaseValue[] array2 = new BaseValue[count];
		int num = 0;
		foreach (KeyValuePair<int, BaseValue> change in changes)
		{
			array[num] = (uint)change.Key;
			array2[num] = change.Value;
			num++;
		}
		ApplyChange(pcsEntity, id, new BatchDataChange(array, array2), changeNumber);
	}

	private void ApplyChange(EntityType pcsEntity, Guid id, BaseChange change, int changeNumber, bool ignoreFailure = false)
	{
		if ((_ignoreErrors || ignoreFailure) && change is BatchDataChange batchDataChange && batchDataChange.pids.Count > 1)
		{
			List<uint> list = batchDataChange.pids.ToList();
			List<BaseValue> list2 = batchDataChange.dataValues.ToList();
			for (int i = 0; i < list.Count; i++)
			{
				BatchDataChange change2 = new BatchDataChange(list[i], list2[i]);
				ApplyChange(pcsEntity, id, change2, ++_changeNumber, ignoreFailure);
			}
		}
		else
		{
			UpdateResult updateResult = CalcServiceManager.ApplyChange(_pipe, pcsEntity, id, change, changeNumber, _psError);
			HandleUpdateResult(changeNumber, ignoreFailure, updateResult);
		}
	}

	private void HandleUpdateResult(int changeNumber, bool ignoreFailure, UpdateResult updateResult)
	{
		if (updateResult == null)
		{
			return;
		}
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		ScheduleWebPartErrorsAndMessages.GetSchedulingErrorInfo(_context, updateResult.schedError, changeNumber, dictionary);
		if (dictionary.Count != 0 && !ignoreFailure)
		{
			StringBuilder stringBuilder = new StringBuilder();
			List<string> list = dictionary["messages"] as List<string>;
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					string text = list[i];
					string formatStr = string.Format(CultureInfo.InvariantCulture, "ProjectEngineUpdate : ApplyChange : Encountered a Scheduling Engine Error while processing change number {0}, Error Message: {1}", new object[2] { changeNumber, text });
					stringBuilder.Append(" [ERROR " + i.ToInvariantString() + "]:" + text);
					_psError.SendTraceTag(17077130u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, formatStr);
				}
			}
			else
			{
				_psError.SendTraceTag(17077131u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, "ScheduleWebPartErrorsAndMessages.GetSchedulingErrorInfo returned error with null messages");
			}
			if (!_ignoreErrors)
			{
				throw new ProjectEngineUpdateException(string.Format(CultureInfo.InvariantCulture, "ProjectEngineUpdate : ApplyChange : Encountered {0} errors while processing change number {1}, Errors: {2}", new object[3]
				{
					list?.Count ?? (-1),
					changeNumber,
					stringBuilder.ToString()
				}));
			}
		}
		else
		{
			ExecuteFormulaRecalculateRequest(updateResult, ++_changeNumber);
		}
	}

	private void UpdateCustomFieldBaseValue(EntityType targetEntityType, Guid entityUid, DataRow row, Dictionary<int, BaseValue> updates)
	{
		Guid guid = (Guid)row["MD_PROP_UID"];
		ICustomFieldDefinitionDataProvider customFieldDefinitionDataProvider = _context.GetEnterpriseViewFieldByMdPropUid(guid);
		if (customFieldDefinitionDataProvider == null)
		{
			customFieldDefinitionDataProvider = _localCustomFieldsDefinitionRetreiver.GetDefinition(guid);
			if (customFieldDefinitionDataProvider == null)
			{
				_psError.SendTraceTag(1397702u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Skipping unknown custom field: mdPropUid = {0}", guid);
				return;
			}
		}
		CustomFieldEntityType entityType = customFieldDefinitionDataProvider.EntityType;
		if ((targetEntityType == EntityType.Project && entityType != CustomFieldEntityType.Project) || (targetEntityType == EntityType.Task && entityType != CustomFieldEntityType.Task) || (targetEntityType == EntityType.Resource && entityType != CustomFieldEntityType.Resource) || (targetEntityType == EntityType.Assignment && entityType != CustomFieldEntityType.Assignment && entityType != CustomFieldEntityType.Task && entityType != CustomFieldEntityType.Resource))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Updating MD_PROP_UID {0} of Entity {1} failed. Entity type '{2}' is expected for the custom field but it is '{3}'.", guid, entityUid, targetEntityType.ToString(), entityType.ToString());
			_psError.SendTraceTag(18121675u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, text);
			throw new ProjectEngineUpdateException(text);
		}
		int num = ((row is ProjectDataSet.AssignmentCustomFieldsRow && customFieldDefinitionDataProvider.SecondaryPropId.HasValue) ? customFieldDefinitionDataProvider.SecondaryPropId.Value : customFieldDefinitionDataProvider.PropId);
		if (customFieldDefinitionDataProvider.Formula != null)
		{
			_psError.SendTraceTag(17077132u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Skipping update of formula custom field: mdPropUid = {0}", guid);
		}
		else if (customFieldDefinitionDataProvider.LookupTableUid.HasValue)
		{
			LookUpTableValue lookUpTableValue = null;
			if (updates.TryGetValue(num, out var value))
			{
				lookUpTableValue = value as LookUpTableValue;
			}
			if (lookUpTableValue == null)
			{
				LookUpTableValue lookUpTableValue2 = new LookUpTableValue();
				lookUpTableValue2.data = new List<Guid>();
				lookUpTableValue = (LookUpTableValue)(updates[num] = lookUpTableValue2);
			}
			lookUpTableValue.data.Add((Guid)row["CODE_VALUE"]);
		}
		else if (customFieldDefinitionDataProvider.ConvType.HasValue)
		{
			switch (customFieldDefinitionDataProvider.ConvType.Value)
			{
			case ConversionType.Cost:
			case ConversionType.Number:
				updates[num] = PCSTypeConverter<DoubleConverter>.Instance.Convert((double)(decimal)row["NUM_VALUE"]);
				break;
			case ConversionType.YesNo:
				updates[num] = PCSTypeConverter<BooleanConverter>.Instance.Convert((bool)row["FLAG_VALUE"]);
				break;
			case ConversionType.Date:
			case ConversionType.FinishDate:
			case ConversionType.StartDate:
				updates[num] = PCSTypeConverter<LongConverter>.Instance.Convert(Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetDateTime((DateTime)row["DATE_VALUE"]));
				break;
			case ConversionType.Duration:
				updates[num] = PCSTypeConverter<LongConverter>.Instance.Convert((int)row["DUR_VALUE"]);
				break;
			case ConversionType.String:
				updates[num] = PCSTypeConverter<StringConverter>.Instance.Convert((string)row["TEXT_VALUE"]);
				break;
			}
		}
		else
		{
			_psError.SendTraceTag(1397703u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Skipping custom field with unknown conversion type: mdPropUid = {0}, pid = {1}", guid, num);
		}
	}

	private static bool HasChanges(BatchDataChange batch)
	{
		if (batch != null && batch.pids != null && batch.pids.Count > 0)
		{
			return true;
		}
		return false;
	}

	internal static bool UpdateProjectWithPCS(IPlatformContext context, ProjectDataSet dataset, Guid projectUid, Guid sessionUid, bool inVisibilitySyncMode, bool skipEventHandlers, bool skipPostSSPUpdate)
	{
		try
		{
			int num = 0;
			Guid? guid = null;
			List<SPServer> servers = null;
			HashSet<Guid> serversTried = null;
			while (true)
			{
				try
				{
					EngineSessionState sessionState = EngineSessionState.Initialized;
					string text = string.Empty;
					ProjectDataSet sspChanges = null;
					using (CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(context, guid))
					{
						if (DoesSessionAlreadyExist(context, calcServiceProxy, projectUid))
						{
							string text2 = string.Format(CultureInfo.InvariantCulture, "ProjectEngineUpdate.UpdateProjectWithPCS - editing session already exists for project {0}.", new object[1] { projectUid });
							context.Error.SendTraceTag(17077133u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Unexpected, text2);
							throw new SessionAlreadyExistsException(text2);
						}
						try
						{
							text = calcServiceProxy.OpenProjectForUpdate(projectUid, ref sessionState, inVisibilitySyncMode ? EngineSessionType.VisibilityModeSync : EngineSessionType.CSOM);
							calcServiceProxy.UpdateProject(text, dataset, sessionUid, inVisibilitySyncMode, skipEventHandlers, skipPostSSPUpdate, ref sspChanges);
							calcServiceProxy.SaveProject(text, PSUtility.NewSequentialUid(), sessionUid, saveSync: true, ref sessionState);
						}
						finally
						{
							if (text != null)
							{
								calcServiceProxy.CloseProject(text, projectUid, ref sessionState);
							}
						}
					}
					if (!skipPostSSPUpdate && sspChanges != null)
					{
						if (context.Error.HasErrors)
						{
							context.Error.SendTraceTag(3973597u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "UpdateProjectWithPCS: Sending SSP updates for project {0} canceled due to Error: {1}", projectUid, context.Error.LastError);
							return false;
						}
						Project project = new Project(context);
						context.Error.SendTraceTag(6624735u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "UpdateProjectWithPCS: Sending SSP updates for project {0}", projectUid);
						project.QueueUpdateProjectNoScheduling(PSUtility.NewSequentialUid(), sessionUid, sspChanges, higherPriority: true);
						project.QueuePublishSummary(PSUtility.NewSequentialUid(), projectUid);
					}
				}
				catch (Exception ex)
				{
					if (++num >= 3)
					{
						throw;
					}
					Exception ex2 = ex;
					if (ex is PcsManagerException && ex.InnerException != null)
					{
						ex2 = ex.InnerException;
					}
					if (ex2 is NoAvailableWorkersException || ex2 is EndpointNotFoundException)
					{
						guid = PickRandomPsiServiceInstanceEnabledServerUid(ref servers, ref serversTried);
						if (!guid.HasValue)
						{
							context.Error.SendTraceTag(17077134u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Request to PCS Service failed. And failed to find another server. Will not retry.");
							throw ex2;
						}
						context.Error.SendTraceTag(17077135u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Request to PCS Service failed. Will try with another server : {0}", guid);
						continue;
					}
					throw ex2;
				}
				break;
			}
		}
		catch (ProjectEngineUpdateException ex3)
		{
			context.Error.SendTraceTag(17077136u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "Failed to update project from PCS, Exception:{0}", ex3);
			throw;
		}
		return true;
	}

	private static Guid? PickRandomPsiServiceInstanceEnabledServerUid(ref List<SPServer> servers, ref HashSet<Guid> serversTried)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (servers == null)
		{
			servers = new List<SPServer>();
			foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)
			{
				servers.Add(item);
			}
		}
		if (serversTried == null)
		{
			serversTried = new HashSet<Guid>();
			serversTried.Add(((SPPersistedObject)SPServer.Local).Id);
		}
		Random random = new Random();
		for (int i = 0; i < servers.Count; i++)
		{
			int index = random.Next(servers.Count);
			SPServer val = servers[index];
			if (!((SPPersistedObject)(object)val == (SPPersistedObject)null) && !serversTried.Contains(((SPPersistedObject)val).Id))
			{
				PsiServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)val.ServiceInstances).GetValue<PsiServiceInstance>();
				if ((SPPersistedObject)(object)value != (SPPersistedObject)null && (int)((SPPersistedObject)value).Status == 0)
				{
					serversTried.Add(((SPPersistedObject)val).Id);
					return ((SPPersistedObject)val).Id;
				}
			}
		}
		return null;
	}
}
