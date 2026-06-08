using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SchedulingDalDataAccess : DalDataAccess, IDisposable
{
	private const int guidStringLength = 36;

	private const string generalErrorType = "Statusing";

	private static readonly int sizeOfGuid = Marshal.SizeOf(typeof(Guid));

	private static readonly AssignmentProperties assignmentTimephasedProperties = (AssignmentProperties)104995840;

	private static readonly uint[] assignmentTimephasedPIDs = new uint[7] { 27u, 26u, 25u, 16u, 12u, 17u, 13u };

	private SchedulingDataAccess _data;

	private CustomFieldDataSet _cfSchemaDataSet;

	private LookupTableMultiLangDataSet _ltSchemaDataSet;

	private Dictionary<Guid, ProjectDataSet> _cfChangeDataSets;

	private Dictionary<Guid, Dictionary<Guid, int>> _projCFRowIndex;

	private Dictionary<Guid, Dictionary<Guid, int>> _taskCFRowIndex;

	private Dictionary<Guid, Dictionary<Guid, int>> _assnCFRowIndex;

	private Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, int>>> _taskMultiValueCFRowIndex;

	private Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, int>>> _assnMultiValueCFRowIndex;

	private Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, int>>> _projMultiValueCFRowIndex;

	private Dictionary<Guid, int> _customFieldDefinitionRow;

	private HashSet<Guid> _newAssignments;

	private HashSet<Guid> _newResources;

	private HashSet<Guid> _newTasks;

	private HashSet<Guid> _newLinks;

	private Dictionary<Guid, HashSet<Guid>> _newLocalCustomFields;

	private Dictionary<Guid, HashSet<Guid>> _updatedLocalCustomFields;

	private Dictionary<Guid, HashSet<Guid>> _deletedAssignmentsForProject;

	private Dictionary<Guid, HashSet<Guid>> _deletedDependenciesForProject;

	private Dictionary<Guid, HashSet<Guid>> _deletedTasksForProject;

	private Dictionary<Guid, HashSet<Guid>> _deletedResourcesForProject;

	private CustomFields _customFields;

	private Project _project;

	private Dictionary<Guid, double> _nextResourceOptIndex;

	private IPlatformContext _context;

	private static TableInfo AssignmentCustomFieldValuesSavedTableInfo = new TableInfo("MSP_ASSN_CUSTOM_FIELD_VALUES_SAVED", new string[14]
	{
		"CUSTOM_FIELD_UID", "PROJ_UID", "ASSN_UID", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "FLAG_VALUE", "DUR_VALUE", "NUM_VALUE", "DUR_FMT",
		"DATE_VALUE", "CODE_VALUE", "TEXT_VALUE", "INDICATOR_VALUE"
	}, new string[1] { "CUSTOM_FIELD_UID" }, hasShadowTable: false, hasTimestamps: true, hasPerRowRevisionCounters: true);

	private bool _disposed;

	private string _disposedMessage;

	public CustomFields CustomFields
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
			return _customFields;
		}
	}

	public SchedulingDalDataAccess(IPlatformContext context, DataStoreEnum storeType, SchedulingDataAccess data, CustomFields customFields, Project project)
		: base(context.Dal, storeType)
	{
		_cfChangeDataSets = new Dictionary<Guid, ProjectDataSet>(0);
		_customFields = customFields;
		_data = data;
		_data.StandardCalendarGuid = GetGlobalStandardCalendarGuid();
		_newAssignments = new HashSet<Guid>();
		_newTasks = new HashSet<Guid>();
		_newResources = new HashSet<Guid>();
		_newLinks = new HashSet<Guid>();
		_newLocalCustomFields = new Dictionary<Guid, HashSet<Guid>>(0);
		_updatedLocalCustomFields = new Dictionary<Guid, HashSet<Guid>>(0);
		_deletedAssignmentsForProject = new Dictionary<Guid, HashSet<Guid>>(0);
		_deletedDependenciesForProject = new Dictionary<Guid, HashSet<Guid>>(0);
		_deletedTasksForProject = new Dictionary<Guid, HashSet<Guid>>(0);
		_deletedResourcesForProject = new Dictionary<Guid, HashSet<Guid>>(0);
		_project = project;
		_context = context;
	}

	internal static uint[] GetAssignmentTimephasedPIDs()
	{
		return assignmentTimephasedPIDs;
	}

	internal ArrayList GetTaskSchedulingParameters(TaskRow data, bool create)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		ArrayList arrayList = DalDataAccess.CreateTaskParameters(data, create);
		if (!Guid.Empty.Equals(data.SavedTaskGuid) && !data.taskGuid.Equals(data.SavedTaskGuid))
		{
			string text = "@TASK_UID";
			for (int i = 0; i < arrayList.Count; i++)
			{
				if (arrayList[i] is SqlParameter sqlParameter && text == sqlParameter.ParameterName)
				{
					sqlParameter.Value = data.SavedTaskGuid;
					break;
				}
			}
		}
		AddTaskSchedulingParameters(data, create, arrayList);
		return arrayList;
	}

	internal void AddTaskSchedulingParameters(TaskRow data, bool create, ArrayList param)
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		DateTime utcNow = DateTime.UtcNow;
		ProjectRow projectRow = ((SchedulingEngineData)_data).Projects[((TaskExternalData)data).ProjectGuid] as ProjectRow;
		ULS.ShipAssertTag(926364531u, ULSCat.msoulscat_PS_ProjectStatus, projectRow != null, "Failed to load the project associated with this task.");
		if (create)
		{
			param.Add(DalDataAccess.CreateParam("@PROJ_UID", ((TaskExternalData)data).ProjectGuid, DbType.Guid, ParameterDirection.Input));
			param.Add(DalDataAccess.CreateParam("@TASK_DUR_IS_EST", ((TaskExternalData)data).Estimated, DbType.Boolean, ParameterDirection.Input));
			param.Add(DalDataAccess.CreateParam("@TASK_LEVELING_CAN_SPLIT", true, DbType.Boolean, ParameterDirection.Input));
			param.Add(DalDataAccess.CreateParam("@TASK_LEVELING_DELAY_FMT", projectRow.durFormat & -33, DbType.Int16, ParameterDirection.Input));
			param.Add(DalDataAccess.CreateParam("@CREATED_REV_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
		}
		else
		{
			DalDataAccess.AddParameterIfValid(param, "@TASK_TD_MOD_DATE", utcNow);
			param.Add(DalDataAccess.CreateParam("@TASK_TD_MOD_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
		}
		param.Add(DalDataAccess.CreateParam("@TASK_PRIORITY", ((TaskExternalData)data).Priority, DbType.Int16, ParameterDirection.Input));
		param.Add(DalDataAccess.CreateParam("@TASK_IS_EFFORT_DRIVEN", ((TaskExternalData)data).EffortDriven, DbType.Boolean, ParameterDirection.Input));
		param.Add(DalDataAccess.CreateParam("@TASK_IS_ROLLED_UP", ((TaskExternalData)data).Rolledup, DbType.Boolean, ParameterDirection.Input));
		param.Add(DalDataAccess.CreateParam("@TASK_IS_EXTERNAL", ((TaskExternalData)data).External, DbType.Boolean, ParameterDirection.Input));
		param.Add(DalDataAccess.CreateParam("@TASK_LEVELING_ADJUSTS_ASSN", ((TaskExternalData)data).LevelingAdjustsAssignment, DbType.Boolean, ParameterDirection.Input));
		AbsDateTime earlyStart = ((TaskExternalData)data).EarlyStart;
		DalDataAccess.AddParameterIfValid(param, "@TASK_EARLY_START", ((AbsDateTime)(ref earlyStart)).ToDateTime());
		AbsDateTime earlyFinish = ((TaskExternalData)data).EarlyFinish;
		DalDataAccess.AddParameterIfValid(param, "@TASK_EARLY_FINISH", ((AbsDateTime)(ref earlyFinish)).ToDateTime());
		AbsDateTime lateStart = ((TaskExternalData)data).LateStart;
		DalDataAccess.AddParameterIfValid(param, "@TASK_LATE_START", ((AbsDateTime)(ref lateStart)).ToDateTime());
		AbsDateTime lateFinish = ((TaskExternalData)data).LateFinish;
		DalDataAccess.AddParameterIfValid(param, "@TASK_LATE_FINISH", ((AbsDateTime)(ref lateFinish)).ToDateTime());
		AbsDateTime progress = ((TaskExternalData)data).Progress;
		DalDataAccess.AddParameterIfValid(param, "@TASK_SUMMARY_PROGRESS_DATE", ((AbsDateTime)(ref progress)).ToDateTime());
		param.Add(DalDataAccess.CreateParam("@TASK_START_SLACK", ((TaskExternalData)data).StartSlack.Units, DbType.Int32, ParameterDirection.Input));
		param.Add(DalDataAccess.CreateParam("@TASK_FINISH_SLACK", ((TaskExternalData)data).FinishSlack.Units, DbType.Int32, ParameterDirection.Input));
		param.Add(DalDataAccess.CreateParam("@TASK_FREE_SLACK", ((TaskExternalData)data).FreeSlack.Units, DbType.Int32, ParameterDirection.Input));
		param.Add(DalDataAccess.CreateParam("@TASK_TOTAL_SLACK", ((TaskExternalData)data).TotalSlack.Units, DbType.Int32, ParameterDirection.Input));
		param.Add(DalDataAccess.CreateParam("@TASK_IS_CRITICAL", ((TaskExternalData)data).IsCritical, DbType.Boolean, ParameterDirection.Input));
		AbsDateTime completeThrough = ((TaskExternalData)data).CompleteThrough;
		if (!((AbsDateTime)(ref completeThrough)).IsNA)
		{
			AbsDateTime completeThrough2 = ((TaskExternalData)data).CompleteThrough;
			param.Add(DalDataAccess.CreateParam("@TASK_COMPLETE_THROUGH", ((AbsDateTime)(ref completeThrough2)).ToDateTime(), DbType.DateTime, ParameterDirection.Input));
		}
		param.Add(DalDataAccess.CreateParam("@MOD_REV_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
	}

	internal ArrayList GetAssignmentSchedulingParameters(AssignmentRow data, bool create)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (!PopulateUpdateAssignmentParams(data, create, data.ContourData, out var param))
		{
			_project.Context.Error.AddGeneralErrorTag(896872807u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralInvalidColumnValue);
		}
		if (!Guid.Empty.Equals(data.SavedTaskGuid) && !data.taskGuid.Equals(data.SavedTaskGuid))
		{
			string text = "@TASK_UID";
			for (int i = 0; i < param.Count; i++)
			{
				if (param[i] is SqlParameter sqlParameter && text == sqlParameter.ParameterName)
				{
					sqlParameter.Value = data.SavedTaskGuid;
					break;
				}
			}
		}
		AddAssignmentSchedulingParameters(data, create, param);
		return param;
	}

	private Assignment.OtherType ComputeAssignmentOtherType(AssignmentRow assignmentRow)
	{
		Assignment.OtherType result = Assignment.OtherType.Regular;
		if (assignmentRow.rscGuid == ProjectMain.UnassignedGuid && assignmentRow.taskGuid != ProjectMain.UnassignedGuid && assignmentRow.taskGuid != Guid.Empty)
		{
			ITask val = ((SchedulingEngineData)_data).Tasks[assignmentRow.taskGuid];
			result = ((val != null && val.Work != 0) ? ((val.FixedCost == 0) ? Assignment.OtherType.TaskOnlyWork : Assignment.OtherType.FixedCostsAndTaskOnly) : ((val.FixedCost == 0) ? Assignment.OtherType.RegularUnassigned : Assignment.OtherType.FixedCosts));
		}
		return result;
	}

	internal void AddAssignmentSchedulingParameters(AssignmentRow data, bool create, ArrayList param)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		DateTime utcNow = DateTime.UtcNow;
		ProjectRow projectRow = ((SchedulingEngineData)_data).Projects[data.ProjectGuid] as ProjectRow;
		ULS.ShipAssertTag(926364532u, ULSCat.msoulscat_PS_ProjectStatus, projectRow != null, "Failed to load the project associated with this assignment.");
		if (create)
		{
			param.Add(DalDataAccess.CreateParam("@ASSN_DELAY_FMT", projectRow.durFormat & -33, DbType.Int16, ParameterDirection.Input));
			DalDataAccess.AddParameterIfValid(param, "@CREATED_DATE", utcNow);
			param.Add(DalDataAccess.CreateParam("@CREATED_REV_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
		}
		else
		{
			param.Add(DalDataAccess.CreateParam("@WASSN_LOCKDOWN_BY_MANAGER", data.fLockedByMgr, DbType.Boolean, ParameterDirection.Input));
		}
		param.Add(DalDataAccess.CreateParam("@ASSN_OTHER_TYPE", (int)ComputeAssignmentOtherType(data), DbType.Int32, ParameterDirection.Input));
		if (data.TimephasedDataModified && !create)
		{
			DalDataAccess.AddParameterIfValid(param, "@ASSN_TD_MOD_DATE", utcNow);
			param.Add(DalDataAccess.CreateParam("@ASSN_TD_MOD_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
		}
		param.Add(DalDataAccess.CreateParam("@MOD_REV_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
	}

	internal ArrayList GetResourceParameters(ResourceRow data, bool create)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		DateTime utcNow = DateTime.UtcNow;
		ArrayList arrayList = new ArrayList(18);
		arrayList.Add(DalDataAccess.CreateParam("@RES_UID", data.rscGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@RES_WORK", data.wrkTotal, DbType.Double, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@RES_REG_WORK", data.wrkRegular, DbType.Double, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@RES_OVT_WORK", data.wrkOvt, DbType.Double, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@RES_REM_WORK", data.wrkRemaining, DbType.Double, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@RES_REM_OVT_WORK", data.wrkRemainingOvt, DbType.Double, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@RES_ACT_WORK", data.wrkActual, DbType.Double, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@RES_ACT_OVT_WORK", data.wrkActualOvt, DbType.Double, ParameterDirection.Input));
		DalDataAccess.AddParameterIfValid(arrayList, "@RES_ASSN_START", data.dtStart);
		DalDataAccess.AddParameterIfValid(arrayList, "@RES_ASSN_FINISH", data.dtFinish);
		DalDataAccess.AddParameterIfValid(arrayList, "@RES_AVAIL_FROM", data.dtFrom);
		DalDataAccess.AddParameterIfValid(arrayList, "@RES_AVAIL_TO", data.dtTo);
		arrayList.Add(DalDataAccess.CreateParam("@RES_COST", data.costTotal, DbType.Double, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@RES_OVT_COST", data.costOvt, DbType.Double, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@RES_REM_COST", data.costRemaining, DbType.Double, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@RES_REM_OVT_COST", data.costRemainingOvt, DbType.Double, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@RES_ACT_COST", data.costActual, DbType.Double, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@RES_ACT_OVT_COST", data.costActualOvt, DbType.Double, ParameterDirection.Input));
		if (data.IsNew)
		{
			arrayList.Add(DalDataAccess.CreateParam("@RES_OPTINDX", System.Convert.ToDecimal(((ResourceExternalData)data).Id), DbType.Decimal, ParameterDirection.Input));
		}
		arrayList.Add(DalDataAccess.CreateParam("@RES_PCT_WORK_COMPLETE", ((ResourceExternalData)data).PercentWorkComplete, DbType.Int16, ParameterDirection.Input));
		if (((SchedulingEngineData)_data).Projects[((ResourceExternalData)data).ProjectGuid] is ProjectRow projectRow)
		{
			if (create)
			{
				DalDataAccess.AddParameterIfValid(arrayList, "@CREATED_DATE", utcNow);
				arrayList.Add(DalDataAccess.CreateParam("@CREATED_REV_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
			}
			arrayList.Add(DalDataAccess.CreateParam("@MOD_REV_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
			DalDataAccess.AddParameterIfValid(arrayList, "@MOD_DATE", utcNow);
			DalDataAccess.AddParameterIfValid(arrayList, "@RES_TD_MOD_DATE", utcNow);
			arrayList.Add(DalDataAccess.CreateParam("@RES_TD_MOD_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
		}
		return arrayList;
	}

	private static ArrayList CreateProjectSchedulingParameters(ProjectRow data, bool create)
	{
		ULS.ShipAssertTag(926364533u, ULSCat.msoulscat_PS_ProjectStatus, !create, "Project creation not supported.");
		ArrayList arrayList = new ArrayList(2);
		arrayList.Add(DalDataAccess.CreateParam("@PROJ_UID", data.projGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@PROJ_EXT_EDITED", ((ProjectExternalData)data).ExternallyEdited, DbType.Boolean, ParameterDirection.Input));
		DalDataAccess.AddParameterIfValid(arrayList, "@PROJ_INFO_START_DATE", data.dtStart);
		DalDataAccess.AddParameterIfValid(arrayList, "@PROJ_INFO_FINISH_DATE", data.dtFinish);
		arrayList.Add(DalDataAccess.CreateParam("@REV_RANK", data.RevisionRank, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MOD_REV_COUNTER", data.RevisionCount, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MOD_DATE", DateTime.UtcNow, DbType.DateTime, ParameterDirection.Input));
		if (RequiresEarnedValueRecalc(data))
		{
			arrayList.Add(DalDataAccess.CreateParam("@SET_STALE_FLAGS", 3, DbType.Int32, ParameterDirection.Input));
			arrayList.Add(DalDataAccess.CreateParam("@CLEAR_STALE_FLAGS", 16, DbType.Int32, ParameterDirection.Input));
		}
		return arrayList;
	}

	public virtual int UpdateProject(ProjectRow data)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		return base.store.Project.UpdateProjectData("MSP_DATAEDIT_SET_PROJECT_DATA", CreateProjectSchedulingParameters(data, create: false));
	}

	public int CreateTask(TaskRow data)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (!((IQueryGuid)((SchedulingEngineData)_data).Tasks).Contains(((TaskExternalData)data).ParentOutlineGuid))
		{
			return -1;
		}
		if (base.UseSavedStore || base.UseSubmittedStore)
		{
			if (Guid.Empty.Equals(data.SavedTaskGuid))
			{
				data.SavedTaskGuid = data.taskGuid;
			}
			ArrayList arrayList = new ArrayList(2);
			arrayList.Add(DalDataAccess.CreateParam("@TASK_UID", data.SavedTaskGuid, DbType.Guid, ParameterDirection.Input));
			arrayList.Add(DalDataAccess.CreateParam("@PROJ_UID", ((TaskExternalData)data).ProjectGuid, DbType.Guid, ParameterDirection.Input));
			base.store.Project.UpdateProjectData("MSP_WEB_SP_QRY_StatusApprovalCreateSavedTask", arrayList);
			if (base.UseSubmittedStore)
			{
				ArrayList arrayList2 = new ArrayList(2);
				arrayList2.Add(DalDataAccess.CreateParam("@TASK_UID", data.SavedTaskGuid, DbType.Guid, ParameterDirection.Input));
				arrayList2.Add(DalDataAccess.CreateParam("@PROJ_UID", ((TaskExternalData)data).ProjectGuid, DbType.Guid, ParameterDirection.Input));
				base.store.Project.UpdateProjectData("MSP_WEB_SP_QRY_RestoreSubmittedTask", arrayList2);
			}
			data.fNewTask = false;
			return UpdateTask(data);
		}
		return base.store.Project.UpdateProjectData("MSP_WINPROJ_CREATE_TASK", GetTaskSchedulingParameters(data, create: true));
	}

	public TaskRow MarkTaskCreated(ISvrDocEdit svrDocEdit, Guid projectID, Guid taskID, Guid parentID)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (!(((SchedulingEngineData)_data).Projects[projectID] is ProjectRow projectRow))
		{
			throw new ArgumentException("Invalid project ID.", "projectID");
		}
		if (!((IQueryGuid)((SchedulingEngineData)_data).Tasks).Contains(parentID))
		{
			parentID = ((ProjectExternalData)projectRow).ProjectSummaryTaskGuid;
		}
		((ProjectExternalData)projectRow).ExternallyEdited = true;
		TaskRow taskRow = new TaskRow(_data, projectRow);
		((TaskExternalData)taskRow).Guid = taskID;
		if (svrDocEdit.GetDataForTask(taskID) != null)
		{
			svrDocEdit.GetDataForTask(taskID, taskRow);
		}
		else
		{
			((TaskExternalData)taskRow).ProjectGuid = projectID;
			((TaskExternalData)taskRow).ParentOutlineGuid = parentID;
			svrDocEdit.CreateTask(taskRow);
		}
		if (!((IQueryGuid)((SchedulingEngineData)_data).Tasks).Contains(taskID))
		{
			_data.Insert(projectID, taskRow);
			_newTasks.Add(taskID);
		}
		taskRow.PreviousDuration = RelTime.Zero;
		taskRow.PreviousStart = AbsDateTime.BadDate;
		taskRow.PreviousFinish = AbsDateTime.BadDate;
		taskRow.PreviousPercentComplete = 0;
		taskRow.PreviousCompleteThrough = AbsDateTime.BadDate;
		return taskRow;
	}

	public int UpdateTask(TaskRow data)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (((SchedulingEngineData)_data).Tasks[data.parentGuid] is TaskRow taskRow && ((TaskExternalData)data).Guid != data.parentGuid)
		{
			data.outlineLevel = (short)(taskRow.outlineLevel + 1);
		}
		string storedProcedureName = (base.UseSubmittedStore ? "MSP_DATAEDIT_SET_TASK_SUBMITTED_DATA" : (base.UseSavedStore ? "MSP_DATAEDIT_SET_TASKSAVED_DATA" : "MSP_DATAEDIT_SET_TASK_DATA"));
		return base.store.Project.UpdateProjectData(storedProcedureName, GetTaskSchedulingParameters(data, create: false));
	}

	public void DeleteTask(Guid taskID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (!((IQueryGuid)((SchedulingEngineData)_data).Tasks).Contains(taskID))
		{
			return;
		}
		TaskRow taskRow = ((SchedulingEngineData)_data).Tasks[taskID] as TaskRow;
		ULS.ShipAssertTag(926364534u, ULSCat.msoulscat_PS_ProjectStatus, taskRow != null);
		Guid projectGuid = ((TaskExternalData)taskRow).ProjectGuid;
		HashSet<Guid> hashSet = EnsureDeletedDependenciesList(projectGuid);
		Guid[] taskPredecessors = _data.GetTaskPredecessors(projectGuid, taskID);
		if (taskPredecessors != null)
		{
			for (int i = 0; i < taskPredecessors.Length; i++)
			{
				if (!hashSet.Contains(taskPredecessors[i]))
				{
					DeleteLink(projectGuid, taskPredecessors[i]);
				}
			}
		}
		taskPredecessors = _data.GetTaskSuccessors(projectGuid, taskID);
		if (taskPredecessors != null)
		{
			for (int j = 0; j < taskPredecessors.Length; j++)
			{
				if (!hashSet.Contains(taskPredecessors[j]))
				{
					DeleteLink(projectGuid, taskPredecessors[j]);
				}
			}
		}
		taskPredecessors = _data.GetAllAssnForTask(projectGuid, taskID);
		if (taskPredecessors != null)
		{
			for (int k = 0; k < taskPredecessors.Length; k++)
			{
				AssignmentRow assignmentRow = ((SchedulingEngineData)_data).Assignments[taskPredecessors[k]] as AssignmentRow;
				ULS.ShipAssertTag(926364535u, ULSCat.msoulscat_PS_ProjectStatus, assignmentRow != null);
				DeleteAssignmentCore(assignmentRow);
			}
		}
		HashSet<Guid> hashSet2 = EnsureDeletedTasksList(projectGuid);
		hashSet2.Add(taskID);
		_data.DeleteTask(taskID);
		if (_newTasks != null && _newTasks.Contains(taskID))
		{
			_newTasks.Remove(taskID);
		}
	}

	internal HashSet<Guid> EnsureDeletedTasksList(Guid projectID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		HashSet<Guid> hashSet = null;
		return _deletedTasksForProject.ContainsKey(projectID) ? _deletedTasksForProject[projectID] : (_deletedTasksForProject[projectID] = new HashSet<Guid>());
	}

	public int CreateAssignment(AssignmentRow data)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (base.UseSavedStore || base.UseSubmittedStore)
		{
			if (data.SavedTaskGuid != data.taskGuid)
			{
				ArrayList arrayList = new ArrayList(5);
				arrayList.Add(DalDataAccess.CreateParam("@ASSN_UID", data.assnGuid, DbType.Guid, ParameterDirection.Input));
				arrayList.Add(DalDataAccess.CreateParam("@PROJ_UID", data.ProjectGuid, DbType.Guid, ParameterDirection.Input));
				arrayList.Add(DalDataAccess.CreateParam("@TASK_UID", data.SavedTaskGuid, DbType.Guid, ParameterDirection.Input));
				arrayList.Add(DalDataAccess.CreateParam("@TASK_PUBLISHED_UID", data.TaskGuid, DbType.Guid, ParameterDirection.Input));
				arrayList.Add(DalDataAccess.CreateParam("@RES_UID", data.rscGuid, DbType.Guid, ParameterDirection.Input));
				arrayList.Add(DalDataAccess.CreateParam("@WRES_UID_MANAGER", data.mgrGuid, DbType.Guid, ParameterDirection.Input));
				base.store.Project.UpdateProjectData("MSP_WEB_SP_QRY_StatusApprovalCreateSavedTaskWithAssignment", arrayList);
			}
			else
			{
				ArrayList arrayList2 = new ArrayList(4);
				arrayList2.Add(DalDataAccess.CreateParam("@ASSN_UID", data.assnGuid, DbType.Guid, ParameterDirection.Input));
				arrayList2.Add(DalDataAccess.CreateParam("@PROJ_UID", data.ProjectGuid, DbType.Guid, ParameterDirection.Input));
				arrayList2.Add(DalDataAccess.CreateParam("@TASK_UID", data.SavedTaskGuid, DbType.Guid, ParameterDirection.Input));
				arrayList2.Add(DalDataAccess.CreateParam("@RES_UID", data.rscGuid, DbType.Guid, ParameterDirection.Input));
				arrayList2.Add(DalDataAccess.CreateParam("@WRES_UID_MANAGER", data.mgrGuid, DbType.Guid, ParameterDirection.Input));
				base.store.Project.UpdateProjectData("MSP_WEB_SP_QRY_StatusApprovalCreateSavedAssignment", arrayList2);
			}
			if (base.UseSubmittedStore)
			{
				base.store.Statusing.RestoreSubmittedAssignment(data.assnGuid);
			}
			data.fNewAssn = true;
			data.fIsNew = true;
			return UpdateAssignment(data);
		}
		return base.store.Project.UpdateProjectData("MSP_WINPROJ_CREATE_ASSIGNMENT", GetAssignmentSchedulingParameters(data, create: true));
	}

	public AssignmentRow MarkAssignmentCreated(ISvrDocEdit svrDocEdit, Guid projectID, Guid taskID, Guid assignmentID, Guid resourceID, Guid managerID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (!(((SchedulingEngineData)_data).Projects[projectID] is ProjectRow projectRow))
		{
			throw new ArgumentException("Invalid project ID.", "projectID");
		}
		((ProjectExternalData)projectRow).ExternallyEdited = true;
		AssignmentRow assignmentRow = new AssignmentRow(_data);
		assignmentRow.Guid = assignmentID;
		if (svrDocEdit.GetDataForAssignment(assignmentID) != null)
		{
			svrDocEdit.GetDataForAssignment(assignmentID, assignmentRow);
		}
		else
		{
			assignmentRow.ProjectGuid = projectID;
			assignmentRow.TaskGuid = taskID;
			assignmentRow.AssignedResourceGuid = resourceID;
			svrDocEdit.CreateAssignment(assignmentRow);
			assignmentRow.mgrGuid = managerID;
			if (projectRow.trackingMode == 0)
			{
				assignmentRow.trackingMode = _data.DefaultTrackingMode;
			}
			else
			{
				assignmentRow.trackingMode = projectRow.trackingMode;
			}
		}
		if (!((IQueryGuid)((SchedulingEngineData)_data).Assignments).Contains(assignmentID))
		{
			_data.Insert(projectID, assignmentRow);
		}
		if (!_newAssignments.Contains(assignmentID))
		{
			_newAssignments.Add(assignmentID);
		}
		return assignmentRow;
	}

	public int UpdateAssignment(AssignmentRow data)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (data.TimephasedDataModified && data.Work == 0)
		{
			data.hwdtb = new CturWork();
		}
		string storedProcedureName = (base.UseSubmittedStore ? "MSP_DATAEDIT_SET_ASSIGNMENT_SUBMITTED_DATA" : (base.UseSavedStore ? "MSP_DATAEDIT_SET_ASSIGNMENTSAVED_DATA" : "MSP_DATAEDIT_SET_ASSIGNMENT_DATA"));
		return base.store.Project.UpdateProjectData(storedProcedureName, GetAssignmentSchedulingParameters(data, create: false));
	}

	internal void MarkAsNotNew(Guid assnGuid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (((IQueryGuid)((SchedulingEngineData)_data).Assignments).Contains(assnGuid) && !_newAssignments.Contains(assnGuid))
		{
			AssignmentRow assignmentRow = ((SchedulingEngineData)_data).Assignments[assnGuid] as AssignmentRow;
			assignmentRow.fNewAssn = false;
			assignmentRow.fIsNew = false;
		}
	}

	public void DeleteAssignment(Guid assignmentID, bool deleteTaskIfLastAssignment)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (((IQueryGuid)((SchedulingEngineData)_data).Assignments).Contains(assignmentID))
		{
			bool flag = false;
			AssignmentRow assignmentRow = ((SchedulingEngineData)_data).Assignments[assignmentID] as AssignmentRow;
			ULS.ShipAssertTag(926364536u, ULSCat.msoulscat_PS_ProjectStatus, assignmentRow != null);
			Guid projectGuid = assignmentRow.ProjectGuid;
			if (deleteTaskIfLastAssignment)
			{
				Guid[] allAssnForTask = _data.GetAllAssnForTask(projectGuid, assignmentRow.TaskGuid);
				ULS.ShipAssertTag(926364537u, ULSCat.msoulscat_PS_ProjectStatus, allAssnForTask != null && allAssnForTask.Length >= 1, "Assignment to delete must have a valid task.");
				flag = allAssnForTask.Length == 1;
			}
			DeleteAssignmentCore(assignmentRow);
			if (flag)
			{
				DeleteTask(assignmentRow.TaskGuid);
			}
		}
		if (_newAssignments != null && _newAssignments.Contains(assignmentID))
		{
			_newAssignments.Remove(assignmentID);
		}
	}

	private void AddToDeletedAssignments(Guid projectID, Guid assignmentID)
	{
		HashSet<Guid> hashSet = EnsureDeletedAssignmentList(projectID);
		ULS.ShipAssertTag(926364538u, ULSCat.msoulscat_PS_ProjectStatus, hashSet != null);
		hashSet.Add(assignmentID);
		if (_newAssignments != null && _newAssignments.Contains(assignmentID))
		{
			_newAssignments.Remove(assignmentID);
		}
	}

	private void DeleteAssignmentCore(AssignmentRow assignment)
	{
		AddToDeletedAssignments(assignment.ProjectGuid, assignment.Guid);
		_data.DeleteAssignmentCore(assignment.Guid);
	}

	internal void InsertAssignment(Guid projGuid, AssignmentRow assignment)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		_data.Insert(projGuid, assignment);
		if (_newAssignments == null)
		{
			_newAssignments = new HashSet<Guid>();
		}
		_newAssignments.Add(assignment.Guid);
	}

	public bool Delegate(ISvrDocEdit svrDocEdit, Guid projectID, Guid taskID, Guid assignmentID, DateTime fromDate, Guid[] newResourceID, Guid[] newDelegateAssignmentID, Guid delegatorID)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (newResourceID == null || newResourceID.Length == 0)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
			{
				_context.Error.SendTraceTag(947153456u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Cannot delegate assignment {0} for task {1}, project {2} to null or empty resource set", assignmentID, taskID, projectID);
			}
			return false;
		}
		if (!(((SchedulingEngineData)_data).Assignments[assignmentID] is AssignmentRow assignmentRow))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
			{
				_context.Error.SendTraceTag(947153457u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Cannot delegate null assignment {0} for task {1}, project {2}", assignmentID, taskID, projectID);
			}
			return false;
		}
		DateTime dateTime = fromDate;
		AbsDateTime finish = assignmentRow.Finish;
		if (dateTime > ((AbsDateTime)(ref finish)).ToDateTime())
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
			{
				IPSError error = _context.Error;
				ULSCat msoulscat_PS_ProjectStatus = ULSCat.msoulscat_PS_ProjectStatus;
				object[] array = new object[5]
				{
					assignmentID,
					taskID,
					projectID,
					fromDate.ToString(),
					null
				};
				AbsDateTime finish2 = assignmentRow.Finish;
				array[4] = ((AbsDateTime)(ref finish2)).ToDateTime().ToString();
				error.SendTraceTag(947153458u, msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Cannot delegate assignment {0} for task {1}, project {2} as fromdate {3} is greater than assignment finish date", array);
			}
			return false;
		}
		if (assignmentRow.rscGuid == ProjectMain.UnassignedGuid)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
			{
				_context.Error.SendTraceTag(947153459u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Cannot delegate unassigned assignment {0} for task {1}, project {2}", assignmentID, taskID, projectID);
			}
			return false;
		}
		if (!delegatorID.Equals(assignmentRow.ownerGuid))
		{
			if (!(((SchedulingEngineData)_data).Resources[assignmentRow.rscGuid] is ResourceRow resourceRow))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
				{
					_context.Error.SendTraceTag(947153460u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Cannot delegate assignment {0} for task {1}, project {2} as delegator {3} is not the assignment owner {4}, and owner resource is not on project", assignmentID, taskID, projectID, delegatorID, assignmentRow.ownerGuid);
				}
				return false;
			}
			if (!resourceRow.isTeam)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
				{
					_context.Error.SendTraceTag(947153461u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Cannot delegate non-team resource assignment {0} for task {1}, project {2} as delegator {3} is not the assignment owner {4}", assignmentID, taskID, projectID, delegatorID, assignmentRow.ownerGuid);
				}
				return false;
			}
		}
		DateTime dateTime2;
		if (!Validate.CheckDate(fromDate))
		{
			AbsDateTime start = assignmentRow.Start;
			dateTime2 = ((AbsDateTime)(ref start)).ToDateTime();
		}
		else
		{
			dateTime2 = fromDate;
		}
		fromDate = dateTime2;
		if (!ValidateAssignmentsOnTask(projectID, taskID, newResourceID))
		{
			return false;
		}
		for (int i = 0; i < newResourceID.Length; i++)
		{
			ResourceRow resourceRow2 = ((SchedulingEngineData)_data).Resources[newResourceID[i]] as ResourceRow;
			if (resourceRow2 == null)
			{
				resourceRow2 = MarkResourceCreated(svrDocEdit, projectID, newResourceID[i], isEnterprise: true);
				svrDocEdit.GetDataForResource(newResourceID[i], resourceRow2);
			}
			ULS.ShipAssertTag(926364769u, ULSCat.msoulscat_PS_ProjectStatus, ((IQueryGuid)((SchedulingEngineData)_data).Resources).Contains(newResourceID[i]));
		}
		Guid[] array2 = svrDocEdit.DelegateAssignment(assignmentID, fromDate, newResourceID, newDelegateAssignmentID, null);
		svrDocEdit.GetDataForAssignment(assignmentID, assignmentRow);
		Guid[] array3 = new Guid[array2.Length];
		for (int j = 0; j < array2.Length; j++)
		{
			if (array2[j] != Guid.Empty)
			{
				AssignmentRow assignmentRow2 = ((SchedulingEngineData)_data).Assignments[array2[j]] as AssignmentRow;
				if (assignmentRow2 == null)
				{
					assignmentRow2 = MarkAssignmentCreated(svrDocEdit, projectID, taskID, array2[j], newResourceID[j], assignmentRow.mgrGuid);
				}
				else
				{
					svrDocEdit.GetDataForAssignment(assignmentRow2.Guid, assignmentRow2);
				}
				ULS.ShipAssertTag(926364770u, ULSCat.msoulscat_PS_ProjectStatus, ((IQueryGuid)((SchedulingEngineData)_data).Assignments).Contains(array2[j]));
				ref Guid reference = ref array3[j];
				reference = assignmentRow2.AssignedResourceGuid;
				continue;
			}
			return false;
		}
		if (assignmentRow.Work <= 0 && assignmentRow.Start <= assignmentRow.Finish)
		{
			DeleteAssignment(assignmentID, deleteTaskIfLastAssignment: true);
			svrDocEdit.DeleteData(3, assignmentID);
			svrDocEdit.RecomputeTask(taskID, fRecomputeWork: false, fRecomputeDur: true, bSetDirty: false, fAssignmentsChanging: true);
		}
		if (!(((SchedulingEngineData)_data).Tasks[taskID] is TaskRow taskData))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
			{
				_context.Error.SendTraceTag(1718052659u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Cannot find task {0}", taskID);
			}
			return false;
		}
		svrDocEdit.GetDataForTask(taskID, taskData);
		return true;
	}

	internal bool ValidateAssignmentsOnTask(Guid projectID, Guid taskID, Guid[] newResourceID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		Guid[] allAssnForTask = _data.GetAllAssnForTask(projectID, taskID);
		Guid[] array;
		if (allAssnForTask == null)
		{
			array = newResourceID;
		}
		else
		{
			int num = 0;
			if (newResourceID == null)
			{
				array = new Guid[allAssnForTask.Length];
			}
			else
			{
				array = new Guid[newResourceID.Length + allAssnForTask.Length];
				Array.Copy(newResourceID, array, newResourceID.Length);
				num = newResourceID.Length;
			}
			for (int i = 0; i < allAssnForTask.Length; i++)
			{
				if (((SchedulingEngineData)_data).Assignments[allAssnForTask[i]] is AssignmentRow assignmentRow)
				{
					ref Guid reference = ref array[num++];
					reference = assignmentRow.AssignedResourceGuid;
				}
			}
		}
		if (array.Length > 1)
		{
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] == ProjectMain.UnassignedGuid)
				{
					return false;
				}
			}
		}
		return true;
	}

	internal HashSet<Guid> EnsureDeletedAssignmentList(Guid projectID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		HashSet<Guid> hashSet = null;
		return _deletedAssignmentsForProject.ContainsKey(projectID) ? _deletedAssignmentsForProject[projectID] : (_deletedAssignmentsForProject[projectID] = new HashSet<Guid>());
	}

	private double NextResourceOptIndex(Guid projectID)
	{
		if (_nextResourceOptIndex == null)
		{
			_nextResourceOptIndex = new Dictionary<Guid, double>(1);
		}
		if (!_nextResourceOptIndex.ContainsKey(projectID))
		{
			_nextResourceOptIndex[projectID] = _project.Context.Dal.Working.Project.GetLastResourceInsertInfo(projectID);
		}
		_nextResourceOptIndex[projectID] += 1.0;
		return _nextResourceOptIndex[projectID];
	}

	public ResourceRow MarkResourceCreated(ISvrDocEdit svrDocEdit, Guid projectID, Guid resourceID, bool isEnterprise)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		ResourceRow resourceRow;
		if (isEnterprise)
		{
			resourceRow = GetDataForEnterpriseResource(resourceID) as ResourceRow;
			if (resourceRow == null)
			{
				throw new ArgumentException("The specified ID does not correspond to a valid enterprise resource.", "resourceID");
			}
			if (GetDataForEnterpriseCalendar(resourceRow.calGuid) is CalendarRow calendarRow)
			{
				if (((BasicCalendar)calendarRow).BaseCalendarGuid != Guid.Empty && !((IQueryGuid)((SchedulingEngineData)_data).Calendars).Contains(((BasicCalendar)calendarRow).BaseCalendarGuid) && GetDataForEnterpriseCalendar(((BasicCalendar)calendarRow).BaseCalendarGuid) is CalendarRow calendarRow2)
				{
					((SchedulingEngineData)_data).Calendars.Insert((ICalendar)(object)calendarRow2);
				}
				if (!((IQueryGuid)((SchedulingEngineData)_data).Calendars).Contains(resourceRow.calGuid))
				{
					((SchedulingEngineData)_data).Calendars.Insert((ICalendar)(object)calendarRow);
				}
			}
		}
		else
		{
			resourceRow = new ResourceRow();
			svrDocEdit.CreateResource(resourceRow);
			((ResourceExternalData)resourceRow).Guid = resourceID;
		}
		ULS.ShipAssertTag(926364771u, ULSCat.msoulscat_PS_ProjectStatus, resourceRow != null);
		((ResourceExternalData)resourceRow).ProjectGuid = projectID;
		resourceRow.IsNew = true;
		((ResourceExternalData)resourceRow).Id = NextResourceOptIndex(projectID);
		if (!((IQueryGuid)((SchedulingEngineData)_data).Resources).Contains(resourceID))
		{
			_data.Insert(projectID, resourceRow);
			_newResources.Add(resourceID);
		}
		return resourceRow;
	}

	public int UpdateResource(ResourceRow data)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		return base.store.Project.UpdateProjectData("MSP_DATAEDIT_SET_RESOURCE_DATA", GetResourceParameters(data, create: false));
	}

	internal ArrayList GetLinkSchedulingParameters(LinkRow link, bool create)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		ProjectRow projectRow = ((SchedulingEngineData)_data).Projects[((DependencyExternalData)link).ProjectGuid] as ProjectRow;
		DateTime utcNow = DateTime.UtcNow;
		ArrayList arrayList = new ArrayList(9);
		arrayList.Add(DalDataAccess.CreateParam("@PROJ_UID", ((DependencyExternalData)link).ProjectGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@LINK_UID", link.linkGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@LINK_PRED_UID", link.predecessorTaskGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@LINK_SUCC_UID", link.successorTaskGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@LINK_TYPE", link.linkType, DbType.Int16, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@LINK_LAG_FMT", link.linkLagFormat, DbType.Int16, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@LINK_LAG", link.linkLag, DbType.Int32, ParameterDirection.Input));
		if (create)
		{
			DalDataAccess.AddParameterIfValid(arrayList, "@CREATED_DATE", utcNow);
			arrayList.Add(DalDataAccess.CreateParam("@CREATED_REV_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
		}
		arrayList.Add(DalDataAccess.CreateParam("@MOD_REV_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MOD_DATE", utcNow, DbType.DateTime, ParameterDirection.Input));
		return arrayList;
	}

	public void DeleteLink(Guid projectID, Guid linkID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (((IQueryGuid)((SchedulingEngineData)_data).Dependencies).Contains(linkID))
		{
			LinkRow linkRow = ((SchedulingEngineData)_data).Dependencies[linkID] as LinkRow;
			ULS.ShipAssertTag(1953722992u, ULSCat.msoulscat_PS_ProjectStatus, linkRow != null);
			DeleteLinkCore(projectID, linkRow);
		}
	}

	private void AddToDeletedLinks(Guid projectID, Guid linkID)
	{
		HashSet<Guid> hashSet = EnsureDeletedDependenciesList(projectID);
		ULS.ShipAssertTag(1953722993u, ULSCat.msoulscat_PS_ProjectStatus, hashSet != null);
		hashSet.Add(linkID);
	}

	private void DeleteLinkCore(Guid projectID, LinkRow link)
	{
		AddToDeletedLinks(projectID, link.linkGuid);
		_data.DeleteLink(link.linkGuid);
		if (_newLinks != null && _newLinks.Contains(link.linkGuid))
		{
			_newLinks.Remove(link.linkGuid);
		}
	}

	internal HashSet<Guid> EnsureDeletedDependenciesList(Guid projectID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		HashSet<Guid> hashSet = null;
		return _deletedDependenciesForProject.ContainsKey(projectID) ? _deletedDependenciesForProject[projectID] : (_deletedDependenciesForProject[projectID] = new HashSet<Guid>());
	}

	public int CreateLink(LinkRow link)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		return base.store.Project.UpdateProjectData("MSP_WINPROJ_CREATE_LINK", GetLinkSchedulingParameters(link, create: true));
	}

	protected override IAssnData NewAssnData()
	{
		return new AssignmentRow(_data);
	}

	protected override ICalData NewCalData()
	{
		return new CalendarRow(PSUtility.NewSequentialUid());
	}

	protected override IProjData NewProjData()
	{
		return new ProjectRow(_data);
	}

	protected override IRscData NewRscData()
	{
		return new ResourceRow();
	}

	protected override ITaskData NewTaskData()
	{
		return new TaskRow(_data, null);
	}

	protected virtual IDependency NewDependencyData()
	{
		return (IDependency)(object)new LinkRow();
	}

	public void GetBaselinesForAllTasks(Guid projectGuid)
	{
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		DataSet dataSet = _context.Dal.Working.Statusing.ReadAllTaskBaselinesForProject(projectGuid);
		if (dataSet == null || dataSet.Tables == null || 0 >= dataSet.Tables.Count || dataSet.Tables[0] == null || dataSet.Tables[0].Rows == null || 0 >= dataSet.Tables[0].Rows.Count)
		{
			return;
		}
		DataTable source = dataSet.Tables[0];
		foreach (TaskRow task in (IEnumerable)((SchedulingEngineData)_data).Tasks)
		{
			EnumerableRowCollection<DataRow> source2 = source.AsEnumerable();
			Func<DataRow, bool> predicate = (DataRow r) => r.Field<Guid>("TASK_UID") == ((TaskExternalData)task).Guid && r.Field<Guid>("PROJ_UID") == projectGuid;
			DataRow[] array = source2.Where(predicate).ToArray();
			if (array == null || 0 >= array.Length)
			{
				continue;
			}
			task.taskBaselines = new TaskBaseline[11];
			foreach (DataRow dataRow in array)
			{
				ProjDataRow projDataRow = new ProjDataRow(dataRow);
				short num2 = projDataRow.GetShort("TB_BASE_NUM");
				if (num2 < 0 || num2 > 10)
				{
					ULS.ShipAssertTag(947153462u, ULSCat.msoulscat_PS_ProjectStatus, false, "Invalid baseline contour data");
					continue;
				}
				task.taskBaselines[num2] = new TaskBaseline();
				task.taskBaselines[num2].fixedCost = projDataRow.GetCost("TB_BASE_FIXED_COST");
				task.taskBaselines[num2].fixedCostAccrual = projDataRow.GetShort("TB_BASE_FIXED_COST_ACCRUAL");
				task.taskBaselines[num2].duration = projDataRow.GetRelTime("TB_BASE_DUR");
				task.taskBaselines[num2].start = AbsDateTime.op_Implicit(projDataRow.GetDateTime("TB_BASE_START"));
				task.taskBaselines[num2].finish = AbsDateTime.op_Implicit(projDataRow.GetDateTime("TB_BASE_FINISH"));
				task.taskBaselines[num2].work = projDataRow.GetWork("TB_BASE_WORK");
				task.taskBaselines[num2].cost = projDataRow.GetCost("TB_BASE_COST");
				task.taskBaselines[num2].commitmentStart = AbsDateTime.op_Implicit(projDataRow.GetDateTime("TB_BASE_COMMITMENT_START"));
				task.taskBaselines[num2].commitmentFinish = AbsDateTime.op_Implicit(projDataRow.GetDateTime("TB_BASE_COMMITMENT_FINISH"));
				task.taskBaselines[num2].budgetWork = projDataRow.GetWork("TB_BASE_BUDGET_WORK");
				task.taskBaselines[num2].budgetCost = projDataRow.GetCost("TB_BASE_BUDGET_COST");
			}
		}
	}

	public bool Save(ModificationData modifications)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		return Save(modifications, setAssnTimephasedRevCounter: true);
	}

	public bool Save(ModificationData modifications, bool setAssnTimephasedRevCounter)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected O, but got Unknown
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected O, but got Unknown
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Invalid comparison between Unknown and I8
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Expected O, but got Unknown
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Expected O, but got Unknown
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		bool flag = base.UseSavedStore || base.UseSubmittedStore;
		Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>(modifications.Projects.Count);
		foreach (Modification project in modifications.Projects)
		{
			Modification val = project;
			ProjectRow projectRow = ((SchedulingEngineData)_data).Projects[val.Guid] as ProjectRow;
			if (!dictionary.ContainsKey(((ProjectExternalData)projectRow).Guid))
			{
				int revSeed;
				int revRank;
				if (flag)
				{
					_context.Dal.Operational.Project.GetLatestRevisionCounter(((ProjectExternalData)projectRow).Guid, out revSeed, out revRank);
				}
				else
				{
					_project.AcquireNextRevisionCounter(((ProjectExternalData)projectRow).Guid, out revRank, out revSeed);
				}
				projectRow.RevisionRank = revRank;
				projectRow.RevisionCount = revSeed;
				dictionary[((ProjectExternalData)projectRow).Guid] = null;
			}
		}
		bool flag2 = true;
		if (!flag)
		{
			flag2 &= ApplyDeleted();
		}
		flag2 &= ApplyInserted(flag);
		int num = 0;
		if (!flag)
		{
			foreach (KeyValuePair<Guid, HashSet<Guid>> updatedLocalCustomField in _updatedLocalCustomFields)
			{
				Guid key = updatedLocalCustomField.Key;
				HashSet<Guid> value = updatedLocalCustomField.Value;
				foreach (Guid item in value)
				{
					CustomFieldDataSet.CustomFieldsRow customFieldsRow = _cfSchemaDataSet.CustomFields.FindByMD_PROP_UID(item);
					if (customFieldsRow != null)
					{
						UpdateCustomFieldSecondaryUid(key, customFieldsRow);
					}
				}
			}
		}
		Dictionary<Guid, int> dictionary2 = new Dictionary<Guid, int>(modifications.Projects.Count);
		Dictionary<Guid, object> dictionary3 = new Dictionary<Guid, object>(modifications.Projects.Count);
		foreach (Modification task in modifications.Tasks)
		{
			Modification val2 = task;
			TaskRow taskRow = ((SchedulingEngineData)_data).Tasks[val2.Guid] as TaskRow;
			ULS.ShipAssertTag(926364773u, ULSCat.msoulscat_PS_ProjectStatus, taskRow != null, "Trying to write back changes for task that has not been loaded.");
			if (dictionary3.ContainsKey(((TaskExternalData)taskRow).Guid))
			{
				continue;
			}
			if (taskRow.winprojUniqueId == -1)
			{
				if (!dictionary2.ContainsKey(((TaskExternalData)taskRow).ProjectGuid))
				{
					dictionary2[((TaskExternalData)taskRow).ProjectGuid] = base.store.Project.GetTaskUniqueId(((TaskExternalData)taskRow).ProjectGuid);
				}
				dictionary2[((TaskExternalData)taskRow).ProjectGuid]++;
				taskRow.winprojUniqueId = dictionary2[((TaskExternalData)taskRow).ProjectGuid];
			}
			num += UpdateTask(taskRow);
			dictionary3[((TaskExternalData)taskRow).Guid] = null;
		}
		num = 0;
		Dictionary<Guid, object> dictionary4 = new Dictionary<Guid, object>(modifications.Projects.Count);
		foreach (Modification assignment in modifications.Assignments)
		{
			Modification val3 = assignment;
			AssignmentRow assignmentRow = ((SchedulingEngineData)_data).Assignments[val3.Guid] as AssignmentRow;
			ULS.ShipAssertTag(926364774u, ULSCat.msoulscat_PS_ProjectStatus, assignmentRow != null, "Trying to write back changes for assn that has not been loaded.");
			if (!dictionary4.ContainsKey(assignmentRow.Guid))
			{
				if (setAssnTimephasedRevCounter)
				{
					assignmentRow.TimephasedDataModified |= (val3.Changes & assignmentTimephasedProperties) != 0;
				}
				num += UpdateAssignment(assignmentRow);
				dictionary4[assignmentRow.Guid] = null;
			}
		}
		num = 0;
		if (!flag)
		{
			Dictionary<Guid, object> dictionary5 = new Dictionary<Guid, object>(modifications.Projects.Count);
			foreach (Modification resource in modifications.Resources)
			{
				Modification val4 = resource;
				ResourceRow resourceRow = ((SchedulingEngineData)_data).Resources[val4.Guid] as ResourceRow;
				ULS.ShipAssertTag(926364775u, ULSCat.msoulscat_PS_ProjectStatus, resourceRow != null, "Trying to write back changes for resource that has not been loaded.");
				if (!dictionary5.ContainsKey(((ResourceExternalData)resourceRow).Guid))
				{
					num += UpdateResource(resourceRow);
					dictionary5[((ResourceExternalData)resourceRow).Guid] = null;
				}
			}
		}
		if (!flag)
		{
			Dictionary<Guid, object> dictionary6 = new Dictionary<Guid, object>(modifications.Projects.Count);
			foreach (Modification project2 in modifications.Projects)
			{
				Modification val5 = project2;
				ProjectRow projectRow2 = ((SchedulingEngineData)_data).Projects[val5.Guid] as ProjectRow;
				if (!dictionary6.ContainsKey(((ProjectExternalData)projectRow2).Guid))
				{
					num += UpdateProject(projectRow2);
					base.store.Project.UpdateProjectAncestorRollups(((ProjectExternalData)projectRow2).Guid);
					dictionary6[((ProjectExternalData)projectRow2).Guid] = null;
				}
			}
		}
		FillCustomFieldPropIds(modifications);
		Dictionary<Guid, object> dictionary7 = new Dictionary<Guid, object>(modifications.Projects.Count);
		foreach (Modification project3 in modifications.Projects)
		{
			Modification val6 = project3;
			ProjectRow projectRow3 = ((SchedulingEngineData)_data).Projects[val6.Guid] as ProjectRow;
			if (dictionary7.ContainsKey(((ProjectExternalData)projectRow3).Guid))
			{
				continue;
			}
			if (_cfChangeDataSets.ContainsKey(val6.Guid))
			{
				ProjectDataSet projectDataSet = _cfChangeDataSets[val6.Guid];
				if (!flag)
				{
					base.store.Project.UpdateCustomFieldsForProject(val6.Guid, projectDataSet, projectRow3.RevisionCount);
				}
				else if (base.UseSavedStore && !base.UseSubmittedStore && projectDataSet.AssignmentCustomFields != null && projectDataSet.AssignmentCustomFields.Rows.Count > 0)
				{
					base.store.Project.UpdateDataTable(AssignmentCustomFieldValuesSavedTableInfo, projectDataSet.AssignmentCustomFields, -2);
				}
			}
			dictionary7[((ProjectExternalData)projectRow3).Guid] = null;
		}
		return flag2;
	}

	private void FillCustomFieldPropIds(ModificationData modifications)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Expected O, but got Unknown
		Dictionary<Guid, int?> dictionary = new Dictionary<Guid, int?>();
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (Modification project in modifications.Projects)
		{
			Modification val = project;
			ProjectRow projectRow = ((SchedulingEngineData)_data).Projects[val.Guid] as ProjectRow;
			if (!hashSet.Contains(((ProjectExternalData)projectRow).Guid) && _cfChangeDataSets.ContainsKey(val.Guid))
			{
				ProjectDataSet projectDataSet = _cfChangeDataSets[val.Guid];
				if (projectDataSet.ProjectCustomFields != null && projectDataSet.ProjectCustomFields.Rows.Count > 0)
				{
					foreach (ProjectDataSet.ProjectCustomFieldsRow projectCustomField in projectDataSet.ProjectCustomFields)
					{
						if (projectCustomField.RowState != DataRowState.Deleted && !projectCustomField.IsMD_PROP_UIDNull() && projectCustomField.IsMD_PROP_IDNull() && !dictionary.ContainsKey(projectCustomField.MD_PROP_UID))
						{
							dictionary.Add(projectCustomField.MD_PROP_UID, null);
						}
					}
				}
				if (projectDataSet.TaskCustomFields != null && projectDataSet.TaskCustomFields.Rows.Count > 0)
				{
					foreach (ProjectDataSet.TaskCustomFieldsRow taskCustomField in projectDataSet.TaskCustomFields)
					{
						if (taskCustomField.RowState != DataRowState.Deleted && !taskCustomField.IsMD_PROP_UIDNull() && taskCustomField.IsMD_PROP_IDNull() && !dictionary.ContainsKey(taskCustomField.MD_PROP_UID))
						{
							dictionary.Add(taskCustomField.MD_PROP_UID, null);
						}
					}
				}
				if (projectDataSet.ProjectResourceCustomFields != null && projectDataSet.ProjectResourceCustomFields.Rows.Count > 0)
				{
					foreach (ProjectDataSet.ProjectResourceCustomFieldsRow projectResourceCustomField in projectDataSet.ProjectResourceCustomFields)
					{
						if (projectResourceCustomField.RowState != DataRowState.Deleted && !projectResourceCustomField.IsMD_PROP_UIDNull() && projectResourceCustomField.IsMD_PROP_IDNull() && !dictionary.ContainsKey(projectResourceCustomField.MD_PROP_UID))
						{
							dictionary.Add(projectResourceCustomField.MD_PROP_UID, null);
						}
					}
				}
				if (projectDataSet.AssignmentCustomFields != null && projectDataSet.AssignmentCustomFields.Rows.Count > 0)
				{
					foreach (ProjectDataSet.AssignmentCustomFieldsRow assignmentCustomField in projectDataSet.AssignmentCustomFields)
					{
						if (assignmentCustomField.RowState != DataRowState.Deleted && !assignmentCustomField.IsMD_PROP_UIDNull() && assignmentCustomField.IsMD_PROP_IDNull() && !dictionary.ContainsKey(assignmentCustomField.MD_PROP_UID))
						{
							dictionary.Add(assignmentCustomField.MD_PROP_UID, null);
						}
					}
				}
			}
			hashSet.Add(((ProjectExternalData)projectRow).Guid);
		}
		_context.Dal.Operational.CustomField.GetEnterpriseCustomFieldPropIDsFromUIDs(dictionary);
		Guid[] array = (from t in dictionary
			where !t.Value.HasValue
			select t.Key).ToArray();
		Guid[] array2 = array;
		foreach (Guid guid in array2)
		{
			dictionary[guid] = CustomFields.ConvertMdPropUidToMdPropId(guid);
		}
		hashSet.Clear();
		foreach (Modification project2 in modifications.Projects)
		{
			Modification val2 = project2;
			ProjectRow projectRow2 = ((SchedulingEngineData)_data).Projects[val2.Guid] as ProjectRow;
			if (!hashSet.Contains(((ProjectExternalData)projectRow2).Guid) && _cfChangeDataSets.ContainsKey(val2.Guid))
			{
				ProjectDataSet projectDataSet2 = _cfChangeDataSets[val2.Guid];
				if (projectDataSet2.ProjectCustomFields != null && projectDataSet2.ProjectCustomFields.Rows.Count > 0)
				{
					foreach (ProjectDataSet.ProjectCustomFieldsRow projectCustomField2 in projectDataSet2.ProjectCustomFields)
					{
						if (projectCustomField2.RowState != DataRowState.Deleted && !projectCustomField2.IsMD_PROP_UIDNull() && projectCustomField2.IsMD_PROP_IDNull())
						{
							projectCustomField2.MD_PROP_ID = dictionary[projectCustomField2.MD_PROP_UID].Value;
						}
					}
				}
				if (projectDataSet2.TaskCustomFields != null && projectDataSet2.TaskCustomFields.Rows.Count > 0)
				{
					foreach (ProjectDataSet.TaskCustomFieldsRow taskCustomField2 in projectDataSet2.TaskCustomFields)
					{
						if (taskCustomField2.RowState != DataRowState.Deleted && !taskCustomField2.IsMD_PROP_UIDNull() && taskCustomField2.IsMD_PROP_IDNull())
						{
							taskCustomField2.MD_PROP_ID = dictionary[taskCustomField2.MD_PROP_UID].Value;
						}
					}
				}
				if (projectDataSet2.ProjectResourceCustomFields != null && projectDataSet2.ProjectResourceCustomFields.Rows.Count > 0)
				{
					foreach (ProjectDataSet.ProjectResourceCustomFieldsRow projectResourceCustomField2 in projectDataSet2.ProjectResourceCustomFields)
					{
						if (projectResourceCustomField2.RowState != DataRowState.Deleted && !projectResourceCustomField2.IsMD_PROP_UIDNull() && projectResourceCustomField2.IsMD_PROP_IDNull())
						{
							projectResourceCustomField2.MD_PROP_ID = dictionary[projectResourceCustomField2.MD_PROP_UID].Value;
						}
					}
				}
				if (projectDataSet2.AssignmentCustomFields != null && projectDataSet2.AssignmentCustomFields.Rows.Count > 0)
				{
					foreach (ProjectDataSet.AssignmentCustomFieldsRow assignmentCustomField2 in projectDataSet2.AssignmentCustomFields)
					{
						if (assignmentCustomField2.RowState != DataRowState.Deleted && !assignmentCustomField2.IsMD_PROP_UIDNull() && assignmentCustomField2.IsMD_PROP_IDNull())
						{
							assignmentCustomField2.MD_PROP_ID = dictionary[assignmentCustomField2.MD_PROP_UID].Value;
						}
					}
				}
			}
			hashSet.Add(((ProjectExternalData)projectRow2).Guid);
		}
	}

	private static bool RequiresEarnedValueRecalc(ProjectRow project)
	{
		return true;
	}

	public void CopyCustomFieldsOnReassignment(Guid projectID, Guid oldAssignmentUID, Guid[] newAssignmentUIDs)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (!_cfChangeDataSets.ContainsKey(projectID))
		{
			return;
		}
		ProjectDataSet projectDataSet = _cfChangeDataSets[projectID];
		string filterExpression = string.Concat("ASSN_UID = '", oldAssignmentUID, "'");
		DataRow[] array = projectDataSet.AssignmentCustomFields.Select(filterExpression);
		if (array == null || array.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			Guid guid = (Guid)array[i]["MD_PROP_UID"];
			DataRow[] array2 = _cfSchemaDataSet.CustomFields.Select(string.Concat("MD_PROP_UID_SECONDARY = '", guid, "'"));
			if (array2 == null || 0 >= array2.Length)
			{
				continue;
			}
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = (CustomFieldDataSet.CustomFieldsRow)array2[0];
			if (customFieldsRow.MD_PROP_COPY_ON_REASSIGNMENT)
			{
				object obj = array[i]["CODE_VALUE"];
				if (obj == null || obj is DBNull)
				{
					obj = DalDataAccess.GetCustomFieldValue(array[i]);
				}
				for (int j = 0; j < newAssignmentUIDs.Length; j++)
				{
					AddCustomFieldChange(projectID, 3, newAssignmentUIDs[j], guid, obj, projectDataSet, customFieldsRow, deleteExistingValues: false, useNewRow: false);
				}
			}
		}
	}

	public void InitCustomFields(Guid projectGuid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		_cfSchemaDataSet = _customFields.ReadCustomFields(string.Empty, autoCheckOut: false);
		CustomFieldDataSet dataSet = _context.Dal.Project.ReadProjectLocalCustomFieldDefinitions(projectGuid);
		_cfSchemaDataSet.Merge(dataSet);
		_cfSchemaDataSet.AcceptChanges();
		if (_customFieldDefinitionRow == null)
		{
			_customFieldDefinitionRow = new Dictionary<Guid, int>();
		}
		FillCustomFieldDefinitions(_cfSchemaDataSet, _customFieldDefinitionRow);
		foreach (ProjectRow item in (IEnumerable)((SchedulingEngineData)_data).Projects)
		{
			ProjectMain.EntitySqlFilter filter = (ProjectMain.EntitySqlFilter)4320;
			ProjectDataSet projectDataSet = base.store.Project.ReadProject(((ProjectExternalData)item).Guid, (int)filter);
			ULS.ShipAssertTag(926364776u, ULSCat.msoulscat_PS_ProjectStatus, !_cfChangeDataSets.ContainsKey(((ProjectExternalData)item).Guid), "Cannot add custom fields before calling InitCustomFields.");
			_cfChangeDataSets[((ProjectExternalData)item).Guid] = projectDataSet;
			int entity = 0;
			DataTable customFieldsTable = GetCustomFieldsTable(projectDataSet, entity);
			if (_projCFRowIndex == null)
			{
				_projCFRowIndex = new Dictionary<Guid, Dictionary<Guid, int>>();
			}
			if (_projMultiValueCFRowIndex == null)
			{
				_projMultiValueCFRowIndex = new Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, int>>>();
			}
			DataColumn customFieldsIDColumn = GetCustomFieldsIDColumn(projectDataSet, entity);
			DataColumn customFieldsPropertyUIDColumn = GetCustomFieldsPropertyUIDColumn(projectDataSet, entity);
			for (int i = 0; i < customFieldsTable.Rows.Count; i++)
			{
				Guid key = (Guid)customFieldsTable.Rows[i][customFieldsIDColumn];
				Guid key2 = (Guid)customFieldsTable.Rows[i][customFieldsPropertyUIDColumn];
				if (!_customFieldDefinitionRow.ContainsKey(key2))
				{
					continue;
				}
				if (!_projCFRowIndex.ContainsKey(key))
				{
					_projCFRowIndex.Add(key, new Dictionary<Guid, int>());
				}
				_projCFRowIndex[key][key2] = i;
				int index = _customFieldDefinitionRow[key2];
				CustomFieldDataSet.CustomFieldsRow customFieldsRow = (CustomFieldDataSet.CustomFieldsRow)_cfSchemaDataSet.CustomFields.Rows[index];
				if (customFieldsRow.MD_PROP_MAX_VALUES > 1)
				{
					if (!_projMultiValueCFRowIndex.ContainsKey(key))
					{
						_projMultiValueCFRowIndex.Add(key, new Dictionary<Guid, Dictionary<Guid, int>>());
					}
					if (!_projMultiValueCFRowIndex[key].ContainsKey(key2))
					{
						_projMultiValueCFRowIndex[key].Add(key2, new Dictionary<Guid, int>());
					}
					Guid key3 = (customFieldsTable.Rows[i].IsNull("CODE_VALUE") ? Guid.Empty : ((Guid)customFieldsTable.Rows[i]["CODE_VALUE"]));
					_projMultiValueCFRowIndex[key][key2].Add(key3, i);
				}
			}
			entity = 1;
			customFieldsTable = GetCustomFieldsTable(projectDataSet, entity);
			if (_taskCFRowIndex == null)
			{
				_taskCFRowIndex = new Dictionary<Guid, Dictionary<Guid, int>>();
			}
			if (_taskMultiValueCFRowIndex == null)
			{
				_taskMultiValueCFRowIndex = new Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, int>>>();
			}
			customFieldsIDColumn = GetCustomFieldsIDColumn(projectDataSet, entity);
			customFieldsPropertyUIDColumn = GetCustomFieldsPropertyUIDColumn(projectDataSet, entity);
			for (int j = 0; j < customFieldsTable.Rows.Count; j++)
			{
				Guid key4 = (Guid)customFieldsTable.Rows[j][customFieldsIDColumn];
				Guid key5 = (Guid)customFieldsTable.Rows[j][customFieldsPropertyUIDColumn];
				if (!_customFieldDefinitionRow.ContainsKey(key5))
				{
					continue;
				}
				if (!_taskCFRowIndex.ContainsKey(key4))
				{
					_taskCFRowIndex.Add(key4, new Dictionary<Guid, int>());
				}
				_taskCFRowIndex[key4][key5] = j;
				int index2 = _customFieldDefinitionRow[key5];
				CustomFieldDataSet.CustomFieldsRow customFieldsRow2 = (CustomFieldDataSet.CustomFieldsRow)_cfSchemaDataSet.CustomFields.Rows[index2];
				if (customFieldsRow2.MD_PROP_MAX_VALUES > 1)
				{
					if (!_taskMultiValueCFRowIndex.ContainsKey(key4))
					{
						_taskMultiValueCFRowIndex.Add(key4, new Dictionary<Guid, Dictionary<Guid, int>>());
					}
					if (!_taskMultiValueCFRowIndex[key4].ContainsKey(key5))
					{
						_taskMultiValueCFRowIndex[key4].Add(key5, new Dictionary<Guid, int>());
					}
					Guid key6 = (customFieldsTable.Rows[j].IsNull("CODE_VALUE") ? Guid.Empty : ((Guid)customFieldsTable.Rows[j]["CODE_VALUE"]));
					_taskMultiValueCFRowIndex[key4][key5].Add(key6, j);
				}
			}
			entity = 3;
			customFieldsTable = GetCustomFieldsTable(projectDataSet, entity);
			if (_assnCFRowIndex == null)
			{
				_assnCFRowIndex = new Dictionary<Guid, Dictionary<Guid, int>>();
			}
			if (_assnMultiValueCFRowIndex == null)
			{
				_assnMultiValueCFRowIndex = new Dictionary<Guid, Dictionary<Guid, Dictionary<Guid, int>>>();
			}
			customFieldsIDColumn = GetCustomFieldsIDColumn(projectDataSet, entity);
			customFieldsPropertyUIDColumn = GetCustomFieldsPropertyUIDColumn(projectDataSet, entity);
			for (int k = 0; k < customFieldsTable.Rows.Count; k++)
			{
				Guid key7 = (Guid)customFieldsTable.Rows[k][customFieldsIDColumn];
				Guid key8 = (Guid)customFieldsTable.Rows[k][customFieldsPropertyUIDColumn];
				if (!_customFieldDefinitionRow.ContainsKey(key8))
				{
					continue;
				}
				if (!_assnCFRowIndex.ContainsKey(key7))
				{
					_assnCFRowIndex.Add(key7, new Dictionary<Guid, int>());
				}
				_assnCFRowIndex[key7][key8] = k;
				int index3 = _customFieldDefinitionRow[key8];
				CustomFieldDataSet.CustomFieldsRow customFieldsRow3 = (CustomFieldDataSet.CustomFieldsRow)_cfSchemaDataSet.CustomFields.Rows[index3];
				if (customFieldsRow3.MD_PROP_MAX_VALUES > 1)
				{
					if (!_assnMultiValueCFRowIndex.ContainsKey(key7))
					{
						_assnMultiValueCFRowIndex.Add(key7, new Dictionary<Guid, Dictionary<Guid, int>>());
					}
					if (!_assnMultiValueCFRowIndex[key7].ContainsKey(key8))
					{
						_assnMultiValueCFRowIndex[key7].Add(key8, new Dictionary<Guid, int>());
					}
					Guid key9 = (customFieldsTable.Rows[k].IsNull("CODE_VALUE") ? Guid.Empty : ((Guid)customFieldsTable.Rows[k]["CODE_VALUE"]));
					_assnMultiValueCFRowIndex[key7][key8].Add(key9, k);
				}
			}
		}
		_cfChangeDataSets[projectGuid].ProjectCustomFields.INDICATOR_VALUEColumn.ReadOnly = false;
		_cfChangeDataSets[projectGuid].TaskCustomFields.INDICATOR_VALUEColumn.ReadOnly = false;
		_cfChangeDataSets[projectGuid].ProjectResourceCustomFields.INDICATOR_VALUEColumn.ReadOnly = false;
		_cfChangeDataSets[projectGuid].AssignmentCustomFields.INDICATOR_VALUEColumn.ReadOnly = false;
	}

	private static void FillCustomFieldDefinitions(CustomFieldDataSet _cfSchemaDataSet, Dictionary<Guid, int> customFieldDefinitionRow)
	{
		if (customFieldDefinitionRow == null)
		{
			return;
		}
		for (int i = 0; i < _cfSchemaDataSet.CustomFields.Rows.Count; i++)
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = (CustomFieldDataSet.CustomFieldsRow)_cfSchemaDataSet.CustomFields.Rows[i];
			customFieldDefinitionRow.Add(customFieldsRow.MD_PROP_UID, i);
			if (!customFieldsRow.IsMD_PROP_UID_SECONDARYNull())
			{
				customFieldDefinitionRow.Add(customFieldsRow.MD_PROP_UID_SECONDARY, i);
			}
		}
	}

	private static DataTable GetCustomFieldsTable(ProjectDataSet cfChangeDataSet, int entity)
	{
		return entity switch
		{
			0 => cfChangeDataSet.ProjectCustomFields, 
			1 => cfChangeDataSet.TaskCustomFields, 
			3 => cfChangeDataSet.AssignmentCustomFields, 
			2 => cfChangeDataSet.ProjectResourceCustomFields, 
			_ => throw new ArgumentException("Invalid DataEdit entity ID", "entity"), 
		};
	}

	private static DataColumn GetCustomFieldsIDColumn(ProjectDataSet cfChangeDataSet, int entity)
	{
		return entity switch
		{
			0 => cfChangeDataSet.ProjectCustomFields.PROJ_UIDColumn, 
			1 => cfChangeDataSet.TaskCustomFields.TASK_UIDColumn, 
			3 => cfChangeDataSet.AssignmentCustomFields.ASSN_UIDColumn, 
			2 => cfChangeDataSet.ProjectResourceCustomFields.RES_UIDColumn, 
			_ => throw new ArgumentException("Invalid DataEdit entity ID", "entity"), 
		};
	}

	private static DataColumn GetCustomFieldsPropertyUIDColumn(ProjectDataSet cfChangeDataSet, int entity)
	{
		return entity switch
		{
			0 => cfChangeDataSet.ProjectCustomFields.MD_PROP_UIDColumn, 
			1 => cfChangeDataSet.TaskCustomFields.MD_PROP_UIDColumn, 
			3 => cfChangeDataSet.AssignmentCustomFields.MD_PROP_UIDColumn, 
			2 => cfChangeDataSet.ProjectResourceCustomFields.MD_PROP_UIDColumn, 
			_ => throw new ArgumentException("Invalid DataEdit entity ID", "entity"), 
		};
	}

	public bool AddCustomFieldChange(Guid projectID, int entityTypeID, Guid uniqueID, Guid propertyID, object value, string cfName, CustomField.LocalType cfType)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		ULS.ShipAssertTag(926364778u, ULSCat.msoulscat_PS_ProjectStatus, _cfSchemaDataSet != null, "Must call InitCustomFields before attempting to log custom field change.");
		ProjectDataSet projectDataSet = null;
		if (_cfChangeDataSets.ContainsKey(projectID))
		{
			projectDataSet = _cfChangeDataSets[projectID];
		}
		else
		{
			ProjectDataSet projectDataSet2 = (_cfChangeDataSets[projectID] = new ProjectDataSet());
			projectDataSet = projectDataSet2;
		}
		ULS.ShipAssertTag(926364779u, ULSCat.msoulscat_PS_ProjectStatus, projectDataSet != null);
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = null;
		if (3 == entityTypeID)
		{
			DataRow[] array = _cfSchemaDataSet.CustomFields.Select(string.Concat("MD_PROP_UID_SECONDARY = '", propertyID, "'"));
			if (array != null && 0 < array.Length)
			{
				customFieldsRow = (CustomFieldDataSet.CustomFieldsRow)array[0];
			}
			else if (CustomFields.IsAssignmentLocalCustomField(propertyID))
			{
				Guid empty = Guid.Empty;
				empty = ((!CustomFields.IsTaskAssignmentLocalCustomField(propertyID)) ? CustomFields.GetResourceCustomFieldGuidForAssignmentLocalField(propertyID) : CustomFields.GetTaskCustomFieldGuidForAssignmentLocalField(propertyID));
				if (!Guid.Empty.Equals(empty))
				{
					customFieldsRow = _cfSchemaDataSet.CustomFields.FindByMD_PROP_UID(empty);
				}
				if (customFieldsRow != null)
				{
					customFieldsRow.MD_PROP_UID_SECONDARY = propertyID;
					customFieldsRow.MD_PROP_ID_SECONDARY = CustomFields.ConvertMdPropUidToMdPropId(propertyID);
					HashSet<Guid> hashSet = null;
					if (_updatedLocalCustomFields.ContainsKey(projectID))
					{
						hashSet = _updatedLocalCustomFields[projectID];
					}
					else
					{
						hashSet = new HashSet<Guid>();
						_updatedLocalCustomFields[projectID] = hashSet;
					}
					hashSet.Add(customFieldsRow.MD_PROP_UID);
				}
				else if (!Guid.Empty.Equals(empty))
				{
					customFieldsRow = CreateLocalCustomFieldDefinition(projectID, empty);
					if (customFieldsRow != null)
					{
						HashSet<Guid> hashSet2 = null;
						if (_newLocalCustomFields.ContainsKey(projectID))
						{
							hashSet2 = _newLocalCustomFields[projectID];
						}
						else
						{
							hashSet2 = new HashSet<Guid>();
							_newLocalCustomFields[projectID] = hashSet2;
						}
						hashSet2.Add(customFieldsRow.MD_PROP_UID);
					}
				}
			}
		}
		else
		{
			customFieldsRow = _cfSchemaDataSet.CustomFields.FindByMD_PROP_UID(propertyID);
		}
		if (customFieldsRow == null)
		{
			return false;
		}
		if (3 == entityTypeID && customFieldsRow.IsMD_PROP_UID_SECONDARYNull())
		{
			return false;
		}
		if (!customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull() && !Guid.Empty.Equals(customFieldsRow.MD_LOOKUP_TABLE_UID))
		{
			if (1 < customFieldsRow.MD_PROP_MAX_VALUES)
			{
				if (value is List<LookupTableValueData> list)
				{
					for (int i = 0; i < list.Count; i++)
					{
						AddCustomFieldChange(projectID, entityTypeID, uniqueID, propertyID, list[i].LTGuid, projectDataSet, customFieldsRow, 0 == i, useNewRow: true);
					}
				}
			}
			else
			{
				AddCustomFieldChange(projectID, entityTypeID, uniqueID, propertyID, ((LookupTableValueData)value).LTGuid, projectDataSet, customFieldsRow, deleteExistingValues: false, useNewRow: false);
			}
		}
		else
		{
			AddCustomFieldChange(projectID, entityTypeID, uniqueID, propertyID, value, projectDataSet, customFieldsRow, deleteExistingValues: false, useNewRow: false);
		}
		return true;
	}

	private bool AddCustomFieldChange(Guid projectID, int entityTypeID, Guid uniqueID, Guid propertyID, object value, ProjectDataSet cfChangeDataSet, CustomFieldDataSet.CustomFieldsRow cfSchemaRow, bool deleteExistingValues, bool useNewRow)
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		int num = cfSchemaRow.MD_PROP_ID;
		if (3 == entityTypeID)
		{
			propertyID = cfSchemaRow.MD_PROP_UID_SECONDARY;
			num = cfSchemaRow.MD_PROP_ID_SECONDARY;
		}
		bool isNewRow = false;
		DataRow customFieldsRow = GetCustomFieldsRow(entityTypeID, projectID, uniqueID, propertyID, cfChangeDataSet, deleteExistingValues, useNewRow, out isNewRow);
		if (isNewRow)
		{
			customFieldsRow["MD_PROP_UID"] = propertyID;
			customFieldsRow["MD_PROP_ID"] = num;
			customFieldsRow["FIELD_TYPE_ENUM"] = cfSchemaRow.MD_PROP_TYPE_ENUM;
		}
		if (!cfSchemaRow.IsMD_LOOKUP_TABLE_UIDNull())
		{
			customFieldsRow["CODE_VALUE"] = value;
		}
		else
		{
			CustomField.LocalType mD_PROP_TYPE_ENUM = (CustomField.LocalType)cfSchemaRow.MD_PROP_TYPE_ENUM;
			if (ConvertCustomFieldValue(mD_PROP_TYPE_ENUM, ref value))
			{
				switch (mD_PROP_TYPE_ENUM)
				{
				case CustomField.LocalType.Text:
					customFieldsRow["TEXT_VALUE"] = System.Convert.ToString(value);
					break;
				case CustomField.LocalType.Cost:
					customFieldsRow["NUM_VALUE"] = System.Convert.ToDecimal(value);
					break;
				case CustomField.LocalType.Number:
					customFieldsRow["NUM_VALUE"] = System.Convert.ToDecimal(value);
					break;
				case CustomField.LocalType.Duration:
					customFieldsRow["DUR_VALUE"] = ((typeof(RelTime) == value.GetType()) ? ((RelTime)value).Units : System.Convert.ToInt32(value));
					if (customFieldsRow.IsNull("DUR_FMT"))
					{
						customFieldsRow["DUR_FMT"] = 7;
					}
					break;
				case CustomField.LocalType.Flag:
					customFieldsRow["FLAG_VALUE"] = System.Convert.ToBoolean(value);
					break;
				case CustomField.LocalType.Date:
				case CustomField.LocalType.FinishDate:
				case CustomField.LocalType.StartDate:
					customFieldsRow["DATE_VALUE"] = System.Convert.ToDateTime(value);
					break;
				default:
					ULS.ShipAssertTag(926364780u, ULSCat.msoulscat_PS_ProjectStatus, false, "Invalid property type.");
					break;
				}
			}
		}
		if (isNewRow)
		{
			DataTable dataTable = null;
			switch (entityTypeID)
			{
			case 0:
				dataTable = cfChangeDataSet.ProjectCustomFields;
				if (!_projCFRowIndex.ContainsKey(uniqueID))
				{
					_projCFRowIndex.Add(uniqueID, new Dictionary<Guid, int>());
				}
				_projCFRowIndex[uniqueID][propertyID] = dataTable.Rows.Count;
				break;
			case 1:
				dataTable = cfChangeDataSet.TaskCustomFields;
				if (!_taskCFRowIndex.ContainsKey(uniqueID))
				{
					_taskCFRowIndex.Add(uniqueID, new Dictionary<Guid, int>());
				}
				_taskCFRowIndex[uniqueID][propertyID] = dataTable.Rows.Count;
				break;
			case 3:
				dataTable = cfChangeDataSet.AssignmentCustomFields;
				if (!_assnCFRowIndex.ContainsKey(uniqueID))
				{
					_assnCFRowIndex.Add(uniqueID, new Dictionary<Guid, int>());
				}
				_assnCFRowIndex[uniqueID][propertyID] = dataTable.Rows.Count;
				break;
			}
			ULS.ShipAssertTag(926364781u, ULSCat.msoulscat_PS_ProjectStatus, dataTable != null, "Invalid custom field entity type.");
			dataTable.Rows.Add(customFieldsRow);
		}
		return true;
	}

	private static bool ConvertCustomFieldValue(CustomField.LocalType type, ref object value)
	{
		bool result = true;
		switch (type)
		{
		case CustomField.LocalType.Cost:
			if (value is string)
			{
				result = decimal.TryParse(value.ToString(), out var result3);
				value = result3;
			}
			break;
		case CustomField.LocalType.Number:
			if (value is string)
			{
				result = decimal.TryParse(value.ToString(), out var result5);
				value = result5;
			}
			break;
		case CustomField.LocalType.Duration:
			if (value is string)
			{
				result = int.TryParse(value.ToString(), out var result6);
				value = result6;
			}
			break;
		case CustomField.LocalType.Flag:
			if (value is string)
			{
				result = bool.TryParse(value.ToString(), out var result4);
				value = result4;
			}
			break;
		case CustomField.LocalType.Date:
		case CustomField.LocalType.FinishDate:
		case CustomField.LocalType.StartDate:
			if (value is string)
			{
				result = DateTime.TryParse(value.ToString(), out var result2);
				value = result2;
			}
			break;
		default:
			result = false;
			break;
		case CustomField.LocalType.Text:
			break;
		}
		return result;
	}

	private DataRow GetCustomFieldsRow(int entityTypeID, Guid projectID, Guid uniqueID, Guid propertyID, ProjectDataSet cfChangeDataSet, bool deleteExistingValues, bool useNewRow, out bool isNewRow)
	{
		DataRow dataRow = null;
		ULS.ShipAssertTag(926364782u, ULSCat.msoulscat_PS_ProjectStatus, _taskCFRowIndex != null, "Trying to add custom field change without calling InitCustomFields.");
		ULS.ShipAssertTag(926364783u, ULSCat.msoulscat_PS_ProjectStatus, _assnCFRowIndex != null, "Trying to add custom field change without calling InitCustomFields.");
		isNewRow = true;
		int index = -1;
		if (deleteExistingValues)
		{
			switch (entityTypeID)
			{
			case 0:
			{
				DataRow[] array5 = cfChangeDataSet.ProjectCustomFields.Select(string.Concat("MD_PROP_UID = '", propertyID, "'"));
				if (array5 != null)
				{
					DataRow[] array6 = array5;
					foreach (DataRow dataRow4 in array6)
					{
						dataRow4.Delete();
					}
				}
				break;
			}
			case 3:
			{
				DataRow[] array3 = cfChangeDataSet.AssignmentCustomFields.Select(string.Concat("ASSN_UID = '", uniqueID, "' AND MD_PROP_UID = '", propertyID, "'"));
				if (array3 != null)
				{
					DataRow[] array4 = array3;
					foreach (DataRow dataRow3 in array4)
					{
						dataRow3.Delete();
					}
				}
				break;
			}
			case 2:
			{
				DataRow[] array7 = cfChangeDataSet.ProjectResourceCustomFields.Select(string.Concat("RES_UID = '", uniqueID, "' AND MD_PROP_UID = '", propertyID, "'"));
				if (array7 != null)
				{
					DataRow[] array8 = array7;
					foreach (DataRow dataRow5 in array8)
					{
						dataRow5.Delete();
					}
				}
				break;
			}
			case 1:
			{
				DataRow[] array = cfChangeDataSet.TaskCustomFields.Select(string.Concat("TASK_UID = '", uniqueID, "' AND MD_PROP_UID = '", propertyID, "'"));
				if (array != null)
				{
					DataRow[] array2 = array;
					foreach (DataRow dataRow2 in array2)
					{
						dataRow2.Delete();
					}
				}
				break;
			}
			}
		}
		if (useNewRow)
		{
			isNewRow = true;
			index = -1;
		}
		else
		{
			switch (entityTypeID)
			{
			case 3:
				isNewRow = !_assnCFRowIndex.ContainsKey(uniqueID) || !_assnCFRowIndex[uniqueID].ContainsKey(propertyID);
				index = (isNewRow ? (-1) : _assnCFRowIndex[uniqueID][propertyID]);
				break;
			case 1:
				isNewRow = !_taskCFRowIndex.ContainsKey(uniqueID) || !_taskCFRowIndex[uniqueID].ContainsKey(propertyID);
				index = (isNewRow ? (-1) : _taskCFRowIndex[uniqueID][propertyID]);
				break;
			case 0:
				isNewRow = !_projCFRowIndex.ContainsKey(uniqueID) || !_projCFRowIndex[uniqueID].ContainsKey(propertyID);
				index = (isNewRow ? (-1) : _projCFRowIndex[uniqueID][propertyID]);
				break;
			}
		}
		switch (entityTypeID)
		{
		case 0:
			if (isNewRow)
			{
				dataRow = cfChangeDataSet.ProjectCustomFields.NewProjectCustomFieldsRow();
				dataRow["CUSTOM_FIELD_UID"] = PSUtility.NewSequentialUid();
				dataRow["PROJ_UID"] = projectID;
			}
			else
			{
				dataRow = cfChangeDataSet.ProjectCustomFields[index];
			}
			break;
		case 1:
			if (isNewRow)
			{
				dataRow = cfChangeDataSet.TaskCustomFields.NewTaskCustomFieldsRow();
				dataRow["CUSTOM_FIELD_UID"] = PSUtility.NewSequentialUid();
				dataRow["PROJ_UID"] = projectID;
				dataRow["TASK_UID"] = uniqueID;
			}
			else
			{
				dataRow = cfChangeDataSet.TaskCustomFields[index];
			}
			break;
		case 2:
			if (isNewRow)
			{
				dataRow = cfChangeDataSet.ProjectResourceCustomFields.NewProjectResourceCustomFieldsRow();
				dataRow["CUSTOM_FIELD_UID"] = PSUtility.NewSequentialUid();
				dataRow["PROJ_UID"] = projectID;
				dataRow["RES_UID"] = uniqueID;
			}
			else
			{
				dataRow = cfChangeDataSet.ProjectResourceCustomFields[index];
			}
			break;
		case 3:
			if (isNewRow)
			{
				dataRow = cfChangeDataSet.AssignmentCustomFields.NewAssignmentCustomFieldsRow();
				dataRow["CUSTOM_FIELD_UID"] = PSUtility.NewSequentialUid();
				dataRow["PROJ_UID"] = projectID;
				dataRow["ASSN_UID"] = uniqueID;
			}
			else
			{
				dataRow = cfChangeDataSet.AssignmentCustomFields[index];
			}
			break;
		default:
			ULS.ShipAssertTag(926364784u, ULSCat.msoulscat_PS_ProjectStatus, false, "Invalid entity type.");
			break;
		}
		return dataRow;
	}

	public void FillDependency(LinkRow data, Guid guidDep, ProjDataRow dr)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		((DependencyExternalData)data).Guid = guidDep;
		((DependencyExternalData)data).ProjectGuid = dr.GetGuid("PROJ_SUCC_UID");
		((DependencyExternalData)data).TaskGuid = dr.GetGuid("LINK_SUCC_UID");
		((DependencyExternalData)data).PredecessorProjectGuid = dr.GetGuid("PROJ_PRED_UID");
		((DependencyExternalData)data).PredecessorTaskGuid = dr.GetGuid("LINK_PRED_UID");
		data.linkLag = dr.GetInt("LINK_LAG");
		data.linkLagFormat = dr.GetShort("LINK_LAG_FMT");
		((DependencyExternalData)data).Type = (DependencyType)dr.GetInt("LINK_TYPE");
		ITask val = ((SchedulingEngineData)_data).Tasks[((DependencyExternalData)data).TaskGuid];
		data.InitializeForScheduling((val == null) ? RelTime.Zero : val.Duration);
	}

	public void AddSchedulingData(Guid docGuid, bool includeDummyNodes)
	{
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		DAL.StoreDal storeDal = (IsGlobal(docGuid) ? base.globalStore : base.store);
		DataSet projectData = storeDal.Project.GetProjectData(docGuid, Guid.Empty, ProjectDataType.ProjectSchedulingData);
		if (projectData == null)
		{
			return;
		}
		DataTable dataTable = projectData.Tables["Project"];
		DataTable dataTable2 = projectData.Tables["Task"];
		DataTable dataTable3 = projectData.Tables["Assignment"];
		DataTable dataTable4 = projectData.Tables["Resource"];
		DataTable dataTable5 = projectData.Tables["Calendar"];
		DataTable dataTable6 = projectData.Tables["Dependency"];
		if (dataTable == null || dataTable2 == null || dataTable3 == null || dataTable4 == null || dataTable5 == null || dataTable6 == null || dataTable.Rows.Count != 1)
		{
			return;
		}
		ProjectRow projectRow = null;
		if (((SchedulingEngineData)_data).Projects[docGuid] == null)
		{
			projectRow = NewProjData() as ProjectRow;
			DalDataAccess.FillProjData(projectRow, docGuid, dataTable.Rows[0]);
			projectRow.managerGuid = _project.Context.ResId;
			projectRow.firstDayOfWeek = ((!dataTable.Rows[0].IsNull("PROJ_OPT_WEEK_START_DAY")) ? ((short)dataTable.Rows[0]["PROJ_OPT_WEEK_START_DAY"]) : 0);
			_data.Insert(projectRow);
		}
		else
		{
			projectRow = ((SchedulingEngineData)_data).Projects[docGuid] as ProjectRow;
		}
		ULS.ShipAssertTag(926364785u, ULSCat.msoulscat_PS_ProjectStatus, projectRow != null);
		int count = dataTable2.Rows.Count;
		if (count > 0)
		{
			for (int i = 0; i < count; i++)
			{
				ProjDataRow projDataRow = new ProjDataRow(dataTable2.Rows[i]);
				Guid guid = projDataRow.GetGuid("TASK_UID");
				if (!Microsoft.Office.Project.Server.Library.Task.WinProjScratchTask.Equals(guid) && !Microsoft.Office.Project.Server.Library.Task.WinProjUnassignedTask.Equals(guid) && !Microsoft.Office.Project.Server.Library.Task.WinProjUnknownTask.Equals(guid) && ((SchedulingEngineData)_data).Tasks[guid] == null && NewTaskData() is TaskRow taskRow)
				{
					DalDataAccess.FillTaskData(taskRow, guid, projDataRow);
					FixupTaskData(taskRow);
					if (((TaskExternalData)taskRow).External)
					{
						((TaskExternalData)taskRow).GhostType = (GhostType)2;
					}
					if (includeDummyNodes || !taskRow.IsDummy)
					{
						_data.Insert(((ProjectExternalData)projectRow).Guid, taskRow);
					}
				}
			}
			foreach (KeyValuePair<Guid, HashSet<Guid>> item in _deletedTasksForProject)
			{
				if (item.Value == null)
				{
					continue;
				}
				foreach (Guid item2 in item.Value)
				{
					if (((IQueryGuid)((SchedulingEngineData)_data).Tasks).Contains(item2))
					{
						_data.DeleteTask(item2);
					}
				}
			}
		}
		int count2 = dataTable3.Rows.Count;
		if (count2 > 0)
		{
			for (int j = 0; j < count2; j++)
			{
				ProjDataRow projDataRow2 = new ProjDataRow(dataTable3.Rows[j]);
				Guid guid2 = projDataRow2.GetGuid("ASSN_UID");
				if (((SchedulingEngineData)_data).Assignments[guid2] == null)
				{
					IAssnData assnData = NewAssnData();
					DalDataAccess.FillAssignmentData(assnData, guid2, docGuid, projDataRow2, getSRA: false, base.UseSavedStore);
					_data.Insert(((ProjectExternalData)projectRow).Guid, assnData as AssignmentRow);
				}
			}
			foreach (KeyValuePair<Guid, HashSet<Guid>> item3 in _deletedAssignmentsForProject)
			{
				if (item3.Value == null)
				{
					continue;
				}
				foreach (Guid item4 in item3.Value)
				{
					if (((IQueryGuid)((SchedulingEngineData)_data).Assignments).Contains(item4))
					{
						_data.DeleteAssignment(item4);
					}
				}
			}
		}
		int count3 = dataTable4.Rows.Count;
		if (count3 > 0)
		{
			for (int k = 0; k < count3; k++)
			{
				ProjDataRow projDataRow3 = new ProjDataRow(dataTable4.Rows[k]);
				Guid guid3 = projDataRow3.GetGuid("RES_UID");
				if (((SchedulingEngineData)_data).Resources[guid3] == null)
				{
					ResourceRow resourceRow = NewRscData() as ResourceRow;
					DalDataAccess.FillResourceData(resourceRow, guid3, projDataRow3);
					_data.Insert(((ProjectExternalData)projectRow).Guid, resourceRow);
				}
			}
			foreach (KeyValuePair<Guid, HashSet<Guid>> item5 in _deletedResourcesForProject)
			{
				if (item5.Value == null)
				{
					continue;
				}
				foreach (Guid item6 in item5.Value)
				{
					if (((IQueryGuid)((SchedulingEngineData)_data).Resources).Contains(item6))
					{
						_data.DeleteResource(item6);
					}
				}
			}
		}
		int count4 = dataTable5.Rows.Count;
		if (count4 > 0)
		{
			for (int l = 0; l < count4; l++)
			{
				ProjDataRow projDataRow4 = new ProjDataRow(dataTable5.Rows[l]);
				Guid guid4 = projDataRow4.GetGuid("CAL_UID");
				if (((SchedulingEngineData)_data).Calendars[guid4] == null)
				{
					ICalData calData = NewCalData();
					DalDataAccess.FillCalendarData(calData, guid4, projDataRow4);
					if (!calData.fIsBase && calData.calInfo.BaseCalendarGuid == Guid.Empty)
					{
						calData.calInfo.BaseCalendarGuid = ((ProjectExternalData)projectRow).CalendarGuid;
					}
					_data.Insert(calData as CalendarRow);
				}
			}
		}
		int count5 = dataTable6.Rows.Count;
		if (count5 > 0)
		{
			for (int m = 0; m < count5; m++)
			{
				ProjDataRow projDataRow5 = new ProjDataRow(dataTable6.Rows[m]);
				Guid guid5 = projDataRow5.GetGuid("LINK_UID");
				if (((SchedulingEngineData)_data).Dependencies[guid5] == null)
				{
					LinkRow linkRow = NewDependencyData() as LinkRow;
					FillDependency(linkRow, guid5, projDataRow5);
					_data.Insert((IDependency)(object)linkRow);
				}
			}
		}
		if (base.UseSavedStore || base.UseSubmittedStore)
		{
			return;
		}
		projectData = storeDal.Project.ReadSchedulingData(docGuid);
		if (projectData == null || projectData.Tables == null || projectData.Tables.Count <= 0)
		{
			return;
		}
		dataTable2 = projectData.Tables[0];
		if (dataTable2 == null || dataTable2.Rows == null || dataTable2.Rows.Count <= 0)
		{
			return;
		}
		for (int n = 0; n < dataTable2.Rows.Count; n++)
		{
			DataRow dataRow = dataTable2.Rows[n];
			if (dataRow == null)
			{
				continue;
			}
			Guid guid6 = (Guid)dataRow["TASK_UID"];
			if (((SchedulingEngineData)_data).Tasks[guid6] is TaskRow taskRow2)
			{
				if (!dataRow.IsNull("TASK_IS_CRITICAL"))
				{
					((TaskExternalData)taskRow2).IsCritical = (bool)dataRow["TASK_IS_CRITICAL"];
				}
				if (!dataRow.IsNull("TASK_TOTAL_SLACK"))
				{
					((TaskExternalData)taskRow2).TotalSlack = RelTime.op_Implicit((int)dataRow["TASK_TOTAL_SLACK"]);
				}
				if (!dataRow.IsNull("TASK_FREE_SLACK"))
				{
					((TaskExternalData)taskRow2).FreeSlack = RelTime.op_Implicit((int)dataRow["TASK_FREE_SLACK"]);
				}
				if (!dataRow.IsNull("TASK_START_SLACK"))
				{
					((TaskExternalData)taskRow2).StartSlack = RelTime.op_Implicit((int)dataRow["TASK_START_SLACK"]);
				}
				if (!dataRow.IsNull("TASK_FINISH_SLACK"))
				{
					((TaskExternalData)taskRow2).FinishSlack = RelTime.op_Implicit((int)dataRow["TASK_FINISH_SLACK"]);
				}
				if (!dataRow.IsNull("TASK_EARLY_FINISH"))
				{
					((TaskExternalData)taskRow2).EarlyFinish = AbsDateTime.op_Implicit((DateTime)dataRow["TASK_EARLY_FINISH"]);
				}
				if (!dataRow.IsNull("TASK_EARLY_START"))
				{
					((TaskExternalData)taskRow2).EarlyStart = AbsDateTime.op_Implicit((DateTime)dataRow["TASK_EARLY_START"]);
				}
				if (!dataRow.IsNull("TASK_LATE_FINISH"))
				{
					((TaskExternalData)taskRow2).LateFinish = AbsDateTime.op_Implicit((DateTime)dataRow["TASK_LATE_FINISH"]);
				}
				if (!dataRow.IsNull("TASK_LATE_START"))
				{
					((TaskExternalData)taskRow2).LateStart = AbsDateTime.op_Implicit((DateTime)dataRow["TASK_LATE_START"]);
				}
			}
		}
	}

	internal bool ApplyInserted(bool isRebuildingStatusingInformation)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		bool result = true;
		if (!isRebuildingStatusingInformation && _newResources.Count > 0)
		{
			Dictionary<Guid, Dictionary<Guid, bool>> dictionary = new Dictionary<Guid, Dictionary<Guid, bool>>();
			foreach (Guid newResource in _newResources)
			{
				ResourceRow resourceRow = ((SchedulingEngineData)_data).Resources[newResource] as ResourceRow;
				ULS.ShipAssertTag(926364786u, ULSCat.msoulscat_PS_ProjectStatus, resourceRow != null);
				if (!dictionary.ContainsKey(((ResourceExternalData)resourceRow).ProjectGuid))
				{
					dictionary.Add(((ResourceExternalData)resourceRow).ProjectGuid, new Dictionary<Guid, bool>());
				}
				dictionary[((ResourceExternalData)resourceRow).ProjectGuid].Add(((ResourceExternalData)resourceRow).Guid, value: true);
			}
			foreach (KeyValuePair<Guid, Dictionary<Guid, bool>> item in dictionary)
			{
				ProjectRow projectRow = ((SchedulingEngineData)_data).Projects[item.Key] as ProjectRow;
				ULS.ShipAssertTag(926364787u, ULSCat.msoulscat_PS_ProjectStatus, projectRow != null);
				_context.Dal.Working.Project.AddEnterpriseResources(((ProjectExternalData)projectRow).Guid, item.Value.Keys.ToSet(), projectRow.RevisionCount);
			}
		}
		foreach (Guid newTask in _newTasks)
		{
			TaskRow taskRow = ((SchedulingEngineData)_data).Tasks[newTask] as TaskRow;
			ULS.ShipAssertTag(926364788u, ULSCat.msoulscat_PS_ProjectStatus, taskRow != null);
			CreateTask(taskRow);
		}
		foreach (Guid newAssignment in _newAssignments)
		{
			AssignmentRow assignmentRow = ((SchedulingEngineData)_data).Assignments[newAssignment] as AssignmentRow;
			ULS.ShipAssertTag(926364789u, ULSCat.msoulscat_PS_ProjectStatus, assignmentRow != null);
			CreateAssignment(assignmentRow);
		}
		foreach (Guid newLink in _newLinks)
		{
			LinkRow linkRow = ((SchedulingEngineData)_data).Dependencies[newLink] as LinkRow;
			ULS.ShipAssertTag(880239716u, ULSCat.msoulscat_PS_ProjectStatus, linkRow != null);
			CreateLink(linkRow);
		}
		if (!isRebuildingStatusingInformation)
		{
			foreach (KeyValuePair<Guid, HashSet<Guid>> newLocalCustomField in _newLocalCustomFields)
			{
				Guid key = newLocalCustomField.Key;
				HashSet<Guid> value = newLocalCustomField.Value;
				foreach (Guid item2 in value)
				{
					CustomFieldDataSet.CustomFieldsRow customFieldsRow = _cfSchemaDataSet.CustomFields.FindByMD_PROP_UID(item2);
					if (customFieldsRow != null)
					{
						CreateNewLocalCustomField(key, customFieldsRow);
					}
				}
			}
		}
		return result;
	}

	private void CreateNewLocalCustomField(Guid projGuid, CustomFieldDataSet.CustomFieldsRow cfSchemaRow)
	{
		ProjectRow projectRow = ((SchedulingEngineData)_data).Projects[projGuid] as ProjectRow;
		DateTime utcNow = DateTime.UtcNow;
		ArrayList arrayList = new ArrayList(12);
		arrayList.Add(DalDataAccess.CreateParam("@PROJ_UID", projGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MD_PROP_UID", cfSchemaRow.MD_PROP_UID, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MD_PROP_UID_SECONDARY", cfSchemaRow.MD_PROP_UID_SECONDARY, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MD_PROP_ID", cfSchemaRow.MD_PROP_ID, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MD_PROP_ID_SECONDARY", cfSchemaRow.MD_PROP_ID_SECONDARY, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MD_ENT_TYPE_UID", cfSchemaRow.MD_ENT_TYPE_UID, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MD_PROP_NAME", cfSchemaRow.MD_PROP_NAME, DbType.String, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MD_PROP_TYPE_ENUM", cfSchemaRow.MD_PROP_TYPE_ENUM, DbType.Byte, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@CREATED_REV_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MOD_REV_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@CREATED_DATE", utcNow, DbType.DateTime, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MOD_DATE", utcNow, DbType.DateTime, ParameterDirection.Input));
		base.store.Project.UpdateProjectData("MSP_WINPROJ_CREATE_OR_UPDATE_LOCAL_CUSTOM_FIELD", arrayList);
	}

	private void UpdateCustomFieldSecondaryUid(Guid projGuid, CustomFieldDataSet.CustomFieldsRow cfSchemaRow)
	{
		ProjectRow projectRow = ((SchedulingEngineData)_data).Projects[projGuid] as ProjectRow;
		DateTime utcNow = DateTime.UtcNow;
		ArrayList arrayList = new ArrayList(12);
		arrayList.Add(DalDataAccess.CreateParam("@PROJ_UID", projGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MD_PROP_UID", cfSchemaRow.MD_PROP_UID, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MD_PROP_UID_SECONDARY", cfSchemaRow.MD_PROP_UID_SECONDARY, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MD_PROP_ID_SECONDARY", cfSchemaRow.MD_PROP_ID_SECONDARY, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MOD_REV_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(DalDataAccess.CreateParam("@MOD_DATE", utcNow, DbType.DateTime, ParameterDirection.Input));
		base.store.Project.UpdateProjectData("MSP_STATUS_APPROVAL_UPDATE_CUSTOM_FIELD_UID_SECONDARY", arrayList);
	}

	private bool ApplyDeleted()
	{
		bool flag = true;
		flag &= ApplyDeleted("MSP_WINPROJ_DELETE_ASSIGNMENTS", _deletedAssignmentsForProject);
		flag &= ApplyDeleted("MSP_WINPROJ_DELETE_LINKS", _deletedDependenciesForProject);
		flag &= ApplyDeleted("MSP_WINPROJ_DELETE_TASKS", _deletedTasksForProject);
		return flag & ApplyDeleted("MSP_WINPROJ_DELETE_PROJECT_RESOURCES", _deletedResourcesForProject);
	}

	internal bool ApplyDeleted(string storedProcedureName, Dictionary<Guid, HashSet<Guid>> itemsToDelete)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		DateTime utcNow = DateTime.UtcNow;
		bool flag = true;
		foreach (KeyValuePair<Guid, HashSet<Guid>> item in itemsToDelete)
		{
			Guid key = item.Key;
			if (((SchedulingEngineData)_data).Projects[key] is ProjectRow projectRow)
			{
				HashSet<Guid> value = item.Value;
				ULS.ShipAssertTag(926364793u, ULSCat.msoulscat_PS_ProjectStatus, value != null);
				ByteArray val = new ByteArray(value.Count * sizeOfGuid);
				int num = 0;
				foreach (Guid item2 in value)
				{
					val.SetGuidFromOffset(num, item2);
					num += sizeOfGuid;
				}
				ULS.ShipAssertTag(926364794u, ULSCat.msoulscat_PS_ProjectStatus, num == val.Data.Length);
				ArrayList arrayList = new ArrayList(3);
				arrayList.Add(DalDataAccess.CreateParam("@UIDS", val.Data, DbType.Binary, ParameterDirection.Input));
				arrayList.Add(DalDataAccess.CreateParam("@PROJ_UID", key, DbType.Guid, ParameterDirection.Input));
				arrayList.Add(DalDataAccess.CreateParam("@DELETED_DATE", utcNow, DbType.DateTime, ParameterDirection.Input));
				arrayList.Add(DalDataAccess.CreateParam("@DELETED_REV_COUNTER", projectRow.RevisionCount, DbType.Int32, ParameterDirection.Input));
				int num2 = base.store.Project.UpdateProjectData(storedProcedureName, arrayList);
				flag &= num2 >= value.Count || (num2 == -1 && value.Count == 0);
			}
			else
			{
				flag = false;
			}
		}
		return flag;
	}

	internal CustomFieldDataSet.CustomFieldsRow CreateLocalCustomFieldDefinition(Guid projUid, Guid cfGuid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (!CustomFields.IsLocalCustomField(cfGuid))
		{
			return null;
		}
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = _cfSchemaDataSet.CustomFields.NewCustomFieldsRow();
		customFieldsRow.MD_PROP_UID = cfGuid;
		Entity entity = null;
		if (CustomFields.IsTaskLocalCustomField(cfGuid))
		{
			customFieldsRow.MD_PROP_UID_SECONDARY = CustomFields.GetAssignmentCustomFieldGuidForTaskLocalField(cfGuid);
			customFieldsRow.MD_PROP_TYPE_ENUM = (byte)CustomFields.GetTaskLocalCustomFieldType(cfGuid);
			entity = EntityCollection.Entities.TaskEntity;
		}
		else if (CustomFields.IsResourceLocalCustomField(cfGuid))
		{
			customFieldsRow.MD_PROP_UID_SECONDARY = CustomFields.GetAssignmentCustomFieldGuidForResourceLocalField(cfGuid);
			customFieldsRow.MD_PROP_TYPE_ENUM = (byte)CustomFields.GetResourceLocalCustomFieldType(cfGuid);
			entity = EntityCollection.Entities.ResourceEntity;
		}
		else
		{
			if (!CustomFields.IsAssignmentLocalCustomField(cfGuid))
			{
				return null;
			}
			customFieldsRow.MD_PROP_UID_SECONDARY = customFieldsRow.MD_PROP_UID;
			if (CustomFields.IsResourceAssignmentLocalCustomField(cfGuid))
			{
				customFieldsRow.MD_PROP_UID = CustomFields.GetResourceCustomFieldGuidForAssignmentLocalField(cfGuid);
				customFieldsRow.MD_PROP_TYPE_ENUM = (byte)CustomFields.GetResourceLocalCustomFieldType(customFieldsRow.MD_PROP_UID);
				entity = EntityCollection.Entities.ResourceEntity;
			}
			else if (CustomFields.IsTaskAssignmentLocalCustomField(cfGuid))
			{
				customFieldsRow.MD_PROP_UID = CustomFields.GetTaskCustomFieldGuidForAssignmentLocalField(cfGuid);
				customFieldsRow.MD_PROP_TYPE_ENUM = (byte)CustomFields.GetTaskLocalCustomFieldType(customFieldsRow.MD_PROP_UID);
				entity = EntityCollection.Entities.TaskEntity;
			}
		}
		customFieldsRow.MD_PROP_ID = CustomFields.ConvertMdPropUidToMdPropId(customFieldsRow.MD_PROP_UID);
		customFieldsRow.MD_PROP_ID_SECONDARY = CustomFields.ConvertMdPropUidToMdPropId(customFieldsRow.MD_PROP_UID_SECONDARY);
		customFieldsRow.MD_AGGREGATION_TYPE_ENUM = 10;
		customFieldsRow.MD_PROP_MAX_VALUES = 1;
		customFieldsRow.MD_ENT_TYPE_UID = new Guid(entity.UniqueId);
		DataSet dataSet = _context.Dal.Operational.View.ReadLocalCustomFieldsByMdPropUids(customFieldsRow.MD_PROP_UID.ToString(string.Empty, CultureInfo.InvariantCulture), _context.LCID);
		if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
		{
			customFieldsRow.MD_PROP_NAME = (string)dataSet.Tables[0].Rows[0]["CONV_STRING"];
		}
		if (!_newLocalCustomFields.ContainsKey(projUid))
		{
			_newLocalCustomFields.Add(projUid, new HashSet<Guid>());
		}
		_newLocalCustomFields[projUid].Add(customFieldsRow.MD_PROP_UID);
		_customFieldDefinitionRow[cfGuid] = _cfSchemaDataSet.CustomFields.Rows.Count;
		_cfSchemaDataSet.CustomFields.AddCustomFieldsRow(customFieldsRow);
		_cfSchemaDataSet.CustomFields.AcceptChanges();
		return customFieldsRow;
	}

	internal void ForceLoadEnterpriseEntities(IEnumerable<Guid> resList, CalendarUpdatesDataSet calToUpdDs)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingDalDataAccess", _disposedMessage);
		if (resList != null)
		{
			foreach (Guid res in resList)
			{
				IResource val = (IResource)(object)(GetDataForEnterpriseResource(res) as ResourceRow);
				if (val != null)
				{
					if (((SchedulingEngineData)_data).Resources[res] != null)
					{
						((SchedulingEngineData)_data).Resources.Update(val);
					}
					else
					{
						((SchedulingEngineData)_data).Resources.Insert(val);
					}
				}
			}
		}
		if (calToUpdDs == null)
		{
			return;
		}
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (CalendarUpdatesDataSet.CalendarsRow calendar in calToUpdDs.Calendars)
		{
			hashSet.Add(calendar.CAL_UID);
			ULS.SendTraceTag(3731545u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "We want to load calender {0}", calendar.CAL_UID);
		}
		Dictionary<Guid, CalendarRow> dictionary = BuildCalendarDataDictionary(calToUpdDs);
		foreach (Guid key in dictionary.Keys)
		{
			CalendarRow calendarRow = dictionary[key];
			if (calendarRow == null)
			{
				continue;
			}
			if (((BasicCalendar)calendarRow).BaseCalendarGuid != Guid.Empty && !hashSet.Contains(((BasicCalendar)calendarRow).BaseCalendarGuid))
			{
				ULS.SendTraceTag(2433226u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Unexpected, "Base Calendar {0} of resource {1} should had been loaded in the initalizing sproc", ((BasicCalendar)calendarRow).BaseCalendarGuid, key);
				if (((SchedulingEngineData)_data).Calendars[((BasicCalendar)calendarRow).BaseCalendarGuid] == null && GetDataForEnterpriseCalendar(((BasicCalendar)calendarRow).BaseCalendarGuid) is CalendarRow calendarRow2)
				{
					((SchedulingEngineData)_data).Calendars.Insert((ICalendar)(object)calendarRow2);
				}
			}
			if (((SchedulingEngineData)_data).Calendars[key] != null)
			{
				((SchedulingEngineData)_data).Calendars.Update((ICalendar)(object)calendarRow);
			}
			else
			{
				((SchedulingEngineData)_data).Calendars.Insert((ICalendar)(object)calendarRow);
			}
		}
	}

	private Dictionary<Guid, CalendarRow> BuildCalendarDataDictionary(CalendarUpdatesDataSet calToUpdDs)
	{
		Dictionary<Guid, CalendarUpdatesDataSet.CalendarsRow> dictionary = calToUpdDs.Calendars.OfType<CalendarUpdatesDataSet.CalendarsRow>().ToDictionary((CalendarUpdatesDataSet.CalendarsRow row) => row.CAL_UID);
		ICalData[] calendarDataFromDataSet = GetCalendarDataFromDataSet(calToUpdDs);
		ICalData[] array = calendarDataFromDataSet;
		foreach (ICalData calData in array)
		{
			calData.fIsBase = dictionary[calData.calGuid].CAL_IS_BASE_CAL;
			calData.fIsResCal = !calData.fIsBase;
			ULS.SendTraceTag(3731546u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "Loaded calender {0} which {1}", calData.calGuid, calData.fIsBase ? "IS a base calender" : "IS NOT a base calender");
		}
		return calendarDataFromDataSet.ToDictionary((ICalData cal) => cal.calGuid, (ICalData cal) => cal as CalendarRow);
	}

	internal int GetProjectRevisionCounter(Guid projectUid)
	{
		if (((SchedulingEngineData)_data).Projects[projectUid] is ProjectRow projectRow)
		{
			return projectRow.RevisionCount;
		}
		return -1;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && _ltSchemaDataSet != null)
			{
				_ltSchemaDataSet.Dispose();
				_ltSchemaDataSet = null;
			}
			_disposed = true;
			_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
			{
				new StackTrace(),
				Thread.CurrentThread.ManagedThreadId
			});
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
