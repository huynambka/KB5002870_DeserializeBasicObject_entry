using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[DesignerCategory("code")]
[Serializable]
[ToolboxItem(true)]
internal class SchedulingData : ISvrDataAccess, IFieldEvaluator, IDisposable
{
	private SchedulingEngineData _engineData;

	[NonSerialized]
	private NodeConsistencyData _nodeConsistencyData;

	private ProjectDataSet _userData;

	private BasicCalendar _projectCalendar;

	private Guid _projectCalendarGuid;

	private Dictionary<Guid, Dictionary<int, DataRow>>[] _guidPropertyMapping;

	private static BasicCalendar _defaultCalendar;

	private DalDataAccess _dalDataAccess;

	[NonSerialized]
	private ProjectMain _project;

	private Hashtable _assignmentsPer;

	private Dictionary<Guid, List<Guid>> _taskChildren;

	private bool _isNewEntities;

	[NonSerialized]
	private DataRow _enterpriseStandardCalendarRow;

	private Guid _standardCalendarGuid = Guid.Empty;

	private Dictionary<string, BasicCalendar> _calendars;

	private bool _disposed;

	private string _disposedMessage;

	public SchedulingEngineData EngineData
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			return _engineData;
		}
	}

	public NodeConsistencyData NodeConsistencyData
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			return _nodeConsistencyData;
		}
	}

	public ProjectDataSet UserData
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			return _userData;
		}
	}

	public BasicCalendar ProjectCalendar
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			return _projectCalendar;
		}
	}

	public Guid ProjectCalendarGuid
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			return _projectCalendarGuid;
		}
	}

	public Dictionary<Guid, Dictionary<int, DataRow>>[] GuidPropertyMapping
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			return _guidPropertyMapping;
		}
		set
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			_guidPropertyMapping = value;
		}
	}

	public BasicCalendar DefaultCalendar
	{
		get
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected O, but got Unknown
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected O, but got Unknown
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Expected O, but got Unknown
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Expected O, but got Unknown
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			if (_defaultCalendar == null)
			{
				Guid globalDocGuid = GetGlobalDocGuid();
				if (globalDocGuid != WinConst.s_bad_guid)
				{
					_defaultCalendar = DalDataAccess.GetProjData(globalDocGuid).defaultCalendar;
				}
				else
				{
					DayInfo val = new DayInfo();
					DayInfo val2 = new DayInfo((Shift[])(object)new Shift[2]
					{
						new Shift((short)480, (short)720, false),
						new Shift((short)780, (short)1020, false)
					});
					_defaultCalendar = new BasicCalendar("", (DayInfo[])(object)new DayInfo[7] { val, val2, val2, val2, val2, val2, val });
				}
			}
			return _defaultCalendar;
		}
	}

	private DalDataAccess DalDataAccess
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			if (_dalDataAccess == null)
			{
				DAL dal = _project.Context.Dal;
				_dalDataAccess = new DalDataAccess(dal, DataStoreEnum.PublishedStore);
			}
			return _dalDataAccess;
		}
	}

	public Guid ProjectUid
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			return _project.Existence.projectUid;
		}
	}

	public bool UseSavedStore
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			return false;
		}
		set
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		}
	}

	public TextConverter TextConverter
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			return null;
		}
	}

	public int DefaultDurationUnits
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
			return 7;
		}
	}

	public SchedulingData(ProjectMain project)
	{
		_project = project;
		_assignmentsPer = new Hashtable();
		_taskChildren = new Dictionary<Guid, List<Guid>>();
	}

	ILinkData ISvrDataAccess.GetDataForLink(Guid docGuid, Guid linkGuid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	IEngagementData ISvrDataAccess.GetDataForEngagement(Guid docGuid, Guid engagementGuid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public IProjData GetProjData(Guid docGuid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return FindProjectDataRow(docGuid);
	}

	public Guid GetGlobalDocGuid()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return DalDataAccess.GetGlobalDocGuid();
	}

	public ProjDataAll GetAllProjectData(Guid docGuid, int lcid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public IProjData[] GetAllProjects()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public ITaskData GetDataForTask(Guid docGuid, Guid guidTask)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return FindTaskDataRow(guidTask);
	}

	public ITaskData GetBaselinesForTask(Guid docGuid, Guid guidTask)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public Guid[] GetLinksWhereTaskIsSuccessor(Guid docGuid, Guid guidTask)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		throw new NotImplementedException();
	}

	public Guid[] GetLinksWhereTaskIsPredecessor(Guid docGuid, Guid guidTask)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		throw new NotImplementedException();
	}

	public IRscData GetDataForResource(Guid docGuid, Guid guidRsc)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		IRscData rscData = FindResourceDataRow(guidRsc);
		if (rscData != null && rscData.calGuid == Guid.Empty)
		{
			rscData.calGuid = EngineData.Projects[docGuid].CalendarGuid;
		}
		return rscData;
	}

	public IRscData GetDataForEnterpriseResource(Guid guidRsc)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		IRscData rscData = FindResourceDataRow(guidRsc);
		if (rscData != null && rscData.isEnt)
		{
			return rscData;
		}
		return null;
	}

	public IRscData GetBaselinesForResource(Guid docGuid, Guid guidRsc)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public Guid GetGlobalStandardCalendarGuid()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (_standardCalendarGuid == Guid.Empty)
		{
			CalendarAdapterUtilities calendarAdapterUtilities = new CalendarAdapterUtilities(_project.Context);
			_standardCalendarGuid = calendarAdapterUtilities.StandardCalendarGuid;
		}
		return _standardCalendarGuid;
	}

	public ICalData GetDataForCalendar(Guid docGuid, Guid guidCal)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return FindCalendarDataRow(guidCal);
	}

	public ICalData GetDataForEnterpriseCalendar(Guid guidCal)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public IAssnData GetDataForAssignment(Guid docGuid, Guid guidAssn)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public IAssnData GetDataForSummaryResourceAssignment(Guid resPlanGuid, Guid guidAssn)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public IAssnData GetBaselinesForAssignment(Guid docGuid, Guid guidAssn)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public IAssnData GetDataForResourcePlanAssignment(Guid docGuid, Guid guidItem, bool byResourceUid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public IResourcePlanHeaderData GetDataForResourcePlanHeader(Guid docGuid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public Guid[] GetAllResourcesInResourcePlan(Guid resPlanGuid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public int CreateAssignment(Guid docGuid, IAssnData data)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return 0;
	}

	public int UpdateAssignment(IAssnData data)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return 0;
	}

	public int UpdateSummaryResourceAssignments(IAssnData[] assignments)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return 0;
	}

	public int DeleteAssignment(Guid docGuid, Guid guidAssn)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return 0;
	}

	public int DeleteSummaryResourceAssignment(Guid docGuid, Guid rscGuid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return 0;
	}

	public Guid[] GetAllAssnForTask(Guid docGuid, Guid guidTask)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (docGuid != _project.SchedulingData.ProjectUid)
		{
			return new Guid[0];
		}
		return GetAssignments(guidTask);
	}

	public List<Guid> GetTaskChildren(Guid docGuid, Guid guidTask)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (docGuid != _project.SchedulingData.ProjectUid)
		{
			return new List<Guid>();
		}
		return GetTaskChildren(guidTask);
	}

	public Guid[] GetActiveAssnForRsc(Guid docGuid, Guid guidRsc)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		throw new NotImplementedException();
	}

	public Guid[] GetAllAssnForRsc(Guid docGuid, Guid guidRsc)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public Guid[] GetAllProjectLevelSummaryResourceAssignmentsForResource(Guid guidRsc, bool includeProposedBookings)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public Guid GetSummaryResourceAssignmentUid(Guid docGuid, Guid guidRsc)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return Guid.Empty;
	}

	public DataSet GetSummaryResourceAssignmentUids(Guid docGuid, Guid[] guidRscList)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	public Guid LockServerLevelSummaryResourceAssignment(Guid guidRsc)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return Guid.Empty;
	}

	public void Release(Guid docGuid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
	}

	public ChangeLog GetChangeLog(Guid docGuid, int entityUid, Guid guid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return null;
	}

	private object GetProjectData(Guid nodeUid, int fieldUid)
	{
		if (_userData.Project.Rows.Count == 0)
		{
			return ProjectMain.PropertyGetValue(0, _guidPropertyMapping, nodeUid, fieldUid);
		}
		object result = null;
		ProjectDataSet.ProjectRow projectRow = _userData.Project[0];
		switch (fieldUid)
		{
		case 37748769:
			if (projectRow["PROJ_OPT_DEF_FINISH_TIME"] != DBNull.Value)
			{
				result = projectRow["PROJ_OPT_DEF_FINISH_TIME"];
			}
			break;
		case 37748764:
			if (projectRow["PROJ_OPT_DEF_START_TIME"] != DBNull.Value)
			{
				result = projectRow["PROJ_OPT_DEF_START_TIME"];
			}
			break;
		case 37748765:
			if (projectRow["PROJ_OPT_MINUTES_PER_DAY"] != DBNull.Value)
			{
				result = projectRow["PROJ_OPT_MINUTES_PER_DAY"];
			}
			break;
		case 37748766:
			if (projectRow["PROJ_OPT_MINUTES_PER_WEEK"] != DBNull.Value)
			{
				result = projectRow["PROJ_OPT_MINUTES_PER_WEEK"];
			}
			break;
		case 37748833:
			if (projectRow["PROJ_NAME"] != DBNull.Value)
			{
				result = projectRow["PROJ_NAME"];
			}
			break;
		case 37748748:
			if (projectRow["PROJ_PROP_AUTHOR"] != DBNull.Value)
			{
				result = projectRow["PROJ_PROP_AUTHOR"];
			}
			break;
		case 37748745:
			if (projectRow["PROJ_PROP_SUBJECT"] != DBNull.Value)
			{
				result = projectRow["PROJ_PROP_SUBJECT"];
			}
			break;
		case 37748744:
			if (projectRow["PROJ_PROP_TITLE"] != DBNull.Value)
			{
				result = projectRow["PROJ_PROP_TITLE"];
			}
			break;
		default:
			result = ProjectMain.PropertyGetValue(0, _guidPropertyMapping, nodeUid, fieldUid);
			break;
		}
		return result;
	}

	private object GetTaskData(Guid nodeUid, int fieldUid)
	{
		object result = null;
		if (fieldUid == 188744965 || fieldUid == 188744966 || fieldUid == 188744967)
		{
			return GetFreeFormTaskValue(nodeUid, fieldUid);
		}
		if (!_project.Existence.entityUids.ContainsKey(nodeUid) || _project.Existence.entityUids[nodeUid].GetType() != typeof(ProjectDataSet.TaskRow))
		{
			return ProjectMain.PropertyGetValue(1, _guidPropertyMapping, nodeUid, fieldUid);
		}
		ProjectDataSet.TaskRow taskRow = (ProjectDataSet.TaskRow)_project.Existence.entityUids[nodeUid];
		switch (fieldUid)
		{
		case 188743812:
			if (FormulaDataProvider.HaveColumn(taskRow, "TASK_IS_EFFORT_DRIVEN"))
			{
				result = taskRow["TASK_IS_EFFORT_DRIVEN"];
			}
			break;
		case 188743932:
			if (FormulaDataProvider.HaveColumn(taskRow, "TASK_LEVELING_CAN_SPLIT"))
			{
				result = taskRow["TASK_LEVELING_CAN_SPLIT"];
			}
			break;
		case 188743704:
			if (FormulaDataProvider.HaveColumn(taskRow, "TASK_IS_MILESTONE"))
			{
				result = taskRow["TASK_IS_MILESTONE"];
			}
			break;
		case 188743808:
			if (FormulaDataProvider.HaveColumn(taskRow, "TASK_TYPE"))
			{
				result = taskRow["TASK_TYPE"];
			}
			break;
		case 188744799:
			if (FormulaDataProvider.HaveColumn(taskRow, "TASK_PHY_PCT_COMP"))
			{
				result = taskRow["TASK_PHY_PCT_COMP"];
			}
			break;
		case 188743694:
			if (FormulaDataProvider.HaveColumn(taskRow, "TASK_NAME"))
			{
				result = taskRow["TASK_NAME"];
			}
			break;
		case 188743764:
			result = GetTaskData(_project.Existence.projectUid, 37748833);
			break;
		case 188744965:
			if (FormulaDataProvider.HaveColumn(taskRow, "TASK_START_TXT"))
			{
				result = taskRow["TASK_START_TXT"];
			}
			else if (FormulaDataProvider.HaveColumn(taskRow, "TASK_START_DATE"))
			{
				result = taskRow["TASK_START_DATE"];
			}
			break;
		case 188744966:
			if (FormulaDataProvider.HaveColumn(taskRow, "TASK_FINISH_TXT"))
			{
				result = taskRow["TASK_FINISH_TXT"];
			}
			else if (FormulaDataProvider.HaveColumn(taskRow, "TASK_FINISH_DATE"))
			{
				result = taskRow["TASK_FINISH_DATE"];
			}
			break;
		case 188744967:
			if (FormulaDataProvider.HaveColumn(taskRow, "TASK_DUR_TXT"))
			{
				result = taskRow["TASK_DUR_TXT"];
			}
			else if (FormulaDataProvider.HaveColumn(taskRow, "TASK_DUR"))
			{
				result = taskRow["TASK_DUR"];
			}
			break;
		default:
			result = ProjectMain.PropertyGetValue(1, _guidPropertyMapping, nodeUid, fieldUid);
			break;
		}
		return result;
	}

	private object GetFreeFormTaskValue(Guid nodeUid, int fieldPid)
	{
		if (_nodeConsistencyData.Tasks.Contains(nodeUid))
		{
			ITaskNodeConsistency taskNodeConsistency = _nodeConsistencyData.Tasks[nodeUid];
			switch (fieldPid)
			{
			case 188744965:
				if (taskNodeConsistency.freeformStartString == null)
				{
					return GetFreeformValueFromScheduling(nodeUid, (ITask task) => task.FreeformStart);
				}
				return taskNodeConsistency.freeformStartString;
			case 188744966:
				if (taskNodeConsistency.freeformFinishString == null)
				{
					return GetFreeformValueFromScheduling(nodeUid, (ITask task) => task.FreeformFinish);
				}
				return taskNodeConsistency.freeformFinishString;
			case 188744967:
				if (taskNodeConsistency.freeformDurationString == null)
				{
					return GetFreeformValueFromScheduling(nodeUid, delegate(ITask task)
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0008: Unknown result type (might be due to invalid IL or missing references)
						//IL_000d: Unknown result type (might be due to invalid IL or missing references)
						_ = task.FreeformDuration;
						RelTime freeformDuration = task.FreeformDuration;
						return ((RelTime)(ref freeformDuration)).Minutes;
					});
				}
				return taskNodeConsistency.freeformDurationString;
			default:
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unexpected field PID ({0}). The method only knows how to deal with StartText, FinishText and DurationText", new object[1] { fieldPid }), "fieldPid");
			}
		}
		return null;
	}

	private object GetFreeformValueFromScheduling(Guid nodeUid, Func<ITask, object> getter)
	{
		if (((IQueryGuid)_engineData.Tasks).Contains(nodeUid))
		{
			return getter(_engineData.Tasks[nodeUid]);
		}
		return null;
	}

	private object GetResourceData(Guid nodeUid, int fieldUid)
	{
		object result = null;
		if (!_project.Existence.entityUids.ContainsKey(nodeUid))
		{
			return ProjectMain.PropertyGetValue(2, _guidPropertyMapping, nodeUid, fieldUid);
		}
		ProjectDataSet.ProjectResourceRow projectResourceRow = (ProjectDataSet.ProjectResourceRow)_project.Existence.entityUids[nodeUid];
		switch (fieldUid)
		{
		case 205520953:
			if (projectResourceRow["RES_AVAIL_FROM"] != DBNull.Value)
			{
				result = projectResourceRow["RES_AVAIL_FROM"];
			}
			break;
		case 205520954:
			if (projectResourceRow["RES_AVAIL_TO"] != DBNull.Value)
			{
				result = projectResourceRow["RES_AVAIL_TO"];
			}
			break;
		case 205520925:
			if (projectResourceRow["RES_AVAIL_TO"] != DBNull.Value)
			{
				result = projectResourceRow["RES_AVAIL_TO"];
			}
			break;
		case 205521194:
			if (projectResourceRow["RES_TYPE"] != DBNull.Value)
			{
				result = projectResourceRow["RES_TYPE"];
			}
			break;
		case 205520931:
			if (projectResourceRow["WRES_EMAIL"] != DBNull.Value)
			{
				result = projectResourceRow["WRES_EMAIL"];
			}
			break;
		case 205520899:
			if (projectResourceRow["RES_GROUP"] != DBNull.Value)
			{
				result = projectResourceRow["RES_GROUP"];
			}
			break;
		case 205521034:
			if (projectResourceRow["RES_HYPERLINK_FRIENDLY_NAME"] != DBNull.Value)
			{
				result = projectResourceRow["RES_HYPERLINK_FRIENDLY_NAME"];
			}
			break;
		case 205521035:
			if (projectResourceRow["RES_HYPERLINK_ADDRESS"] != DBNull.Value)
			{
				result = projectResourceRow["RES_HYPERLINK_ADDRESS"];
			}
			break;
		case 205521036:
			if (projectResourceRow["RES_HYPERLINK_SUB_ADDRESS"] != DBNull.Value)
			{
				result = projectResourceRow["RES_HYPERLINK_SUB_ADDRESS"];
			}
			break;
		case 205520898:
			if (projectResourceRow["RES_INITIALS"] != DBNull.Value)
			{
				result = projectResourceRow["RES_INITIALS"];
			}
			break;
		case 205521195:
			if (projectResourceRow["RES_MATERIAL_LABEL"] != DBNull.Value)
			{
				result = projectResourceRow["RES_MATERIAL_LABEL"];
			}
			break;
		case 205520897:
			if (projectResourceRow["RES_NAME"] != DBNull.Value)
			{
				result = projectResourceRow["RES_NAME"];
			}
			break;
		case 205521148:
			if (projectResourceRow["RES_PHONETICS"] != DBNull.Value)
			{
				result = projectResourceRow["RES_PHONETICS"];
			}
			break;
		default:
			result = ProjectMain.PropertyGetValue(2, _guidPropertyMapping, nodeUid, fieldUid);
			break;
		}
		return result;
	}

	private static object GetAssignmentData()
	{
		return null;
	}

	public int GetProjectFirstDayOfWeek()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return _nodeConsistencyData.Projects[ProjectUid]?.firstDayOfWeek ?? 0;
	}

	public object GetData(int entityId, Guid nodeId, int fieldId)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return entityId switch
		{
			0 => GetProjectData(nodeId, fieldId), 
			1 => GetTaskData(nodeId, fieldId), 
			2 => GetResourceData(nodeId, fieldId), 
			3 => GetAssignmentData(), 
			_ => null, 
		};
	}

	public BasicCalendar GetCalendar(string name)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (_calendars == null)
		{
			_calendars = new Dictionary<string, BasicCalendar>();
			DataSet dataSet = _project.Context.Dal.Operational.Project.ReadCalendars(ProjectUid);
			if (dataSet.Tables.Count > 0)
			{
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					if (row["CAL_NAME"] is DBNull || string.IsNullOrEmpty((string)row["CAL_NAME"]) || row["CAL_UID"] is DBNull)
					{
						continue;
					}
					string key = (string)row["CAL_NAME"];
					Guid guid = (Guid)row["CAL_UID"];
					if (((IQueryGuid)_engineData.Calendars).Contains(guid))
					{
						ICalendar val = _engineData.Calendars[guid];
						BasicCalendar val2 = (BasicCalendar)(object)((val is BasicCalendar) ? val : null);
						if (val2 != null)
						{
							_calendars[key] = val2;
						}
					}
				}
			}
		}
		if (!_calendars.ContainsKey(name))
		{
			_calendars[name] = ProjectCalendar;
		}
		return _calendars[name];
	}

	public BasicCalendar GetBasicStandardCalendar()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return ProjectCalendar;
	}

	public IPlatformContext GetPlatformContext()
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	private void SetDummyResCalendars()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		Guid projectCalendarGuid = ProjectCalendarGuid;
		if (!((IQueryGuid)_engineData.Calendars).Contains(projectCalendarGuid) || !_project.SchedulingData._nodeConsistencyData.Calendars.Contains(projectCalendarGuid))
		{
			return;
		}
		Guid[] array = new Guid[2]
		{
			ProjectMain.UnknownGuid,
			ProjectMain.UnassignedGuid
		};
		CalendarExternalData defaultCalendar = (CalendarExternalData)_engineData.Calendars[projectCalendarGuid];
		Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar calendar = (Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar)_nodeConsistencyData.Calendars[projectCalendarGuid];
		Guid[] array2 = array;
		foreach (Guid guid in array2)
		{
			CalendarExternalData val = CreateCalendarData(guid, (BasicCalendar)(object)defaultCalendar);
			if (((IQueryGuid)_engineData.Calendars).Contains(guid))
			{
				_engineData.Calendars.Delete(guid);
			}
			_engineData.Calendars.Insert((ICalendar)(object)val);
			Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar calendar2 = (Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar)CreateBaseCalendar(guid, calendar.calInfo);
			if (_nodeConsistencyData.Calendars.Contains(guid))
			{
				_nodeConsistencyData.Calendars.Delete(guid);
			}
			_nodeConsistencyData.Calendars.Insert(calendar2);
		}
	}

	private void AddDummyNode(Guid projectUid, bool isCreatingNewProject, Guid dummyUid, int type)
	{
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		if (dummyUid != ProjectMain.CalDefaultGuid)
		{
			if (isCreatingNewProject)
			{
				ProjectDataSet.TaskRow taskRow = _userData.Task.NewTaskRow();
				taskRow.TASK_UID = dummyUid;
				taskRow.PROJ_UID = projectUid;
				taskRow.TASK_TYPE = 1000;
				taskRow.AddPosition = 3;
				taskRow["TASK_PUBLISHED_UID"] = taskRow.TASK_UID;
				_userData.Task.AddTaskRow(taskRow);
				TaskExternalData val = new TaskExternalData();
				val.Guid = dummyUid;
				val.ProjectGuid = projectUid;
				_engineData.Tasks.Insert((ITask)(object)val);
			}
			Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task task = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task();
			task.guid = dummyUid;
			_nodeConsistencyData.Tasks.Insert(task);
			if (isCreatingNewProject)
			{
				ProjectDataSet.ProjectResourceRow projectResourceRow = _userData.ProjectResource.NewProjectResourceRow();
				projectResourceRow.RES_UID = dummyUid;
				projectResourceRow.PROJ_UID = projectUid;
				projectResourceRow.RES_MAX_UNITS = 0.0;
				projectResourceRow.RES_TYPE = type;
				_userData.ProjectResource.AddProjectResourceRow(projectResourceRow);
				ResourceExternalData val2 = new ResourceExternalData();
				val2.Guid = dummyUid;
				val2.ProjectGuid = projectUid;
				val2.CanLevel = false;
				val2.MaxUnits = 0.0;
				val2.IsUnassigned = val2.Guid == ProjectMain.UnassignedGuid;
				_engineData.Resources.Insert((IResource)(object)val2);
			}
			Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Resource();
			resource.guid = dummyUid;
			_nodeConsistencyData.Resources.Insert(resource);
		}
		if (isCreatingNewProject)
		{
			CalendarExternalData val3 = new CalendarExternalData(dummyUid, ProjectCalendar);
			val3.Guid = dummyUid;
			val3.ProjectGuid = projectUid;
			DataRow dataRow = _userData.Tables["MSP_PROJECT_CALENDARS"].NewRow();
			dataRow["CAL_UID"] = dummyUid;
			dataRow["PROJ_UID"] = projectUid;
			dataRow["CAL_INFO"] = WebProjDataReader.CreateCalendarInfo((BasicCalendar)(object)val3).Data;
			_userData.Tables["MSP_PROJECT_CALENDARS"].Rows.Add(dataRow);
			_engineData.Calendars.Insert((ICalendar)(object)val3);
		}
		Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar calendar = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar();
		calendar.guid = dummyUid;
		_nodeConsistencyData.Calendars.Insert(calendar);
	}

	private void AddDummyNodes(Guid projectUid, bool isCreatingNewProject)
	{
		AddDummyNode(projectUid, isCreatingNewProject, ProjectMain.ScratchGuid, -1);
		AddDummyNode(projectUid, isCreatingNewProject, ProjectMain.UnknownGuid, -2);
		AddDummyNode(projectUid, isCreatingNewProject, ProjectMain.UnassignedGuid, -3);
		AddDummyNode(projectUid, isCreatingNewProject, ProjectMain.CalDefaultGuid, -4);
	}

	internal static CalendarExternalData CreateCalendarData(Guid guid, BasicCalendar defaultCalendar)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		return new CalendarExternalData(guid, defaultCalendar);
	}

	internal static ICalendarNodeConsistency CreateBaseCalendar(Guid guid, BasicCalendar basicCalendar)
	{
		Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar calendar = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar();
		calendar.guid = guid;
		calendar.fIsBase = true;
		calendar.fIsBaseline = false;
		calendar.fIsResCal = false;
		calendar.fHasResChanges = false;
		calendar.calInfo = basicCalendar;
		return calendar;
	}

	private DataRow GetCalendar(Guid calendarGuid)
	{
		if (calendarGuid.Equals(Guid.Empty))
		{
			return null;
		}
		DataSet dataSet = _project.Context.Dal.Operational.Project.ReadEnterpriseCalendars(new Guid[1] { calendarGuid }, isBaseCalendar: true);
		if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
		{
			return dataSet.Tables[0].Rows[0];
		}
		return null;
	}

	public DataRow GetStandardCalendar()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (_enterpriseStandardCalendarRow == null)
		{
			Guid globalStandardCalendarGuid = GetGlobalStandardCalendarGuid();
			if (!globalStandardCalendarGuid.Equals(Guid.Empty))
			{
				DataSet dataSet = _project.Context.Dal.Operational.Project.ReadEnterpriseCalendars(new Guid[1] { globalStandardCalendarGuid }, isBaseCalendar: true);
				if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					_enterpriseStandardCalendarRow = dataSet.Tables[0].Rows[0];
				}
			}
			if (_enterpriseStandardCalendarRow == null)
			{
				DataSet projectData = _project.Context.Dal.Operational.Project.GetProjectData(Guid.Empty, Guid.Empty, ProjectDataType.AllEnterpriseCalendars);
				if (projectData != null && projectData.Tables[0].Rows.Count > 0)
				{
					for (int i = 0; i < projectData.Tables[0].Rows.Count; i++)
					{
						if ((string)projectData.Tables[0].Rows[i]["CAL_NAME"] == "Standard")
						{
							_enterpriseStandardCalendarRow = projectData.Tables[0].Rows[i];
							break;
						}
					}
				}
			}
		}
		return _enterpriseStandardCalendarRow;
	}

	private void DetermineProjectCalendar()
	{
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Expected O, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected O, but got Unknown
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Expected O, but got Unknown
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Expected O, but got Unknown
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Expected O, but got Unknown
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Expected O, but got Unknown
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Expected O, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		Guid projectUid = Guid.Empty;
		Guid guid = Guid.Empty;
		ProjectDataSet projectData = _project.ProjectData;
		if (projectData != null && projectData.Project.Rows.Count > 0)
		{
			projectUid = projectData.Project[0].PROJ_UID;
			if (!projectUid.Equals(Guid.Empty) && projectData.Project[0]["CAL_UID"] != DBNull.Value)
			{
				guid = projectData.Project[0].CAL_UID;
			}
		}
		if (projectUid.Equals(Guid.Empty))
		{
			projectUid = _project.Existence.projectUid;
		}
		if (!projectUid.Equals(Guid.Empty))
		{
			if (guid.Equals(Guid.Empty))
			{
				DataSet projectData2 = _project.Context.Dal.Working.Project.GetProjectData(projectUid, Guid.Empty, ProjectDataType.Project);
				if (projectData2 != null && projectData2.Tables[0].Rows.Count > 0 && projectData2.Tables[0].Rows[0]["CAL_UID"] != DBNull.Value)
				{
					guid = (Guid)projectData2.Tables[0].Rows[0]["CAL_UID"];
				}
			}
			if (guid != Guid.Empty)
			{
				DataSet projectData3 = _project.Context.Dal.Working.Project.GetProjectData(projectUid, guid, ProjectDataType.Calendar);
				if (projectData3 != null && projectData3.Tables[0].Rows.Count > 0)
				{
					CalendarBuilder val = new CalendarBuilder();
					ByteArray val2 = null;
					if (projectData3.Tables[0].Rows[0]["CAL_INFO"] != DBNull.Value)
					{
						val2 = new ByteArray((byte[])projectData3.Tables[0].Rows[0]["CAL_INFO"]);
					}
					WebProjDataReader.GetCalendarInfo(val2, val);
					_projectCalendar = (BasicCalendar)(object)val.ToCalendar();
					_projectCalendarGuid = guid;
					if (_projectCalendar.BaseCalendar == null)
					{
						_projectCalendar.BaseCalendar = DefaultCalendar;
					}
					return;
				}
			}
		}
		DataRow dataRow = null;
		if (UserData != null && UserData.Project.Count > 0 && !UserData.Project[0].IsCAL_UIDNull() && !UserData.Project[0].CAL_UID.Equals(Guid.Empty))
		{
			dataRow = GetCalendar(UserData.Project[0].CAL_UID);
		}
		if (dataRow == null)
		{
			dataRow = GetStandardCalendar();
		}
		if (dataRow != null)
		{
			CalendarBuilder val3 = new CalendarBuilder();
			ByteArray val4 = null;
			if (dataRow["CAL_INFO"] != DBNull.Value)
			{
				val4 = new ByteArray((byte[])dataRow["CAL_INFO"]);
			}
			WebProjDataReader.GetCalendarInfo(val4, val3);
			_projectCalendar = (BasicCalendar)(object)val3.ToCalendar();
			_projectCalendar.BaseCalendar = DefaultCalendar;
			_projectCalendarGuid = (Guid)dataRow["CAL_UID"];
		}
		else
		{
			DayInfo val5 = new DayInfo();
			DayInfo val6 = new DayInfo((Shift[])(object)new Shift[2]
			{
				new Shift((short)480, (short)720, false),
				new Shift((short)780, (short)1020, false)
			});
			_projectCalendar = new BasicCalendar("", (DayInfo[])(object)new DayInfo[7] { val5, val6, val6, val6, val6, val6, val5 });
			_projectCalendarGuid = PSUtility.NewSequentialUid();
		}
	}

	private Guid AddInitialProjectCalendars(Guid projectUid)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		Guid guid = _engineData.Projects[projectUid].CalendarGuid;
		if (guid == Guid.Empty)
		{
			DataRow dataRow = _userData.Tables["MSP_PROJECT_CALENDARS"].NewRow();
			DataRow standardCalendar = GetStandardCalendar();
			CalendarExternalData val;
			if (standardCalendar == null)
			{
				guid = PSUtility.NewSequentialUid();
				val = CreateCalendarData(guid, _projectCalendar);
				dataRow["CAL_NAME"] = "Standard";
				dataRow["CAL_BASE_UID"] = Guid.Empty;
			}
			else
			{
				guid = (Guid)standardCalendar["CAL_UID"];
				val = (CalendarExternalData)((standardCalendar["CAL_INFO"] != DBNull.Value) ? ((object)new CalendarExternalData(guid, _projectCalendar)) : ((object)CreateCalendarData(guid, _projectCalendar)));
				dataRow["CAL_NAME"] = standardCalendar["CAL_NAME"];
				dataRow["CAL_BASE_UID"] = standardCalendar["CAL_BASE_UID"];
			}
			ICalendarNodeConsistency calendarNodeConsistency = CreateBaseCalendar(guid, (BasicCalendar)(object)val);
			_engineData.Calendars.Insert((ICalendar)(object)val);
			_nodeConsistencyData.Calendars.Insert((Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar)calendarNodeConsistency);
			_engineData.Projects[projectUid].CalendarGuid = val.Guid;
			dataRow["CAL_INFO"] = WebProjDataReader.CreateCalendarInfo((BasicCalendar)(object)val).Data;
			dataRow["CAL_UID"] = guid;
			dataRow["PROJ_UID"] = projectUid;
			dataRow["CAL_IS_BASE_CAL"] = 1;
			dataRow["CAL_IS_ENTERPRISE_CAL"] = true;
			_userData.Tables["MSP_PROJECT_CALENDARS"].Rows.Add(dataRow);
		}
		return guid;
	}

	private void AddDefaultResource()
	{
		EntityInfo[] info = EntityData.Resource.Info;
		ProjectDataSet.ProjectResourceRow projectResourceRow = _userData.ProjectResource.NewProjectResourceRow();
		for (int i = 0; i < info.Length; i++)
		{
			if (info[i].DefaultValue != null)
			{
				projectResourceRow[info[i].ColumnName] = info[i].DefaultValue;
			}
		}
		projectResourceRow.PROJ_UID = _userData.Project[0].PROJ_UID;
		projectResourceRow.RES_UID = ProjectMain.SummaryRowGuid;
		projectResourceRow.RES_MAX_UNITS = 1.0;
		projectResourceRow.RES_TYPE = -4;
		projectResourceRow["RES_OPTINDX"] = 1.0;
		projectResourceRow["RES_WINPROJ_UNIQUE_ID"] = 0;
		_userData.ProjectResource.AddProjectResourceRow(projectResourceRow);
	}

	private static LagType GetSchedulingEngineLagType(Microsoft.Office.Project.Server.Library.Task.DurationFormat linkLagFormat)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		LagType result = (LagType)0;
		switch (linkLagFormat)
		{
		case Microsoft.Office.Project.Server.Library.Task.DurationFormat.Percent:
		case Microsoft.Office.Project.Server.Library.Task.DurationFormat.EstPercent:
			result = (LagType)2;
			break;
		case Microsoft.Office.Project.Server.Library.Task.DurationFormat.EPercent:
		case Microsoft.Office.Project.Server.Library.Task.DurationFormat.EEstPercent:
			result = (LagType)3;
			break;
		default:
			if ((linkLagFormat & (Microsoft.Office.Project.Server.Library.Task.DurationFormat)2) == (Microsoft.Office.Project.Server.Library.Task.DurationFormat)1)
			{
				result = (LagType)1;
			}
			break;
		}
		return result;
	}

	public void CopyProjectDataToSchedulingData(bool addInitialCalendarsAndResource)
	{
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < _userData.Project.Rows.Count; i++)
		{
			ProjectDataSet.ProjectRow projectRow = _userData.Project[i];
			IProject val = _engineData.Projects[_userData.Project[i].PROJ_UID];
			IProjData projData = new SharedProjectData(val, _nodeConsistencyData.Projects[_userData.Project[i].PROJ_UID]);
			if (projectRow["PROJ_OPT_MINUTES_PER_DAY"] != DBNull.Value)
			{
				projData.minsPerDay = (int)projectRow["PROJ_OPT_MINUTES_PER_DAY"];
			}
			bool flag = projectRow.IsNull("PROJ_NEW_TASKS_ARE_MANUAL");
			if (projectRow.Table.Columns.Contains("PROJ_NEW_TASKS_ARE_MANUAL") && !flag)
			{
				projData.fNewTasksAreManual = (bool)projectRow["PROJ_NEW_TASKS_ARE_MANUAL"];
			}
			if (!projectRow.IsPROJ_OPT_DEF_TASK_TYPENull())
			{
				projData.taskType = (short)projectRow.PROJ_OPT_DEF_TASK_TYPE;
			}
			if (!projectRow.IsCAL_UIDNull())
			{
				projData.projCalendar = projectRow.CAL_UID;
			}
			if (!projectRow.IsPROJ_INFO_SCHED_FROMNull())
			{
				projData.fSchedFromStart = projectRow.PROJ_INFO_SCHED_FROM;
			}
			if (!projectRow.IsPROJ_INFO_START_DATENull())
			{
				projData.dtStart = projectRow.PROJ_INFO_START_DATE;
			}
			if (!projectRow.IsPROJ_INFO_FINISH_DATENull())
			{
				projData.dtFinish = projectRow.PROJ_INFO_FINISH_DATE;
			}
			if (_isNewEntities)
			{
				projData.dtCurrent = (projectRow.IsPROJ_INFO_CURRENT_DATENull() ? projData.dtStart : projectRow.PROJ_INFO_CURRENT_DATE);
				projData.fEditableActualCosts = !projectRow.IsPROJ_OPT_CALC_ACT_COSTSNull() && projectRow.PROJ_OPT_CALC_ACT_COSTS;
			}
			if (!projectRow.IsPROJ_OPT_CRITICAL_SLACK_LIMITNull())
			{
				val.CriticalSlackLimit = RelTime.op_Implicit(projectRow.PROJ_OPT_CRITICAL_SLACK_LIMIT);
			}
			if (!projectRow.IsPROJ_OPT_MULT_CRITICAL_PATHSNull())
			{
				val.MultipleCriticalPaths = projectRow.PROJ_OPT_MULT_CRITICAL_PATHS;
			}
			if (!projectRow.IsPROJ_OPT_HONOR_CONSTRAINTSNull())
			{
				val.TasksHonorConstraints = projectRow.PROJ_OPT_HONOR_CONSTRAINTS;
			}
			if (!projectRow.IsPROJ_INFO_STATUS_DATENull())
			{
				if (projectRow.PROJ_INFO_STATUS_DATE <= ValidationConst.MinProjectDate)
				{
					val.Status = AbsDateTime.BadDate;
				}
				else
				{
					val.Status = AbsDateTime.op_Implicit(projectRow.PROJ_INFO_STATUS_DATE);
				}
			}
			if (!KillSwitch.WeekStartFixOnProjectCreationKillSwitch_IsActivated && !projectRow.IsPROJ_OPT_WEEK_START_DAYNull())
			{
				projData.firstDayOfWeek = projectRow.PROJ_OPT_WEEK_START_DAY;
			}
			val.DefaultCalendar = DefaultCalendar;
			if (addInitialCalendarsAndResource)
			{
				AddInitialProjectCalendars(_userData.Project[i].PROJ_UID);
				AddDefaultResource();
			}
		}
	}

	public void CopyUserDataToSchedulingData(bool scheduledWithPcs)
	{
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (!_isNewEntities)
		{
			CopyProjectDataToSchedulingData(addInitialCalendarsAndResource: false);
		}
		if (scheduledWithPcs)
		{
			return;
		}
		bool flag = _isNewEntities && _userData.Task.Columns.Contains("TASK_IS_MANUAL");
		if (flag)
		{
			_userData.Task.Columns["TASK_SCHED_START"].ReadOnly = false;
			_userData.Task.Columns["TASK_SCHED_FINISH"].ReadOnly = false;
		}
		for (int i = 0; i < _userData.Task.Rows.Count; i++)
		{
			ProjectDataSet.TaskRow taskRow = _userData.Task[i];
			ITask val = _engineData.Tasks[taskRow.TASK_UID];
			ITaskData taskData = new SharedTaskData(val, _nodeConsistencyData.Tasks[taskRow.TASK_UID]);
			if (!taskRow.IsTASK_IS_MILESTONENull())
			{
				taskData.fMilestone = taskRow.TASK_IS_MILESTONE;
			}
			if (!taskRow.IsTASK_IS_NULLNull())
			{
				taskData.fNull = taskRow.TASK_IS_NULL;
			}
			if (!taskRow.IsTASK_NAMENull())
			{
				taskData.name = taskRow.TASK_NAME;
			}
			if (!taskRow.IsTASK_PARENT_UIDNull())
			{
				taskData.parentGuid = taskRow.TASK_PARENT_UID;
			}
			if (!taskRow.IsTASK_IS_SUMMARYNull())
			{
				taskData.fSummary = taskRow.TASK_IS_SUMMARY;
			}
			bool flag2 = ((_userData.Task.Columns.Contains("TASK_IS_MANUAL") && !taskRow.IsTASK_IS_MANUALNull()) ? taskRow.TASK_IS_MANUAL : taskData.fFreeform);
			if (_userData.Task.Columns.Contains("TASK_SCHED_DUR") && !taskRow.IsTASK_SCHED_DURNull())
			{
				if (!flag2)
				{
					taskRow.TASK_DUR = taskRow.TASK_SCHED_DUR;
				}
				taskRow.SetTASK_SCHED_DURNull();
			}
			if (_userData.Task.Columns.Contains("TASK_SCHED_DUR_FMT") && !taskRow.IsTASK_SCHED_DUR_FMTNull() && !flag2)
			{
				taskRow.TASK_DUR_FMT = taskRow.TASK_SCHED_DUR_FMT;
			}
			if (!taskRow.IsTASK_DUR_FMTNull())
			{
				val.Estimated = Microsoft.Office.Project.Conversion.Utilities.DurationIsEstimated(taskRow.TASK_DUR_FMT);
				taskRow.TASK_DUR_IS_EST = val.Estimated;
			}
			else
			{
				short num = taskData.durFormat;
				if (!taskRow.IsDurationTypeNull())
				{
					bool flag3 = taskRow.DurationType != 0;
					bool flag4 = Microsoft.Office.Project.Conversion.Utilities.DurationIsElapsed(num);
					if (flag4 != flag3)
					{
						num = (short)(taskRow.TASK_DUR_FMT = ((!flag4) ? ((short)(num - 1)) : ((short)(num + 1))));
					}
				}
				if (!taskRow.IsTASK_DUR_IS_ESTNull())
				{
					val.Estimated = taskRow.TASK_DUR_IS_EST;
					bool flag5 = Microsoft.Office.Project.Conversion.Utilities.DurationIsEstimated(num);
					if (flag5 != val.Estimated)
					{
						num = ((!val.Estimated) ? ((short)(num - 32)) : ((short)(num + 32)));
						taskRow.TASK_DUR_FMT = num;
					}
				}
			}
			if (_userData.Task.Columns.Contains("TASK_SCHED_DUR_FMT") && !taskRow.IsTASK_DUR_FMTNull())
			{
				taskRow.TASK_SCHED_DUR_FMT = taskRow.TASK_DUR_FMT;
			}
			if (!taskRow.IsTASK_CAL_UIDNull())
			{
				taskData.calGuid = taskRow.TASK_CAL_UID;
			}
			if (!taskRow.IsTASK_DEADLINENull())
			{
				val.Deadline = AbsDateTime.op_Implicit(taskRow.TASK_DEADLINE);
			}
			if (!taskRow.IsTASK_IS_EFFORT_DRIVENNull())
			{
				val.EffortDriven = taskRow.TASK_IS_EFFORT_DRIVEN;
			}
			if (!taskRow.IsTASK_PRIORITYNull())
			{
				val.Priority = taskRow.TASK_PRIORITY;
			}
			if (!taskRow.IsTASK_FIXED_COSTNull())
			{
				val.FixedCost = System.Convert.ToInt64(double.IsNaN(taskRow.TASK_FIXED_COST) ? 0.0 : taskRow.TASK_FIXED_COST);
			}
			if (!taskRow.IsTASK_FIXED_COST_ACCRUALNull())
			{
				val.FixedCostAccrual = (Accrual)taskRow.TASK_FIXED_COST_ACCRUAL;
			}
			if (!taskRow.IsTASK_TYPENull())
			{
				val.TaskType = (TaskType)taskRow.TASK_TYPE;
			}
			if (!taskRow.IsTASK_OUTLINE_LEVELNull())
			{
				val.OutlineLevel = taskRow.TASK_OUTLINE_LEVEL;
			}
			if (!taskRow.IsTASK_LEVELING_ADJUSTS_ASSNNull())
			{
				val.LevelingAdjustsAssignment = taskRow.TASK_LEVELING_ADJUSTS_ASSN;
			}
			if (taskRow["TASK_PARENT_UID"] != DBNull.Value)
			{
				val.ParentOutlineGuid = (Guid)taskRow["TASK_PARENT_UID"];
			}
			if (taskRow["TASK_OPTINDX"] != DBNull.Value)
			{
				val.Id = (double)taskRow["TASK_OPTINDX"];
			}
			if (taskRow["TASK_CONSTRAINT_TYPE"] != DBNull.Value)
			{
				taskData.consType = (short)taskRow["TASK_CONSTRAINT_TYPE"];
			}
			if (taskRow["TASK_CONSTRAINT_DATE"] != DBNull.Value)
			{
				if (taskData.consType == 1 || taskData.consType == 0)
				{
					IProject val2 = _engineData.Projects[taskRow.PROJ_UID];
					taskData.consType = (short)((val2 == null || val2.ScheduledFromStart) ? 4 : 7);
					taskRow["TASK_CONSTRAINT_TYPE"] = taskData.consType;
				}
				taskData.dtConstraint = (DateTime)taskRow["TASK_CONSTRAINT_DATE"];
			}
			if (!taskRow.IsTASK_IS_NULLNull() && taskRow.TASK_IS_NULL)
			{
				taskRow.TASK_OUTLINE_LEVEL = 0;
				taskRow.SetTASK_PARENT_UIDNull();
			}
			if (flag && flag2)
			{
				taskRow.SetTASK_SCHED_STARTNull();
				taskRow.SetTASK_SCHED_FINISHNull();
			}
			if (_userData.Task.HasColumn("TASK_IS_ACTIVE") && !taskRow.IsTASK_IS_ACTIVENull())
			{
				val.IsActive = taskRow.TASK_IS_ACTIVE;
			}
		}
		for (int j = 0; j < _userData.ProjectResource.Rows.Count; j++)
		{
			ProjectDataSet.ProjectResourceRow projectResourceRow = _userData.ProjectResource[j];
			IResource val3 = _engineData.Resources[_userData.ProjectResource[j].RES_UID];
			IRscData rscData = new SharedResourceData(val3, _nodeConsistencyData.Resources[_userData.ProjectResource[j].RES_UID]);
			rscData.fCostIsValid = true;
			if (!projectResourceRow.IsRES_ACCRUE_ATNull())
			{
				rscData.accrual = projectResourceRow.RES_ACCRUE_AT;
			}
			if (!projectResourceRow.IsRES_TYPENull())
			{
				rscData.type = (short)ProjectMain.GetSchedulingEngineResType((Microsoft.Office.Project.Server.Library.Resource.Type)projectResourceRow.RES_TYPE);
			}
			if (rscData.type == 2)
			{
				projectResourceRow.RES_STD_RATE_FMT = 8;
			}
			if (projectResourceRow["RES_OPTINDX"] != DBNull.Value)
			{
				val3.Id = (double)projectResourceRow["RES_OPTINDX"];
			}
			if (!projectResourceRow.IsRES_MAX_UNITSNull())
			{
				projectResourceRow.RES_MAX_UNITS *= 10000.0;
				rscData.unitsAvailable = projectResourceRow.RES_MAX_UNITS;
			}
		}
		_userData.Assignment.Columns["TASK_NAME"].ReadOnly = false;
		for (int k = 0; k < _userData.Assignment.Rows.Count; k++)
		{
			ProjectDataSet.AssignmentRow assignmentRow = _userData.Assignment[k];
			if (assignmentRow["ASSN_UNITS"] != DBNull.Value)
			{
				assignmentRow.ASSN_UNITS /= 10000.0;
			}
			IAssignment val4 = _engineData.Assignments[assignmentRow.ASSN_UID];
			val4.AssignedResourceGuid = _userData.Assignment[k].RES_UID;
			assignmentRow.TASK_NAME = _nodeConsistencyData.Tasks[assignmentRow.TASK_UID].name;
			IAssnData assnData = new SharedAssignmentData(val4, _nodeConsistencyData.Assignments[_userData.Assignment[k].ASSN_UID], this);
			IRscData rscData2 = new SharedResourceData(_engineData.Resources[val4.AssignedResourceGuid], _nodeConsistencyData.Resources[val4.AssignedResourceGuid]);
			if (rscData2 != null && rscData2.type == 1)
			{
				assnData.fMaterial = true;
			}
			if (assignmentRow["ASSN_COST_RATE_TABLE"] != DBNull.Value)
			{
				val4.CostRateTable = (int)assignmentRow["ASSN_COST_RATE_TABLE"];
			}
			if (assignmentRow["ASSN_MATERIAL_RATE_FMT"] != DBNull.Value)
			{
				val4.MaterialRateFormat = (short)assignmentRow["ASSN_MATERIAL_RATE_FMT"];
			}
		}
		for (int l = 0; l < _userData.Dependency.Rows.Count; l++)
		{
			ProjectDataSet.DependencyRow dependencyRow = _userData.Dependency[l];
			IDependency val5 = _engineData.Dependencies[_userData.Dependency[l].LINK_UID];
			if (dependencyRow.IsLINK_LAGNull() && _isNewEntities)
			{
				dependencyRow.LINK_LAG = 0;
			}
			if (!dependencyRow.IsLINK_LAGNull())
			{
				val5.LeadLagTime = new RelTime(dependencyRow.LINK_LAG);
			}
			if (dependencyRow.IsLINK_LAG_FMTNull() && _isNewEntities)
			{
				dependencyRow.LINK_LAG_FMT = 7;
			}
			if (!dependencyRow.IsLINK_LAG_FMTNull())
			{
				val5.LeadLagType = GetSchedulingEngineLagType((Microsoft.Office.Project.Server.Library.Task.DurationFormat)dependencyRow.LINK_LAG_FMT);
			}
			if (dependencyRow.IsLINK_TYPENull() && _isNewEntities)
			{
				dependencyRow.LINK_TYPE = 1;
			}
			if (!dependencyRow.IsLINK_TYPENull())
			{
				val5.Type = (DependencyType)dependencyRow.LINK_TYPE;
			}
			val5.PredecessorTaskGuid = dependencyRow.LINK_PRED_UID;
			val5.TaskGuid = dependencyRow.LINK_SUCC_UID;
		}
	}

	private static bool TaskHasWork(ProjectDataSet.TaskRow taskRow)
	{
		if ((taskRow["TASK_WORK"] != DBNull.Value && taskRow.TASK_WORK != 0.0) || (taskRow["TASK_ACT_WORK"] != System.Convert.DBNull && taskRow.TASK_ACT_WORK != 0.0) || (taskRow["TASK_REM_WORK"] != System.Convert.DBNull && taskRow.TASK_REM_WORK != 0.0))
		{
			return true;
		}
		return false;
	}

	internal Microsoft.Office.Project.Server.Library.Assignment.OtherType DetermineAssignmentOtherType(ProjectDataSet.AssignmentRow assignmentRow)
	{
		Microsoft.Office.Project.Server.Library.Assignment.OtherType result = Microsoft.Office.Project.Server.Library.Assignment.OtherType.Regular;
		if (assignmentRow.RES_UID == ProjectMain.UnassignedGuid && assignmentRow.TASK_UID != ProjectMain.UnassignedGuid && assignmentRow.TASK_UID != Guid.Empty)
		{
			ITask val = _engineData.Tasks[assignmentRow.TASK_UID];
			ProjectDataSet.TaskRow taskRow = null;
			object obj = _project.Existence.entityUids[assignmentRow.TASK_UID];
			if (obj != null && obj.GetType() == typeof(ProjectDataSet.TaskRow))
			{
				taskRow = (ProjectDataSet.TaskRow)_project.Existence.entityUids[assignmentRow.TASK_UID];
			}
			result = (((taskRow == null || !TaskHasWork(taskRow)) && (val == null || val.Work == 0)) ? (((taskRow == null || taskRow.IsTASK_FIXED_COSTNull() || taskRow.TASK_FIXED_COST == 0.0) && (val == null || val.FixedCost == 0)) ? Microsoft.Office.Project.Server.Library.Assignment.OtherType.RegularUnassigned : Microsoft.Office.Project.Server.Library.Assignment.OtherType.FixedCosts) : (((taskRow == null || taskRow.IsTASK_FIXED_COSTNull() || taskRow.TASK_FIXED_COST == 0.0) && (val == null || val.FixedCost == 0)) ? Microsoft.Office.Project.Server.Library.Assignment.OtherType.TaskOnlyWork : Microsoft.Office.Project.Server.Library.Assignment.OtherType.FixedCostsAndTaskOnly));
		}
		return result;
	}

	internal void AddAssignmentData(SvrDoc docEdit, ProjectDataSet.AssignmentRow assignmentRow, bool isUnassigned)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Assignment assignment = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Assignment();
		assignment.guid = assignmentRow.ASSN_UID;
		_nodeConsistencyData.Assignments.Insert(assignment);
		AssignmentExternalData val = new AssignmentExternalData();
		val.Guid = assignmentRow.ASSN_UID;
		val.ProjectGuid = assignmentRow.PROJ_UID;
		val.AssignedResourceGuid = assignmentRow.RES_UID;
		val.TaskGuid = assignmentRow.TASK_UID;
		_engineData.Assignments.Insert((IAssignment)(object)val);
		IAssnData assnData = new SharedAssignmentData(_engineData.Assignments[assignmentRow.ASSN_UID], _nodeConsistencyData.Assignments[assignmentRow.ASSN_UID], this);
		assnData.assnGuid = val.Guid;
		assnData.taskGuid = val.TaskGuid;
		assnData.rscGuid = val.AssignedResourceGuid;
		docEdit.CreateAssignment(assnData);
		assignmentRow["ASSN_OTHER_TYPE"] = (int)DetermineAssignmentOtherType(assignmentRow);
		docEdit.GetDataForTask(val.TaskGuid, FindTaskDataRow(val.TaskGuid));
		if (_nodeConsistencyData.Tasks.Contains(val.TaskGuid))
		{
			_nodeConsistencyData.Tasks[val.TaskGuid].IsDirty = true;
		}
	}

	internal void ChangeSummary()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (_project.Existence.outlineSummaryTaskUids.Count == 0 && _project.Existence.nonSummaryTaskUids.Count == 0)
		{
			return;
		}
		SvrDoc svrDoc = new SvrDoc(_project.Existence.projectUid, this, null);
		TaskCntr taskCntr = svrDoc.GetTaskCntr();
		foreach (Guid key in _project.Existence.outlineSummaryTaskUids.Keys)
		{
			ITaskNodeConsistency taskNodeConsistency = NodeConsistencyData.Tasks[key];
			if (taskNodeConsistency != null)
			{
				ArrayList value = (ArrayList)_assignmentsPer[key];
				_assignmentsPer[key] = new ArrayList();
				taskCntr.SetSummary(key, fSummary: true);
				_assignmentsPer[key] = value;
				svrDoc.GetDataForTask(key, SharedTaskData.Create(EngineData.Tasks[key], taskNodeConsistency));
				taskNodeConsistency.IsDirty = true;
			}
		}
		foreach (Guid key2 in _project.Existence.nonSummaryTaskUids.Keys)
		{
			ITaskNodeConsistency taskNodeConsistency2 = NodeConsistencyData.Tasks[key2];
			if (taskNodeConsistency2 != null)
			{
				taskCntr.SetSummary(key2, fSummary: false);
				svrDoc.GetDataForTask(key2, SharedTaskData.Create(EngineData.Tasks[key2], taskNodeConsistency2));
				taskNodeConsistency2.IsDirty = true;
			}
		}
		svrDoc.Release();
	}

	internal void EnsureAssignments()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (((ISchedulingEngineDataTable)_engineData.Tasks).Count == 0)
		{
			return;
		}
		SvrDoc svrDoc = new SvrDoc(_project.Existence.projectUid, this, null);
		if (_userData == null)
		{
			_userData = new ProjectDataSet();
			ProjectMain.AddProjectColumns(_userData.Assignment, EntityData.Assignment.Info);
		}
		foreach (ITask item in (IEnumerable)_engineData.Tasks)
		{
			ITask val = item;
			if (ProjectMain.IsDummyGuid(val.Guid))
			{
				continue;
			}
			ITaskNodeConsistency taskNodeConsistency = _nodeConsistencyData.Tasks[val.Guid];
			if (taskNodeConsistency == null)
			{
				continue;
			}
			if (taskNodeConsistency.fSummary || taskNodeConsistency.fNull)
			{
				Guid[] assignments = GetAssignments(val.Guid);
				if (assignments == null || assignments.Length == 0)
				{
					continue;
				}
				ArrayList arrayList = (taskNodeConsistency.fSummary ? new ArrayList() : null);
				for (int i = 0; i < assignments.Length; i++)
				{
					IAssignment val2 = _engineData.Assignments[assignments[i]];
					if (taskNodeConsistency.fNull || (taskNodeConsistency.fSummary && val2.AssignedResourceGuid == ProjectMain.UnassignedGuid))
					{
						_project.Existence.deletedEntityUids[val2.Guid] = ProjectExistence.RowType.Assignment;
						_nodeConsistencyData.Assignments.Delete(val2.Guid);
						_engineData.Assignments.Delete(val2.Guid);
						ArrayList arrayList2 = (ArrayList)_assignmentsPer[val2.AssignedResourceGuid];
						if (arrayList2 != null && arrayList2.Count > 0)
						{
							arrayList2.Remove(val2.Guid);
						}
					}
					else
					{
						arrayList.Add(val2.Guid);
					}
				}
				if (arrayList != null && arrayList.Count > 0)
				{
					if (arrayList.Count != assignments.Length)
					{
						_assignmentsPer[val.Guid] = arrayList;
					}
				}
				else
				{
					_assignmentsPer.Remove(val.Guid);
				}
			}
			else if (!_assignmentsPer.Contains(val.Guid))
			{
				ProjectDataSet.AssignmentRow assignmentRow = _userData.Assignment.NewAssignmentRow();
				assignmentRow.PROJ_UID = _project.Existence.projectUid;
				assignmentRow.ASSN_UID = PSUtility.NewSequentialUid();
				assignmentRow.TASK_UID = val.Guid;
				assignmentRow.RES_UID = ProjectMain.UnassignedGuid;
				assignmentRow.TASK_NAME = taskNodeConsistency.name;
				ProjectMain.SetAssignmentDefaults(_userData.Assignment, assignmentRow, _project.Context.ResId);
				_userData.Assignment.AddAssignmentRow(assignmentRow);
				_project.Existence.entityUids[assignmentRow.ASSN_UID] = assignmentRow;
				AddAssignmentData(svrDoc, assignmentRow, isUnassigned: true);
				ArrayList arrayList3 = new ArrayList();
				arrayList3.Add(assignmentRow.ASSN_UID);
				_assignmentsPer[val.Guid] = arrayList3;
			}
		}
		svrDoc.Release();
	}

	private void CheckLinks()
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		ProjectDataSet.DependencyDataTable dependency = _userData.Dependency;
		int count = dependency.Rows.Count;
		if (count == 0)
		{
			return;
		}
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < count; i++)
		{
			ProjectDataSet.DependencyRow dependencyRow = dependency[i];
			List<Guid> list = (List<Guid>)hashtable[dependencyRow.LINK_PRED_UID];
			if (list == null)
			{
				list = new List<Guid>();
				list.Add(dependencyRow.LINK_SUCC_UID);
				hashtable[dependencyRow.LINK_PRED_UID] = list;
				continue;
			}
			int num = list.BinarySearch(dependencyRow.LINK_SUCC_UID);
			if (num >= 0)
			{
				_project.Context.Error.AddRowErrorTag(1651603252u, ULSCat.msoulscat_PS_ProjectOperations, dependencyRow, PSErrorID.TaskLinkAlreadyExists);
				continue;
			}
			num = ~num;
			list.Insert(num, dependencyRow.LINK_SUCC_UID);
		}
		foreach (DependencyExternalData item in (IEnumerable)_engineData.Dependencies)
		{
			DependencyExternalData val = item;
			List<Guid> list2 = (List<Guid>)hashtable[val.PredecessorTaskGuid];
			if (list2 == null || list2.BinarySearch(val.TaskGuid) < 0)
			{
				continue;
			}
			for (int j = 0; j < count; j++)
			{
				ProjectDataSet.DependencyRow dependencyRow2 = dependency[j];
				if (dependencyRow2.LINK_PRED_UID == val.PredecessorTaskGuid && dependencyRow2.LINK_SUCC_UID == val.TaskGuid)
				{
					_project.Context.Error.AddRowErrorTag(1651603253u, ULSCat.msoulscat_PS_ProjectOperations, dependencyRow2, PSErrorID.TaskLinkAlreadyExists);
					break;
				}
			}
		}
	}

	private void CreateNewRows()
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Expected O, but got Unknown
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Expected O, but got Unknown
		//IL_07aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Expected O, but got Unknown
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Expected O, but got Unknown
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Expected O, but got Unknown
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Expected O, but got Unknown
		//IL_09d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Expected O, but got Unknown
		//IL_0ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac8: Expected O, but got Unknown
		bool addInitialCalendarsAndResource = false;
		if (_userData.Project.Rows.Count > 0)
		{
			addInitialCalendarsAndResource = true;
			for (int i = 0; i < _userData.Project.Rows.Count; i++)
			{
				Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Project project = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Project();
				project.guid = _userData.Project[i].PROJ_UID;
				_nodeConsistencyData.Projects.Insert(project);
				ProjectExternalData val = new ProjectExternalData();
				val.Guid = _userData.Project[i].PROJ_UID;
				_engineData.Projects.Insert((IProject)(object)val);
			}
		}
		CopyProjectDataToSchedulingData(addInitialCalendarsAndResource);
		BasicCalendar projectCalendar = ProjectCalendar;
		Guid projectCalendarGuid = ProjectCalendarGuid;
		if (!((IQueryGuid)_engineData.Calendars).Contains(projectCalendarGuid))
		{
			CalendarExternalData val2 = new CalendarExternalData(projectCalendarGuid, projectCalendar);
			val2.ProjectGuid = _project.Existence.projectUid;
			_engineData.Calendars.Insert((ICalendar)(object)val2);
		}
		if (!_nodeConsistencyData.Calendars.Contains(projectCalendarGuid))
		{
			Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar calendar = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar();
			calendar.guid = projectCalendarGuid;
			calendar.fIsBase = true;
			calendar.fIsResCal = false;
			calendar.baseCalGuid = Guid.Empty;
			calendar.calInfo = projectCalendar;
			_nodeConsistencyData.Calendars.Insert(calendar);
		}
		SvrDoc svrDoc = new SvrDoc(_project.Existence.projectUid, new ProjectNodeConsistency(_project), null);
		Hashtable hashtable = new Hashtable();
		for (int j = 0; j < _userData.Assignment.Rows.Count; j++)
		{
			hashtable[_userData.Assignment[j].TASK_UID] = string.Empty;
		}
		bool fNewTasksAreManual = svrDoc.fNewTasksAreManual;
		int num = _project.Context.Dal.Working.Project.GetTaskUniqueId(_project.Existence.projectUid);
		Tuple<double, int>[] array = new Tuple<double, int>[_userData.Task.Rows.Count];
		for (int k = 0; k < _userData.Task.Rows.Count; k++)
		{
			array[k] = new Tuple<double, int>(_userData.Task[k].GetValue<double>("TASK_OPTINDX"), k);
		}
		Array.Sort(array);
		for (int l = 0; l < array.Length; l++)
		{
			ProjectDataSet.TaskRow taskRow = _userData.Task[array[l].Item2];
			if (taskRow.IsNull("TASK_WINPROJ_UNIQUE_ID"))
			{
				num++;
				taskRow["TASK_WINPROJ_UNIQUE_ID"] = num;
			}
			if (!_nodeConsistencyData.Tasks.Contains(taskRow.TASK_UID))
			{
				Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task task = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task();
				task.guid = taskRow.TASK_UID;
				_nodeConsistencyData.Tasks.Insert(task);
			}
			if (!((IQueryGuid)_engineData.Tasks).Contains(taskRow.TASK_UID))
			{
				TaskExternalData val3 = new TaskExternalData();
				val3.Guid = taskRow.TASK_UID;
				val3.ProjectGuid = taskRow.PROJ_UID;
				_engineData.Tasks.Insert((ITask)(object)val3);
				ITaskData taskData = new SharedTaskData(_engineData.Tasks[taskRow.TASK_UID], _nodeConsistencyData.Tasks[taskRow.TASK_UID]);
				taskData.taskGuid = val3.Guid;
				if (!taskRow.IsTASK_PARENT_UIDNull())
				{
					taskData.parentGuid = taskRow.TASK_PARENT_UID;
				}
				bool fNewTasksAreManual2 = (taskData.fFreeform = ((_userData.Task.Columns.Contains("TASK_IS_MANUAL") && !taskRow.IsTASK_IS_MANUALNull()) ? taskRow.TASK_IS_MANUAL : fNewTasksAreManual));
				svrDoc.fNewTasksAreManual = fNewTasksAreManual2;
				svrDoc.CreateTask(taskData);
				taskData.fCostIsValid = true;
			}
			if (taskRow.IsTASK_CAL_UIDNull() || taskRow.TASK_CAL_UID.Equals(Guid.Empty))
			{
				continue;
			}
			Guid tASK_CAL_UID = taskRow.TASK_CAL_UID;
			if (!((IQueryGuid)_engineData.Calendars).Contains(tASK_CAL_UID) || !_nodeConsistencyData.Calendars.Contains(tASK_CAL_UID))
			{
				DataRow calendar2 = GetCalendar(tASK_CAL_UID);
				CalendarBuilder val4 = new CalendarBuilder();
				ByteArray val5 = null;
				if (calendar2["CAL_INFO"] != DBNull.Value)
				{
					val5 = new ByteArray((byte[])calendar2["CAL_INFO"]);
				}
				WebProjDataReader.GetCalendarInfo(val5, val4);
				BasicCalendar val6 = (BasicCalendar)(object)val4.ToCalendar();
				if (!((IQueryGuid)_engineData.Calendars).Contains(tASK_CAL_UID))
				{
					CalendarExternalData val7 = new CalendarExternalData(tASK_CAL_UID, val6);
					val7.ProjectGuid = _project.Existence.projectUid;
					_engineData.Calendars.Insert((ICalendar)(object)val7);
				}
				if (!_nodeConsistencyData.Calendars.Contains(tASK_CAL_UID))
				{
					Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar calendar3 = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar();
					calendar3.guid = tASK_CAL_UID;
					calendar3.fIsBase = true;
					calendar3.fIsResCal = false;
					calendar3.baseCalGuid = Guid.Empty;
					calendar3.calInfo = val6;
					_nodeConsistencyData.Calendars.Insert(calendar3);
				}
			}
		}
		svrDoc.fNewTasksAreManual = fNewTasksAreManual;
		double num2 = _project.Context.Dal.Working.Project.GetLastResourceInsertInfo(_project.Existence.projectUid);
		num = _project.Context.Dal.Working.Project.GetResourceUniqueId(_project.Existence.projectUid);
		for (int m = 0; m < _userData.ProjectResource.Rows.Count; m++)
		{
			if (_userData.ProjectResource[m].IsNull("RES_OPTINDX"))
			{
				num2 += 1.0;
				_userData.ProjectResource[m]["RES_OPTINDX"] = num2;
			}
			if (_userData.ProjectResource[m].IsNull("RES_WINPROJ_UNIQUE_ID"))
			{
				num++;
				_userData.ProjectResource[m]["RES_WINPROJ_UNIQUE_ID"] = num;
			}
			Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Resource();
			resource.guid = _userData.ProjectResource[m].RES_UID;
			resource.fCostIsValid = true;
			_nodeConsistencyData.Resources.Insert(resource);
			ResourceExternalData val8 = new ResourceExternalData();
			val8.Guid = _userData.ProjectResource[m].RES_UID;
			val8.ProjectGuid = _userData.ProjectResource[m].PROJ_UID;
			val8.MaxUnits = _userData.ProjectResource[m].RES_MAX_UNITS;
			if (!_userData.ProjectResource[m].IsNull("RES_TYPE"))
			{
				val8.Type = ProjectMain.GetSchedulingEngineResType((Microsoft.Office.Project.Server.Library.Resource.Type)_userData.ProjectResource[m]["RES_TYPE"]);
			}
			val8.IsUnassigned = val8.Guid == ProjectMain.UnassignedGuid;
			val8.CalendarGuid = val8.Guid;
			_engineData.Resources.Insert((IResource)(object)val8);
			CalendarExternalData val9 = new CalendarExternalData(_userData.ProjectResource[m].RES_UID, projectCalendar);
			val9.ProjectGuid = _userData.ProjectResource[m].PROJ_UID;
			DataRow dataRow = _userData.Tables["MSP_PROJECT_CALENDARS"].NewRow();
			dataRow["CAL_UID"] = _userData.ProjectResource[m].RES_UID;
			dataRow["PROJ_UID"] = _project.Existence.projectUid;
			dataRow["CAL_BASE_UID"] = projectCalendarGuid;
			dataRow["CAL_IS_BASE_CAL"] = false;
			dataRow["CAL_INFO"] = WebProjDataReader.CreateCalendarInfo(projectCalendar).Data;
			_userData.Tables["MSP_PROJECT_CALENDARS"].Rows.Add(dataRow);
			Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar calendar4 = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar();
			calendar4.guid = _userData.ProjectResource[m].RES_UID;
			calendar4.fIsBase = false;
			calendar4.fIsResCal = true;
			calendar4.baseCalGuid = projectCalendarGuid;
			calendar4.calInfo = projectCalendar;
			_nodeConsistencyData.Calendars.Insert(calendar4);
			_engineData.Calendars.Insert((ICalendar)(object)val9);
		}
		for (int n = 0; n < _userData.Project.Rows.Count; n++)
		{
			AddDummyNodes(_project.Existence.projectUid, isCreatingNewProject: true);
		}
		if (_userData.Project.Rows.Count == 0)
		{
			AddDummyNodes(_project.Existence.projectUid, isCreatingNewProject: false);
		}
		for (int num3 = 0; num3 < _userData.Assignment.Rows.Count; num3++)
		{
			AddAssignmentData(svrDoc, _userData.Assignment[num3], isUnassigned: false);
		}
		CheckLinks();
		for (int num4 = 0; num4 < _userData.Dependency.Rows.Count; num4++)
		{
			DependencyExternalData val10 = new DependencyExternalData();
			val10.Guid = _userData.Dependency[num4].LINK_UID;
			val10.ProjectGuid = _userData.Dependency[num4].PROJ_UID;
			val10.TaskGuid = _userData.Dependency[num4].LINK_SUCC_UID;
			val10.PredecessorProjectGuid = _userData.Dependency[num4].PROJ_UID;
			val10.PredecessorTaskGuid = _userData.Dependency[num4].LINK_PRED_UID;
			_engineData.Dependencies.Insert((IDependency)(object)val10);
		}
		foreach (BasicCalendar item in (IEnumerable)_engineData.Calendars)
		{
			BasicCalendar val11 = item;
			if (val11.BaseCalendarGuid.Equals(Guid.Empty) && val11.BaseCalendar == null && !object.ReferenceEquals(val11, projectCalendar))
			{
				val11.BaseCalendar = projectCalendar;
			}
		}
		svrDoc.Release();
	}

	public void DetermineTaskChildren()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		foreach (Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task task in _nodeConsistencyData.Tasks)
		{
			if (!_taskChildren.ContainsKey(task.parentGuid))
			{
				_taskChildren[task.parentGuid] = new List<Guid>();
			}
			_taskChildren[task.parentGuid].Add(task.guid);
		}
	}

	public void UpdateSchedulingDataFromNC()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (_nodeConsistencyData == null || _nodeConsistencyData.Tasks == null)
		{
			return;
		}
		foreach (Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task task in _nodeConsistencyData.Tasks)
		{
			ITask val = _engineData.Tasks[task.guid];
			if (val != null)
			{
				val.IsPlaceHolder = val.IsFreeform && (task.freeformStartString != null || task.freeformFinishString != null || task.freeformDurationString != null);
				val.IsDatelessPlaceholder = val.IsFreeform && task.freeformStartString != null && task.freeformFinishString != null;
			}
		}
	}

	private void DetermineAssignmentsPer()
	{
		_assignmentsPer = new Hashtable();
		foreach (IAssignmentNodeConsistency assignment in _nodeConsistencyData.Assignments)
		{
			IAssignment val = _engineData.Assignments[assignment.guid];
			if (_project.Existence.deletedEntityUids.Contains(assignment.guid))
			{
				Guid empty = Guid.Empty;
				if (val != null)
				{
					empty = val.TaskGuid;
				}
				else
				{
					if (!_project.Existence.deletedAssignmentUids.Contains(assignment.guid))
					{
						continue;
					}
					empty = (Guid)_project.Existence.deletedAssignmentUids[assignment.guid];
				}
				ITaskNodeConsistency taskNodeConsistency = _nodeConsistencyData.Tasks[empty];
				if (taskNodeConsistency != null && Guid.Empty.Equals(taskNodeConsistency.mgrGuid))
				{
					taskNodeConsistency.mgrGuid = assignment.mgrGuid;
				}
				continue;
			}
			if (val != null && val.TaskGuid != Guid.Empty)
			{
				if (!_assignmentsPer.ContainsKey(val.TaskGuid))
				{
					ArrayList arrayList = new ArrayList();
					arrayList.Add(val.Guid);
					_assignmentsPer[val.TaskGuid] = arrayList;
				}
				else
				{
					((ArrayList)_assignmentsPer[val.TaskGuid]).Add(val.Guid);
				}
			}
			if (val != null && val.AssignedResourceGuid != Guid.Empty)
			{
				if (!_assignmentsPer.ContainsKey(val.AssignedResourceGuid))
				{
					ArrayList arrayList2 = new ArrayList();
					arrayList2.Add(val.Guid);
					_assignmentsPer[val.AssignedResourceGuid] = arrayList2;
				}
				else
				{
					((ArrayList)_assignmentsPer[val.AssignedResourceGuid]).Add(val.Guid);
				}
			}
		}
	}

	public List<Guid> GetTaskChildren(Guid taskID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (_taskChildren.ContainsKey(taskID))
		{
			return _taskChildren[taskID];
		}
		return new List<Guid>();
	}

	public int SetTaskParentGuid(Guid projUid, Guid newParentUid, Guid oldParentUid, Guid taskUid)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (_taskChildren.ContainsKey(oldParentUid))
		{
			_taskChildren[oldParentUid].Remove(taskUid);
		}
		if (!_taskChildren.TryGetValue(newParentUid, out var value))
		{
			_taskChildren.Add(newParentUid, new List<Guid> { taskUid });
		}
		else if (!value.Contains(taskUid))
		{
			value.Add(taskUid);
		}
		return 0;
	}

	public Guid[] GetAssignments(Guid dataID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (_assignmentsPer.ContainsKey(dataID))
		{
			object obj = _assignmentsPer[dataID];
			if (obj != null)
			{
				return (Guid[])((ArrayList)obj).ToArray(typeof(Guid));
			}
		}
		return null;
	}

	public IProjData FindProjectDataRow(Guid dataID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return SharedProjectData.Create(_engineData.Projects[dataID], _nodeConsistencyData.Projects[dataID]);
	}

	public ITaskData FindTaskDataRow(Guid dataID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return SharedTaskData.Create(_engineData.Tasks[dataID], _nodeConsistencyData.Tasks[dataID]);
	}

	public IRscData FindResourceDataRow(Guid dataID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return SharedResourceData.Create(_engineData.Resources[dataID], _nodeConsistencyData.Resources[dataID]);
	}

	public IAssnData FindAssignmentDataRow(Guid dataID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		return SharedAssignmentData.Create(_engineData.Assignments[dataID], _nodeConsistencyData.Assignments[dataID], this);
	}

	public ICalData FindCalendarDataRow(Guid dataID)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		if (!((IQueryGuid)_engineData.Calendars).Contains(dataID) || !_nodeConsistencyData.Calendars.Contains(dataID))
		{
			return null;
		}
		return SharedCalendarData.Create(_engineData.Calendars[dataID], _nodeConsistencyData.Calendars[dataID]);
	}

	public void InitData(ProjectDataSet userData, bool isNew)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		_isNewEntities = isNew;
		_userData = userData;
		if (userData != null)
		{
			DetermineProjectCalendar();
		}
	}

	public void LoadData(bool isDelete, bool scheduledWithPcs)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		_engineData = _project.Context.Dal.Working.Scheduling.LoadProjectData(_project.Existence.projectUid);
		Hashtable deletedDependencyTasks = null;
		if (isDelete)
		{
			deletedDependencyTasks = new Hashtable();
			Hashtable hashtable = new Hashtable();
			foreach (ITask item in (IEnumerable)_project.SchedulingData.EngineData.Tasks)
			{
				ITask val = item;
				if (ProjectMain.IsDummyGuid(val.Guid))
				{
					continue;
				}
				Guid parentOutlineGuid = val.ParentOutlineGuid;
				if (val.OutlineLevel > 1 && !_project.Existence.deletedEntityUids.Contains(parentOutlineGuid))
				{
					int num = 0;
					if (hashtable.Contains(parentOutlineGuid))
					{
						num = (int)hashtable[parentOutlineGuid];
						hashtable.Remove(parentOutlineGuid);
					}
					if (!_project.Existence.deletedEntityUids.Contains(val.Guid))
					{
						num++;
					}
					hashtable[parentOutlineGuid] = num;
				}
			}
			ProjectSchedule.DeleteFromSchedule(_project.SchedulingData.EngineData, _project.Existence.deletedEntityUids, deletedDependencyTasks);
			_nodeConsistencyData = _project.Context.Dal.Working.Scheduling.ReadNodeConsistencyData(_project.Existence.projectUid);
			foreach (Guid key in hashtable.Keys)
			{
				if ((int)hashtable[key] <= 0)
				{
					ITaskNodeConsistency taskNodeConsistency = _nodeConsistencyData.Tasks[key];
					if (taskNodeConsistency != null && taskNodeConsistency.fSummary)
					{
						_project.Existence.nonSummaryTaskUids[key] = null;
					}
				}
			}
		}
		else
		{
			_nodeConsistencyData = _project.Context.Dal.Working.Scheduling.ReadNodeConsistencyData(_project.Existence.projectUid);
			foreach (Guid key2 in _project.Existence.newParentTaskUids.Keys)
			{
				Guid guid3 = (Guid)_project.Existence.newParentTaskUids[key2];
				ITask val2 = _engineData.Tasks[key2];
				if (val2 != null)
				{
					val2.ParentOutlineGuid = guid3;
				}
				ITaskNodeConsistency taskNodeConsistency2 = _nodeConsistencyData.Tasks[key2];
				if (taskNodeConsistency2 != null)
				{
					taskNodeConsistency2.parentGuid = guid3;
					taskNodeConsistency2.IsDirty = true;
				}
			}
		}
		if (_isNewEntities && !scheduledWithPcs)
		{
			DetermineAssignmentsPer();
			CreateNewRows();
		}
		SetDummyResCalendars();
		DetermineAssignmentsPer();
		if (isDelete)
		{
			ProjectSchedule.PostDependencyDeleteFromSchedule(_engineData, _assignmentsPer, deletedDependencyTasks);
		}
	}

	public void SaveData(ModificationData modData, DataRowState operation, ProjectMain.ProjectLocks projectLock, int revisionCounter, int revisionRank)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "SchedulingData", _disposedMessage);
		DAL dal = _project.Context.Dal;
		if (revisionCounter < 0)
		{
			Project.AcquireNextRevisionCounter(_project.Context, _project.Existence.projectUid, out revisionRank, out revisionCounter);
		}
		dal.Working.Project.SaveProject(this, _project.FormulaCalcedData, modData, _project.Existence.deletedEntityUids, operation, revisionCounter, projectLock, _project.HasWbsChanged);
		dal.Working.Project.SetProjectEditedFlag(_project.Existence.projectUid);
		Project.SetCurrentProjectRevisionCounter(_project.Context, _project.Existence.projectUid, revisionRank, revisionCounter);
		if (projectLock != ProjectMain.ProjectLocks.None)
		{
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_project.Context);
		ProjectPostEventArgs e = new ProjectPostEventArgs();
		if (e != null)
		{
			e.ProjectGuid = _project.Existence.projectUid;
			if (!string.IsNullOrEmpty(_project.Existence.projectName))
			{
				e.ProjectName = _project.Existence.projectName;
			}
			else
			{
				ProjectDataSet projectData = _project.ProjectData;
				if (projectData != null && projectData.Project.Rows.Count > 0)
				{
					e.ProjectName = projectData.Project[0].PROJ_NAME;
				}
			}
		}
		serverEventManager.Project.FireSaved(_project.Context, e);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && _userData != null)
			{
				_userData.Dispose();
				_userData = null;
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
