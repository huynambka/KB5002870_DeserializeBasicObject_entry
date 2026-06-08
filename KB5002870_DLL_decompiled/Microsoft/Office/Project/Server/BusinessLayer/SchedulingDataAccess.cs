using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class SchedulingDataAccess : SchedulingEngineData, ISvrDataAccess, IFieldEvaluator
{
	private Dictionary<Guid, List<Guid>> _assnIDForResource;

	private Dictionary<Guid, List<Guid>> _assnIDForTask;

	private Dictionary<string, CalendarRow> _calendars;

	private Dictionary<Guid, List<Guid>> _childGuidForTask;

	private CalendarExternalData _defaultCalendar;

	private int _defaultTrackingMode;

	private IPlatformContext _context;

	private Dictionary<Guid, List<Guid>> _predecessorsForTask;

	private bool _protectedActuals;

	private Dictionary<Guid, List<Guid>> _successorsForTask;

	private Dictionary<Guid, Dictionary<Guid, object>> _customFieldValues;

	private Dictionary<Guid, string> _customFieldNames;

	private Dictionary<Guid, Guid> _projectSummaryTasks = new Dictionary<Guid, Guid>(1);

	[NonSerialized]
	private TextConverter _textConverter;

	private Guid _standardCalendarGuid;

	private PredSuccStringCalculator<ILinkData> _predSuccCalc;

	public Guid StandardCalendarGuid
	{
		get
		{
			return _standardCalendarGuid;
		}
		set
		{
			_standardCalendarGuid = value;
		}
	}

	public int DefaultTrackingMode
	{
		get
		{
			return _defaultTrackingMode;
		}
		set
		{
			_defaultTrackingMode = value;
		}
	}

	public bool ProtectedActuals
	{
		get
		{
			return _protectedActuals;
		}
		set
		{
			_protectedActuals = value;
		}
	}

	public Dictionary<int, Guid> CustomFieldIdToUidMap { get; set; }

	public Dictionary<Guid, CustomFieldDataSet.CustomFieldsRow> CustomFieldDefinitions { get; set; }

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

	public TextConverter TextConverter => EnsureTextConverter();

	int IFieldEvaluator.DefaultDurationUnits
	{
		get
		{
			IEnumerator enumerator = ((IEnumerable)((SchedulingEngineData)this).Projects).GetEnumerator();
			enumerator.Reset();
			if (enumerator.MoveNext() && enumerator.Current is ProjectRow projectRow)
			{
				return projectRow.durFormat;
			}
			return 7;
		}
	}

	public SchedulingDataAccess(IPlatformContext context)
	{
		_assnIDForTask = new Dictionary<Guid, List<Guid>>();
		_assnIDForResource = new Dictionary<Guid, List<Guid>>();
		_calendars = new Dictionary<string, CalendarRow>(0);
		_childGuidForTask = new Dictionary<Guid, List<Guid>>();
		_customFieldValues = new Dictionary<Guid, Dictionary<Guid, object>>(0);
		_customFieldNames = new Dictionary<Guid, string>(0);
		_defaultTrackingMode = 2;
		_context = context;
		_predecessorsForTask = new Dictionary<Guid, List<Guid>>();
		_successorsForTask = new Dictionary<Guid, List<Guid>>();
		_standardCalendarGuid = Guid.Empty;
		_predSuccCalc = CreatePredSuccCalc();
	}

	private PredSuccStringCalculator<ILinkData> CreatePredSuccCalc()
	{
		char listSeparator = new Project(_context).ReadServerListSeparator();
		return new PredSuccStringCalculator<ILinkData>(listSeparator, GetDataForLink, (Guid p, Guid t) => GetDataForTask(p, t).displayId);
	}

	public Dictionary<Guid, object> GetCustomFieldValuesTable(Guid propertyID)
	{
		if (_customFieldValues.ContainsKey(propertyID))
		{
			return _customFieldValues[propertyID];
		}
		return null;
	}

	public object GetCustomFieldValue(Guid itemID, Guid propertyID)
	{
		object customFieldValueCore = GetCustomFieldValueCore(itemID, propertyID);
		if (customFieldValueCore is List<LookupTableValueData>)
		{
			return ((List<LookupTableValueData>)customFieldValueCore).ToArray();
		}
		return customFieldValueCore;
	}

	private object GetCustomFieldValueCore(Guid itemID, Guid propertyID)
	{
		Dictionary<Guid, object> customFieldValuesTable = GetCustomFieldValuesTable(propertyID);
		if (customFieldValuesTable == null)
		{
			return null;
		}
		if (!customFieldValuesTable.ContainsKey(itemID))
		{
			return null;
		}
		return customFieldValuesTable[itemID];
	}

	public void SetCustomFieldValue(Guid itemID, Guid propertyID, object value, bool multivalued)
	{
		Dictionary<Guid, object> dictionary = GetCustomFieldValuesTable(propertyID);
		if (dictionary == null)
		{
			dictionary = (_customFieldValues[propertyID] = new Dictionary<Guid, object>(1));
		}
		if (multivalued)
		{
			value = CommonFunc.GetMultiValueList(propertyID, value, dictionary.ContainsKey(itemID) ? dictionary[itemID] : null);
		}
		dictionary[itemID] = value;
	}

	public string GetCustomFieldName(Guid propertyID)
	{
		if (_customFieldNames.ContainsKey(propertyID))
		{
			return _customFieldNames[propertyID];
		}
		return null;
	}

	public void SetCustomFieldName(Guid propertyID, string propertyName)
	{
		_customFieldNames[propertyID] = propertyName;
	}

	public void Insert(ProjectRow value)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		if (value != null)
		{
			((SchedulingEngineData)this).Projects.Insert((IProject)(object)value);
			if (_defaultCalendar == null)
			{
				_defaultCalendar = new CalendarExternalData(PSUtility.NewSequentialUid(), ((ProjectExternalData)value).DefaultCalendar);
			}
		}
	}

	public void Insert(Guid projectID, AssignmentRow value)
	{
		if (value != null)
		{
			value.ExternalData.ProjectGuid = projectID;
			List<Guid> list = null;
			list = (_assnIDForTask.ContainsKey(value.taskGuid) ? _assnIDForTask[value.taskGuid] : (_assnIDForTask[value.taskGuid] = new List<Guid>()));
			list.Add(value.assnGuid);
			list = (_assnIDForResource.ContainsKey(value.rscGuid) ? _assnIDForResource[value.rscGuid] : (_assnIDForResource[value.rscGuid] = new List<Guid>()));
			list.Add(value.assnGuid);
			((SchedulingEngineData)this).Assignments.Insert((IAssignment)(object)value);
		}
	}

	public void Insert(Guid projectID, TaskRow value)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (value != null)
		{
			((TaskExternalData)value).ProjectGuid = projectID;
			if (((TaskExternalData)value).IsFreeform)
			{
				value.PreviousDuration = ((TaskExternalData)value).FreeformDuration;
				value.PreviousStart = ((TaskExternalData)value).FreeformStart;
				value.PreviousFinish = ((TaskExternalData)value).FreeformFinish;
			}
			else
			{
				value.PreviousDuration = ((TaskExternalData)value).Duration;
				value.PreviousStart = ((TaskExternalData)value).Start;
				value.PreviousFinish = ((TaskExternalData)value).Finish;
			}
			value.PreviousPercentComplete = ((TaskExternalData)value).PercentComplete;
			value.PreviousCompleteThrough = ((TaskExternalData)value).CompleteThrough;
			List<Guid> list = EnsureChildList(value.parentGuid);
			if (value.parentGuid != ((TaskExternalData)value).Guid)
			{
				list.Add(value.taskGuid);
			}
			((SchedulingEngineData)this).Tasks.Insert((ITask)(object)value);
			if (value.parentGuid == ((TaskExternalData)value).Guid)
			{
				_projectSummaryTasks[projectID] = ((TaskExternalData)value).Guid;
			}
		}
	}

	public void Insert(CalendarRow value)
	{
		if (value != null)
		{
			value.InitializedForScheduling = false;
			if (!_calendars.ContainsKey(((BasicCalendar)value).Name) && !string.IsNullOrEmpty(((BasicCalendar)value).Name))
			{
				_calendars[((BasicCalendar)value).Name] = value;
			}
			((SchedulingEngineData)this).Calendars.Insert((ICalendar)(object)value);
		}
	}

	private void InsertCostRateTables(ResourceRow res, CturRate[] costRateTables)
	{
		int num = 0;
		((ResourceExternalData)res).CostRateTable = new Guid[costRateTables.Length];
		foreach (CturRate cturRate in costRateTables)
		{
			if (cturRate != null)
			{
				CostRateTableExternalData val = Convert.ToWebProj.FromDataEdit.CostRateTable(cturRate);
				ref Guid reference = ref ((ResourceExternalData)res).CostRateTable[num++];
				reference = val.Guid;
				((SchedulingEngineData)this).RateTables.Insert((IRateTable)(object)val);
			}
			else
			{
				ref Guid reference2 = ref ((ResourceExternalData)res).CostRateTable[num++];
				reference2 = Guid.Empty;
			}
		}
	}

	public void Insert(Guid projectID, ResourceRow value)
	{
		if (value != null)
		{
			((ResourceExternalData)value).IsUnassigned = ((ResourceExternalData)value).Guid == ProjectMain.UnassignedGuid;
			((ResourceExternalData)value).ProjectGuid = projectID;
			((SchedulingEngineData)this).Resources.Insert((IResource)(object)value);
		}
		InsertCostRateTables(value, new CturRate[5] { value.rateTableA, value.rateTableB, value.rateTableC, value.rateTableD, value.rateTableE });
	}

	public void Insert(IDependency value)
	{
		if (value != null)
		{
			List<Guid> list = EnsureSuccessorList(value.PredecessorTaskGuid);
			list.Add(value.Guid);
			list = EnsurePredecessorList(value.TaskGuid);
			list.Add(value.Guid);
			((SchedulingEngineData)this).Dependencies.Insert(value);
		}
	}

	public void DeleteTask(Guid taskID)
	{
		_assnIDForTask.Remove(taskID);
		_childGuidForTask.Remove(taskID);
		_predecessorsForTask.Remove(taskID);
		_successorsForTask.Remove(taskID);
		((SchedulingEngineData)this).Tasks.Delete(taskID);
	}

	public virtual void DeleteAssignment(Guid assignmentID)
	{
		DeleteAssignmentCore(assignmentID);
	}

	public void DeleteAssignmentCore(Guid assignmentID)
	{
		if (((SchedulingEngineData)this).Assignments[assignmentID] is AssignmentRow assignmentRow)
		{
			if (((SchedulingEngineData)this).Tasks[assignmentRow.TaskGuid] is TaskRow taskRow)
			{
				List<Guid> list = _assnIDForTask[((TaskExternalData)taskRow).Guid];
				ULS.ShipAssertTag(926365025u, ULSCat.msoulscat_PS_ProjectStatus, list != null, "Could not find find list of assignments for task.");
				list.Remove(assignmentID);
			}
			if (((SchedulingEngineData)this).Resources[assignmentRow.AssignedResourceGuid] is ResourceRow resourceRow)
			{
				List<Guid> list2 = _assnIDForResource[((ResourceExternalData)resourceRow).Guid];
				list2.Remove(assignmentID);
			}
		}
		((SchedulingEngineData)this).Assignments.Delete(assignmentID);
	}

	public void DeleteLink(Guid linkID)
	{
		((SchedulingEngineData)this).Dependencies.Delete(linkID);
	}

	public void DeleteResource(Guid resourceID)
	{
		_assnIDForResource.Remove(resourceID);
		((SchedulingEngineData)this).Resources.Delete(resourceID);
	}

	private List<Guid> EnsureChildList(Guid parentGuid)
	{
		List<Guid> list = null;
		return _childGuidForTask.ContainsKey(parentGuid) ? _childGuidForTask[parentGuid] : (_childGuidForTask[parentGuid] = new List<Guid>());
	}

	private List<Guid> EnsurePredecessorList(Guid taskID)
	{
		List<Guid> list = null;
		return _predecessorsForTask.ContainsKey(taskID) ? _predecessorsForTask[taskID] : (_predecessorsForTask[taskID] = new List<Guid>());
	}

	private List<Guid> EnsureSuccessorList(Guid taskID)
	{
		List<Guid> list = null;
		return _successorsForTask.ContainsKey(taskID) ? _successorsForTask[taskID] : (_successorsForTask[taskID] = new List<Guid>());
	}

	int ISvrDataAccess.DeleteAssignment(Guid docGuid, Guid guidAssn)
	{
		if (((SchedulingEngineData)this).Assignments[guidAssn] is AssignmentRow)
		{
			DeleteAssignment(guidAssn);
			return 0;
		}
		return 134217734;
	}

	public void Fill(ProjDataAll projDataAll, bool includeDummyNodes)
	{
		if (projDataAll == null)
		{
			return;
		}
		ProjectRow projectRow = projDataAll.projData as ProjectRow;
		if (projectRow != null)
		{
			Insert(projectRow);
		}
		if (projDataAll.assnData != null)
		{
			for (int i = 0; i < projDataAll.assnData.Length; i++)
			{
				Insert(((ProjectExternalData)projectRow).Guid, projDataAll.assnData[i] as AssignmentRow);
			}
		}
		if (projDataAll.rscData != null)
		{
			for (int j = 0; j < projDataAll.rscData.Length; j++)
			{
				Insert(((ProjectExternalData)projectRow).Guid, projDataAll.rscData[j] as ResourceRow);
			}
		}
		if (projDataAll.calData != null)
		{
			for (int k = 0; k < projDataAll.calData.Length; k++)
			{
				Insert(projDataAll.calData[k] as CalendarRow);
			}
		}
		if (projDataAll.taskData == null)
		{
			return;
		}
		for (int l = 0; l < projDataAll.taskData.Length; l++)
		{
			if (projDataAll.taskData[l] is TaskRow taskRow && (includeDummyNodes || !taskRow.IsDummy))
			{
				Insert(((ProjectExternalData)projectRow).Guid, projDataAll.taskData[l] as TaskRow);
			}
		}
	}

	public Guid GetGlobalDocGuid()
	{
		return Guid.Empty;
	}

	ProjDataAll ISvrDataAccess.GetAllProjectData(Guid docGuid, int lcid)
	{
		throw new NotImplementedException();
	}

	IProjData[] ISvrDataAccess.GetAllProjects()
	{
		IProjData[] array = new IProjData[((ISchedulingEngineDataTable)((SchedulingEngineData)this).Projects).Count];
		int num = 0;
		foreach (ProjectRow item in (IEnumerable)((SchedulingEngineData)this).Projects)
		{
			if (item != null)
			{
				array[num++] = item;
			}
		}
		ULS.ShipAssertTag(926365026u, ULSCat.msoulscat_PS_ProjectStatus, array.Length == num);
		return array;
	}

	public IAssnData GetDataForAssignment(Guid docGuid, Guid guidAssn)
	{
		return ((SchedulingEngineData)this).Assignments[guidAssn] as AssignmentRow;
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

	public IRscData GetDataForResource(Guid docGuid, Guid guidRsc)
	{
		return ((SchedulingEngineData)this).Resources[guidRsc] as ResourceRow;
	}

	public IRscData GetBaselinesForResource(Guid docGuid, Guid guidRsc)
	{
		return null;
	}

	public IRscData GetDataForEnterpriseResource(Guid guidRsc)
	{
		IRscData rscData = ((SchedulingEngineData)this).Resources[guidRsc] as ResourceRow;
		if (rscData != null && rscData.isEnt)
		{
			return rscData;
		}
		return null;
	}

	public IProjData GetProjData(Guid docGuid)
	{
		return ((SchedulingEngineData)this).Projects[docGuid] as ProjectRow;
	}

	public Guid GetGlobalStandardCalendarGuid()
	{
		return StandardCalendarGuid;
	}

	public ICalData GetDataForCalendar(Guid docGuid, Guid guidCal)
	{
		return ((SchedulingEngineData)this).Calendars[guidCal] as CalendarRow;
	}

	public ICalData GetDataForEnterpriseCalendar(Guid guidCal)
	{
		return null;
	}

	public ITaskData GetDataForTask(Guid docGuid, Guid guidTask)
	{
		return ((SchedulingEngineData)this).Tasks[guidTask] as TaskRow;
	}

	public ITaskData GetBaselinesForTask(Guid docGuid, Guid guidTask)
	{
		return null;
	}

	public Guid[] GetActiveAssnForRsc(Guid docGuid, Guid guidRsc)
	{
		throw new NotImplementedException();
	}

	Guid[] ISvrDataAccess.GetAllAssnForRsc(Guid docGuid, Guid guidRsc)
	{
		if (_assnIDForResource.ContainsKey(guidRsc))
		{
			return _assnIDForResource[guidRsc].ToArray();
		}
		return null;
	}

	Guid[] ISvrDataAccess.GetAllProjectLevelSummaryResourceAssignmentsForResource(Guid guidRsc, bool includeProposedBookings)
	{
		throw new NotImplementedException();
	}

	Guid ISvrDataAccess.GetSummaryResourceAssignmentUid(Guid docGuid, Guid guidRsc)
	{
		throw new NotImplementedException();
	}

	DataSet ISvrDataAccess.GetSummaryResourceAssignmentUids(Guid docGuid, Guid[] guidRscList)
	{
		throw new NotImplementedException();
	}

	Guid ISvrDataAccess.LockServerLevelSummaryResourceAssignment(Guid guidRsc)
	{
		throw new NotImplementedException();
	}

	public Guid[] GetAllAssnForTask(Guid docGuid, Guid guidTask)
	{
		if (_assnIDForTask.ContainsKey(guidTask))
		{
			return _assnIDForTask[guidTask].ToArray();
		}
		return new Guid[0];
	}

	public bool ResourceAssignedToTask(Guid projectID, Guid taskID, Guid resourceID)
	{
		Guid[] allAssnForTask = GetAllAssnForTask(projectID, taskID);
		if (allAssnForTask != null)
		{
			for (int i = 0; i < allAssnForTask.Length; i++)
			{
				if (((SchedulingEngineData)this).Assignments[allAssnForTask[i]] is AssignmentRow assignmentRow && assignmentRow.AssignedResourceGuid == resourceID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<Guid> GetTaskChildren(Guid docGuid, Guid guidTask)
	{
		return EnsureChildList(guidTask);
	}

	public int SetTaskParentGuid(Guid projUid, Guid newParentUid, Guid oldParentUid, Guid taskUid)
	{
		if (oldParentUid != newParentUid)
		{
			EnsureChildList(oldParentUid).Remove(taskUid);
			List<Guid> list = EnsureChildList(newParentUid);
			if (!list.Contains(taskUid))
			{
				list.Add(taskUid);
			}
		}
		return 0;
	}

	public Guid[] GetTaskPredecessors(Guid docGuid, Guid guidTask)
	{
		if (_predecessorsForTask.ContainsKey(guidTask))
		{
			return _predecessorsForTask[guidTask].ToArray();
		}
		return null;
	}

	public Guid[] GetLinksWhereTaskIsSuccessor(Guid docGuid, Guid guidTask)
	{
		return GetTaskPredecessors(docGuid, guidTask);
	}

	public Guid[] GetTaskSuccessors(Guid docGuid, Guid guidTask)
	{
		if (_successorsForTask.ContainsKey(guidTask))
		{
			return _successorsForTask[guidTask].ToArray();
		}
		return null;
	}

	public Guid[] GetLinksWhereTaskIsPredecessor(Guid docGuid, Guid guidTask)
	{
		return GetTaskSuccessors(docGuid, guidTask);
	}

	void ISvrDataAccess.Release(Guid docGuid)
	{
		_assnIDForResource.Clear();
		_assnIDForTask.Clear();
		_childGuidForTask.Clear();
	}

	int ISvrDataAccess.CreateAssignment(Guid docGuid, IAssnData data)
	{
		AssignmentRow assignmentRow = data as AssignmentRow;
		if (assignmentRow == null)
		{
			assignmentRow = new AssignmentRow(this);
			data.Copy(assignmentRow);
		}
		Insert(docGuid, assignmentRow);
		return 0;
	}

	int ISvrDataAccess.UpdateAssignment(IAssnData data)
	{
		if (((SchedulingEngineData)this).Assignments[data.assnGuid] is AssignmentRow)
		{
			return 0;
		}
		return 134217734;
	}

	int ISvrDataAccess.UpdateSummaryResourceAssignments(IAssnData[] assignments)
	{
		throw new NotImplementedException();
	}

	int ISvrDataAccess.DeleteSummaryResourceAssignment(Guid docGuid, Guid rscGuid)
	{
		throw new NotImplementedException();
	}

	public ILinkData GetDataForLink(Guid docGuid, Guid linkGuid)
	{
		return ((SchedulingEngineData)this).Dependencies[linkGuid] as LinkRow;
	}

	public IEngagementData GetDataForEngagement(Guid docGuid, Guid engagementGuid)
	{
		throw new NotImplementedException();
	}

	internal void UpdateDisplayIds(ModificationData modifications, bool preview)
	{
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		if (((SchedulingEngineData)this).Tasks == null || ((ISchedulingEngineDataTable)((SchedulingEngineData)this).Tasks).Count <= 0)
		{
			return;
		}
		double[] array = new double[((ISchedulingEngineDataTable)((SchedulingEngineData)this).Tasks).Count];
		Guid[] array2 = new Guid[((ISchedulingEngineDataTable)((SchedulingEngineData)this).Tasks).Count];
		int num = 0;
		foreach (TaskRow item in (IEnumerable)((SchedulingEngineData)this).Tasks)
		{
			if (item == null)
			{
				ref Guid reference = ref array2[num];
				reference = Guid.Empty;
				array[num] = 0.0;
			}
			else
			{
				ref Guid reference2 = ref array2[num];
				reference2 = ((TaskExternalData)item).Guid;
				array[num] = item.optindx;
			}
			num++;
		}
		ULS.ShipAssertTag(2020632419u, ULSCat.msoulscat_PS_ProjectStatus, num == ((ISchedulingEngineDataTable)((SchedulingEngineData)this).Tasks).Count);
		Array.Sort(array, array2);
		int num2 = 0;
		for (num = 0; num < array.Length; num++)
		{
			TaskRow taskRow2 = (TaskRow)(object)((SchedulingEngineData)this).Tasks[array2[num]];
			if (taskRow2 != null)
			{
				if (preview)
				{
					((TaskExternalData)taskRow2).Id = num2;
				}
				if (taskRow2.displayId != num2)
				{
					taskRow2.displayId = num2;
					if (modifications != null && modifications.Tasks != null)
					{
						modifications.Tasks.Add(new Modification(((TaskExternalData)taskRow2).Guid, (ChangeState)1, 4611686018427387903L));
					}
				}
			}
			num2++;
		}
	}

	int IFieldEvaluator.GetProjectFirstDayOfWeek()
	{
		IEnumerator enumerator = ((IEnumerable)((SchedulingEngineData)this).Projects).GetEnumerator();
		enumerator.Reset();
		if (enumerator.MoveNext() && enumerator.Current is ProjectRow projectRow)
		{
			return projectRow.firstDayOfWeek;
		}
		return 0;
	}

	public IPlatformContext GetPlatformContext()
	{
		return _context;
	}

	object IFieldEvaluator.GetData(int entityId, Guid nodeId, int fieldId)
	{
		return GetData(entityId, nodeId, fieldId);
	}

	private static object GetNode(SchedulingDataAccess data, Guid uid, int entityId)
	{
		return (FormulaDataProvider.EntityType)entityId switch
		{
			FormulaDataProvider.EntityType.Project => ((SchedulingEngineData)data).Projects[uid], 
			FormulaDataProvider.EntityType.Task => ((SchedulingEngineData)data).Tasks[uid], 
			FormulaDataProvider.EntityType.Resource => ((SchedulingEngineData)data).Resources[uid], 
			FormulaDataProvider.EntityType.Assignment => ((SchedulingEngineData)data).Assignments[uid], 
			_ => null, 
		};
	}

	public object GetData(int entityId, Guid nodeId, int fieldId)
	{
		object value = null;
		if (CustomFieldIdToUidMap != null && CustomFieldIdToUidMap.TryGetValue(fieldId, out var value2) && _customFieldValues.ContainsKey(value2) && _customFieldValues[value2].TryGetValue(nodeId, out value) && CustomFieldDefinitions.TryGetValue(value2, out var value3))
		{
			if (value == null)
			{
				return null;
			}
			switch ((CustomField.Type)value3.MD_PROP_TYPE_ENUM)
			{
			case CustomField.Type.COST:
			{
				if (decimal.TryParse(value.ToString(), out var result2))
				{
					value = result2 / 100m;
				}
				break;
			}
			case CustomField.Type.DURATION:
			{
				if (int.TryParse(value.ToString(), out var result))
				{
					value = result / 10;
				}
				break;
			}
			}
			return value;
		}
		switch ((FormulaDataProvider.EntityType)entityId)
		{
		case FormulaDataProvider.EntityType.Assignment:
		{
			AssignmentRow node4 = GetNode(this, nodeId, entityId) as AssignmentRow;
			return GetAssignmentValue(node4, fieldId);
		}
		case FormulaDataProvider.EntityType.Project:
		{
			ProjectRow node3 = GetNode(this, nodeId, entityId) as ProjectRow;
			return GetProjectValue(node3, fieldId);
		}
		case FormulaDataProvider.EntityType.Resource:
		{
			ResourceRow node2 = GetNode(this, nodeId, entityId) as ResourceRow;
			return GetResourceValue(node2, fieldId);
		}
		case FormulaDataProvider.EntityType.Task:
		{
			TaskRow node = GetNode(this, nodeId, entityId) as TaskRow;
			return GetTaskValue(node, fieldId);
		}
		default:
			return null;
		}
	}

	public object GetAssignmentValue(AssignmentRow node, int propertyId)
	{
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		if (node != null)
		{
			PropertyType propertyType = PropertyType.InvalidEng96;
			object obj = null;
			switch (propertyId)
			{
			case 255852551:
				propertyType = PropertyType.UnitsEng96;
				obj = node.Units;
				break;
			case 255852552:
				propertyType = PropertyType.WorkEng96;
				obj = node.Work;
				break;
			case 255852553:
				propertyType = PropertyType.WorkEng96;
				obj = node.OvertimeWork;
				break;
			case 255852554:
				propertyType = PropertyType.WorkEng96;
				obj = node.ActualWork;
				break;
			case 255852555:
				propertyType = PropertyType.WorkEng96;
				obj = node.RegularWork;
				break;
			case 255852556:
				propertyType = PropertyType.WorkEng96;
				obj = node.RemainingWork;
				break;
			case 255852557:
				propertyType = PropertyType.WorkEng96;
				obj = node.ActualOvertimeWork;
				break;
			case 255852558:
				propertyType = PropertyType.WorkEng96;
				obj = node.RemainingOvertimeWork;
				break;
			case 255852564:
				propertyType = PropertyType.DateEng96;
				obj = node.Start;
				break;
			case 255852565:
				propertyType = PropertyType.FinishDateEng96;
				obj = node.Finish;
				break;
			case 255852566:
				propertyType = PropertyType.DateEng96;
				obj = node.ActualStart;
				break;
			case 255852567:
				propertyType = PropertyType.FinishDateEng96;
				obj = node.ActualFinish;
				break;
			case 255852568:
				propertyType = PropertyType.DateEng96;
				obj = node.Resume;
				break;
			case 255852569:
				propertyType = PropertyType.DurationEng96;
				obj = node.Delay;
				break;
			case 255852570:
				propertyType = PropertyType.CostEng96;
				obj = node.Cost;
				break;
			case 255852571:
				propertyType = PropertyType.CostEng96;
				obj = node.OvertimeCost;
				break;
			case 255852572:
				propertyType = PropertyType.CostEng96;
				obj = node.ActualCost;
				break;
			case 255852573:
				propertyType = PropertyType.CostEng96;
				obj = node.RemainingCost;
				break;
			case 255852574:
				propertyType = PropertyType.CostEng96;
				obj = node.ActualOvertimeCost;
				break;
			case 255852575:
				propertyType = PropertyType.CostEng96;
				obj = node.RemainingOvertimeCost;
				break;
			case 255852587:
				propertyType = PropertyType.PercentEng96;
				obj = node.PercentWorkComplete;
				break;
			case 255852624:
				propertyType = PropertyType.RateTableEng96;
				obj = node.CostRateTable;
				break;
			case 255852679:
				propertyType = PropertyType.YesNoEng96;
				obj = node.IsOverallocated;
				break;
			case 255852808:
				propertyType = PropertyType.DateEng96;
				obj = node.Stop;
				break;
			case 255853180:
				propertyType = PropertyType.GuidEng96;
				obj = node.Guid;
				break;
			case 255852545:
				propertyType = PropertyType.UidEng96;
				obj = node.TaskGuid;
				break;
			case 255852546:
				propertyType = PropertyType.UidEng96;
				obj = node.AssignedResourceGuid;
				break;
			case 255852616:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fIsConfirmed;
				break;
			case 255852680:
				propertyType = PropertyType.InvalidEng96;
				obj = node.fIsDeleted;
				break;
			case 255852817:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fMaterial;
				break;
			case 255853209:
				propertyType = PropertyType.GuidEng96;
				obj = node.mgrGuid;
				break;
			case 255852692:
				propertyType = PropertyType.StringEng96;
				obj = node.name;
				break;
			case 255853211:
				propertyType = PropertyType.GuidEng96;
				obj = node.ownerGuid;
				break;
			case 255852623:
				propertyType = PropertyType.StringEng96;
				obj = node.submitNote;
				break;
			}
			if (obj == null)
			{
				return null;
			}
			switch (propertyType)
			{
			case PropertyType.DurationEng96:
				return (double)System.Convert.ChangeType(obj, typeof(double)) / 10.0;
			case PropertyType.WorkEng96:
			case PropertyType.WorkRateEng96:
				return (double)System.Convert.ChangeType(obj, typeof(double)) / 1000.0;
			case PropertyType.CostEng96:
			case PropertyType.CostRateEng96:
				return (double)System.Convert.ChangeType(obj, typeof(double)) / 100.0;
			case PropertyType.DateEng96:
				if (obj is AbsDateTime val)
				{
					return ((AbsDateTime)(ref val)).ToDateTime();
				}
				break;
			}
			return obj;
		}
		return null;
	}

	public object GetProjectValue(ProjectRow node, int propertyId)
	{
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		if (node != null)
		{
			PropertyType propertyType = PropertyType.InvalidEng96;
			object obj = null;
			switch (propertyId)
			{
			case 37748738:
				propertyType = PropertyType.DateEng96;
				obj = ((ProjectExternalData)node).Start;
				break;
			case 37748739:
				propertyType = PropertyType.FinishDateEng96;
				obj = ((ProjectExternalData)node).Finish;
				break;
			case 37748740:
				propertyType = PropertyType.YesNoEng96;
				obj = ((ProjectExternalData)node).ScheduledFromStart;
				break;
			case 37748756:
				propertyType = PropertyType.LongEng96;
				obj = ((ProjectExternalData)node).CriticalSlackLimit;
				break;
			case 37748777:
				propertyType = PropertyType.GuidEng96;
				obj = ((ProjectExternalData)node).Guid;
				break;
			case 37748793:
				propertyType = PropertyType.YesNoEng96;
				obj = ((ProjectExternalData)node).MultipleCriticalPaths;
				break;
			case 37748794:
				propertyType = PropertyType.YesNoEng96;
				obj = ((ProjectExternalData)node).TasksHonorConstraints;
				break;
			case 37748802:
				propertyType = PropertyType.YesNoEng96;
				obj = ((ProjectExternalData)node).EditableActualCosts;
				break;
			case 37748805:
				propertyType = PropertyType.DateEng96;
				obj = ((ProjectExternalData)node).Status;
				break;
			case 37753736:
				propertyType = PropertyType.StringEng96;
				obj = ((ProjectExternalData)node).DefaultCalendar;
				break;
			case 37753794:
				propertyType = PropertyType.GuidEng96;
				obj = ((ProjectExternalData)node).CalendarGuid;
				break;
			case 37753747:
				propertyType = PropertyType.StringEng96;
				obj = node.baselineCalendar;
				break;
			case 37748757:
				propertyType = PropertyType.WordEng96;
				obj = node.durFormat;
				break;
			case 37748786:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fEffortDriven;
				break;
			case 37748807:
				propertyType = PropertyType.WordEng96;
				obj = node.fixedCostAccrual;
				break;
			case 37753760:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fMoveActualIfLater;
				break;
			case 37753763:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fMoveActualToStatus;
				break;
			case 37753800:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fNewTasksAreManual;
				break;
			case 37753762:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fMoveRemainingIfEarlier;
				break;
			case 37753761:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fMoveRemainingToStatus;
				break;
			case 37753738:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fNewTasksEstimated;
				break;
			case 37748765:
				propertyType = PropertyType.LongEng96;
				obj = node.minsPerDay;
				break;
			case 37748766:
				propertyType = PropertyType.LongEng96;
				obj = node.minsPerWeek;
				break;
			case 37748833:
				propertyType = PropertyType.StringEng96;
				obj = node.projName;
				break;
			case 37748785:
				propertyType = PropertyType.TaskTypeEng96;
				obj = node.taskType;
				break;
			case 37748758:
				propertyType = PropertyType.WordEng96;
				obj = node.wrkFormat;
				break;
			}
			if (obj == null)
			{
				return null;
			}
			switch (propertyType)
			{
			case PropertyType.DurationEng96:
				return (double)System.Convert.ChangeType(obj, typeof(double)) / 10.0;
			case PropertyType.WorkEng96:
			case PropertyType.WorkRateEng96:
				return (double)System.Convert.ChangeType(obj, typeof(double)) / 1000.0;
			case PropertyType.CostEng96:
			case PropertyType.CostRateEng96:
				return (double)System.Convert.ChangeType(obj, typeof(double)) / 100.0;
			case PropertyType.DateEng96:
				if (obj is AbsDateTime val)
				{
					return ((AbsDateTime)(ref val)).ToDateTime();
				}
				break;
			}
			return obj;
		}
		return null;
	}

	public object GetResourceValue(ResourceRow node, int propertyId)
	{
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		if (node != null)
		{
			PropertyType propertyType = PropertyType.InvalidEng96;
			object obj = null;
			switch (propertyId)
			{
			case 205520900:
				propertyType = PropertyType.UnitsEng96;
				obj = ((ResourceExternalData)node).MaxUnits;
				break;
			case 205520902:
				propertyType = PropertyType.CostRateEng96;
				obj = ((ResourceExternalData)node).StandardRate;
				break;
			case 205520903:
				propertyType = PropertyType.CostRateEng96;
				obj = ((ResourceExternalData)node).OvertimeRate;
				break;
			case 205520907:
				propertyType = PropertyType.CostEng96;
				obj = ((ResourceExternalData)node).ActualCost;
				break;
			case 205520908:
				propertyType = PropertyType.CostEng96;
				obj = ((ResourceExternalData)node).Cost;
				break;
			case 205520909:
				propertyType = PropertyType.WorkEng96;
				obj = ((ResourceExternalData)node).Work;
				break;
			case 205520910:
				propertyType = PropertyType.WorkEng96;
				obj = ((ResourceExternalData)node).ActualWork;
				break;
			case 205520912:
				propertyType = PropertyType.WorkEng96;
				obj = ((ResourceExternalData)node).OvertimeWork;
				break;
			case 205520914:
				propertyType = PropertyType.CostEng96;
				obj = ((ResourceExternalData)node).CostPerUse;
				break;
			case 205520915:
				propertyType = PropertyType.AccrualEng96;
				obj = ((ResourceExternalData)node).AccrueAt;
				break;
			case 205520917:
				propertyType = PropertyType.CostEng96;
				obj = ((ResourceExternalData)node).RemainingCost;
				break;
			case 205520918:
				propertyType = PropertyType.WorkEng96;
				obj = ((ResourceExternalData)node).RemainingWork;
				break;
			case 205520921:
				propertyType = PropertyType.YesNoEng96;
				obj = ((ResourceExternalData)node).IsOverallocated;
				break;
			case 205520922:
				propertyType = PropertyType.UnitsEng96;
				obj = ((ResourceExternalData)node).PeakUnits;
				break;
			case 205520934:
				propertyType = PropertyType.WorkEng96;
				obj = ((ResourceExternalData)node).RegularWork;
				break;
			case 205520935:
				propertyType = PropertyType.WorkEng96;
				obj = ((ResourceExternalData)node).ActualOvertimeWork;
				break;
			case 205520936:
				propertyType = PropertyType.WorkEng96;
				obj = ((ResourceExternalData)node).RemainingOvertimeWork;
				break;
			case 205520943:
				propertyType = PropertyType.CostEng96;
				obj = ((ResourceExternalData)node).OvertimeCost;
				break;
			case 205520944:
				propertyType = PropertyType.CostEng96;
				obj = ((ResourceExternalData)node).ActualOvertimeCost;
				break;
			case 205520945:
				propertyType = PropertyType.CostEng96;
				obj = ((ResourceExternalData)node).RemainingOvertimeCost;
				break;
			case 205521059:
				propertyType = PropertyType.YesNoEng96;
				obj = ((ResourceExternalData)node).CanLevel;
				break;
			case 205520923:
				propertyType = PropertyType.UidEng96;
				obj = ((ResourceExternalData)node).Guid;
				break;
			case 205520896:
				propertyType = PropertyType.ExIdEng96;
				obj = ((ResourceExternalData)node).Id;
				break;
			case 205521595:
				propertyType = PropertyType.BookingEng96;
				obj = node.bookingType;
				break;
			case 205521158:
				propertyType = PropertyType.FinishDateEng96;
				obj = node.dtFinish;
				break;
			case 205520953:
				propertyType = PropertyType.DateEng96;
				obj = node.dtFrom;
				break;
			case 205521161:
				propertyType = PropertyType.DateEng96;
				obj = node.dtStart;
				break;
			case 205520954:
				propertyType = PropertyType.FinishDateEng96;
				obj = node.dtTo;
				break;
			case 205520931:
				propertyType = PropertyType.StringEng96;
				obj = node.email;
				break;
			case 205521632:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fCostIsValid;
				break;
			case 205520897:
				propertyType = PropertyType.StringEng96;
				obj = node.name;
				break;
			}
			if (obj == null)
			{
				return null;
			}
			switch (propertyType)
			{
			case PropertyType.DurationEng96:
				return (double)System.Convert.ChangeType(obj, typeof(double)) / 10.0;
			case PropertyType.WorkEng96:
			case PropertyType.WorkRateEng96:
				return (double)System.Convert.ChangeType(obj, typeof(double)) / 1000.0;
			case PropertyType.CostEng96:
			case PropertyType.CostRateEng96:
				return (double)System.Convert.ChangeType(obj, typeof(double)) / 100.0;
			case PropertyType.DateEng96:
				if (obj is AbsDateTime val)
				{
					return ((AbsDateTime)(ref val)).ToDateTime();
				}
				break;
			}
			return obj;
		}
		return null;
	}

	public object GetTaskValue(TaskRow node, int propertyId)
	{
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0903: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		if (node != null)
		{
			PropertyType propertyType = PropertyType.InvalidEng96;
			object obj = null;
			switch (propertyId)
			{
			case 188743680:
				propertyType = PropertyType.WorkEng96;
				obj = ((TaskExternalData)node).Work;
				break;
			case 188743682:
				propertyType = PropertyType.WorkEng96;
				obj = ((TaskExternalData)node).ActualWork;
				break;
			case 188743684:
				propertyType = PropertyType.WorkEng96;
				obj = ((TaskExternalData)node).RemainingWork;
				break;
			case 188743685:
				propertyType = PropertyType.CostEng96;
				obj = ((TaskExternalData)node).Cost;
				break;
			case 188743687:
				propertyType = PropertyType.CostEng96;
				obj = ((TaskExternalData)node).ActualCost;
				break;
			case 188743688:
				propertyType = PropertyType.CostEng96;
				obj = ((TaskExternalData)node).FixedCost;
				break;
			case 188743690:
				propertyType = PropertyType.CostEng96;
				obj = ((TaskExternalData)node).RemainingCost;
				break;
			case 188743699:
				propertyType = PropertyType.YesNoEng96;
				obj = ((TaskExternalData)node).IsCritical;
				break;
			case 188743700:
				propertyType = PropertyType.ElapedDurEng96;
				obj = ((TaskExternalData)node).LevelingDelay;
				break;
			case 188743701:
				propertyType = PropertyType.DurationEng96;
				obj = ((TaskExternalData)node).FreeSlack;
				break;
			case 188743702:
				propertyType = PropertyType.DurationEng96;
				obj = ((TaskExternalData)node).TotalSlack;
				break;
			case 188743705:
				propertyType = PropertyType.PriorityEng96;
				obj = ((TaskExternalData)node).Priority;
				break;
			case 188743708:
				propertyType = PropertyType.DurationEng96;
				obj = ((TaskExternalData)node).ActualDuration;
				break;
			case 188743709:
				propertyType = PropertyType.DurationEng96;
				obj = ((TaskExternalData)node).Duration;
				break;
			case 188744968:
				propertyType = PropertyType.DurationEng96;
				obj = ((TaskExternalData)node).FreeformDuration;
				break;
			case 188744967:
				obj = node.freeformDurationString;
				if (obj == null)
				{
					obj = ((TaskExternalData)node).FreeformDuration;
					propertyType = PropertyType.DurationEng96;
				}
				else
				{
					propertyType = PropertyType.StringEng96;
				}
				break;
			case 188743711:
				propertyType = PropertyType.DurationEng96;
				obj = ((TaskExternalData)node).RemainingDuration;
				break;
			case 188743712:
				propertyType = PropertyType.PercentEng96;
				obj = ((TaskExternalData)node).PercentComplete;
				break;
			case 188743713:
				propertyType = PropertyType.PercentEng96;
				obj = ((TaskExternalData)node).PercentWorkComplete;
				break;
			case 188744963:
				propertyType = PropertyType.DateEng96;
				obj = ((TaskExternalData)node).FreeformStart;
				break;
			case 188743715:
				propertyType = PropertyType.DateEng96;
				obj = ((TaskExternalData)node).Start;
				break;
			case 188744965:
				obj = node.freeformStartString;
				if (obj == null)
				{
					obj = ((TaskExternalData)node).FreeformStart;
					propertyType = PropertyType.DateEng96;
				}
				else
				{
					propertyType = PropertyType.StringEng96;
				}
				break;
			case 188744964:
				propertyType = PropertyType.FinishDateEng96;
				obj = ((TaskExternalData)node).FreeformFinish;
				break;
			case 188743716:
				propertyType = PropertyType.FinishDateEng96;
				obj = ((TaskExternalData)node).Finish;
				break;
			case 188744966:
				obj = node.freeformFinishString;
				if (obj == null)
				{
					obj = ((TaskExternalData)node).FreeformFinish;
					propertyType = PropertyType.FinishDateEng96;
				}
				else
				{
					propertyType = PropertyType.StringEng96;
				}
				break;
			case 188743717:
				propertyType = PropertyType.DateEng96;
				obj = ((TaskExternalData)node).EarlyStart;
				break;
			case 188743718:
				propertyType = PropertyType.FinishDateEng96;
				obj = ((TaskExternalData)node).EarlyFinish;
				break;
			case 188743719:
				propertyType = PropertyType.DateEng96;
				obj = ((TaskExternalData)node).LateStart;
				break;
			case 188743720:
				propertyType = PropertyType.FinishDateEng96;
				obj = ((TaskExternalData)node).LateFinish;
				break;
			case 188743721:
				propertyType = PropertyType.DateEng96;
				obj = ((TaskExternalData)node).ActualStart;
				break;
			case 188743722:
				propertyType = PropertyType.FinishDateEng96;
				obj = ((TaskExternalData)node).ActualFinish;
				break;
			case 188743779:
				propertyType = PropertyType.DateEng96;
				obj = ((TaskExternalData)node).Resume;
				break;
			case 188743780:
				propertyType = PropertyType.FinishDateEng96;
				obj = ((TaskExternalData)node).Stop;
				break;
			case 188743808:
				propertyType = PropertyType.TaskTypeEng96;
				obj = ((TaskExternalData)node).TaskType;
				break;
			case 188743812:
				propertyType = PropertyType.YesNoEng96;
				obj = ((TaskExternalData)node).EffortDriven;
				break;
			case 188743843:
				propertyType = PropertyType.WorkEng96;
				obj = ((TaskExternalData)node).OvertimeWork;
				break;
			case 188743844:
				propertyType = PropertyType.WorkEng96;
				obj = ((TaskExternalData)node).ActualOvertimeWork;
				break;
			case 188743845:
				propertyType = PropertyType.WorkEng96;
				obj = ((TaskExternalData)node).RemainingOvertimeWork;
				break;
			case 188743846:
				propertyType = PropertyType.WorkEng96;
				obj = ((TaskExternalData)node).RegularWork;
				break;
			case 188743848:
				propertyType = PropertyType.CostEng96;
				obj = ((TaskExternalData)node).OvertimeCost;
				break;
			case 188743849:
				propertyType = PropertyType.CostEng96;
				obj = ((TaskExternalData)node).ActualOvertimeCost;
				break;
			case 188743850:
				propertyType = PropertyType.CostEng96;
				obj = ((TaskExternalData)node).RemainingOvertimeCost;
				break;
			case 188743880:
				propertyType = PropertyType.AccrualEng96;
				obj = ((TaskExternalData)node).FixedCostAccrual;
				break;
			case 188743905:
				propertyType = PropertyType.YesNoEng96;
				obj = ((TaskExternalData)node).IsOverallocated;
				break;
			case 188743929:
				propertyType = PropertyType.WordEng96;
				obj = ((TaskExternalData)node).OutlineLevel;
				break;
			case 188744049:
				propertyType = PropertyType.DateEng96;
				obj = ((TaskExternalData)node).PreleveledStart;
				break;
			case 188744050:
				propertyType = PropertyType.FinishDateEng96;
				obj = ((TaskExternalData)node).PreleveledFinish;
				break;
			case 188744076:
				propertyType = PropertyType.YesNoEng96;
				obj = ((TaskExternalData)node).Estimated;
				break;
			case 188744079:
				propertyType = PropertyType.YesNoEng96;
				obj = ((TaskExternalData)node).IgnoreResourceCalendar;
				break;
			case 188744117:
				propertyType = PropertyType.FinishDateEng96;
				obj = ((TaskExternalData)node).Deadline;
				break;
			case 188743766:
				propertyType = PropertyType.UidEng96;
				obj = ((TaskExternalData)node).Guid;
				break;
			case 188744824:
				propertyType = PropertyType.GuidEng96;
				obj = ((TaskExternalData)node).CalendarGuid;
				break;
			case 188743703:
				propertyType = PropertyType.ExIdEng96;
				obj = ((TaskExternalData)node).Id - 1.0;
				break;
			case 188743918:
				propertyType = PropertyType.InvalidEng96;
				obj = ((TaskExternalData)node).ParentOutlineGuid;
				break;
			case 188743697:
				propertyType = PropertyType.ConsTypeEng96;
				obj = node.consType;
				break;
			case 188743698:
				propertyType = PropertyType.DateEng96;
				obj = node.dtConstraint;
				break;
			case 188744159:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fCostIsValid;
				break;
			case 188743751:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fIsMarked;
				break;
			case 188743704:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fMilestone;
				break;
			case 188743811:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fSubProj;
				break;
			case 188743772:
				propertyType = PropertyType.YesNoEng96;
				obj = node.fSummary;
				break;
			case 188743694:
				propertyType = PropertyType.StringEng96;
				obj = node.name;
				break;
			case 188744825:
				propertyType = PropertyType.DoubleEng96;
				obj = node.optindx;
				break;
			case 188743774:
				propertyType = PropertyType.StringEng96;
				obj = node.publishedNotes;
				break;
			case 188743727:
			{
				propertyType = PropertyType.StringEng96;
				Guid[] taskPredecessors = GetTaskPredecessors(((TaskExternalData)node).ProjectGuid, ((TaskExternalData)node).Guid);
				obj = LinkGuidListToTaskIDString(((TaskExternalData)node).ProjectGuid, taskPredecessors, (ILinkData link) => link.predecessorTaskGuid);
				break;
			}
			case 188743728:
			{
				propertyType = PropertyType.StringEng96;
				Guid[] taskSuccessors = GetTaskSuccessors(((TaskExternalData)node).ProjectGuid, ((TaskExternalData)node).Guid);
				obj = LinkGuidListToTaskIDString(((TaskExternalData)node).ProjectGuid, taskSuccessors, (ILinkData link) => link.successorTaskGuid);
				break;
			}
			}
			if (obj == null)
			{
				return null;
			}
			switch (propertyType)
			{
			case PropertyType.DurationEng96:
				if (obj is RelTime)
				{
					obj = ((RelTime)obj).Units;
				}
				return (double)System.Convert.ChangeType(obj, typeof(double)) / 10.0;
			case PropertyType.WorkEng96:
			case PropertyType.WorkRateEng96:
				return (double)System.Convert.ChangeType(obj, typeof(double)) / 1000.0;
			case PropertyType.CostEng96:
			case PropertyType.CostRateEng96:
				return (double)System.Convert.ChangeType(obj, typeof(double)) / 100.0;
			case PropertyType.DateEng96:
			case PropertyType.FinishDateEng96:
				if (obj is AbsDateTime val)
				{
					return ((AbsDateTime)(ref val)).ToDateTime();
				}
				break;
			}
			return obj;
		}
		return null;
	}

	internal string LinkGuidListToTaskIDString(Guid projUid, IEnumerable<Guid> linkGuids, Func<ILinkData, Guid> getOtherTaskGuid)
	{
		return _predSuccCalc.GetPredSuccString(projUid, linkGuids, getOtherTaskGuid);
	}

	BasicCalendar IFieldEvaluator.GetCalendar(string name)
	{
		if (!_calendars.ContainsKey(name))
		{
			return null;
		}
		return (BasicCalendar)(object)_calendars[name];
	}

	BasicCalendar IFieldEvaluator.GetBasicStandardCalendar()
	{
		throw new NotImplementedException();
	}

	private TextConverter EnsureTextConverter()
	{
		if (_textConverter == null)
		{
			_textConverter = new TextConverter(_context);
		}
		return _textConverter;
	}

	public ChangeLog GetChangeLog(Guid docGuid, int entityID, Guid guid)
	{
		return null;
	}

	internal virtual void GetTaskCustomFieldValues(Guid projUid, Guid taskUid, Dictionary<Guid, object> table)
	{
	}

	internal virtual void GetAssignmentCustomFieldValues(Guid projUid, Guid assnUid, Dictionary<Guid, object> table)
	{
	}

	internal virtual void GetProjectCustomFieldValues(Guid projUid, Dictionary<Guid, object> table)
	{
	}
}
