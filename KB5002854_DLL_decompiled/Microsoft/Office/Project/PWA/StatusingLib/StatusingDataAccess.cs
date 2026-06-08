using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.PWA.StatusingLib.NodeConsistencyMapping;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.PWA.StatusingLib;

[Serializable]
internal class StatusingDataAccess : ISvrDataAccess
{
	protected static readonly uint _Pid_RemainingWorkTable = 49u;

	protected static readonly uint _Pid_ActualWorkTable = 50u;

	protected static readonly uint _Pid_ActualOvertimeWorkTable = 51u;

	protected static readonly uint _Pid_ActualExceptions = 87u;

	protected static readonly uint _Pid_RemainingWorkExceptions = 635u;

	protected static readonly uint _Pid_SraActualWorkTable = 679u;

	protected static readonly uint _Pid_SraActualOvertimeWorkTable = 680u;

	protected static readonly uint _Pid_UnitsTable = 276u;

	protected static readonly uint _Pid_RateTableA = 61u;

	protected static readonly uint _Pid_RateTableB = 62u;

	protected static readonly uint _Pid_RateTableC = 63u;

	protected static readonly uint _Pid_RateTableD = 64u;

	protected static readonly uint _Pid_RateTableE = 65u;

	[NonSerialized]
	protected StatusingDataSet datacache;

	[NonSerialized]
	protected PJContext pjContext;

	[NonSerialized]
	private Dictionary<Guid, Dictionary<Guid, List<Guid>>> m_taskAssignments;

	[NonSerialized]
	private Dictionary<Guid, Dictionary<Guid, List<Guid>>> m_resourceAssignments;

	[NonSerialized]
	private Dictionary<Guid, ICalData> m_projectCalendars;

	[NonSerialized]
	private Dictionary<Guid, Dictionary<Guid, int>> m_resRowIndex;

	private Guid m_eglobalProjGuid = Guid.Empty;

	private Guid m_standardCalendarGuid = Guid.Empty;

	public static readonly int DAL_update_success = 1;

	internal StatusingDataSet DataCache
	{
		get
		{
			return datacache;
		}
		set
		{
			datacache = value;
		}
	}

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

	private void CacheNCData()
	{
		if (m_taskAssignments == null)
		{
			CreateAssignmentMappings();
			CacheProjectBaseCalendars();
			CacheResourceRowIndexes();
		}
	}

	public StatusingDataAccess(StatusingDataSet data)
	{
		datacache = data;
		CacheNCData();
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
		throw new NotImplementedException();
	}

