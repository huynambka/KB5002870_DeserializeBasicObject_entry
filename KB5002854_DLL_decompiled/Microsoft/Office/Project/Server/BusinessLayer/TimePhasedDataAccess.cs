using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal class TimePhasedDataAccess : ISvrDataAccess
{
	[NonSerialized]
	protected StatusingPageLoadDataSet m_dataSet;

	[NonSerialized]
	private Dictionary<Guid, Dictionary<Guid, List<Guid>>> m_taskAssignments;

	[NonSerialized]
	private Dictionary<Guid, Dictionary<Guid, List<Guid>>> m_resourceAssignments;

	[NonSerialized]
	private Dictionary<Guid, ICalData> m_projectCalendars;

	[NonSerialized]
	private Dictionary<Guid, Dictionary<Guid, int>> m_resRowIndex;

	[NonSerialized]
	private ISvrDataAccess m_defaultDataAccess;

	public bool UseSavedStore
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public TimePhasedDataAccess(StatusingPageLoadDataSet dataset, ISvrDataAccess defaultDataAccess)
	{
		m_dataSet = dataset;
		m_defaultDataAccess = defaultDataAccess;
		CreateAssignmentMappings();
		CacheProjectBaseCalendars();
		CacheResourceRowIndexes();
	}

	public Guid[] GetLinksWhereTaskIsSuccessor(Guid docGuid, Guid guidTask)
	{
		throw new NotImplementedException();
	}

	public Guid[] GetLinksWhereTaskIsPredecessor(Guid docGuid, Guid guidTask)
	{
		throw new NotImplementedException();
	}

	public ILinkData GetDataForLink(Guid docGuid, Guid linkGuid)
	{
		throw new NotImplementedException();
	}

	public IEngagementData GetDataForEngagement(Guid docGuid, Guid engagementGuid)
	{
		throw new NotImplementedException();
	}

	public int CreateAssignment(Guid docGuid, IAssnData data)
	{
		throw new NotImplementedException();
	}

	public int DeleteAssignment(Guid docGuid, Guid guidAssn)
	{
		throw new NotImplementedException();
	}

	public int DeleteSummaryResourceAssignment(Guid docGuid, Guid rscGuid)
	{
		if (m_defaultDataAccess != null)
		{
			return m_defaultDataAccess.DeleteSummaryResourceAssignment(docGuid, rscGuid);
		}
		throw new InvalidOperationException("A default dataaccess object was not set");
	}

	public Guid[] GetAllAssnForRsc(Guid docGuid, Guid guidRsc)
	{
		if (m_resourceAssignments.ContainsKey(docGuid) && m_resourceAssignments[docGuid].ContainsKey(guidRsc))
		{
			return m_resourceAssignments[docGuid][guidRsc].ToArray();
		}
		return null;
	}

	public Guid[] GetAllAssnForTask(Guid docGuid, Guid guidTask)
	{
		if (m_taskAssignments.ContainsKey(docGuid) && m_taskAssignments[docGuid].ContainsKey(guidTask))
		{
			return m_taskAssignments[docGuid][guidTask].ToArray();
		}
		return null;
	}

	public Guid[] GetActiveAssnForRsc(Guid docGuid, Guid guidRsc)
	{
		Guid[] allAssnForRsc = GetAllAssnForRsc(docGuid, guidRsc);
		if (allAssnForRsc != null)
		{
			List<Guid> list = new List<Guid>();
			for (int i = 0; i < allAssnForRsc.Length; i++)
			{
				StatusingPageLoadDataSet.AssignmentsRow assignmentsRow = m_dataSet.Assignments.FindByASSN_UID(allAssnForRsc[i]);
				if (assignmentsRow != null)
				{
					Guid tASK_UID = assignmentsRow.TASK_UID;
					StatusingPageLoadDataSet.TasksRow tasksRow = m_dataSet.Tasks.FindByPROJ_UIDTASK_UID(docGuid, tASK_UID);
					if (tasksRow != null && !tasksRow.IsTASK_IS_ACTIVENull() && tasksRow.TASK_IS_ACTIVE)
					{
						list.Add(allAssnForRsc[i]);
					}
				}
			}
			return list.ToArray();
		}
		return null;
	}

	public ProjDataAll GetAllProjectData(Guid docGuid, int lcid)
	{
		throw new NotImplementedException();
	}

	public Guid[] GetAllProjectLevelSummaryResourceAssignmentsForResource(Guid guidRsc, bool includeProposedBookings)
	{
		if (m_defaultDataAccess != null)
		{
			return m_defaultDataAccess.GetAllProjectLevelSummaryResourceAssignmentsForResource(guidRsc, includeProposedBookings);
		}
		throw new InvalidOperationException("A default dataaccess object was not set");
	}

	public IProjData[] GetAllProjects()
	{
		throw new NotImplementedException();
	}

	public Guid GetSummaryResourceAssignmentUid(Guid docGuid, Guid guidRsc)
	{
		if (m_defaultDataAccess != null)
		{
			return m_defaultDataAccess.GetSummaryResourceAssignmentUid(docGuid, guidRsc);
		}
		throw new InvalidOperationException("A default dataaccess object was not set");
	}

	public DataSet GetSummaryResourceAssignmentUids(Guid docGuid, Guid[] guidRscList)
	{
		if (m_defaultDataAccess != null)
		{
			return m_defaultDataAccess.GetSummaryResourceAssignmentUids(docGuid, guidRscList);
		}
		throw new InvalidOperationException("A default dataaccess object was not set");
	}

	public Guid LockServerLevelSummaryResourceAssignment(Guid guidRsc)
	{
		if (m_defaultDataAccess != null)
		{
			return m_defaultDataAccess.LockServerLevelSummaryResourceAssignment(guidRsc);
		}
		throw new InvalidOperationException("A default dataaccess object was not set");
	}

	public ITaskData GetBaselinesForTask(Guid docGuid, Guid guidTask)
	{
		throw new NotImplementedException();
	}

	public IAssnData GetDataForAssignment(Guid docGuid, Guid guidAssn)
	{
		if (m_dataSet == null)
		{
			throw new InvalidOperationException("GetDataForAssignment: Did not find data for assignment. Did you forget to provide the initial dataset? ProjUid=" + docGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + " AssnUid=" + guidAssn);
		}
		StatusingPageLoadDataSet.AssignmentsRow assignmentsRow = m_dataSet.Assignments.FindByASSN_UID(guidAssn);
		if (assignmentsRow == null)
		{
			throw new InvalidOperationException("GetDataForAssignment: Did not find data for assignment. ProjUid=" + docGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + " AssnUid=" + guidAssn);
		}
		IAssnData assnData = new AssnData();
		DalDataAccess.ProjDataRow dr = new DalDataAccess.ProjDataRow(assignmentsRow);
		DalDataAccess.FillAssignmentData(assnData, guidAssn, docGuid, dr, getSRA: false, useSavedStore: true);
		return assnData;
	}

	public Guid GetGlobalStandardCalendarGuid()
	{
		if (m_dataSet == null || m_dataSet.EnterpriseGlobalCalendar.Count == 0)
		{
			throw new InvalidOperationException("GetGlobalStandardCalendarGuid: Did not find data for enterprise standard calendar. Did you forget to provide the initial dataset?");
		}
		return m_dataSet.EnterpriseGlobalCalendar[0].CAL_UID;
	}

	public ICalData GetDataForCalendar(Guid docGuid, Guid guidCal)
	{
		if (m_dataSet == null)
		{
			throw new InvalidOperationException("GetDataForCalendar: Did not find data for calendar. Did you forgot to provide initial dataaset. ProjUid=" + docGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + " CalUid=" + guidCal);
		}
		StatusingPageLoadDataSet.LocalBaseCalendarsRow localBaseCalendarsRow = m_dataSet.LocalBaseCalendars.FindByPROJ_UIDCAL_UID(docGuid, guidCal);
		if (localBaseCalendarsRow == null)
		{
			ULS.SendTraceTag(1651799862u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, string.Concat("GetDataForCalendar: could not locate data for calendar ", guidCal, " for project ", docGuid, ", using project calendar instead"));
			if (m_projectCalendars.ContainsKey(docGuid))
			{
				return CloneCalendar(m_projectCalendars[docGuid], guidCal);
			}
			ULS.SendTraceTag(1651799863u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, string.Concat("GetDataForCalendar: could not locate data for calendar ", guidCal, " for project ", docGuid));
			throw new InvalidOperationException("GetDataForCalendar: Did not find data for calendar. ProjUid=" + docGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + " CalUid=" + guidCal);
		}
		return GetDataForCalendar(localBaseCalendarsRow);
	}

	private ICalData GetDataForCalendar(StatusingPageLoadDataSet.LocalBaseCalendarsRow row)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ICalData calData = new CalData();
		calData.calGuid = row.CAL_UID;
		string calendarName = (row.IsCAL_NAMENull() ? "" : row.CAL_NAME);
		ByteArray binaryCalendarInformation = (row.IsCAL_INFONull() ? ((ByteArray)null) : new ByteArray(row.CAL_INFO));
		Guid baseCalendarGuid = (row.IsCAL_BASE_UIDNull() ? Guid.Empty : row.CAL_BASE_UID);
		bool cAL_IS_BASE_CAL = row.CAL_IS_BASE_CAL;
		ProjectErrorInformation errorInformation = null;
		DalDataAccess.FillCalendarInfo(calData, binaryCalendarInformation, calendarName, ref errorInformation);
		calData.fIsBase = cAL_IS_BASE_CAL;
		calData.fIsResCal = !cAL_IS_BASE_CAL;
		if (!cAL_IS_BASE_CAL)
		{
			calData.calInfo.BaseCalendarGuid = baseCalendarGuid;
		}
		return calData;
	}

	public ICalData GetDataForCalendar(StatusingPageLoadDataSet.CalendarsRow row)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ICalData calData = new CalData();
		calData.calGuid = row.CAL_UID;
		string calendarName = (row.IsCAL_NAMENull() ? "" : row.CAL_NAME);
		ByteArray binaryCalendarInformation = (row.IsCAL_INFONull() ? ((ByteArray)null) : new ByteArray(row.CAL_INFO));
		Guid baseCalendarGuid = (row.IsCAL_BASE_UIDNull() ? Guid.Empty : row.CAL_BASE_UID);
		bool cAL_IS_BASE_CAL = row.CAL_IS_BASE_CAL;
		ProjectErrorInformation errorInformation = null;
		DalDataAccess.FillCalendarInfo(calData, binaryCalendarInformation, calendarName, ref errorInformation);
		calData.fIsBase = cAL_IS_BASE_CAL;
		calData.fIsResCal = !cAL_IS_BASE_CAL;
		if (!cAL_IS_BASE_CAL)
		{
			calData.calInfo.BaseCalendarGuid = baseCalendarGuid;
		}
		return calData;
	}

	public ICalData GetDataForEnterpriseCalendar(Guid guidCal)
	{
		if (m_dataSet == null)
		{
			throw new InvalidOperationException("GetDataForEnterpriseCalendar: Did not find data for calendar. Did you forgot to provide initial dataaset. CalUid=" + guidCal);
		}
		StatusingPageLoadDataSet.CalendarsRow calendarsRow = m_dataSet.Calendars.FindByCAL_UID(guidCal);
		if (calendarsRow == null)
		{
			ULS.SendTraceTag(2152142u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "GetDataForEnterpriseCalendar: could not locate data for calendar " + guidCal);
			throw new InvalidOperationException("GetDataForCalendar: Did not find data for calendar. CalUid=" + guidCal);
		}
		return GetDataForCalendar(calendarsRow);
	}

	public IRscData GetDataForEnterpriseResource(Guid guidRsc)
	{
		if (m_dataSet == null)
		{
			throw new InvalidOperationException("GetDataForEnterpriseResource: Did not find data for enterprise resource. Did you forgot to provide initial dataaset. ResourceUid=" + guidRsc);
		}
		DataRow dataRow = m_dataSet.EnterpriseResources.FindByRES_UID(guidRsc);
		if (dataRow == null)
		{
			return null;
		}
		IRscData rscData = new RscData();
		DalDataAccess.ProjDataRow dr = new DalDataAccess.ProjDataRow(dataRow);
		DalDataAccess.FillEnterpriseResourceData(rscData, guidRsc, dr);
		return rscData;
	}

	public IRscData GetBaselinesForResource(Guid docGuid, Guid guidRsc)
	{
		throw new NotImplementedException();
	}

	public IRscData GetDataForResource(Guid docGuid, Guid guidRsc)
	{
		if (m_resRowIndex.ContainsKey(docGuid) && m_resRowIndex[docGuid].TryGetValue(guidRsc, out var value))
		{
			DataRow dataRow = m_dataSet.Resources[value];
			IRscData rscData = new RscData();
			DalDataAccess.ProjDataRow dr = new DalDataAccess.ProjDataRow(dataRow);
			DalDataAccess.FillEnterpriseResourceData(rscData, guidRsc, dr);
			return rscData;
		}
		return null;
	}

	public IAssnData GetBaselinesForAssignment(Guid docGuid, Guid guidAssn)
	{
		throw new NotImplementedException();
	}

	public IAssnData GetDataForSummaryResourceAssignment(Guid docGuid, Guid guidAssn)
	{
		if (m_defaultDataAccess != null)
		{
			return m_defaultDataAccess.GetDataForSummaryResourceAssignment(docGuid, guidAssn);
		}
		throw new InvalidOperationException("A default dataaccess object was not set");
	}

	public IAssnData GetDataForResourcePlanAssignment(Guid resPlanGuid, Guid guidItem, bool byResourceUid)
	{
		if (m_defaultDataAccess != null)
		{
			return m_defaultDataAccess.GetDataForResourcePlanAssignment(resPlanGuid, guidItem, byResourceUid);
		}
		throw new InvalidOperationException("A default dataaccess object was not set");
	}

	public IResourcePlanHeaderData GetDataForResourcePlanHeader(Guid docGuid)
	{
		if (m_defaultDataAccess != null)
		{
			return m_defaultDataAccess.GetDataForResourcePlanHeader(docGuid);
		}
		throw new InvalidOperationException("A default dataaccess object was not set");
	}

	public Guid[] GetAllResourcesInResourcePlan(Guid resPlanGuid)
	{
		throw new NotImplementedException();
	}

	public ITaskData GetDataForTask(Guid docGuid, Guid guidTask)
	{
		if (m_dataSet == null)
		{
			throw new InvalidOperationException("GetDataForTask: Did not find data for task. Did you forgot to provide initial dataaset. ProjUid=" + docGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + " TaskUid=" + guidTask);
		}
		DataRow dataRow = m_dataSet.Tasks.FindByPROJ_UIDTASK_UID(docGuid, guidTask);
		if (dataRow == null)
		{
			throw new InvalidOperationException("GetDataForTask: Did not find data for task. ProjUid=" + docGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + " TaskUid=" + guidTask);
		}
		ITaskData taskData = new TaskData();
		DalDataAccess.ProjDataRow dr = new DalDataAccess.ProjDataRow(dataRow);
		DalDataAccess.FillTaskData(taskData, guidTask, dr);
		return taskData;
	}

	public Guid GetGlobalDocGuid()
	{
		if (m_dataSet == null || m_dataSet.EnterpriseGlobalProject.Count == 0)
		{
			throw new InvalidOperationException("GetGlobalDocGuid: Did not find data for enterprise global. Did you forget to provide the initial dataset?");
		}
		return m_dataSet.EnterpriseGlobalProject[0].PROJ_UID;
	}

	public IProjData GetProjData(Guid docGuid)
	{
		if (m_dataSet == null)
		{
			throw new InvalidOperationException("GetProjData: Did not find data for project. Did you forgot to provide initial dataaset. ProjUid=" + docGuid);
		}
		StatusingPageLoadDataSet.ProjectsRow projectsRow = m_dataSet.Projects.FindByPROJ_UID(docGuid);
		if (projectsRow == null)
		{
			if (m_defaultDataAccess != null)
			{
				return m_defaultDataAccess.GetProjData(docGuid);
			}
			throw new InvalidOperationException("A default dataaccess object was not set");
		}
		IProjData projData = new ProjData();
		DalDataAccess.FillProjData(projData, docGuid, projectsRow);
		return projData;
	}

	public List<Guid> GetTaskChildren(Guid docGuid, Guid guidTask)
	{
		throw new NotImplementedException();
	}

	public int SetTaskParentGuid(Guid projUid, Guid newParentUid, Guid oldParentUid, Guid taskUid)
	{
		throw new NotImplementedException();
	}

	public void Release(Guid docGuid)
	{
	}

	public int UpdateAssignment(IAssnData data)
	{
		throw new NotImplementedException();
	}

	public int UpdateSummaryResourceAssignments(IAssnData[] assignments)
	{
		if (m_defaultDataAccess != null)
		{
			return m_defaultDataAccess.UpdateSummaryResourceAssignments(assignments);
		}
		throw new InvalidOperationException("A default dataaccess object was not set");
	}

	public ChangeLog GetChangeLog(Guid docGuid, int entityID, Guid guid)
	{
		return null;
	}

	private ICalData CloneCalendar(ICalData calData, Guid calGuid)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		ICalData calData2 = new CalData();
		calData2.calGuid = calGuid;
		calData2.fIsBase = calData.fIsBase;
		calData2.fIsResCal = calData.fIsResCal;
		calData2.calInfo = new BasicCalendar(calData.calInfo);
		calData2.calInfo.BaseCalendarGuid = calData.calInfo.BaseCalendarGuid;
		return calData2;
	}

	private void CreateAssignmentMappings()
	{
		m_taskAssignments = new Dictionary<Guid, Dictionary<Guid, List<Guid>>>();
		m_resourceAssignments = new Dictionary<Guid, Dictionary<Guid, List<Guid>>>();
		for (int i = 0; i < m_dataSet.Assignments.Count; i++)
		{
			StatusingPageLoadDataSet.AssignmentsRow assignmentsRow = (StatusingPageLoadDataSet.AssignmentsRow)m_dataSet.Assignments.Rows[i];
			AddToAssignmentMappings(m_taskAssignments, assignmentsRow.PROJ_UID, assignmentsRow.TASK_UID, assignmentsRow.ASSN_UID);
			AddToAssignmentMappings(m_resourceAssignments, assignmentsRow.PROJ_UID, assignmentsRow.RES_UID, assignmentsRow.ASSN_UID);
		}
	}

	private void CacheProjectBaseCalendars()
	{
		m_projectCalendars = new Dictionary<Guid, ICalData>();
		for (int i = 0; i < m_dataSet.Projects.Count; i++)
		{
			StatusingPageLoadDataSet.ProjectsRow projectsRow = (StatusingPageLoadDataSet.ProjectsRow)m_dataSet.Projects.Rows[i];
			if (projectsRow.IsCAL_UIDNull())
			{
				continue;
			}
			Guid pROJ_UID = projectsRow.PROJ_UID;
			Guid cAL_UID = projectsRow.CAL_UID;
			StatusingPageLoadDataSet.CalendarsRow calendarsRow = m_dataSet.Calendars.FindByCAL_UID(cAL_UID);
			if (calendarsRow == null)
			{
				StatusingPageLoadDataSet.LocalBaseCalendarsRow localBaseCalendarsRow = m_dataSet.LocalBaseCalendars.FindByPROJ_UIDCAL_UID(pROJ_UID, cAL_UID);
				if (localBaseCalendarsRow == null)
				{
					ULS.SendTraceTag(1651799865u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, string.Concat("CacheProjectBaseCalendars: could not locate data for calendar ", cAL_UID, " for project ", pROJ_UID));
					throw new InvalidOperationException("CacheProjectBaseCalendars could not find project calendar for project. CalUid=" + cAL_UID);
				}
				m_projectCalendars[pROJ_UID] = GetDataForCalendar(localBaseCalendarsRow);
			}
			else
			{
				m_projectCalendars[pROJ_UID] = GetDataForCalendar(calendarsRow);
			}
		}
	}

	private void CacheResourceRowIndexes()
	{
		m_resRowIndex = new Dictionary<Guid, Dictionary<Guid, int>>();
		for (int i = 0; i < m_dataSet.Resources.Rows.Count; i++)
		{
			DataRow dataRow = m_dataSet.Resources.Rows[i];
			Guid key = (Guid)dataRow["PROJ_UID"];
			Guid key2 = (Guid)dataRow["RES_UID"];
			if (!m_resRowIndex.ContainsKey(key))
			{
				m_resRowIndex.Add(key, new Dictionary<Guid, int>());
			}
			m_resRowIndex[key].Add(key2, i);
		}
	}

	private void AddToAssignmentMappings(Dictionary<Guid, Dictionary<Guid, List<Guid>>> map, Guid projGuid, Guid entityGuid, Guid assnGuid)
	{
		if (!map.ContainsKey(projGuid))
		{
			map[projGuid] = new Dictionary<Guid, List<Guid>>();
		}
		Dictionary<Guid, List<Guid>> dictionary = map[projGuid];
		if (!dictionary.ContainsKey(entityGuid))
		{
			dictionary[entityGuid] = new List<Guid>(1);
		}
		List<Guid> list = dictionary[entityGuid];
		list.Add(assnGuid);
	}

	internal Guid[] GetProjectUidsForAssignments(Guid[] vAssnUids)
	{
		Guid[] array = new Guid[vAssnUids.Length];
		for (int i = 0; i < vAssnUids.Length; i++)
		{
			StatusingPageLoadDataSet.AssignmentsRow assignmentsRow = m_dataSet.Assignments.FindByASSN_UID(vAssnUids[i]);
			ref Guid reference = ref array[i];
			reference = (Guid)assignmentsRow["PROJ_UID"];
		}
		return array;
	}
}
