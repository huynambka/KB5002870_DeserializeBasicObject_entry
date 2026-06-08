using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectNodeConsistency : ISvrDataAccess
{
	private ProjectMain _project;

	private ISvrDocEdit _docEdit;

	private static readonly HashSet<string> ApplyAfterAssignmentsColumns = new HashSet<string> { "TASK_COST", "TASK_FIXED_COST" };

	public bool UseSavedStore
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public ProjectNodeConsistency(ProjectMain project)
	{
		_project = project;
	}

	public IProjData GetProjData(Guid docGuid)
	{
		if (_project.SchedulingData.EngineData.Projects[docGuid].CalendarGuid == Guid.Empty)
		{
			Guid guid = PSUtility.NewSequentialUid();
			CalendarExternalData val = SchedulingData.CreateCalendarData(guid, _project.SchedulingData.EngineData.Projects[docGuid].DefaultCalendar);
			ICalendarNodeConsistency calendarNodeConsistency = SchedulingData.CreateBaseCalendar(guid, (BasicCalendar)(object)val);
			_project.SchedulingData.EngineData.Calendars.Insert((ICalendar)(object)val);
			_project.SchedulingData.NodeConsistencyData.Calendars.Insert((Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar)calendarNodeConsistency);
			_project.SchedulingData.EngineData.Projects[docGuid].CalendarGuid = val.Guid;
		}
		return _project.SchedulingData.FindProjectDataRow(docGuid);
	}

	public Guid GetGlobalDocGuid()
	{
		return Guid.Empty;
	}

	public ProjDataAll GetAllProjectData(Guid docGuid, int lcid)
	{
		return null;
	}

	public IProjData[] GetAllProjects()
	{
		return null;
	}

	public ITaskData GetDataForTask(Guid docGuid, Guid guidTask)
	{
		return _project.SchedulingData.FindTaskDataRow(guidTask);
	}

	public ITaskData GetBaselinesForTask(Guid docGuid, Guid guidTask)
	{
		return null;
	}

	public Guid[] GetLinksWhereTaskIsSuccessor(Guid docGuid, Guid guidTask)
	{
		throw new NotImplementedException();
	}

	public Guid[] GetLinksWhereTaskIsPredecessor(Guid docGuid, Guid guidTask)
	{
		throw new NotImplementedException();
	}

	public IRscData GetDataForResource(Guid docGuid, Guid guidRsc)
	{
		return _project.SchedulingData.GetDataForResource(docGuid, guidRsc);
	}

	public IRscData GetDataForEnterpriseResource(Guid guidRsc)
	{
		IRscData dataForResource = GetDataForResource(_project.SchedulingData.ProjectUid, guidRsc);
		if (dataForResource != null && dataForResource.isEnt)
		{
			return dataForResource;
		}
		return null;
	}

	public IRscData GetBaselinesForResource(Guid docGuid, Guid guidRsc)
	{
		return null;
	}

	public IAssnData GetDataForAssignment(Guid docGuid, Guid guidAssn)
	{
		return _project.SchedulingData.FindAssignmentDataRow(guidAssn);
	}

	public IAssnData GetBaselinesForAssignment(Guid docGuid, Guid guidAssn)
	{
		return null;
	}

	public IAssnData GetDataForSummaryResourceAssignment(Guid docGuid, Guid guidAssn)
	{
		return null;
	}

	public IAssnData GetDataForResourcePlanAssignment(Guid resPlanGuid, Guid guidItem, bool byResourceUid)
	{
		return null;
	}

	public IResourcePlanHeaderData GetDataForResourcePlanHeader(Guid docGuid)
	{
		return null;
	}

	public Guid[] GetAllResourcesInResourcePlan(Guid resPlanGuid)
	{
		return null;
	}

	public Guid[] GetAllAssnForTask(Guid docGuid, Guid guidTask)
	{
		return _project.SchedulingData.GetAssignments(guidTask);
	}

	public List<Guid> GetTaskChildren(Guid docGuid, Guid guidTask)
	{
		return _project.SchedulingData.GetTaskChildren(guidTask);
	}

	public int SetTaskParentGuid(Guid projUid, Guid newParentUid, Guid oldParentUid, Guid taskUid)
	{
		return _project.SchedulingData.SetTaskParentGuid(projUid, newParentUid, oldParentUid, taskUid);
	}

	public Guid[] GetActiveAssnForRsc(Guid docGuid, Guid guidRsc)
	{
		throw new NotImplementedException();
	}

	public Guid[] GetAllAssnForRsc(Guid docGuid, Guid guidRsc)
	{
		return _project.SchedulingData.GetAssignments(guidRsc);
	}

	public Guid[] GetAllProjectLevelSummaryResourceAssignmentsForResource(Guid guidRsc, bool includeProposedBookings)
	{
		return null;
	}

	public Guid GetSummaryResourceAssignmentUid(Guid docGuid, Guid guidRsc)
	{
		return Guid.Empty;
	}

	public DataSet GetSummaryResourceAssignmentUids(Guid docGuid, Guid[] guidRscList)
	{
		return null;
	}

	public Guid LockServerLevelSummaryResourceAssignment(Guid guidRsc)
	{
		return Guid.Empty;
	}

	public void Release(Guid docGuid)
	{
	}

	public Guid GetGlobalStandardCalendarGuid()
	{
		return _project.SchedulingData.GetGlobalStandardCalendarGuid();
	}

	public ICalData GetDataForCalendar(Guid docGuid, Guid guidCal)
	{
		return _project.SchedulingData.FindCalendarDataRow(guidCal);
	}

	public ICalData GetDataForEnterpriseCalendar(Guid guidCal)
	{
		return null;
	}

	public int CreateAssignment(Guid docGuid, IAssnData data)
	{
		return -1;
	}

	public int UpdateAssignment(IAssnData data)
	{
		return -1;
	}

	public int UpdateSummaryResourceAssignments(IAssnData[] assignments)
	{
		return -1;
	}

	public int DeleteAssignment(Guid docGuid, Guid guidAssn)
	{
		return -1;
	}

	public int DeleteSummaryResourceAssignment(Guid docGuid, Guid rscGuid)
	{
		return -1;
	}

	public ChangeLog GetChangeLog(Guid docGuid, int entityUid, Guid guid)
	{
		return null;
	}

	ILinkData ISvrDataAccess.GetDataForLink(Guid docGuid, Guid linkGuid)
	{
		return null;
	}

	IEngagementData ISvrDataAccess.GetDataForEngagement(Guid docGuid, Guid engagementGuid)
	{
		return null;
	}

	private void HandleRollups()
	{
		Guid[] array = ((IQueryGuid)_project.SchedulingData.EngineData.Tasks).QueryGuids();
		for (int i = 0; i < array.Length; i++)
		{
			_docEdit.RollupAssignmentCosts(array[i]);
			_docEdit.RollupTaskWork(array[i], fRollupChildren: true);
		}
		Guid[] array2 = ((IQueryGuid)_project.SchedulingData.EngineData.Resources).QueryGuids();
		for (int j = 0; j < array2.Length; j++)
		{
			_docEdit.RollupRscWork(array2[j]);
		}
	}

	public void CheckNodeConsistency()
	{
		CheckNodeConsistency(clearCreatedConstraints: false);
	}

	public void CheckNodeConsistency(bool clearCreatedConstraints)
	{
		_project.Context.Error.SendTraceTag(947091821u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Entering CheckNodeConsistency.", _project.Existence.projectUid);
		SvrDoc docEdit = new SvrDoc(_project.Existence.projectUid, this, null);
		_docEdit = docEdit;
		ProjectDataSet userData = _project.SchedulingData.UserData;
		if (userData == null)
		{
			CheckNodeConsistency(_project.SchedulingData.NodeConsistencyData.Tasks);
			HandleRollups();
		}
		else
		{
			CheckNodeConsistency(userData.ProjectResource, isRecalcCost: true);
			CheckNodeConsistency(userData.Task, isRecalcCost: true, clearCreatedConstraints, out var applyAfterAssn);
			CheckNodeConsistency(userData.Assignment, isRecalcCost: true);
			foreach (KeyValuePair<Guid, List<Tuple<uint, object>>> item in applyAfterAssn)
			{
				Guid key = item.Key;
				_docEdit.SetData(1, key, item.Value.Select((Tuple<uint, object> v) => v.Item1).ToArray(), item.Value.Select((Tuple<uint, object> v) => v.Item2).ToArray(), out var _);
				_docEdit.ComputeCosts(1, key);
			}
			GetNodeConsistencyChanges();
		}
		_docEdit.Release();
		SetAssignmentsOtherType(userData.Assignment);
		_project.Context.Error.SendTraceTag(947091822u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Exiting CheckNodeConsistency.", _project.Existence.projectUid);
	}

	private void SetAssignmentsOtherType(ProjectDataSet.AssignmentDataTable table)
	{
		for (int i = 0; i < table.Rows.Count; i++)
		{
			ProjectDataSet.AssignmentRow assignmentRow = table[i];
			if (!_project.Existence.deletedEntityUids.Contains(assignmentRow.ASSN_UID))
			{
				assignmentRow["ASSN_OTHER_TYPE"] = (int)_project.SchedulingData.DetermineAssignmentOtherType(assignmentRow);
			}
		}
	}

	public void CheckForProtectedActuals()
	{
		if (!_project.Context.Dal.Operational.Project.IsProtectedActuals())
		{
			return;
		}
		Hashtable hashtable = new Hashtable();
		AssnCntr assnCntr = ((SvrDoc)_docEdit).GetAssnCntr();
		RscCntr rscCntr = ((SvrDoc)_docEdit).GetRscCntr();
		foreach (IAssignmentNodeConsistency assignment in _project.SchedulingData.NodeConsistencyData.Assignments)
		{
			AssnNode assnNode = assnCntr.GetAssnNode(assignment.guid);
			if (assnNode != null)
			{
				RscNode rscNode = rscCntr.FindRscNode(assnNode.rscGuid);
				if (NeedToReport(assnNode, rscNode))
				{
					IAssignment val = _project.SchedulingData.EngineData.Assignments[assignment.guid];
					hashtable[assignment.guid] = null;
					hashtable[val.TaskGuid] = null;
					hashtable[val.RequestedResourceGuid] = null;
				}
			}
		}
		if (hashtable.Count == 0)
		{
			return;
		}
		foreach (Guid key in hashtable.Keys)
		{
			if (_project.Existence.entityUids.ContainsKey(key))
			{
				_project.Context.Error.AddRowErrorTag(913060962u, ULSCat.msoulscat_PS_ProjectOperations, (DataRow)_project.Existence.entityUids[key], PSErrorID.ProjectActualsAreProtected);
			}
		}
	}

	private static bool NeedToReport(AssnNode node, RscNode rscNode)
	{
		if (!node.fWork || rscNode == null || !rscNode.isEnt)
		{
			return false;
		}
		return AssnCntr.ProtectedActualsProperties.Any((uint pid) => node.IsDirty((int)pid & -251658241));
	}

	private void GetNodeConsistencyChanges()
	{
		foreach (IResourceNodeConsistency resource in _project.SchedulingData.NodeConsistencyData.Resources)
		{
			if (!_project.Existence.deletedEntityUids.Contains(resource.guid) && _docEdit.HasChanges(2, resource.guid))
			{
				_docEdit.GetDataForResource(resource.guid, SharedResourceData.Create(_project.SchedulingData.EngineData.Resources[resource.guid], resource));
				resource.IsDirty = true;
			}
		}
		foreach (ITaskNodeConsistency task in _project.SchedulingData.NodeConsistencyData.Tasks)
		{
			if (!_project.Existence.deletedEntityUids.Contains(task.guid) && _docEdit.HasChanges(1, task.guid))
			{
				_docEdit.GetDataForTask(task.guid, SharedTaskData.Create(_project.SchedulingData.EngineData.Tasks[task.guid], task));
				task.IsDirty = true;
			}
		}
		foreach (IAssignmentNodeConsistency assignment2 in _project.SchedulingData.NodeConsistencyData.Assignments)
		{
			if (!_project.Existence.deletedEntityUids.Contains(assignment2.guid))
			{
				IAssignment assignment = _project.SchedulingData.EngineData.Assignments[assignment2.guid];
				SharedAssignmentData sharedAssignmentData = SharedAssignmentData.Create(assignment, assignment2, _project.SchedulingData);
				_docEdit.GetDataForAssignment(assignment2.guid, sharedAssignmentData);
				sharedAssignmentData.SyncActualWorkContours(_project.SchedulingData.EngineData);
				assignment2.IsDirty = true;
			}
		}
	}

	private void CheckNodeConsistency(ProjectDataSet.ProjectResourceDataTable table, bool isRecalcCost)
	{
		if (table.Rows.Count == 0)
		{
			return;
		}
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		for (int i = 0; i < table.Rows.Count; i++)
		{
			ProjectDataSet.ProjectResourceRow projectResourceRow = table[i];
			if (_project.Existence.deletedEntityUids.Contains(projectResourceRow.RES_UID))
			{
				continue;
			}
			Hashtable names = EntityData.Resource.Names;
			EntityInfo[] info = EntityData.Resource.Info;
			bool flag = (table.Rows[i].RowState & DataRowState.Added) != 0;
			for (int j = 0; j < table.Columns.Count; j++)
			{
				if (projectResourceRow.IsNull(j))
				{
					continue;
				}
				object obj = names[table.Columns[j].ColumnName];
				if (obj == null)
				{
					continue;
				}
				EntityInfo entityInfo = info[(int)obj];
				if (entityInfo.Pid != 0)
				{
					object obj2 = projectResourceRow[j];
					if ((!flag || !object.Equals(entityInfo.DefaultValue, obj2)) && (flag || !object.Equals(projectResourceRow[j, DataRowVersion.Original], obj2)))
					{
						arrayList.Add(entityInfo.Pid);
						arrayList2.Add(obj2);
					}
				}
			}
			_docEdit.SetData(2, projectResourceRow.RES_UID, (uint[])arrayList.ToArray(typeof(uint)), (object[])arrayList2.ToArray(typeof(object)), out var _);
			if (isRecalcCost)
			{
				_docEdit.ComputeCosts(2, projectResourceRow.RES_UID);
			}
			arrayList.Clear();
			arrayList2.Clear();
		}
	}

	private void CheckNodeConsistency(ProjectDataSet.TaskDataTable table, bool isRecalcCost, bool clearCreatedConstraints, out Dictionary<Guid, List<Tuple<uint, object>>> applyAfterAssn)
	{
		applyAfterAssn = new Dictionary<Guid, List<Tuple<uint, object>>>();
		if (table.Rows.Count == 0)
		{
			return;
		}
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		Hashtable names = EntityData.Task.Names;
		EntityInfo[] info = EntityData.Task.Info;
		Hashtable hashtable = new Hashtable();
		DataColumn dataColumn = table.Columns["TASK_DUR"];
		if (dataColumn != null)
		{
			hashtable[dataColumn.Ordinal] = 0;
		}
		dataColumn = table.Columns["TASK_SCHED_DUR"];
		if (dataColumn != null)
		{
			hashtable[dataColumn.Ordinal] = 0;
		}
		dataColumn = table.Columns["TASK_IS_MANUAL"];
		if (dataColumn != null)
		{
			hashtable[dataColumn.Ordinal] = 0;
		}
		for (int i = 0; i < table.Rows.Count; i++)
		{
			ProjectDataSet.TaskRow taskRow = table[i];
			if (_project.Existence.deletedEntityUids.Contains(taskRow.TASK_UID))
			{
				continue;
			}
			bool flag = (table.Rows[i].RowState & DataRowState.Added) != 0;
			for (int j = 0; j < table.Columns.Count; j++)
			{
				if (taskRow.IsNull(j))
				{
					continue;
				}
				object obj = names[table.Columns[j].ColumnName];
				if (obj == null)
				{
					continue;
				}
				EntityInfo entityInfo = info[(int)obj];
				if (entityInfo.Pid == 0)
				{
					continue;
				}
				object obj2 = taskRow[j];
				if ((flag && object.Equals(entityInfo.DefaultValue, obj2) && !hashtable.Contains(j)) || (!flag && object.Equals(taskRow[j, DataRowVersion.Original], obj2)))
				{
					continue;
				}
				if (ApplyAfterAssignmentsColumns.Contains(table.Columns[j].ColumnName))
				{
					if (!applyAfterAssn.TryGetValue(taskRow.TASK_UID, out var value))
					{
						value = (applyAfterAssn[taskRow.TASK_UID] = new List<Tuple<uint, object>>());
					}
					value.Add(new Tuple<uint, object>(entityInfo.Pid, obj2));
				}
				else
				{
					arrayList.Add(entityInfo.Pid);
					arrayList2.Add(obj2);
				}
			}
			ITaskNodeConsistency taskNodeConsistency = _project.SchedulingData.NodeConsistencyData.Tasks[taskRow.TASK_UID];
			if (taskNodeConsistency != null && taskNodeConsistency.fNull)
			{
				if (!flag && arrayList.Count > 0)
				{
					_project.Context.Error.AddRowErrorTag(1630693220u, ULSCat.msoulscat_PS_ProjectOperations, taskRow, PSErrorID.TaskCannotModifyNullTask);
				}
			}
			else
			{
				_docEdit.SetData(1, taskRow.TASK_UID, (uint[])arrayList.ToArray(typeof(uint)), (object[])arrayList2.ToArray(typeof(object)), out var _);
				if (isRecalcCost)
				{
					_docEdit.ComputeCosts(1, taskRow.TASK_UID);
				}
				if (clearCreatedConstraints && !arrayList.Contains(184549393u) && !arrayList.Contains(184549379u))
				{
					_docEdit.SetData(1, taskRow.TASK_UID, 184549393u, WinConst.s_bad_date);
				}
			}
			arrayList.Clear();
			arrayList2.Clear();
		}
		foreach (Guid key in _project.Existence.nonSummaryTaskUids.Keys)
		{
			HandleSummary(key, isSummary: false, isRecalcCost);
		}
		foreach (Guid key2 in _project.Existence.outlineSummaryTaskUids.Keys)
		{
			HandleSummary(key2, isSummary: true, isRecalcCost);
		}
	}

	private void HandleSummary(Guid guid, bool isSummary, bool isRecalcCost)
	{
		_docEdit.SetData(1, guid, 184549413u, isSummary);
		if (isRecalcCost)
		{
			_docEdit.ComputeCosts(1, guid);
		}
	}

	private static void CheckNodeConsistency(TaskTable table)
	{
	}

	private void CheckNodeConsistency(ProjectDataSet.AssignmentDataTable table, bool isRecalcCost)
	{
		if (table.Rows.Count == 0 && _project.Existence.deletedAssignmentUids.Count == 0)
		{
			return;
		}
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		for (int i = 0; i < table.Rows.Count; i++)
		{
			ProjectDataSet.AssignmentRow assignmentRow = table[i];
			if (_project.Existence.deletedEntityUids.Contains(assignmentRow.ASSN_UID))
			{
				continue;
			}
			Hashtable names = EntityData.Assignment.Names;
			EntityInfo[] info = EntityData.Assignment.Info;
			bool flag = (table.Rows[i].RowState & DataRowState.Added) != 0;
			for (int j = 0; j < table.Columns.Count; j++)
			{
				if (assignmentRow.IsNull(j))
				{
					continue;
				}
				object obj = names[table.Columns[j].ColumnName];
				if (obj == null)
				{
					continue;
				}
				EntityInfo entityInfo = info[(int)obj];
				if (entityInfo.Pid != 0)
				{
					object obj2 = assignmentRow[j];
					if ((!flag || !object.Equals(entityInfo.DefaultValue, obj2)) && (flag || !object.Equals(assignmentRow[j, DataRowVersion.Original], obj2)))
					{
						arrayList.Add(entityInfo.Pid);
						arrayList2.Add(obj2);
					}
				}
			}
			_docEdit.SetData(3, assignmentRow.ASSN_UID, (uint[])arrayList.ToArray(typeof(uint)), (object[])arrayList2.ToArray(typeof(object)), out var _);
			if (isRecalcCost)
			{
				_docEdit.ComputeCosts(3, assignmentRow.ASSN_UID);
				_docEdit.ComputeCosts(1, assignmentRow.TASK_UID);
			}
			arrayList.Clear();
			arrayList2.Clear();
		}
		foreach (Guid value in _project.Existence.deletedAssignmentUids.Values)
		{
			if (!_project.Existence.deletedEntityUids.Contains(value))
			{
				_docEdit.RecomputeTask(value, fRecomputeWork: true, fRecomputeDur: true, bSetDirty: true, fAssignmentsChanging: true);
			}
		}
	}
}