	public Guid[] GetActiveAssnForRsc(Guid docGuid, Guid guidRsc)
	{
		throw new NotImplementedException();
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

	public ProjDataAll GetAllProjectData(Guid docGuid, int lcid)
	{
		throw new NotImplementedException();
	}

	public Guid[] GetAllProjectLevelSummaryResourceAssignmentsForResource(Guid guidRsc, bool includeProposedBookings)
	{
		throw new NotImplementedException();
	}

	public IProjData[] GetAllProjects()
	{
		throw new NotImplementedException();
	}

	public Guid GetSummaryResourceAssignmentUid(Guid docGuid, Guid guidRsc)
	{
		throw new NotImplementedException();
	}

	public DataSet GetSummaryResourceAssignmentUids(Guid docGuid, Guid[] guidRscList)
	{
		throw new NotImplementedException();
	}

	public Guid LockServerLevelSummaryResourceAssignment(Guid guidRsc)
	{
		throw new NotImplementedException();
	}

	public ITaskData GetBaselinesForTask(Guid docGuid, Guid guidTask)
	{
		throw new NotImplementedException();
	}

	public IAssnData GetDataForAssignment(Guid docGuid, Guid guidAssn)
	{
		if (datacache == null)
		{
			throw new StatusingException("StatusingDataAccess.GetDataForAssignment could not find pre-cached data.", guidAssn);
		}
		StatusingDataSet.AssignmentsRow assignmentsRow = datacache.Assignments.FindByASSN_UID(guidAssn);
		if (assignmentsRow == null)
		{
			throw new StatusingException("StatusingDataAccess.GetDataForAssignment could not find pre-cached data.", guidAssn);
		}
		IAssnData assnData = new AssnData();
		DalDataAccess.ProjDataRow dr = new DalDataAccess.ProjDataRow(assignmentsRow);
		DalDataAccess.FillAssignmentData(assnData, guidAssn, docGuid, dr, getSRA: false, useSavedStore: true);
		return assnData;
	}

	public Guid GetGlobalStandardCalendarGuid()
	{
		if (Guid.Empty.Equals(m_standardCalendarGuid))
		{
			m_standardCalendarGuid = PJContext.Current.PSI.PWAWebService.ProjectGetEnterpriseStandardCalendarUid();
		}
		return m_standardCalendarGuid;
	}

	public ICalData GetDataForCalendar(Guid docGuid, Guid guidCal)
	{
		if (datacache == null)
		{
			throw new StatusingException("StatusingDataAccess.GetDataForCalendar could not find pre-cached data for project " + docGuid.ToString(), guidCal);
		}
		StatusingDataSet.LocalBaseCalendarsRow localBaseCalendarsRow = datacache.LocalBaseCalendars.FindByPROJ_UIDCAL_UID(docGuid, guidCal);
		if (localBaseCalendarsRow == null)
		{
			ULS.SendTraceTag(1635088226u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "GetDataForCalendar: could not locate data for calendar " + guidCal.ToString() + " for project " + docGuid.ToString() + ", using project calendar instead");
			if (m_projectCalendars.ContainsKey(docGuid))
			{
				return CloneCalendar(m_projectCalendars[docGuid], guidCal);
			}
			ULS.SendTraceTag(1635088227u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "GetDataForCalendar: could not locate data for calendar " + guidCal.ToString() + " for project " + docGuid.ToString());
			throw new StatusingException("StatusingDataAccess.GetDataForCalendar could not find pre-cached data for project " + docGuid.ToString(), guidCal);
		}
		return GetDataForCalendar(localBaseCalendarsRow);
	}

	public ICalData GetDataForEnterpriseCalendar(Guid guidCal)
	{
		throw new NotImplementedException();
	}

	public IRscData GetDataForEnterpriseResource(Guid guidRsc)
	{
		return null;
	}

	public IRscData GetBaselinesForResource(Guid docGuid, Guid guidRsc)
	{
		throw new NotImplementedException();
	}

	public IRscData GetDataForResource(Guid docGuid, Guid guidRsc)
	{
		if (m_resRowIndex.ContainsKey(docGuid) && m_resRowIndex[docGuid].TryGetValue(guidRsc, out var value))
		{
			DataRow dataRow = datacache.Resources[value];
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
		throw new NotImplementedException();
	}

	public IAssnData GetDataForResourcePlanAssignment(Guid resPlanGuid, Guid guidItem, bool byResourceUid)
	{
		throw new NotImplementedException();
	}

	public IResourcePlanHeaderData GetDataForResourcePlanHeader(Guid docGuid)
	{
		throw new NotImplementedException();
	}

	public Guid[] GetAllResourcesInResourcePlan(Guid resPlanGuid)
	{
		throw new NotImplementedException();
	}

	public ITaskData GetDataForTask(Guid docGuid, Guid guidTask)
	{
		if (datacache == null)
		{
			throw new StatusingException("StatusingDataAccess.GetDataForTask could not find pre-cached data.", guidTask);
		}
		DataRow dataRow = datacache.Tasks.FindByPROJ_UIDTASK_UID(docGuid, guidTask);
		if (dataRow == null)
		{
			return null;
		}
		ITaskData taskData = new TaskData();
		DalDataAccess.ProjDataRow dr = new DalDataAccess.ProjDataRow(dataRow);
		DalDataAccess.FillTaskData(taskData, guidTask, dr);
		return taskData;
	}

	public Guid GetGlobalDocGuid()
	{
		if (Guid.Empty.Equals(m_eglobalProjGuid))
		{
			m_eglobalProjGuid = PJContext.Current.PSI.PWAWebService.WinProjGetEGlobalProjectGuid();
		}
		return m_eglobalProjGuid;
	}

	public IProjData GetProjData(Guid docGuid)
	{
		if (datacache == null)
		{
			throw new StatusingException("StatusingDataAccess.GetProjData could not find pre-cached data.", docGuid);
		}
		StatusingDataSet.ProjectsRow projectsRow = datacache.Projects.FindByPROJ_UID(docGuid);
		if (projectsRow == null)
		{
			throw new StatusingException("StatusingDataAccess.GetProjData could not find pre-cached data.", docGuid);
		}
		IProjData projData = new ProjData();
		DalDataAccess.FillProjData(projData, docGuid, projectsRow);
		return projData;
	}

	public List<Guid> GetTaskChildren(Guid docGuid, Guid guidTask)
	{
		return new List<Guid>();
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
		throw new StatusingException("StatusingDataAccess class can only update assignments by way of XML changelist.  Use UpdateAssignments(String) method.");
	}

	public int UpdateSummaryResourceAssignments(IAssnData[] assignments)
	{
		return 0;
	}

	public ChangeLog GetChangeLog(Guid docGuid, int entityID, Guid guid)
	{
		return null;
	}

	public static SQLMapping GetSQLMapping(PJContext pjContext)
	{
		return new SQLMapping(pjContext);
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

	private void CreateAssignmentMappings()
	{
		m_taskAssignments = new Dictionary<Guid, Dictionary<Guid, List<Guid>>>();
		m_resourceAssignments = new Dictionary<Guid, Dictionary<Guid, List<Guid>>>();
		for (int i = 0; i < datacache.Assignments.Count; i++)
		{
			StatusingDataSet.AssignmentsRow assignmentsRow = (StatusingDataSet.AssignmentsRow)datacache.Assignments.Rows[i];
			AddToAssignmentMappings(m_taskAssignments, assignmentsRow.PROJ_UID, assignmentsRow.TASK_UID, assignmentsRow.ASSN_UID);
			AddToAssignmentMappings(m_resourceAssignments, assignmentsRow.PROJ_UID, assignmentsRow.RES_UID, assignmentsRow.ASSN_UID);
		}
	}

	private void CacheProjectBaseCalendars()
	{
		m_projectCalendars = new Dictionary<Guid, ICalData>();
		for (int i = 0; i < datacache.Projects.Count; i++)
		{
			StatusingDataSet.ProjectsRow projectsRow = (StatusingDataSet.ProjectsRow)datacache.Projects.Rows[i];
			if (!projectsRow.IsCAL_UIDNull())
			{
				Guid pROJ_UID = projectsRow.PROJ_UID;
				Guid cAL_UID = projectsRow.CAL_UID;
				StatusingDataSet.LocalBaseCalendarsRow localBaseCalendarsRow = datacache.LocalBaseCalendars.FindByPROJ_UIDCAL_UID(pROJ_UID, cAL_UID);
				if (localBaseCalendarsRow == null)
				{
					ULS.SendTraceTag(1635088229u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "CacheProjectBaseCalendars: could not locate data for calendar " + cAL_UID.ToString() + " for project " + pROJ_UID.ToString());
					throw new StatusingException("StatusingDataAccess.CacheProjectBaseCalendars could not find project calendar for project " + pROJ_UID.ToString(), cAL_UID);
				}
				m_projectCalendars[pROJ_UID] = GetDataForCalendar(localBaseCalendarsRow);
			}
		}
	}

	private void CacheResourceRowIndexes()
	{
		m_resRowIndex = new Dictionary<Guid, Dictionary<Guid, int>>();
		for (int i = 0; i < datacache.Resources.Rows.Count; i++)
		{
			DataRow dataRow = datacache.Resources.Rows[i];
			Guid key = (Guid)dataRow["PROJ_UID"];
			Guid key2 = (Guid)dataRow["RES_UID"];
			if (!m_resRowIndex.ContainsKey(key))
			{
				m_resRowIndex.Add(key, new Dictionary<Guid, int>());
			}
			m_resRowIndex[key].Add(key2, i);
		}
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

	private ICalData GetDataForCalendar(StatusingDataSet.LocalBaseCalendarsRow row)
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

	public ICalData GetDataForCalendar(StatusingDataSet.CalendarsRow row)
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

	public void FillCustomFieldData(StatusingDataEdit dataedit, StatusingDataSet.AssnCustomFieldsDataTable assnCF, StatusingDataSet.TaskCustomFieldsDataTable taskCF, StatusingDataSet.ResourceCustomFieldsDataTable resCF)
	{
		ProjNode projNode = null;
		ProjCntr projCntr = null;
		SvrDoc svrDoc = null;
		Guid guid = Guid.Empty;
		Guid guid2 = Guid.Empty;
		foreach (DataRow row in taskCF.Rows)
		{
			Guid guid3 = (Guid)row["PROJ_UID"];
			Guid guid4 = (Guid)row["TASK_UID"];
			if (guid2 != guid3)
			{
				guid2 = guid3;
				svrDoc = dataedit.InitSvrEditForDoc(guid3) as SvrDoc;
				projCntr = svrDoc.GetTaskCntr();
			}
			if (guid != guid4)
			{
				guid = guid4;
				svrDoc.LoadTask(guid4);
				projNode = ((TaskCntr)projCntr).GetTaskNode(guid4);
			}
			if (projNode != null)
			{
				ITaskData taskData = ((TaskNode)projNode).GetTaskData();
				Guid guid5 = (Guid)row["MD_PROP_UID"];
				bool flag = dataedit.IsLookupTableCustomField(guid3, guid5);
				DalDataAccess.FillCustomFieldData(taskData, row, flag ? dataedit.GetLookupTableFullValue(guid3, guid5, (Guid)row["CODE_VALUE"]) : null, dataedit.IsMultiValueCustomField(guid3, guid5));
				taskData.CopyCustomFieldValuesTo(projNode.CustomFieldValues);
			}
		}
		guid2 = Guid.Empty;
		guid = Guid.Empty;
		foreach (DataRow row2 in assnCF.Rows)
		{
			Guid guid6 = (Guid)row2["PROJ_UID"];
			Guid guid7 = (Guid)row2["ASSN_UID"];
			if (guid2 != guid6)
			{
				guid2 = guid6;
				svrDoc = dataedit.InitSvrEditForDoc(guid6) as SvrDoc;
				projCntr = svrDoc.GetAssnCntr();
			}
			if (guid != guid7)
			{
				guid = guid7;
				svrDoc.LoadAssignment(guid7);
				projNode = ((AssnCntr)projCntr).GetAssnNode(guid7);
			}
			if (projNode != null)
			{
				IAssnData assnData = ((AssnNode)projNode).GetAssnData();
				Guid guid8 = (Guid)row2["MD_PROP_UID"];
				bool flag2 = dataedit.IsLookupTableCustomField(guid6, guid8);
				DalDataAccess.FillCustomFieldData(assnData.CustomFields, row2, (flag2 && row2["CODE_VALUE"] != DBNull.Value) ? dataedit.GetLookupTableFullValue(guid6, guid8, (Guid)row2["CODE_VALUE"]) : null, dataedit.IsMultiValueCustomField(guid6, guid8));
				assnData.CustomFields.CopyCustomFieldValuesTo(projNode.CustomFieldValues);
			}
		}
		guid2 = Guid.Empty;
		guid = Guid.Empty;
		foreach (DataRow row3 in resCF.Rows)
		{
			Guid guid9 = (Guid)row3["PROJ_UID"];
			Guid guid10 = (Guid)row3["RES_UID"];
			if (guid2 != guid9)
			{
				guid2 = guid9;
				svrDoc = dataedit.InitSvrEditForDoc(guid9) as SvrDoc;
				projCntr = svrDoc.GetRscCntr();
			}
			if (guid != guid10)
			{
				guid = guid10;
				svrDoc.LoadResource(guid10);
				projNode = ((RscCntr)projCntr).GetRscNode(guid10);
			}
			if (projNode != null)
			{
				IRscData rscData = ((RscNode)projNode).GetRscData();
				Guid guid11 = (Guid)row3["MD_PROP_UID"];
				bool flag3 = dataedit.IsLookupTableCustomField(guid9, guid11);
				DalDataAccess.FillCustomFieldData(rscData, row3, flag3 ? dataedit.GetLookupTableFullValue(guid9, guid11, (Guid)row3["CODE_VALUE"]) : null, dataedit.IsMultiValueCustomField(guid9, guid11));
				rscData.CopyCustomFieldValuesTo(projNode.CustomFieldValues);
			}
		}
	}

	public static string GetTimephasedSummary(string template, IAssnData assnDetails, RscConst.RscType resType, int minsPerDay, PJContext pjContext)
	{
		TextConverter textConverter = new TextConverter(pjContext);
		textConverter.MinutesPerDay = minsPerDay;
		string text = string.Empty;
		string text2 = string.Empty;
		switch (resType)
		{
		case RscConst.RscType.s_rid_work:
			text = textConverter.ToString(ConversionType.Work, 3, assnDetails.wrkActual);
			text2 = textConverter.ToString(ConversionType.Work, 3, assnDetails.wrkTotal);
			break;
		case RscConst.RscType.s_rid_cost:
			text = textConverter.ToString(ConversionType.Cost, assnDetails.costActual);
			text2 = textConverter.ToString(ConversionType.Cost, assnDetails.costTotal);
			break;
		case RscConst.RscType.s_rid_material:
			text = textConverter.ToString(ConversionType.Work, 9, assnDetails.wrkActual);
			text2 = textConverter.ToString(ConversionType.Work, 9, assnDetails.wrkTotal);
			break;
		}
		string text3 = textConverter.ToString(ConversionType.Percent, assnDetails.pctWrkComplete);
		return PJUtility.FormatString(template, text, text2, text3);
	}
}
