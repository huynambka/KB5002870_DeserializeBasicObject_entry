using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class StatusApprovalGridDataAccess : DalDataAccess
{
	private Dictionary<Guid, Dictionary<Guid, List<Guid>>> m_taskAssignments = new Dictionary<Guid, Dictionary<Guid, List<Guid>>>();

	private Dictionary<Guid, Dictionary<Guid, List<Guid>>> m_resourceAssignments = new Dictionary<Guid, Dictionary<Guid, List<Guid>>>();

	private Dictionary<Guid, DataRow> m_enterpriseCalendars = new Dictionary<Guid, DataRow>();

	private Dictionary<Guid, DataRow> m_projects = new Dictionary<Guid, DataRow>();

	private Dictionary<Guid, ProjDataRow> m_enterpriseResources = new Dictionary<Guid, ProjDataRow>();

	private Dictionary<Guid, Dictionary<Guid, ProjDataRow>> m_assignments = new Dictionary<Guid, Dictionary<Guid, ProjDataRow>>();

	private Dictionary<Guid, Dictionary<Guid, ProjDataRow>> m_tasks = new Dictionary<Guid, Dictionary<Guid, ProjDataRow>>();

	public StatusApprovalGridDataAccess(IPlatformContext context, StatusApprovalDataSet dataSet)
		: base(context.Dal, DataStoreEnum.PublishedStore)
	{
		int count = dataSet.StatusApprovals.Rows.Count;
		HashSet<Guid> taskGuids = new HashSet<Guid>();
		HashSet<Guid> hashSet = new HashSet<Guid>();
		HashSet<Guid> hashSet2 = new HashSet<Guid>();
		HashSet<Guid> hashSet3 = new HashSet<Guid>();
		for (int i = 0; i < count; i++)
		{
			StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = dataSet.StatusApprovals[i];
			if (statusApprovalsRow.IS_ASSN)
			{
				hashSet.Add(statusApprovalsRow.PROJ_UID);
				hashSet3.Add(statusApprovalsRow.ASSN_UID);
				hashSet2.Add(statusApprovalsRow.RES_UID);
			}
		}
		LoadData(context, taskGuids, hashSet, hashSet2, hashSet3);
	}

	public StatusApprovalGridDataAccess(IPlatformContext context, HashSet<Guid> taskGuids, HashSet<Guid> projectGuids, HashSet<Guid> resourceGuids, HashSet<Guid> assignmentGuids)
		: base(context.Dal, DataStoreEnum.PublishedStore)
	{
		LoadData(context, taskGuids, projectGuids, resourceGuids, assignmentGuids);
	}

	private void LoadData(IPlatformContext context, HashSet<Guid> taskGuids, HashSet<Guid> projectGuids, HashSet<Guid> resourceGuids, HashSet<Guid> assignmentGuids)
	{
		DataSet dataSet = context.Dal.Operational.Statusing.ReadApprovalGridData(resourceGuids, projectGuids, assignmentGuids);
		if (dataSet != null && dataSet.Tables.Count == 4)
		{
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				m_projects[(Guid)row["PROJ_UID"]] = row;
			}
			foreach (DataRow row2 in dataSet.Tables[1].Rows)
			{
				ProjDataRow value = new ProjDataRow(row2);
				m_enterpriseResources[(Guid)row2["RES_UID"]] = value;
			}
			foreach (DataRow row3 in dataSet.Tables[2].Rows)
			{
				m_enterpriseCalendars[(Guid)row3["CAL_UID"]] = row3;
			}
			foreach (DataRow row4 in dataSet.Tables[3].Rows)
			{
				ProjDataRow value2 = new ProjDataRow(row4);
				Guid key = (Guid)row4["PROJ_UID"];
				if (!m_assignments.TryGetValue(key, out var value3))
				{
					value3 = (m_assignments[key] = new Dictionary<Guid, ProjDataRow>());
				}
				Guid guid = (Guid)row4["ASSN_UID"];
				value3[guid] = value2;
				Guid guid2 = (Guid)row4["TASK_UID"];
				taskGuids.Add(guid2);
				if (!m_taskAssignments.TryGetValue(key, out var value4))
				{
					value4 = (m_taskAssignments[key] = new Dictionary<Guid, List<Guid>>());
				}
				if (!value4.TryGetValue(guid2, out var value5))
				{
					value5 = (value4[guid2] = new List<Guid>());
				}
				value5.Add(guid);
				Guid key2 = (Guid)row4["RES_UID"];
				if (!m_resourceAssignments.TryGetValue(key, out var value6))
				{
					value6 = (m_resourceAssignments[key] = new Dictionary<Guid, List<Guid>>());
				}
				if (!value6.TryGetValue(key2, out var value7))
				{
					value7 = (value6[key2] = new List<Guid>());
				}
				value7.Add(guid);
			}
		}
		DataSet dataSet2 = context.Dal.Operational.Statusing.ReadTasksForApprovalGrid(taskGuids);
		if (dataSet2 == null || dataSet2.Tables == null || dataSet2.Tables.Count <= 0 || dataSet2.Tables[0] == null || dataSet2.Tables[0].Rows == null)
		{
			return;
		}
		foreach (DataRow row5 in dataSet2.Tables[0].Rows)
		{
			ProjDataRow value8 = new ProjDataRow(row5);
			Guid key3 = (Guid)row5["PROJ_UID"];
			if (!m_tasks.TryGetValue(key3, out var value9))
			{
				value9 = (m_tasks[key3] = new Dictionary<Guid, ProjDataRow>());
			}
			Guid key4 = (Guid)row5["TASK_UID"];
			value9[key4] = value8;
		}
	}

	public override Guid[] GetAllAssnForRsc(Guid docGuid, Guid guidRsc)
	{
		if (!m_resourceAssignments.TryGetValue(docGuid, out var value) || !value.TryGetValue(guidRsc, out var value2))
		{
			return null;
		}
		return value2.ToArray();
	}

	public override Guid[] GetAllAssnForTask(Guid docGuid, Guid guidTask)
	{
		if (!m_taskAssignments.TryGetValue(docGuid, out var value) || !value.TryGetValue(guidTask, out var value2))
		{
			return null;
		}
		return value2.ToArray();
	}

	public override IAssnData GetDataForAssignment(Guid docGuid, Guid guidAssn)
	{
		if (m_assignments.TryGetValue(docGuid, out var value) && value.TryGetValue(guidAssn, out var value2))
		{
			IAssnData assnData = new AssnData();
			DalDataAccess.FillAssignmentData(assnData, guidAssn, docGuid, value2, getSRA: false, useSavedStore: true);
			return assnData;
		}
		return base.GetDataForAssignment(docGuid, guidAssn);
	}

	public override ICalData GetDataForEnterpriseCalendar(Guid guidCal)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (m_enterpriseCalendars.TryGetValue(guidCal, out var value))
		{
			ICalData calData = NewCalData();
			calData.calGuid = (Guid)value["CAL_UID"];
			string calendarName = (value.IsNull("CAL_NAME") ? "" : ((string)value["CAL_NAME"]));
			ByteArray binaryCalendarInformation = (value.IsNull("CAL_INFO") ? ((ByteArray)null) : new ByteArray((byte[])value["CAL_INFO"]));
			Guid baseCalendarGuid = (value.IsNull("CAL_BASE_UID") ? Guid.Empty : ((Guid)value["CAL_BASE_UID"]));
			bool flag = (bool)value["CAL_IS_BASE_CAL"];
			ProjectErrorInformation errorInformation = null;
			DalDataAccess.FillCalendarInfo(calData, binaryCalendarInformation, calendarName, ref errorInformation);
			calData.fIsBase = flag;
			calData.fIsResCal = !flag;
			if (!flag)
			{
				calData.calInfo.BaseCalendarGuid = baseCalendarGuid;
			}
			return calData;
		}
		return base.GetDataForEnterpriseCalendar(guidCal);
	}

	public override IRscData GetDataForEnterpriseResource(Guid guidRsc)
	{
		if (m_enterpriseResources.TryGetValue(guidRsc, out var value))
		{
			IRscData rscData = new RscData();
			DalDataAccess.FillEnterpriseResourceData(rscData, guidRsc, value);
			return rscData;
		}
		return base.GetDataForEnterpriseResource(guidRsc);
	}

	public override ITaskData GetDataForTask(Guid docGuid, Guid guidTask)
	{
		if (m_tasks.TryGetValue(docGuid, out var value) && value.TryGetValue(guidTask, out var value2))
		{
			ITaskData taskData = new TaskData();
			DalDataAccess.FillTaskData(taskData, guidTask, value2);
			return taskData;
		}
		return base.GetDataForTask(docGuid, guidTask);
	}

	public override IProjData GetProjData(Guid docGuid)
	{
		if (m_projects.TryGetValue(docGuid, out var value))
		{
			IProjData projData = new ProjData();
			DalDataAccess.FillProjData(projData, docGuid, value);
			return projData;
		}
		return base.GetProjData(docGuid);
	}
}
