using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectMain : BusinessObject, IDisposable
{
	internal enum EntitySqlFilter
	{
		Project = 1,
		Task = 2,
		Resource = 4,
		Assignment = 8,
		Dependency = 16,
		ProjectCustomFields = 32,
		TaskCustomFields = 64,
		ResourceCustomFields = 128,
		AssignmentCustomFields = 256,
		AssignmentCore = 512,
		ProjectDefaults = 1024,
		AssignmentOwnerDefaults = 2048,
		AssignmentCustomFieldsNoRolldown = 4096,
		CustomFields = 480,
		All = 511,
		Defaults = 3072,
		Min = 1,
		Max = 8191
	}

	[Flags]
	internal enum SSPCalcMode
	{
		NoCalc = 0,
		Schedule = 1,
		CustomFieldFormula = 2,
		FullCalc = 3
	}

	internal enum ProjectLocks
	{
		None,
		New,
		CreateStub,
		StubCreated
	}

	internal class ExistenceData
	{
		internal Guid projectUid;

		internal string projectName;

		internal Hashtable entityUids;

		internal Hashtable taskRefUids;

		internal Hashtable resourceRefUids;

		internal Hashtable calendarRefUids;

		internal Hashtable taskDepRefUids;

		internal Hashtable deletedEntityUids;

		internal Hashtable deletedAssignmentUids;

		internal Hashtable customFieldsRefUids;

		internal Hashtable outlineSummaryTaskUids;

		internal Hashtable nonSummaryTaskUids;

		internal Hashtable newParentTaskUids;

		internal ExistenceData()
		{
			projectUid = Guid.Empty;
			projectName = string.Empty;
			entityUids = new Hashtable();
			taskRefUids = new Hashtable();
			resourceRefUids = new Hashtable();
			calendarRefUids = new Hashtable();
			taskDepRefUids = new Hashtable();
			deletedEntityUids = new Hashtable();
			deletedAssignmentUids = new Hashtable();
			outlineSummaryTaskUids = new Hashtable();
			customFieldsRefUids = new Hashtable();
			nonSummaryTaskUids = new Hashtable();
			newParentTaskUids = new Hashtable();
		}
	}

	private class OutlineNumberingData : IOutlineNumbering
	{
		private ProjectDataSet.TaskDataTable _taskTable;

		public int Count => _taskTable.Rows.Count;

		public OutlineNumberingData(ProjectDataSet.TaskDataTable taskTable)
		{
			_taskTable = taskTable;
		}

		public Guid Current(int i)
		{
			return (Guid)_taskTable.Rows[i]["TASK_UID"];
		}

		public Guid Parent(int i)
		{
			if (_taskTable.Rows[i]["TASK_PARENT_UID"] != DBNull.Value)
			{
				return (Guid)_taskTable.Rows[i]["TASK_PARENT_UID"];
			}
			return (Guid)_taskTable.Rows[i]["TASK_UID"];
		}
	}

	private class CalendarUpdater : ICalendarUpdater
	{
		private SchedulingDataAccess m_dataAccess;

		private SvrDoc m_svrDoc;

		private Guid m_projUid;

		private SchedulingDalDataAccess m_dal;

		private CalendarUpdatesDataSet m_calToUpdDs;

		public CalendarUpdater(Guid projUid, SchedulingDataAccess dataAccess, SchedulingDalDataAccess dal, CalendarUpdatesDataSet calToUpdDs)
		{
			m_dataAccess = dataAccess;
			m_projUid = projUid;
			m_dal = dal;
			m_calToUpdDs = calToUpdDs;
		}

		public void UpdateCalendars()
		{
			List<Guid> list = new List<Guid>();
			foreach (IRscData item in (IEnumerable)((SchedulingEngineData)m_dataAccess).Resources)
			{
				if (item != null && item.isEnt)
				{
					list.Add(item.rscGuid);
				}
			}
			m_dal.ForceLoadEnterpriseEntities(list, m_calToUpdDs);
			Microsoft.Office.Project.SvrDataEdit.SvrDataEdit svrDataEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(m_dataAccess);
			m_svrDoc = svrDataEdit.InitSvrEditForDoc(m_projUid) as SvrDoc;
		}

		public AssnCntr GetUpdatedAssnCntr()
		{
			return m_svrDoc.GetAssnCntr();
		}

		public TaskCntr GetUpdatedTaskCntr()
		{
			return m_svrDoc.GetTaskCntr();
		}

		internal SvrDoc GetUpdatedSvrDoc()
		{
			return m_svrDoc;
		}
	}

	private ExistenceData _existenceData;

	private SchedulingData _schedulingData;

	private ProjectDataSet _projectData;

	private ProjectDataSet _formulaCalcedData;

	private bool _hasWbsChanged;

	public static readonly Guid ScratchGuid = new Guid("A0CB8B77-2A8C-436D-0000-0000000000FF");

	public static readonly Guid UnassignedGuid = new Guid("A0CB8B78-2A8C-436D-0000-0000000000FF");

	public static readonly Guid UnknownGuid = new Guid("A0CB8B79-2A8C-436D-0000-0000000000FF");

	public static readonly Guid CalDefaultGuid = new Guid("A0CB8B7A-2A8C-436D-0000-0000000000FF");

	public static readonly Guid SummaryRowGuid = new Guid("A0CB8B7E-2A8C-436D-0000-0000000000FF");

	private Security _securityWorkerObject;

	private bool _disposed;

	public ExistenceData Existence
	{
		get
		{
			return _existenceData;
		}
		set
		{
			_existenceData = value;
		}
	}

	public SchedulingData SchedulingData
	{
		get
		{
			return _schedulingData;
		}
		set
		{
			_schedulingData = value;
		}
	}

	public IPlatformContext Context => _context;

	public ProjectDataSet ProjectData => _projectData;

	public ProjectDataSet FormulaCalcedData
	{
		get
		{
			return _formulaCalcedData;
		}
		set
		{
			_formulaCalcedData = value;
		}
	}

	public bool HasWbsChanged
	{
		get
		{
			return _hasWbsChanged;
		}
		set
		{
			_hasWbsChanged = value;
		}
	}

	public static bool IsDummyGuid(Guid guid)
	{
		if (!(guid == ScratchGuid) && !(guid == UnassignedGuid))
		{
			return guid == UnknownGuid;
		}
		return true;
	}

	public ProjectMain(IPlatformContext context)
		: base(context)
	{
	}

	public Security GetSecurityWorkerObject()
	{
		if (_securityWorkerObject == null)
		{
			_securityWorkerObject = new Security(_context);
		}
		return _securityWorkerObject;
	}

	public static void CheckinProject(IPlatformContext context, Guid resGuid, Guid projGuid, Guid sessionGuid, bool force, DataStoreEnum store)
	{
		context.Error.SendTraceTag(947091574u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, string.Format("Start {2} checkin of project '{0}' by resource '{1}' to store '{3}'.", projGuid, resGuid, force ? "force" : "", Enum.Format(typeof(DataStoreEnum), store, "G")));
		ProjectDal project = context.Dal.Working.Project;
		if (DataStoreEnum.PublishedStore == store)
		{
			project = context.Dal.Operational.Project;
		}
		DataSet dataSet = project.CheckinProject(projGuid, sessionGuid, resGuid, force);
		AuditLogger.LogAudit(context, (SharePointAuditOperation)(force ? 217 : 213), (ProjectEntity)13);
		if (dataSet != null && dataSet.Tables != null && 0 < dataSet.Tables.Count)
		{
			DataTable dataTable = dataSet.Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				context.Error.AddGeneralErrorTag(913060467u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
				return;
			}
			DataRow dataRow = dataTable.Rows[0];
			if (dataRow.IsNull("PROJ_CHECKOUTBY"))
			{
				context.Error.AddGeneralErrorTag(913060468u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICONotCheckedOut.ToString(), PSErrorID.CICONotCheckedOut);
				return;
			}
			Guid guid = (Guid)dataRow["PROJ_CHECKOUTBY"];
			if (guid != resGuid)
			{
				context.Error.AddGeneralErrorTag(913060469u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutToOtherUser.ToString(), PSErrorID.CICOCheckedOutToOtherUser);
			}
			else
			{
				context.Error.AddGeneralErrorTag(913060470u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutInOtherSession.ToString(), PSErrorID.CICOCheckedOutInOtherSession);
			}
		}
		else
		{
			if (store == DataStoreEnum.WorkingStore)
			{
				context.Dal.Working.Project.DeletePDPQueueJobUids(projGuid);
			}
			else
			{
				context.Error.SendTraceTag(879652971u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Performing project checkin operation for Published store for project '{0}'. Checkin should only happen in Draft store.", projGuid);
			}
			context.Error.SendTraceTag(947091575u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, string.Format("End {2} checkin of project '{0}' by resource '{1}' to store '{3}'.", projGuid, resGuid, force ? "force" : "", Enum.Format(typeof(DataStoreEnum), store, "G")));
		}
	}

	internal static void CheckoutProject(IPlatformContext context, Guid resGuid, Guid projGuid, Guid sessionGuid, string sessionDescription, DataStoreEnum store)
	{
		context.Error.SendTraceTag(845312818u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, string.Format("Start checkout of project '{0}' by resource '{1}' to store '{2}'.", projGuid, resGuid, Enum.Format(typeof(DataStoreEnum), store, "G")));
		ProjectDal project = context.Dal.Working.Project;
		if (DataStoreEnum.PublishedStore == store)
		{
			project = context.Dal.Operational.Project;
		}
		DataSet dataSet = null;
		dataSet = project.CheckoutProject(projGuid, sessionGuid, sessionDescription, resGuid);
		if (dataSet != null && dataSet.Tables != null && 0 < dataSet.Tables.Count)
		{
			DataTable dataTable = dataSet.Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				context.Error.AddGeneralErrorTag(913060471u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
				return;
			}
			DataRow dataRow = dataTable.Rows[0];
			Guid guid = (Guid)dataRow["PROJ_CHECKOUTBY"];
			Guid guid2 = (Guid)dataRow["PROJ_SESSION_UID"];
			if (guid != resGuid)
			{
				context.Error.AddGeneralErrorTag(913060472u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutToOtherUser.ToString(), PSErrorID.CICOCheckedOutToOtherUser);
				return;
			}
			if (guid2 != sessionGuid)
			{
				context.Error.AddGeneralErrorTag(913060473u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutInOtherSession.ToString(), PSErrorID.CICOCheckedOutInOtherSession);
				return;
			}
			context.Error.AddGeneralErrorTag(913060474u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOAlreadyCheckedOutInSameSession.ToString(), PSErrorID.CICOAlreadyCheckedOutInSameSession);
			context.Error.SendTraceTag(4796997u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "Error is: {0}. ", PSErrorID.CICOAlreadyCheckedOutInSameSession.ToString());
		}
		else
		{
			project.ClearCachedProjectData();
			context.Error.SendTraceTag(845312819u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, string.Format("End checkout of project '{0}' by resource '{1}' to store '{2}'.", projGuid, resGuid, Enum.Format(typeof(DataStoreEnum), store, "G")));
			AuditLogger.LogAudit(context, (SharePointAuditOperation)214, (ProjectEntity)13);
		}
	}

	internal static void VerifyProjectCheckedOut(IPlatformContext context, Guid resGuid, Guid projGuid, Guid sessionGuid, DataStoreEnum store, bool ignoreUser, bool ignoreSession)
	{
		ProjectDal project = context.Dal.Working.Project;
		if (DataStoreEnum.PublishedStore == store)
		{
			project = context.Dal.Operational.Project;
		}
		ProjectCheckedOutDataSet projectCheckedOutDataSet = project.VerifyProjectCheckedOut(projGuid);
		if (projectCheckedOutDataSet.CheckedOut.Count == 0)
		{
			context.Error.AddGeneralErrorTag(913060656u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
			return;
		}
		ProjectCheckedOutDataSet.CheckedOutRow checkedOutRow = projectCheckedOutDataSet.CheckedOut[0];
		if (checkedOutRow.IsPROJ_CHECKOUTBYNull())
		{
			context.Error.AddGeneralErrorTag(913060657u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICONotCheckedOut.ToString(), PSErrorID.CICONotCheckedOut);
		}
		else
		{
			if (ignoreUser)
			{
				return;
			}
			if (checkedOutRow.PROJ_CHECKOUTBY != resGuid)
			{
				context.Error.AddGeneralErrorTag(913060658u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutToOtherUser.ToString(), PSErrorID.CICOCheckedOutToOtherUser);
			}
			else if (!ignoreSession)
			{
				if (checkedOutRow.IsPROJ_SESSION_UIDNull())
				{
					context.Error.AddGeneralErrorTag(913060659u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICONotCheckedOut.ToString(), PSErrorID.CICONotCheckedOut);
				}
				else if (checkedOutRow.PROJ_SESSION_UID != sessionGuid)
				{
					context.Error.AddGeneralErrorTag(913060660u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutInOtherSession.ToString(), PSErrorID.CICOCheckedOutInOtherSession);
				}
			}
		}
	}

	internal static void VerifyProjectCheckedOut(IPlatformContext context, Guid resGuid, Guid projGuid, DataStoreEnum store)
	{
		VerifyProjectCheckedOut(context, resGuid, projGuid, store, addErr: true);
	}

	internal static bool IsProjectCheckedOut(IPlatformContext context, Guid projGuid, DataStoreEnum store)
	{
		return VerifyProjectCheckedOut(context, null, projGuid, store, addErr: false);
	}

	internal static bool VerifyProjectCheckedOut(IPlatformContext context, Guid? resGuid, Guid projGuid, DataStoreEnum store, bool addErr)
	{
		Guid sessionUid;
		return VerifyProjectCheckedOut(context, resGuid, projGuid, store, addErr, out sessionUid);
	}

	internal static bool VerifyProjectCheckedOut(IPlatformContext context, Guid? resGuid, Guid projGuid, DataStoreEnum store, bool addErr, out Guid sessionUid)
	{
		ProjectDal project = context.Dal.Working.Project;
		if (DataStoreEnum.PublishedStore == store)
		{
			project = context.Dal.Operational.Project;
		}
		DataSet dataSet = project.VerifyProjectCheckedOut(projGuid);
		DataTable dataTable = dataSet.Tables[0];
		sessionUid = Guid.Empty;
		if (dataTable.Rows.Count == 0)
		{
			if (addErr)
			{
				context.Error.AddGeneralErrorTag(913060661u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectDoesNotExist.ToString(), PSErrorID.ProjectDoesNotExist, projGuid);
			}
			return false;
		}
		DataRow dataRow = dataTable.Rows[0];
		if (dataRow.IsNull("PROJ_CHECKOUTBY"))
		{
			if (addErr)
			{
				context.Error.AddGeneralErrorTag(913060662u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICONotCheckedOut.ToString(), PSErrorID.CICONotCheckedOut);
			}
			return false;
		}
		Guid guid = (Guid)dataRow["PROJ_CHECKOUTBY"];
		if (resGuid.HasValue && guid != resGuid.Value)
		{
			if (addErr)
			{
				context.Error.AddGeneralErrorTag(913060663u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.CICOCheckedOutToOtherUser.ToString(), PSErrorID.CICOCheckedOutToOtherUser);
			}
			return true;
		}
		if (!dataRow.IsNull("PROJ_SESSION_UID"))
		{
			sessionUid = (Guid)dataRow["PROJ_SESSION_UID"];
		}
		return true;
	}

	internal static object PropertyGetValue(int type, Dictionary<Guid, Dictionary<int, DataRow>>[] guidPropertyMapping, Guid nodeUid, int fieldUid)
	{
		if (!guidPropertyMapping[type].ContainsKey(nodeUid) || !guidPropertyMapping[type][nodeUid].ContainsKey(fieldUid))
		{
			return null;
		}
		return PropertyGetValue(guidPropertyMapping[type][nodeUid][fieldUid]);
	}

	internal static object PropertyGetValue(DataRow propertyRow)
	{
		if (propertyRow["CODE_VALUE"] != DBNull.Value)
		{
			return null;
		}
		object result = null;
		switch ((CustomField.Type)(byte)propertyRow["FIELD_TYPE_ENUM"])
		{
		case CustomField.Type.TEXT:
			result = propertyRow["TEXT_VALUE"];
			break;
		case CustomField.Type.NUMBER:
			result = propertyRow["NUM_VALUE"];
			break;
		case CustomField.Type.COST:
			result = propertyRow.Field<decimal?>("NUM_VALUE") / (decimal?)100m;
			break;
		case CustomField.Type.DURATION:
			result = propertyRow.Field<int?>("DUR_VALUE") / 10;
			break;
		case CustomField.Type.FLAG:
			result = propertyRow["FLAG_VALUE"];
			break;
		case CustomField.Type.DATE:
			result = propertyRow.Field<DateTime?>("DATE_VALUE");
			break;
		}
		return result;
	}

	internal static bool GetBudgetStateFromResType(Microsoft.Office.Project.Server.Library.Resource.Type resType)
	{
		switch (resType)
		{
		case Microsoft.Office.Project.Server.Library.Resource.Type.IS_NONBUDGET_TYPE_MAXIMUM:
		case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetCostResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetMaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetWorkResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetCostResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetMaterialResource:
			return true;
		default:
			return false;
		}
	}

	internal static ResourceType GetSchedulingEngineResType(Microsoft.Office.Project.Server.Library.Resource.Type resType)
	{
		switch (resType)
		{
		case Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.CAN_LOG_IN_MAXIMUM:
		case Microsoft.Office.Project.Server.Library.Resource.Type.IS_NONBUDGET_TYPE_MAXIMUM:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetWorkResource:
			return (ResourceType)0;
		case Microsoft.Office.Project.Server.Library.Resource.Type.MaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericMaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetMaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetMaterialResource:
			return (ResourceType)1;
		case Microsoft.Office.Project.Server.Library.Resource.Type.CostResources:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericCostResources:
		case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetCostResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetCostResource:
			return (ResourceType)2;
		default:
			return (ResourceType)0;
		}
	}

	public static Guid SafeGetUid(DataRow row, string column)
	{
		if (row.RowState == DataRowState.Deleted)
		{
			return (Guid)row[column, DataRowVersion.Original];
		}
		return (Guid)row[column];
	}

	internal static Guid GetProjectUid(ProjectDataSet dataset)
	{
		Guid result = Guid.Empty;
		if (dataset != null)
		{
			if (dataset.Tables.Count > 0)
			{
				if (dataset.Project != null && dataset.Project.Count != 0)
				{
					result = dataset.Project[0].PROJ_UID;
				}
				else
				{
					foreach (DataTable table in dataset.Tables)
					{
						if (table.Rows.Count != 0)
						{
							result = SafeGetUid(table.Rows[0], "PROJ_UID");
							break;
						}
					}
				}
			}
			else
			{
				result = PSUtility.NewSequentialUid();
			}
		}
		return result;
	}

	internal static string GetProjectName(ProjectDataSet projectDataSet, Guid projectUid)
	{
		string text = null;
		if (projectDataSet != null && projectDataSet.Project != null && projectDataSet.Project.Count > 0 && !projectDataSet.Project[0].IsPROJ_NAMENull())
		{
			text = projectDataSet.Project[0].PROJ_NAME;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = projectUid.ToString(string.Empty, CultureInfo.InvariantCulture);
		}
		return text;
	}

	internal static bool HasData(IPlatformContext context, ProjectDataSet dataset)
	{
		if (dataset == null)
		{
			context.Error.AddGeneralErrorTag(926364001u, ULSCat.msoulscat_PS_ProjectOperations, "Null parameter", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		bool flag = false;
		foreach (DataTable table in dataset.Tables)
		{
			if (table.Rows.Count != 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		return true;
	}

	internal static bool ValidGuid(IPlatformContext context, Guid projectUid)
	{
		if (projectUid == Guid.Empty)
		{
			context.Error.AddGeneralErrorTag(926364002u, ULSCat.msoulscat_PS_ProjectOperations, "Empty project GUID", PSErrorID.ProjectIDInvalid);
			return false;
		}
		return true;
	}

	internal static void SetOutlineNumbers(ProjectDataSet dataset)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SetOutlineNumbers");
		try
		{
			Dictionary<Guid, string> dictionary = OutlineNumbers.CreateOutlineNumbers(new OutlineNumberingData(dataset.Task), 0);
			ProjectDataSet.TaskDataTable task = dataset.Task;
			task.Columns["TASK_OUTLINE_NUM"].ReadOnly = false;
			for (int i = 0; i < task.Rows.Count; i++)
			{
				task[i]["TASK_OUTLINE_NUM"] = dictionary[task[i].TASK_UID];
			}
			task.Columns["TASK_OUTLINE_NUM"].ReadOnly = true;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void SyncFreeFormFields(ProjectDataSet dataset)
	{
		ProjectDataSet.TaskDataTable task = dataset.Task;
		if (task == null || task.Rows.Count == 0 || !task.Columns.Contains("TASK_IS_MANUAL"))
		{
			return;
		}
		bool readOnly = task.Columns["TASK_SCHED_START"].ReadOnly;
		if (readOnly)
		{
			task.Columns["TASK_SCHED_START"].ReadOnly = false;
		}
		bool readOnly2 = task.Columns["TASK_SCHED_FINISH"].ReadOnly;
		if (readOnly2)
		{
			task.Columns["TASK_SCHED_FINISH"].ReadOnly = false;
		}
		for (int i = 0; i < task.Rows.Count; i++)
		{
			ProjectDataSet.TaskRow taskRow = task[i];
			if (!taskRow.TASK_IS_MANUAL)
			{
				if (taskRow.IsTASK_SCHED_STARTNull())
				{
					taskRow.SetTASK_START_DATENull();
				}
				else
				{
					taskRow.TASK_START_DATE = taskRow.TASK_SCHED_START;
				}
				if (taskRow.IsTASK_SCHED_FINISHNull())
				{
					taskRow.SetTASK_FINISH_DATENull();
				}
				else
				{
					taskRow.TASK_FINISH_DATE = taskRow.TASK_SCHED_FINISH;
				}
				if (taskRow.IsTASK_SCHED_DURNull())
				{
					taskRow.SetTASK_DURNull();
				}
				else
				{
					taskRow.TASK_DUR = taskRow.TASK_SCHED_DUR;
				}
				taskRow.SetTASK_START_TXTNull();
				taskRow.SetTASK_FINISH_TXTNull();
				taskRow.SetTASK_DUR_TXTNull();
			}
		}
		if (readOnly)
		{
			task.Columns["TASK_SCHED_START"].ReadOnly = true;
		}
		if (readOnly2)
		{
			task.Columns["TASK_SCHED_FINISH"].ReadOnly = true;
		}
	}

	internal static void AddLocalCustomFieldDefinitions(ProjectDataSet projectDataSet, DAL.StoreDal dal, IPlatformContext context)
	{
		Guid guid = (from r in projectDataSet.Project.AsEnumerable()
			select r.Field<Guid>("PROJ_UID")).FirstOrDefault();
		if (guid == Guid.Empty)
		{
			throw new InvalidOperationException("Cannot retrieve project level custom field information without a valid Project row in the data set");
		}
		ISqlBatchRequest sqlBatchRequest = context.Dal.GetSqlBatchRequest("Read Custom Field Definitions For Project");
		BatchResultForQuery<CustomFieldDataSet> batchResultForQuery = dal.Project.ReadProjectLocalCustomFieldDefinitions(sqlBatchRequest, guid);
		BatchResultForQuery<LookupTableDataSet> batchResultForQuery2 = dal.Project.ReadProjectLookupTablesSimpleByUids(sqlBatchRequest, null, guid.ToString(), null);
		sqlBatchRequest.ProcessRequests();
		projectDataSet.Merge(batchResultForQuery.DataSet);
		projectDataSet.Merge(batchResultForQuery2.DataSet);
	}

	public static void ValidateReadOnlyColumns(IPlatformContext context, ProjectDataSet dataset, bool fClearColumns, bool fNew)
	{
		ValidateReadOnlyColumns(context, dataset.Project, new ProjectDataSet.ProjectDataTable(), fClearColumns, fNew);
		ValidateReadOnlyColumns(context, dataset.Task, new ProjectDataSet.TaskDataTable(), fClearColumns, fNew);
		ValidateReadOnlyColumns(context, dataset.Assignment, new ProjectDataSet.AssignmentDataTable(), fClearColumns, fNew);
		ValidateReadOnlyColumns(context, dataset.ProjectResource, new ProjectDataSet.ProjectResourceDataTable(), fClearColumns, fNew);
	}

	internal static void ValidateReadOnlyColumns(IPlatformContext context, DataTable tableToValidate, DataTable tablePattern, bool fClearColumns, bool fNew)
	{
		ArrayList arrayList = new ArrayList();
		if (tableToValidate.Rows.Count == 0)
		{
			fClearColumns = false;
		}
		HashSet<string> hashSet = new HashSet<string>();
		hashSet.Add("TASK_SCHED_START");
		hashSet.Add("TASK_SCHED_FINISH");
		hashSet.Add("ENTERPRISE_PROJECT_TYPE_UID");
		hashSet.Add("ENTERPRISE_PROJECT_TYPE_NAME");
		hashSet.Add("TASK_COMPLETE_THROUGH");
		hashSet.Add("PROJ_IS_TASK_LIST");
		hashSet.Add("PROJ_WINPROJ_VERSION_NUMBER");
		HashSet<string> hashSet2 = hashSet;
		foreach (DataColumn column in tablePattern.Columns)
		{
			if (!column.ReadOnly)
			{
				continue;
			}
			DataColumn dataColumn2 = tableToValidate.Columns[column.ColumnName];
			if (dataColumn2 == null)
			{
				continue;
			}
			if (dataColumn2.ReadOnly)
			{
				if (fClearColumns)
				{
					arrayList.Add(dataColumn2);
				}
			}
			else
			{
				if (hashSet2.Contains(column.ColumnName))
				{
					continue;
				}
				bool flag = true;
				if (tableToValidate.Rows.Count > 0)
				{
					foreach (DataRow row in tableToValidate.Rows)
					{
						if (row[column.ColumnName] != DBNull.Value)
						{
							flag = false;
							break;
						}
					}
				}
				if (!flag)
				{
					context.Error.AddGeneralErrorTag(930112356u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Validation", PSErrorID.ProjectColumnNotReadOnly, tablePattern.TableName, column.ColumnName);
					fClearColumns = false;
				}
			}
		}
		if (!fClearColumns || arrayList.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < arrayList.Count; i++)
		{
			((DataColumn)arrayList[i]).ReadOnly = false;
		}
		foreach (DataRow row2 in tableToValidate.Rows)
		{
			if (row2.RowState != DataRowState.Added && row2.RowState != DataRowState.Modified)
			{
				continue;
			}
			for (int i = 0; i < arrayList.Count; i++)
			{
				DataColumn dataColumn3 = (DataColumn)arrayList[i];
				if (!fNew || !("TASK_IS_NULL" == dataColumn3.ColumnName))
				{
					row2[dataColumn3] = DBNull.Value;
				}
			}
		}
		for (int i = 0; i < arrayList.Count; i++)
		{
			((DataColumn)arrayList[i]).ReadOnly = true;
		}
	}

	internal static void SetLocalIDs(ProjectDataSet dataset)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SetLocalIDs");
		try
		{
			ProjectDataSet.ProjectResourceDataTable projectResource = dataset.ProjectResource;
			projectResource.Columns["RES_ID"].ReadOnly = false;
			for (int i = 0; i < projectResource.Rows.Count; i++)
			{
				projectResource[i]["RES_ID"] = i;
			}
			projectResource.Columns["RES_ID"].ReadOnly = true;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static ProjectDataSet GetDeltaFromDataset(ProjectDataSet dataset, IPlatformContext context, bool nullOutReadonly)
	{
		ProjectDataSet projectDataSet = (ProjectDataSet)dataset.GetChanges();
		if (projectDataSet == null)
		{
			projectDataSet = new ProjectDataSet();
		}
		else
		{
			if (nullOutReadonly)
			{
				NullOutReadonly(projectDataSet);
			}
			DataTable assignmentCustomFields = projectDataSet.AssignmentCustomFields;
			if (assignmentCustomFields != null && assignmentCustomFields.Rows.Count > 0)
			{
				for (int i = 0; i < assignmentCustomFields.Rows.Count; i++)
				{
					DataRow dataRow = assignmentCustomFields.Rows[i];
					if (dataRow.RowState == DataRowState.Modified && (int)dataRow["INHERITED"] == 1)
					{
						dataRow.AcceptChanges();
						dataRow.SetAdded();
					}
				}
			}
		}
		return projectDataSet;
	}

	private Dictionary<Guid, bool> GetSummaryTasks(DataSet results)
	{
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		DataTable dataTable = results.Tables[0];
		if (dataTable != null)
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				dictionary[(Guid)dataTable.Rows[i]["TASK_UID"]] = true;
			}
		}
		foreach (Guid key in _existenceData.taskRefUids.Keys)
		{
			if (_existenceData.entityUids.ContainsKey(key))
			{
				ProjectDataSet.TaskRow taskRow = (ProjectDataSet.TaskRow)_existenceData.entityUids[key];
				if (!taskRow.IsTASK_IS_SUMMARYNull() && taskRow.TASK_IS_SUMMARY)
				{
					dictionary[key] = true;
				}
			}
		}
		return dictionary;
	}

	private Dictionary<Guid, Microsoft.Office.Project.Server.Library.Resource.Type> GetBudgetResources(DataSet results)
	{
		Dictionary<Guid, Microsoft.Office.Project.Server.Library.Resource.Type> dictionary = new Dictionary<Guid, Microsoft.Office.Project.Server.Library.Resource.Type>();
		DataTable dataTable = results.Tables[1];
		if (dataTable != null)
		{
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				Guid key = (Guid)dataTable.Rows[i]["RES_UID"];
				Microsoft.Office.Project.Server.Library.Resource.Type value = (Microsoft.Office.Project.Server.Library.Resource.Type)int.Parse(dataTable.Rows[i]["RES_TYPE"].ToString(), CultureInfo.InvariantCulture);
				dictionary[key] = value;
			}
		}
		foreach (Guid key2 in _existenceData.resourceRefUids.Keys)
		{
			if (_existenceData.entityUids.ContainsKey(key2))
			{
				ProjectDataSet.ProjectResourceRow projectResourceRow = (ProjectDataSet.ProjectResourceRow)_existenceData.entityUids[key2];
				if (!projectResourceRow.IsRES_TYPENull() && GetBudgetStateFromResType((Microsoft.Office.Project.Server.Library.Resource.Type)projectResourceRow.RES_TYPE))
				{
					dictionary[key2] = (Microsoft.Office.Project.Server.Library.Resource.Type)projectResourceRow.RES_TYPE;
				}
			}
		}
		return dictionary;
	}

	internal static void ConvertCosts(ProjectDataSet dataset, bool toInternal, bool convertCustomFields, IPlatformContext context, ViewConstants.ViewType viewType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ConvertCosts");
		try
		{
			ConversionTypeManager.ConvertCostColumns(dataset.Project, toInternal, EntityCollection.Entities.ProjectEntity, "MSP_PROJECTS");
			ConversionTypeManager.ConvertCostColumns(dataset.Task, toInternal, EntityCollection.Entities.TaskEntity, "MSP_TASKS");
			ConversionTypeManager.ConvertCostColumns(dataset.Task, toInternal, EntityCollection.Entities.TaskEntity, "MSP_TASK_BASELINES");
			ConversionTypeManager.ConvertCostColumns(dataset.ProjectResource, toInternal, EntityCollection.Entities.ResourceEntity, "MSP_PROJECT_RESOURCES");
			ConversionTypeManager.ConvertCostColumns(dataset.ProjectResource, toInternal, EntityCollection.Entities.ResourceEntity, "MSP_PROJECT_RESOURCE_BASELINES");
			ConversionTypeManager.ConvertCostColumns(dataset.Assignment, toInternal, EntityCollection.Entities.AssignmentEntity, "MSP_ASSIGNMENTS");
			ConversionTypeManager.ConvertCostColumns(dataset.Assignment, toInternal, EntityCollection.Entities.AssignmentEntity, "MSP_ASSIGNMENT_BASELINES");
			if (convertCustomFields)
			{
				ConversionTypeManager.ConvertCustomFieldCosts(dataset.ProjectCustomFields, toInternal);
				ConversionTypeManager.ConvertCustomFieldCosts(dataset.TaskCustomFields, toInternal);
				ConversionTypeManager.ConvertCustomFieldCosts(dataset.ProjectResourceCustomFields, toInternal);
				ConversionTypeManager.ConvertCustomFieldCosts(dataset.AssignmentCustomFields, toInternal);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void ConvertCosts(ProjectCenterDataSet dataset, bool toInternal, bool convertCustomFields, IPlatformContext context, ViewConstants.ViewType viewType)
	{
		ConversionTypeManager.ConvertCostColumns(dataset.ProjectSummaries, toInternal, context, viewType);
		if (convertCustomFields)
		{
			ConversionTypeManager.ConvertCustomFieldCosts(dataset.ProjectSummaryCustomFields, toInternal);
		}
	}

	internal void VerifyExternalTasks(Guid projectUid, ProjectDataSet dataset)
	{
		Hashtable projectExternalTasks = _context.Dal.Working.Project.GetProjectExternalTasks(projectUid);
		if (projectExternalTasks.Count == 0)
		{
			return;
		}
		ProjectDataSet.TaskDataTable task = dataset.Task;
		for (int i = 0; i < task.Rows.Count; i++)
		{
			ProjectDataSet.TaskRow taskRow = (ProjectDataSet.TaskRow)task.Rows[i];
			if ((taskRow.RowState == DataRowState.Added || taskRow.RowState == DataRowState.Modified) && projectExternalTasks.ContainsKey(taskRow.TASK_UID))
			{
				_context.Error.AddRowErrorTag(946105965u, ULSCat.msoulscat_PS_ProjectOperations, taskRow, PSErrorID.TaskCannotEditExternal);
			}
		}
	}

	internal void VerifySummaryTasksAndBudgetAssignments(ProjectDataSet dataset, Guid projectSummaryTaskGuid)
	{
		if (_existenceData.taskRefUids.Count == 0 && _existenceData.resourceRefUids.Count == 0)
		{
			return;
		}
		Guid projectUid = GetProjectUid(dataset);
		DAL dal = _context.Dal;
		DataSet results = dal.Working.Project.CheckForBudgetResourceAssignments(projectUid, _existenceData.taskRefUids.Keys.Cast<Guid>().ToSet(), _existenceData.resourceRefUids.Keys.Cast<Guid>().ToSet());
		Dictionary<Guid, bool> summaryTasks = GetSummaryTasks(results);
		Dictionary<Guid, Microsoft.Office.Project.Server.Library.Resource.Type> budgetResources = GetBudgetResources(results);
		ProjectDataSet.TaskDataTable task = dataset.Task;
		for (int i = 0; i < task.Rows.Count; i++)
		{
			ProjectDataSet.TaskRow taskRow = (ProjectDataSet.TaskRow)task.Rows[i];
			if ((taskRow.RowState != DataRowState.Added && taskRow.RowState != DataRowState.Modified) || (taskRow["AddPosition"] != DBNull.Value && (int)taskRow["AddPosition"] == 4) || !summaryTasks.ContainsKey(taskRow.TASK_UID) || taskRow.RowState != DataRowState.Modified || (!taskRow.IsTASK_IS_SUMMARYNull() && !taskRow.TASK_IS_SUMMARY))
			{
				continue;
			}
			foreach (string key in FieldLists.SummaryTaskReadOnly.Keys)
			{
				if (FieldHasNewValue(taskRow, key))
				{
					_context.Error.AddRowErrorTag(913060665u, ULSCat.msoulscat_PS_ProjectOperations, taskRow, PSErrorID.TaskCannotEditSummary);
					break;
				}
			}
		}
		ProjectDataSet.AssignmentDataTable assignment = dataset.Assignment;
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		DataSet assignmentsWithSummaryTasks = _context.Dal.Working.Project.GetAssignmentsWithSummaryTasks(GetProjectUid(dataset));
		if (assignmentsWithSummaryTasks != null && assignmentsWithSummaryTasks.Tables.Count == 1)
		{
			for (int j = 0; j < assignmentsWithSummaryTasks.Tables[0].Rows.Count; j++)
			{
				dictionary[(Guid)assignmentsWithSummaryTasks.Tables[0].Rows[j]["ASSN_UID"]] = true;
			}
		}
		for (int k = 0; k < assignment.Rows.Count; k++)
		{
			ProjectDataSet.AssignmentRow assignmentRow = (ProjectDataSet.AssignmentRow)assignment.Rows[k];
			bool flag = assignmentRow.TASK_UID == projectSummaryTaskGuid;
			bool flag2 = budgetResources.ContainsKey(assignmentRow.RES_UID);
			if ((flag && !flag2) || (!flag && flag2))
			{
				_context.Error.AddRowErrorTag(913733485u, ULSCat.msoulscat_PS_ProjectOperations, assignmentRow, PSErrorID.AssignmentInvalid);
			}
			if (flag2)
			{
				VerifyBudgetAssignment(assignmentRow, budgetResources[assignmentRow.RES_UID]);
			}
			else if (dictionary.ContainsKey(assignmentRow.ASSN_UID) || summaryTasks.ContainsKey(assignmentRow.TASK_UID))
			{
				_context.Error.AddRowErrorTag(913733486u, ULSCat.msoulscat_PS_ProjectOperations, assignment.Rows[k], PSErrorID.AssignmentCannotEditSummaryTask);
			}
		}
	}

	internal static object GetDefaultValueFromType(Type type)
	{
		if (!type.IsValueType)
		{
			return null;
		}
		return Activator.CreateInstance(type);
	}

	internal static bool FieldHasNewValue(DataRow dataRow, string fieldName)
	{
		if (dataRow.RowState == DataRowState.Added)
		{
			object defaultValueFromType = GetDefaultValueFromType(dataRow.Table.Columns[fieldName].DataType);
			if (dataRow[fieldName] != DBNull.Value)
			{
				if (!object.Equals(dataRow[fieldName], dataRow.Table.Columns[fieldName].DefaultValue))
				{
					return !object.Equals(dataRow[fieldName], defaultValueFromType);
				}
				return false;
			}
			return false;
		}
		if (dataRow.RowState == DataRowState.Modified)
		{
			if (dataRow[fieldName] != DBNull.Value)
			{
				return !object.Equals(dataRow[fieldName, DataRowVersion.Current], dataRow[fieldName, DataRowVersion.Original]);
			}
			return false;
		}
		return false;
	}

	internal void VerifyBudgetAssignment(ProjectDataSet.AssignmentRow assignmentRow, Microsoft.Office.Project.Server.Library.Resource.Type resourceType)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I4
		if (assignmentRow.RowState == DataRowState.Modified && FieldHasNewValue(assignmentRow, "TASK_UID"))
		{
			_context.Error.AddRowErrorTag(913733487u, ULSCat.msoulscat_PS_ProjectOperations, assignmentRow, "TASK_UID", PSErrorID.AssignmentInvalid);
			return;
		}
		foreach (DataColumn column in assignmentRow.Table.Columns)
		{
			string columnName = column.ColumnName;
			if (FieldHasNewValue(assignmentRow, columnName) && !FieldLists.BudgetAssignmentApplicable.ContainsField(columnName))
			{
				_context.Error.AddRowErrorTag(913733488u, ULSCat.msoulscat_PS_ProjectOperations, assignmentRow, columnName, PSErrorID.AssignmentFieldsInvalidForBudget);
				return;
			}
		}
		string text = (((int)GetSchedulingEngineResType(resourceType) == 2) ? "ASSN_BUDGET_WORK" : "ASSN_BUDGET_COST");
		if (FieldHasNewValue(assignmentRow, text))
		{
			_context.Error.AddRowErrorTag(926364003u, ULSCat.msoulscat_PS_ProjectOperations, assignmentRow, text, PSErrorID.AssignmentFieldsInvalidForBudget);
		}
	}

	internal static void RemoveEnterpriseResources(IPlatformContext context, ProjectDataSet dataset)
	{
		if (dataset.ProjectResource.Rows.Count <= 0)
		{
			return;
		}
		Dictionary<Guid, ProjectDataSet.ProjectResourceRow> dictionary = dataset.ProjectResource.OfType<ProjectDataSet.ProjectResourceRow>().ToDictionary((ProjectDataSet.ProjectResourceRow r) => (r.RowState != DataRowState.Deleted) ? r.RES_UID : ((Guid)r["RES_UID", DataRowVersion.Original]));
		DataSet resourceInfo = context.Dal.Working.Project.GetResourceInfo(GetProjectUid(dataset), dictionary.Keys.ToSet());
		if (resourceInfo != null && resourceInfo.Tables[0].Rows.Count > 0)
		{
			DataTable dataTable = resourceInfo.Tables[0];
			for (int num = 0; num < dataTable.Rows.Count; num++)
			{
				if (dataTable.Rows[num].GetValue<bool>("RES_IS_ENTERPRISE_RESOURCE"))
				{
					ProjectDataSet.ProjectResourceRow projectResourceRow = dictionary[dataTable.Rows[num].GetValue<Guid>("RES_UID")];
					if (projectResourceRow.RowState != DataRowState.Deleted)
					{
						projectResourceRow.Delete();
					}
					projectResourceRow.AcceptChanges();
				}
			}
		}
		IEnumerable<ProjectDataSet.ProjectResourceRow> enumerable = dictionary.Values.Where((ProjectDataSet.ProjectResourceRow r) => r.RowState == DataRowState.Added && r.GetValue<bool>("RES_IS_ENTERPRISE_RESOURCE"));
		foreach (ProjectDataSet.ProjectResourceRow item in enumerable)
		{
			item.Delete();
			item.AcceptChanges();
		}
	}

	internal static void QuickDeleteProject(IPlatformContext context, Guid projectUid)
	{
		context.Dal.Operational.Security.RemoveProjectFromOwnersTable(projectUid);
		context.Dal.Working.Project.DeleteProject(projectUid);
	}

	internal static void AddToProjectQueue(IPlatformContext context, Guid projectUid, Guid sessionUid, ProjectDataSet dataset, bool deleteOnError, Guid jobUid, bool bAllowEntRes, Guid templateUid, QueueConstants.QueueMsgType msgType, string projectName, ProjectDataSet projectDataSetForEvent, bool fromTemplate = false)
	{
		ProjectAddToMessage message = (fromTemplate ? new ProjectAddToForTemplateMessage(dataset, projectUid, deleteOnError, bAllowEntRes, templateUid, projectName, projectDataSetForEvent) : ((!Flighting.IsFlightEnabled(context, ExpFeatureId.ProjectServer_ScheduleWithPCS)) ? new ProjectAddToMessage(dataset, projectUid, deleteOnError, bAllowEntRes, templateUid, projectName, projectDataSetForEvent) : new ProjectAddToWithPCSMessage(dataset, projectUid, sessionUid, deleteOnError, bAllowEntRes, templateUid, projectName, projectDataSetForEvent)));
		ProjectQueueSender.ProcessMessage(context, projectUid, msgType, message, new JobTicket(jobUid, context.TrackingId, projectUid));
	}

	private static void NullOutReadonly(DataTable table, EntityInfo[] entityInfo)
	{
		for (int i = 0; i < table.Rows.Count; i++)
		{
			DataRow dataRow = table.Rows[i];
			if (dataRow.RowState != DataRowState.Modified)
			{
				continue;
			}
			dataRow.BeginEdit();
			for (int j = 0; j < entityInfo.Length; j++)
			{
				if (entityInfo[j].ReadOnlyOnUpdate && table.Columns[entityInfo[j].ColumnName].AllowDBNull)
				{
					table.Columns[entityInfo[j].ColumnName].ReadOnly = false;
					dataRow[entityInfo[j].ColumnName] = System.Convert.DBNull;
				}
			}
			dataRow.EndEdit();
		}
	}

	private static void NullOutReadonly(ProjectDataSet dataset)
	{
		NullOutReadonly(dataset.Project, ProjectDataInfo.EntityInfo);
		NullOutReadonly(dataset.Task, TaskDataInfo.EntityInfo);
		NullOutReadonly(dataset.ProjectResource, ResourceDataInfo.EntityInfo);
		NullOutReadonly(dataset.Assignment, AssignmentDataInfo.EntityInfo);
		for (int i = 0; i < dataset.Tables.Count; i++)
		{
			DataTable dataTable = dataset.Tables[i];
			if (dataTable is ProjectDataSet.ProjectCustomFieldsDataTable || dataTable is ProjectDataSet.TaskCustomFieldsDataTable || dataTable is ProjectDataSet.ProjectResourceCustomFieldsDataTable || dataTable is ProjectDataSet.AssignmentCustomFieldsDataTable)
			{
				continue;
			}
			for (int j = 0; j < dataTable.Rows.Count; j++)
			{
				DataRow dataRow = dataTable.Rows[j];
				if (dataRow.RowState != DataRowState.Modified)
				{
					continue;
				}
				dataRow.BeginEdit();
				for (int k = 0; k < dataTable.Columns.Count; k++)
				{
					if (dataTable.Columns[k].AllowDBNull && object.Equals(dataRow[k, DataRowVersion.Current], dataRow[k, DataRowVersion.Original]))
					{
						dataTable.Columns[k].ReadOnly = false;
						dataRow[k] = System.Convert.DBNull;
					}
				}
				dataRow.EndEdit();
			}
		}
	}

	private static void MarkFieldsAsReadonly(DataTable table, EntityInfo[] entityInfo)
	{
		for (int i = 0; i < entityInfo.Length; i++)
		{
			if (entityInfo[i].ReadOnlyOnUpdate)
			{
				table.Columns[entityInfo[i].ColumnName].ReadOnly = true;
			}
		}
	}

	internal static void MarkFieldsAsReadonly(ProjectDataSet dataset)
	{
		MarkFieldsAsReadonly(dataset.Project, ProjectDataInfo.EntityInfo);
		MarkFieldsAsReadonly(dataset.Task, TaskDataInfo.EntityInfo);
		MarkFieldsAsReadonly(dataset.ProjectResource, ResourceDataInfo.EntityInfo);
		MarkFieldsAsReadonly(dataset.Assignment, AssignmentDataInfo.EntityInfo);
	}

	internal static int GetServerTrackingMethodInfo(IPlatformContext context)
	{
		StatusingSettingsDataSet statusingSettingsDataSet = new Admin(context).ReadStatusingSettings();
		StatusingSettingsDataSet.StatusingSettingsRow statusingSettingsRow = statusingSettingsDataSet.StatusingSettings[0];
		return (statusingSettingsRow.WADMIN_IS_TRACKING_METHOD_LOCKED ? 1 : 0) * 10 + statusingSettingsRow.WADMIN_DEFAULT_TRACKING_METHOD;
	}

	internal static bool SkipSchedule()
	{
		try
		{
			string name = "SOFTWARE\\Microsoft\\Office\\16.0\\MS Project\\Server";
			string name2 = "SkipSchedule";
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
			if (registryKey != null)
			{
				object value = registryKey.GetValue(name2);
				if (value != null && registryKey.GetValueKind(name2) == RegistryValueKind.DWord)
				{
					return 0 != (int)value;
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	internal bool HandleProject(ProjectDataSet dataset, Guid projectUid, Guid sessionUid, SSPCalcMode calcMode, Guid userUid, string userName, bool isNew, bool addColumns, ProjectLocks projectLock)
	{
		return HandleProject(dataset, projectUid, calcMode, userUid, userName, isNew, addColumns, projectLock, fCheckReadOnly: true, fCheckProtectedActuals: true, fAllowAddEntRes: false, fOptIndexRecalced: false, Guid.Empty, sessionUid);
	}

	internal bool HandleProject(ProjectDataSet dataset, Guid projectUid, SSPCalcMode calcMode, Guid userUid, string userName, bool isNew, bool addColumns, ProjectLocks projectLock, bool fCheckReadOnly, bool fCheckProtectedActuals, bool fAllowAddEntRes, bool fOptIndexRecalced, Guid templateUid, Guid sessionUid)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HandleProject");
		try
		{
			_context.Error.SendTraceTag(947091577u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Entering HandleProject: {0}.", projectUid);
			if (!HasData(_context, dataset) || !ValidGuid(_context, projectUid))
			{
				return false;
			}
			if (!isNew)
			{
				VerifyProjectCheckedOut(_context, _context.ResId, projectUid, DataStoreEnum.WorkingStore);
				if (_context.Error.HasErrors)
				{
					return false;
				}
			}
			if (fCheckReadOnly && templateUid.Equals(Guid.Empty))
			{
				ValidateReadOnlyColumns(_context, dataset, fClearColumns: true, isNew);
				if (_context.Error.HasErrors)
				{
					return false;
				}
			}
			if (addColumns)
			{
				AddProjectColumns(dataset);
			}
			dataset.ProjectResource.Columns["RES_IS_ENTERPRISE_RESOURCE"].ReadOnly = false;
			ProjectExistence projectExistence = new ProjectExistence(this);
			projectExistence.CheckExistence(dataset, isNew, fAllowAddEntRes);
			if (_context.Error.HasErrors)
			{
				_context.Error.SendTraceTag(947091578u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Existence failed.", projectUid);
				return false;
			}
			_projectData = (isNew ? new ProjectDataSet() : _context.Dal.Working.Project.ReadProject(Existence.projectUid, 1));
			if (isNew)
			{
				HasWbsChanged = true;
				AddSummaryNodes(dataset);
			}
			int revCount = -1;
			int revRank = -1;
			_context.Error.SendTraceTag(947091760u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Checking outline.", projectUid);
			ProjectOutline projectOutline = new ProjectOutline(this);
			if (isNew)
			{
				if (!projectOutline.HandleTaskInserts(dataset, projectUid, _existenceData.entityUids, isUpdate: false))
				{
					if (fOptIndexRecalced)
					{
						_context.Error.SendTraceTag(845312820u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Outline failed after indices recalc.", projectUid);
						_context.Error.AddGeneralErrorTag(845312821u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.TaskUnableToInsert);
					}
					else
					{
						Project.AcquireNextRevisionCounter(_context, _existenceData.projectUid, out revRank, out revCount);
						_context.Dal.Working.Project.RecalcOptIndices(projectUid, revRank, revCount);
						if (!_context.Error.HasErrors)
						{
							return HandleProject(dataset, projectUid, calcMode, userUid, userName, isNew, addColumns: false, projectLock, fCheckReadOnly: false, fCheckProtectedActuals, fAllowAddEntRes, fOptIndexRecalced: true, templateUid, sessionUid);
						}
					}
				}
			}
			else if (projectOutline.UpdateOutlineLevel(dataset, projectUid))
			{
				HasWbsChanged = true;
			}
			if (_context.Error.HasErrors)
			{
				_context.Error.SendTraceTag(947091761u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Outline failed.", projectUid);
				return false;
			}
			VerifySummaryTasksAndBudgetAssignments(dataset, projectOutline.GetProjectSummaryTask(projectUid));
			if (_context.Error.HasErrors)
			{
				_context.Error.SendTraceTag(947091762u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Summary/budget assignment validation failed.", projectUid);
				return false;
			}
			VerifyExternalTasks(projectUid, dataset);
			if (_context.Error.HasErrors)
			{
				_context.Error.SendTraceTag(947091763u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: External Tasks validation failed.", projectUid);
				return false;
			}
			bool flag = calcMode != SSPCalcMode.NoCalc && (isNew || IsCalcNeeded(dataset));
			_context.Error.SendTraceTag(947091764u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Is calc needed: {0}.", flag ? "Yes" : "No", projectUid);
			_schedulingData = new SchedulingData(this);
			_schedulingData.InitData(dataset, isNew);
			if (isNew)
			{
				AddCalendarTable(dataset);
				SetProjectDefaults(dataset, userUid, userName);
				if (_context.Error.HasErrors)
				{
					return false;
				}
			}
			else
			{
				SetProjectDefaultsOnUpdate(dataset);
			}
			return HandleProjectInternal(dataset, projectUid, calcMode, userUid, isNew, projectLock, fCheckProtectedActuals, templateUid, sessionUid, revCount, revRank, projectOutline, flag);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool HandleProjectInternal(ProjectDataSet dataset, Guid projectUid, SSPCalcMode calcMode, Guid userUid, bool isNew, ProjectLocks projectLock, bool fCheckProtectedActuals, Guid templateUid, Guid sessionUid, int revisionCounter, int revisionRank, ProjectOutline outline, bool isCalcNeeded)
	{
		bool flag = false;
		if (isCalcNeeded && !SkipSchedule() && (calcMode & SSPCalcMode.Schedule) == SSPCalcMode.Schedule && Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ScheduleWithPCS))
		{
			if (sessionUid != Guid.Empty)
			{
				flag = true;
				using ProjectDataSet projectDataSet = (ProjectDataSet)dataset.GetChanges();
				if (projectDataSet != null)
				{
					ClearTable(projectDataSet.ProjectCustomFields);
					ClearTable(projectDataSet.ProjectResourceCustomFields);
					using ProjectDataSet projectDataSet2 = (ProjectDataSet)projectDataSet.GetChanges();
					if (projectDataSet2 != null)
					{
						PreSaveEnterpriseResources(projectDataSet2, projectUid, ref revisionRank, ref revisionCounter);
						try
						{
							ProjectEngineUpdate.UpdateProjectWithPCS(_context, projectDataSet2, projectUid, sessionUid, inVisibilitySyncMode: false, skipEventHandlers: true, skipPostSSPUpdate: true);
						}
						catch (Exception ex)
						{
							_context.Error.AddGeneralErrorTag(17077138u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectSchedulingEngineException, ex);
							return false;
						}
						FixupLookupTableChanges(dataset, projectUid);
						revisionCounter = -1;
						revisionRank = -1;
					}
				}
			}
			else
			{
				_context.Error.SendTraceTag(17077139u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "HandleProject shouldn't be called with empty sessionUid, when ProjectServer_ScheduleWithPCS is turned on and when scheduling is needed. ProjectUid={0}, SessionUid={1}, SSPCalcMode={2}", projectUid, sessionUid, calcMode);
			}
		}
		ConvertCosts(dataset, toInternal: true, convertCustomFields: false, Context, ViewConstants.ViewType.PROJECT);
		NullOutReadonly(dataset);
		if (flag)
		{
			dataset.Task.AcceptChanges();
			dataset.Assignment.AcceptChanges();
			dataset.ProjectResource.AcceptChanges();
			dataset.Dependency.AcceptChanges();
			dataset.TaskCustomFields.AcceptChanges();
			dataset.AssignmentCustomFields.AcceptChanges();
		}
		ModificationData modData = null;
		if (!LoadDataAndApplyChanges(projectUid, fCheckProtectedActuals, templateUid, ref revisionCounter, ref revisionRank, outline, flag))
		{
			return false;
		}
		if (isCalcNeeded)
		{
			if (!SkipSchedule() && (calcMode & SSPCalcMode.Schedule) == SSPCalcMode.Schedule && !flag)
			{
				if (Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ScheduleWithPCS))
				{
					_context.Error.SendTraceTag(17077140u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "ProjectServer_ScheduleWithPCS is turned on, skipping SSP scheduling. ProjectUid={0}, SessionUid={1}, SSPCalcMode={2}", projectUid, sessionUid, calcMode);
				}
				else
				{
					try
					{
						ProjectSchedule projectSchedule = new ProjectSchedule(this);
						modData = projectSchedule.Schedule();
					}
					catch (Exception ex2)
					{
						_context.Error.AddGeneralErrorTag(913060719u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectSchedulingEngineException, ex2);
						return false;
					}
					ExcludeNullTaskChanges(modData);
				}
			}
			if ((calcMode & SSPCalcMode.CustomFieldFormula) == SSPCalcMode.CustomFieldFormula)
			{
				try
				{
					_context.Error.SendTraceTag(947091769u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Evaluating formulas.", projectUid);
					ProjectFormula projectFormula = new ProjectFormula(this);
					projectFormula.Evaluate(_context);
				}
				catch (Exception ex3)
				{
					_context.Error.SendTraceTag(947350625u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Evaluating formulas failed.", projectUid);
					_context.Error.SendTraceTag(947350626u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "{0}", ex3);
				}
			}
		}
		try
		{
			SaveSchedulingData(projectUid, modData, isNew ? DataRowState.Added : DataRowState.Modified, projectLock, revisionCounter, revisionRank);
		}
		catch (Exception ex4)
		{
			_context.Error.AddGeneralErrorTag(913060725u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectUpdateDatabaseException, ex4);
			return false;
		}
		DataSet dataSet = _context.Dal.Security.ReadProjectOwner(projectUid);
		Guid guid = Guid.Empty;
		Guid empty = Guid.Empty;
		if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
		{
			guid = (Guid)dataSet.Tables[0].Rows[0]["RES_UID"];
			_context.Error.SendTraceTag(1716362u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "HandleProject: The original project owner is {0}", guid);
		}
		if (0 < dataset.Project.Count && !dataset.Project[0].IsProjectOwnerIDNull())
		{
			empty = dataset.Project[0].ProjectOwnerID;
			if (empty == Guid.Empty && guid != Guid.Empty)
			{
				empty = ((userUid == Guid.Empty) ? _context.ResId : userUid);
				_context.Error.SendTraceTag(1716363u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "HandleProject: The new owner is not set through the dataset, and the project does not yet have an owner, setting new owner to the context user {0}", empty);
			}
			if (guid != empty)
			{
				_context.Error.SendTraceTag(1716364u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "HandleProject: The new owner of the project is {0}. (_context.ResId is {1}, originalOwner is {2})", empty, _context.ResId, guid);
				PSProjectPermissionSynchronizer pSProjectPermissionSynchronizer = new PSProjectPermissionSynchronizer(_context, shouldSyncProjectSites: true, new HashSet<Guid> { guid, empty }, new HashSet<Guid> { projectUid });
				_context.Dal.Operational.Project.CreateOrUpdateProjectOwnerForSecurity(projectUid, empty);
				pSProjectPermissionSynchronizer.QueueSynchronizeUsers();
			}
			else
			{
				_context.Error.SendTraceTag(1716365u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "HandleProject: There is no ownership change.");
			}
		}
		if (!_context.Error.HasErrors && templateUid != Guid.Empty)
		{
			CloneFrontEndData(projectUid, templateUid, dataset.Tables["TASK_MAPPING"]);
		}
		_context.Error.SendTraceTag(947091812u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Exiting HandleProject: {0}.", projectUid);
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)(isNew ? 215 : 218), (ProjectEntity)13);
		return true;
	}

	private void PreSaveEnterpriseResources(ProjectDataSet dataset, Guid projectUid, ref int revisionRank, ref int revisionCounter)
	{
		Hashtable hashtable = new Hashtable(dataset.ProjectResource.Rows.Count);
		for (int i = 0; i < dataset.ProjectResource.Rows.Count; i++)
		{
			ProjectDataSet.ProjectResourceRow projectResourceRow = dataset.ProjectResource[i];
			if (projectResourceRow.RowState != DataRowState.Deleted && projectResourceRow["RES_IS_ENTERPRISE_RESOURCE"] != DBNull.Value && (bool)projectResourceRow["RES_IS_ENTERPRISE_RESOURCE"])
			{
				hashtable[projectResourceRow.RES_UID] = null;
			}
		}
		if (hashtable.Count > 0)
		{
			if (revisionCounter < 0)
			{
				Project.AcquireNextRevisionCounter(_context, projectUid, out revisionRank, out revisionCounter);
			}
			_context.Dal.Project.AddEnterpriseResources(projectUid, hashtable.Keys.Cast<Guid>().ToSet(), revisionCounter);
		}
	}

	private void FixupLookupTableChanges(ProjectDataSet dataset, Guid projectUid)
	{
		DataTable dataTable = dataset.Tables["LookupTables"];
		DataTable dataTable2 = dataset.Tables["LookupTableMasks"];
		DataTable dataTable3 = dataset.Tables["LookupTableTrees"];
		if ((dataTable == null || dataTable.Rows.Count == 0) && (dataTable2 == null || dataTable2.Rows.Count == 0) && (dataTable3 == null || dataTable3.Rows.Count == 0))
		{
			return;
		}
		LookupTableDataSet lookupTableDataSet = _context.Dal.Working.Project.ReadProjectLookupTablesSimpleByUidsTyped(null, projectUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		if (dataTable != null && dataTable.Rows.Count > 0)
		{
			HashSet<Tuple<Guid, Guid>> hashSet = new HashSet<Tuple<Guid, Guid>>();
			DataTable dataTable4 = lookupTableDataSet.Tables["LookupTables"];
			if (dataTable4 != null && dataTable4.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable4.Rows)
				{
					hashSet.Add(Tuple.Create((Guid)row["LT_UID"], (Guid)row["PROJ_UID"]));
				}
			}
			foreach (DataRow row2 in dataTable.Rows)
			{
				bool flag = hashSet.Contains(Tuple.Create((Guid)row2["LT_UID"], (Guid)row2["PROJ_UID"]));
				if ((row2.RowState == DataRowState.Added && flag) || (row2.RowState == DataRowState.Deleted && !flag))
				{
					row2.AcceptChanges();
				}
			}
		}
		if (dataTable2 != null && dataTable2.Rows.Count > 0)
		{
			HashSet<Tuple<Guid, Guid, int>> hashSet2 = new HashSet<Tuple<Guid, Guid, int>>();
			DataTable dataTable5 = lookupTableDataSet.Tables["LookupTableMasks"];
			if (dataTable5 != null && dataTable5.Rows.Count > 0)
			{
				foreach (DataRow row3 in dataTable5.Rows)
				{
					hashSet2.Add(Tuple.Create((Guid)row3["LT_UID"], (Guid)row3["PROJ_UID"], (int)row3["LT_MASK_STRUCT_LEVEL"]));
				}
			}
			foreach (DataRow row4 in dataTable2.Rows)
			{
				bool flag2 = hashSet2.Contains(Tuple.Create((Guid)row4["LT_UID"], (Guid)row4["PROJ_UID"], (int)row4["LT_MASK_STRUCT_LEVEL"]));
				if ((row4.RowState == DataRowState.Added && flag2) || (row4.RowState == DataRowState.Deleted && !flag2))
				{
					row4.AcceptChanges();
				}
			}
		}
		if (dataTable3 == null || dataTable3.Rows.Count <= 0)
		{
			return;
		}
		HashSet<Tuple<Guid, Guid, Guid>> hashSet3 = new HashSet<Tuple<Guid, Guid, Guid>>();
		DataTable dataTable6 = lookupTableDataSet.Tables["LookupTableTrees"];
		if (dataTable6 != null && dataTable6.Rows.Count > 0)
		{
			foreach (DataRow row5 in dataTable6.Rows)
			{
				hashSet3.Add(Tuple.Create((Guid)row5["LT_UID"], (Guid)row5["PROJ_UID"], row5.IsNull("LT_PARENT_STRUCT_UID") ? Guid.Empty : ((Guid)row5["LT_PARENT_STRUCT_UID"])));
			}
		}
		foreach (DataRow row6 in dataTable3.Rows)
		{
			bool flag3 = hashSet3.Contains(Tuple.Create((Guid)row6["LT_UID"], (Guid)row6["PROJ_UID"], row6.IsNull("LT_PARENT_STRUCT_UID") ? Guid.Empty : ((Guid)row6["LT_PARENT_STRUCT_UID"])));
			if ((row6.RowState == DataRowState.Added && flag3) || (row6.RowState == DataRowState.Deleted && !flag3))
			{
				row6.AcceptChanges();
			}
		}
	}

	private void ClearTable(DataTable dt)
	{
		if (dt != null && dt.Rows.Count > 0)
		{
			dt.Rows.Clear();
			dt.AcceptChanges();
		}
	}

	private bool LoadDataAndApplyChanges(Guid projectUid, bool fCheckProtectedActuals, Guid templateUid, ref int revisionCounter, ref int revisionRank, ProjectOutline outline, bool scheduledWithPcs)
	{
		Project.AcquireNextRevisionCounter(_context, _existenceData.projectUid, out revisionRank, out revisionCounter);
		LoadSchedulingData(isDelete: false, ref revisionCounter, scheduledWithPcs);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		_context.Error.SendTraceTag(947091765u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Copying user data to local data.", projectUid);
		_schedulingData.CopyUserDataToSchedulingData(scheduledWithPcs);
		_schedulingData.DetermineTaskChildren();
		SetProjectSummaryTask(_schedulingData, outline);
		_schedulingData.ChangeSummary();
		_schedulingData.EnsureAssignments();
		try
		{
			ProjectNodeConsistency projectNodeConsistency = new ProjectNodeConsistency(this);
			projectNodeConsistency.CheckNodeConsistency(templateUid != Guid.Empty);
			if (_context.Error.HasErrors)
			{
				_context.Error.SendTraceTag(947091766u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Node consistency failed.", projectUid);
				return false;
			}
			if (fCheckProtectedActuals)
			{
				projectNodeConsistency.CheckForProtectedActuals();
				if (_context.Error.HasErrors)
				{
					return false;
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947091767u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "SSP: Node consistency failed.", projectUid);
			_context.Error.AddGeneralErrorTag(913060718u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectNodeConsistencyException, ex);
			return false;
		}
		_schedulingData.UpdateSchedulingDataFromNC();
		return true;
	}

	internal bool HandleProject2(MessageContext mContext, ProjectDataSet dataset, Guid projectUid, Guid sessionUid, bool inVisibilitySyncMode = false)
	{
		bool result = false;
		try
		{
			result = ProjectEngineUpdate.UpdateProjectWithPCS(_context, dataset, projectUid, sessionUid, inVisibilitySyncMode, skipEventHandlers: false, skipPostSSPUpdate: false);
		}
		catch (DeniedByEventHandlerException)
		{
			mContext.ReturnValue = QueueProcReturnType.CancelGroup;
			mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
			return true;
		}
		catch (Exception ex2)
		{
			_context.Error.SendTraceTag(17077141u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "Failed to update project with PCS");
			_context.Error.AddGeneralErrorTag(17077142u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectSchedulingEngineException, ex2);
		}
		return result;
	}

	private void CloneFrontEndData(Guid projectUid, Guid templateUid, DataTable TaskMapping)
	{
		DataSet dataSet = _context.Dal.Working.Project.ReadFrontEndData(templateUid);
		if (dataSet != null && dataSet.Tables.Count == 1)
		{
			Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
			if (TaskMapping != null)
			{
				foreach (DataRow row in TaskMapping.Rows)
				{
					dictionary[row.Field<Guid>("original")] = row.Field<Guid>("mapped");
				}
			}
			foreach (DataRow row2 in dataSet.Tables[0].Rows)
			{
				row2["PROJ_UID"] = projectUid;
				row2["PFE_UID"] = PSUtility.NewSequentialUid();
				if (dictionary.Count() > 0)
				{
					string text = row2.Field<string>("PFE_PROPERTIES");
					if (!string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(2360642u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Starting Timeline Re-Guidization [{0}]", row2.Field<string>("PFE_OBJECT_NAME"));
						row2.SetField("PFE_PROPERTIES", TimelineConverter.ReGuidizeTimelineData(text, dictionary));
						ULS.SendTraceTag(2360643u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Finishing Timeline Re-Guidization [{0}]", row2.Field<string>("PFE_OBJECT_NAME"));
					}
				}
				row2.AcceptChanges();
				row2.SetAdded();
			}
		}
		_context.Dal.Working.Project.WriteFrontEndData(dataSet);
	}

	private void ExcludeNullTaskChanges(ModificationData modData)
	{
		if (modData == null)
		{
			return;
		}
		int count = modData.Tasks.Count;
		for (int num = count - 1; num >= 0; num--)
		{
			ITaskNodeConsistency taskNodeConsistency = SchedulingData.NodeConsistencyData.Tasks[modData.Tasks[num].Guid];
			if (taskNodeConsistency != null && taskNodeConsistency.fNull)
			{
				modData.Tasks.RemoveAt(num);
			}
		}
	}

	internal void HandleRenameProject(ProjectDataSet dataset, Guid sessionUid, Guid projectUid)
	{
		bool flag = false;
		CheckoutProject(_context, _context.ResId, projectUid, sessionUid, "", DataStoreEnum.WorkingStore);
		switch (_context.Error.LastError)
		{
		case PSErrorID.CICOAlreadyCheckedOutToYou:
		case PSErrorID.CICOCheckedOutInOtherSession:
		case PSErrorID.CICOAlreadyCheckedOutInSameSession:
			flag = true;
			_context.Error.ClearAllErrors();
			break;
		case PSErrorID.ProjectDoesNotExist:
		case PSErrorID.GeneralItemDoesNotExist:
		case PSErrorID.CICOCheckedOutToOtherUser:
		case PSErrorID.CICONotCheckedOut:
			return;
		}
		SSPCalcMode calcMode = SSPCalcMode.FullCalc;
		if (Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ScheduleWithPCS))
		{
			calcMode = SSPCalcMode.CustomFieldFormula;
		}
		HandleProject(dataset, projectUid, sessionUid, calcMode, _context.ResId, _context.UserName, isNew: false, addColumns: true, ProjectLocks.None);
		if (!_context.Error.HasErrors && !flag)
		{
			CheckinProject(_context, _context.ResId, projectUid, sessionUid, force: false, DataStoreEnum.WorkingStore);
		}
	}

	internal void HandleDeleteProject(Guid projectUid)
	{
		_context.Error.SendTraceTag(947091813u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Entering HandleDeleteProject.", projectUid);
		VerifyProjectCheckedOut(_context, _context.ResId, projectUid, DataStoreEnum.WorkingStore);
		if (!_context.Error.HasErrors)
		{
			ProjectExistence projectExistence = new ProjectExistence(this);
			projectExistence.CheckExistence(projectUid, new Guid[1] { projectUid });
			if (_context.Error.HasErrors || _existenceData.deletedEntityUids.Count == 0)
			{
				_context.Error.AddGeneralErrorTag(913060728u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectNotFound);
				return;
			}
			_context.Dal.Working.Project.DeleteProject(_existenceData.projectUid);
			_context.Error.SendTraceTag(947091814u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Exiting HandleDeleteProject.", projectUid);
		}
	}

	internal void HandleDeleteFromProject(Guid projectUid, Guid[] projectEntityUids)
	{
		_context.Error.SendTraceTag(947091815u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Entering HandleDeleteFromProject.", projectUid);
		VerifyProjectCheckedOut(_context, _context.ResId, projectUid, DataStoreEnum.WorkingStore, addErr: true, out var sessionUid);
		if (_context.Error.HasErrors)
		{
			return;
		}
		Guid projectSummaryTask = Guid.Empty;
		_context.Dal.Working.Project.GetProjectSummaryTask(projectUid, ref projectSummaryTask);
		if (projectSummaryTask != Guid.Empty)
		{
			for (int i = 0; i < projectEntityUids.Length; i++)
			{
				if (projectSummaryTask == projectEntityUids[i])
				{
					_context.Error.AddGeneralErrorTag(913060914u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.TaskCannotDeleteProjectSummary);
					return;
				}
			}
		}
		ProjectExistence projectExistence = new ProjectExistence(this);
		bool flag = projectExistence.CheckExistence(projectUid, projectEntityUids);
		_projectData = _context.Dal.Working.Project.ReadProject(projectUid, 1);
		if (_context.Error.HasErrors || _existenceData.deletedEntityUids.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(913060912u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectNotFound);
			return;
		}
		if (flag)
		{
			_context.Error.AddGeneralErrorTag(913060913u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectCannotDelete);
			return;
		}
		Hashtable projectSubProjects = _context.Dal.Working.Project.GetProjectSubProjects(projectUid);
		Hashtable projectExternalTasks = _context.Dal.Working.Project.GetProjectExternalTasks(projectUid);
		Hashtable projectExternalLinks = _context.Dal.Working.Project.GetProjectExternalLinks(projectUid);
		if (projectSubProjects.Count > 0 || projectExternalTasks.Count > 0 || projectExternalLinks.Count > 0)
		{
			for (int j = 0; j < projectEntityUids.Length; j++)
			{
				if (projectSubProjects.ContainsKey(projectEntityUids[j]))
				{
					_context.Error.AddGeneralErrorTag(896825906u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.TaskCannotDeleteSubProject);
					return;
				}
				if (projectExternalTasks.ContainsKey(projectEntityUids[j]))
				{
					_context.Error.AddGeneralErrorTag(946696293u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.TaskCannotDeleteExternal);
					return;
				}
				if (projectExternalLinks.ContainsKey(projectEntityUids[j]))
				{
					_context.Error.AddGeneralErrorTag(946696294u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.TaskLinkCannotDeleteExternal);
					return;
				}
			}
		}
		if (projectEntityUids.Length > 0 && _context.Dal.Operational.Project.IsProtectedActuals())
		{
			Hashtable projectEntObjectsWithActuals = _context.Dal.Working.Project.GetProjectEntObjectsWithActuals(projectUid);
			if (projectEntObjectsWithActuals.Count > 0)
			{
				for (int k = 0; k < projectEntityUids.Length; k++)
				{
					if (projectEntObjectsWithActuals.ContainsKey(projectEntityUids[k]))
					{
						_context.Error.AddGeneralErrorTag(946105967u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectActualsAreProtected);
						return;
					}
				}
			}
		}
		if (Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_ScheduleWithPCS))
		{
			HandleDeletionWithPCS(projectUid, sessionUid);
		}
		else
		{
			HandleDeletionWithSSP(projectUid, projectSummaryTask);
		}
		_context.Error.SendTraceTag(947091816u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Exiting HandleDeleteFromProject.", projectUid);
	}

	private void HandleDeletionWithSSP(Guid projectUid, Guid projectSummaryTask)
	{
		HasWbsChanged = true;
		_schedulingData = new SchedulingData(this);
		_schedulingData.InitData(null, isNew: false);
		Project.AcquireNextRevisionCounter(_context, _existenceData.projectUid, out var revRank, out var revCount);
		LoadSchedulingData(isDelete: true, ref revCount, scheduledWithPcs: false);
		if (projectSummaryTask != Guid.Empty)
		{
			_schedulingData.EngineData.Projects[projectUid].ProjectSummaryTaskGuid = projectSummaryTask;
		}
		_schedulingData.ChangeSummary();
		_schedulingData.EnsureAssignments();
		ProjectNodeConsistency projectNodeConsistency = new ProjectNodeConsistency(this);
		projectNodeConsistency.CheckNodeConsistency();
		ModificationData modData = null;
		if (!SkipSchedule())
		{
			ProjectSchedule projectSchedule = new ProjectSchedule(this);
			modData = projectSchedule.Schedule();
		}
		SaveSchedulingData(projectUid, modData, DataRowState.Added | DataRowState.Modified, ProjectLocks.None, revCount, revRank);
	}

	private void HandleDeletionWithPCS(Guid projectUid, Guid sessionUid)
	{
		using ProjectDataSet projectDataSet = new ProjectDataSet();
		foreach (DictionaryEntry deletedEntityUid in Existence.deletedEntityUids)
		{
			Guid guid = (Guid)deletedEntityUid.Key;
			ProjectExistence.RowType rowType = (ProjectExistence.RowType)deletedEntityUid.Value;
			switch (rowType)
			{
			case ProjectExistence.RowType.Task:
			{
				ProjectDataSet.TaskRow taskRow = projectDataSet.Task.NewTaskRow();
				taskRow.TASK_UID = guid;
				taskRow.PROJ_UID = projectUid;
				projectDataSet.Task.Rows.Add(taskRow);
				break;
			}
			case ProjectExistence.RowType.Assignment:
			{
				ProjectDataSet.AssignmentRow assignmentRow = projectDataSet.Assignment.NewAssignmentRow();
				assignmentRow.ASSN_UID = guid;
				assignmentRow.PROJ_UID = projectUid;
				assignmentRow.TASK_UID = Guid.Empty;
				assignmentRow.RES_UID = Guid.Empty;
				projectDataSet.Assignment.Rows.Add(assignmentRow);
				break;
			}
			case ProjectExistence.RowType.Dependency:
			{
				ProjectDataSet.DependencyRow dependencyRow = projectDataSet.Dependency.NewDependencyRow();
				dependencyRow.LINK_UID = guid;
				dependencyRow.PROJ_UID = projectUid;
				dependencyRow.LINK_PRED_UID = Guid.Empty;
				dependencyRow.LINK_SUCC_UID = Guid.Empty;
				projectDataSet.Dependency.Rows.Add(dependencyRow);
				break;
			}
			case ProjectExistence.RowType.Resource:
			{
				ProjectDataSet.ProjectResourceRow projectResourceRow = projectDataSet.ProjectResource.NewProjectResourceRow();
				projectResourceRow.RES_UID = guid;
				projectResourceRow.PROJ_UID = projectUid;
				projectResourceRow.RES_IS_ENTERPRISE_RESOURCE = false;
				projectDataSet.ProjectResource.Rows.Add(projectResourceRow);
				break;
			}
			default:
				_context.Error.SendTraceTag(17077143u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Cannot process entity row type {0} with PCS.", rowType);
				break;
			}
		}
		projectDataSet.AcceptChanges();
		foreach (ProjectDataSet.TaskRow row in projectDataSet.Task.Rows)
		{
			row.Delete();
		}
		foreach (ProjectDataSet.AssignmentRow row2 in projectDataSet.Assignment.Rows)
		{
			row2.Delete();
		}
		foreach (ProjectDataSet.DependencyRow row3 in projectDataSet.Dependency.Rows)
		{
			row3.Delete();
		}
		foreach (ProjectDataSet.ProjectResourceRow row4 in projectDataSet.ProjectResource.Rows)
		{
			row4.Delete();
		}
		ProjectEngineUpdate.UpdateProjectWithPCS(_context, projectDataSet, projectUid, sessionUid, inVisibilitySyncMode: false, skipEventHandlers: true, skipPostSSPUpdate: true);
	}

	private static void AddCalendarTable(ProjectDataSet dataset)
	{
		if (!dataset.Tables.Contains("MSP_PROJECT_CALENDARS"))
		{
			DataTable dataTable = new DataTable("MSP_PROJECT_CALENDARS");
			DataColumn column = new DataColumn("PROJ_UID", typeof(Guid));
			dataTable.Columns.Add(column);
			column = new DataColumn("CAL_UID", typeof(Guid));
			dataTable.Columns.Add(column);
			column = new DataColumn("CAL_NAME", typeof(string));
			dataTable.Columns.Add(column);
			column = new DataColumn("CAL_BASE_UID", typeof(Guid));
			dataTable.Columns.Add(column);
			column = new DataColumn("CAL_IS_BASE_CAL", typeof(bool));
			dataTable.Columns.Add(column);
			column = new DataColumn("CAL_ENTUID", typeof(Guid));
			dataTable.Columns.Add(column);
			column = new DataColumn("CAL_IS_ENTERPRISE_CAL", typeof(bool));
			dataTable.Columns.Add(column);
			column = new DataColumn("CAL_INFO", typeof(byte[]));
			dataTable.Columns.Add(column);
			dataTable.Constraints.Add(new UniqueConstraint("CalKey", new DataColumn[2]
			{
				dataTable.Columns["CAL_UID"],
				dataTable.Columns["PROJ_UID"]
			}, isPrimaryKey: true));
			dataset.Tables.Add(dataTable);
		}
	}

	internal static void AddProjectColumns(DataTable table, EntityInfo[] entityInfo)
	{
		for (int i = 0; i < entityInfo.Length; i++)
		{
			if (entityInfo[i].AddDynamically && !table.Columns.Contains(entityInfo[i].ColumnName))
			{
				DataColumn column = new DataColumn(entityInfo[i].ColumnName, entityInfo[i].Type);
				table.Columns.Add(column);
			}
		}
	}

	public static void AddProjectColumns(ProjectDataSet dataset)
	{
		ProjectDataSet.ProjectDataTable project = dataset.Project;
		if (project.Rows.Count != 0)
		{
			AddProjectColumns(project, EntityData.Project.Info);
		}
		AddProjectColumns(dataset.Task, EntityData.Task.Info);
		AddProjectColumns(dataset.ProjectResource, EntityData.Resource.Info);
		AddProjectColumns(dataset.Assignment, EntityData.Assignment.Info);
	}

	private static void AddSummaryNodes(ProjectDataSet dataset)
	{
		bool flag = false;
		if (!dataset.Project.Columns.Contains("PROJ_SUMMARY_TASK_UID"))
		{
			DataColumn column = new DataColumn("PROJ_SUMMARY_TASK_UID", typeof(Guid));
			dataset.Project.Columns.Add(column);
		}
		for (int i = 0; i < dataset.Project.Rows.Count; i++)
		{
			ProjectDataSet.ProjectRow projectRow = dataset.Project[i];
			Guid guid = PSUtility.NewSequentialUid();
			ProjectDataSet.TaskRow taskRow = null;
			bool flag2 = true;
			if (dataset.Task.Rows.Count > 0)
			{
				taskRow = (ProjectDataSet.TaskRow)dataset.Task.Rows[0];
				if (!taskRow.IsTASK_OUTLINE_LEVELNull() && taskRow.TASK_OUTLINE_LEVEL == 0)
				{
					guid = taskRow.TASK_UID;
					flag2 = false;
				}
			}
			if (flag2)
			{
				taskRow = dataset.Task.NewTaskRow();
				taskRow.TASK_UID = guid;
			}
			else if (!flag)
			{
				dataset.Task.Columns["TASK_PARENT_UID"].ReadOnly = false;
				dataset.Task.Columns["TASK_IS_SUMMARY"].ReadOnly = false;
				dataset.Task.Columns["TASK_LEVELING_ADJUSTS_ASSN"].ReadOnly = false;
				dataset.Task.Columns["TASK_IS_EFFORT_DRIVEN"].ReadOnly = false;
				dataset.Task.Columns["TASK_FIXED_COST_ACCRUAL"].ReadOnly = false;
				dataset.Task.Columns["TASK_TYPE"].ReadOnly = false;
				flag = true;
			}
			projectRow["PROJ_SUMMARY_TASK_UID"] = guid;
			taskRow.TASK_PARENT_UID = guid;
			taskRow.PROJ_UID = projectRow.PROJ_UID;
			taskRow.TASK_NAME = projectRow.PROJ_NAME;
			taskRow.TASK_IS_SUMMARY = true;
			taskRow.TASK_IS_MILESTONE = false;
			taskRow.TASK_LEVELING_CAN_SPLIT = true;
			taskRow.TASK_LEVELING_ADJUSTS_ASSN = true;
			taskRow.TASK_IS_EFFORT_DRIVEN = false;
			taskRow.TASK_FIXED_COST_ACCRUAL = 3;
			if (taskRow.Table.Columns.Contains("TASK_SCHED_DUR_FMT"))
			{
				taskRow.TASK_SCHED_DUR_FMT = 53;
			}
			taskRow.TASK_DUR_FMT = 53;
			taskRow.AddPosition = 4;
			taskRow.TASK_TYPE = 1;
			if (flag2)
			{
				dataset.Task.AddTaskRow(taskRow);
			}
		}
		if (flag)
		{
			ProjectDal.SetReadOnlyColumns(dataset.Task, new ProjectDataSet.TaskDataTable());
		}
	}

	private void SetProjectDefaultsOnUpdate(ProjectDataSet dataset)
	{
		ProjectDataSet.ProjectDataTable project = dataset.Project;
		ProjectDataSet.ProjectRow projectRow = null;
		if (project.Rows.Count != 1)
		{
			return;
		}
		projectRow = project[0];
		if (!projectRow.IsPROJ_NAMENull())
		{
			string projectNameFromProjectUid = new Project(Context).GetProjectNameFromProjectUid(_existenceData.projectUid, DataStoreEnum.WorkingStore);
			if (!projectNameFromProjectUid.Equals(projectRow.PROJ_NAME))
			{
				Guid projectSummaryTask = Guid.Empty;
				_context.Dal.Working.Project.GetProjectSummaryTask(_existenceData.projectUid, ref projectSummaryTask);
				bool flag = !projectRow.IsPROJ_PROP_TITLENull() && PSUtility.IsColumnChanged(projectRow, projectRow.Table.Columns["PROJ_PROP_TITLE"]);
				if (projectSummaryTask != Guid.Empty)
				{
					ProjectDataSet.TaskRow taskRow = dataset.Task.FindByTASK_UIDPROJ_UID(projectSummaryTask, _existenceData.projectUid);
					if (taskRow == null)
					{
						taskRow = dataset.Task.NewTaskRow();
						taskRow.PROJ_UID = _existenceData.projectUid;
						taskRow.TASK_UID = projectSummaryTask;
						taskRow.TASK_IS_SUMMARY = true;
						taskRow.TASK_IS_MANUAL = false;
						dataset.Task.AddTaskRow(taskRow);
						taskRow.AcceptChanges();
						if (!_existenceData.entityUids.ContainsKey(projectSummaryTask))
						{
							_existenceData.entityUids[projectSummaryTask] = taskRow;
						}
					}
					taskRow.TASK_NAME = (flag ? projectRow.PROJ_PROP_TITLE : projectRow.PROJ_NAME);
				}
				if (!flag)
				{
					projectRow.PROJ_PROP_TITLE = projectRow.PROJ_NAME;
				}
			}
		}
		if (!projectRow.IsProjectOwnerIDNull())
		{
			projectRow["WRES_UID"] = projectRow.ProjectOwnerID;
		}
	}

	private static void SetEntityDefaults(DataTable table, DataRow row, EntityInfo[] entityInfo, DataTable defaultTable)
	{
		DataRow dataRow = null;
		if (defaultTable != null && defaultTable.Rows.Count > 0)
		{
			dataRow = defaultTable.Rows[0];
		}
		row.BeginEdit();
		for (int i = 0; i < entityInfo.Length; i++)
		{
			if (!table.Columns.Contains(entityInfo[i].ColumnName))
			{
				continue;
			}
			table.Columns[entityInfo[i].ColumnName].ReadOnly = false;
			if (row[entityInfo[i].ColumnName] == DBNull.Value)
			{
				if (dataRow != null && defaultTable.Columns.Contains(entityInfo[i].ColumnName) && dataRow[entityInfo[i].ColumnName] != DBNull.Value)
				{
					row[entityInfo[i].ColumnName] = dataRow[entityInfo[i].ColumnName];
				}
				else if (entityInfo[i].DefaultValue != null)
				{
					row[entityInfo[i].ColumnName] = entityInfo[i].DefaultValue;
				}
			}
		}
		row.EndEdit();
	}

	private void SetProjectDefaults(ProjectDataSet dataset, Guid userUid, string userName)
	{
		DateTime dateTime = PSDBUtility.SqlNow();
		ProjectDataSet.ProjectDataTable project = dataset.Project;
		ProjectDataSet.ProjectRow projectRow = null;
		ProjectDataSet projectDataSet = null;
		int num = 0;
		int num2 = 0;
		bool flag = false;
		if (!project.HasColumn("PROJ_NEW_TASKS_ARE_MANUAL"))
		{
			DataColumn column = new DataColumn("PROJ_NEW_TASKS_ARE_MANUAL", typeof(bool));
			project.Columns.Add(column);
		}
		if (!project.HasColumn("PROJ_WINPROJ_VERSION_NUMBER"))
		{
			project.Columns.Add(new DataColumn("PROJ_WINPROJ_VERSION_NUMBER", typeof(decimal)));
		}
		Guid enterpriseGlobalProjectUID = _context.Dal.Operational.Project.GetEnterpriseGlobalProjectUID();
		if (enterpriseGlobalProjectUID == _existenceData.projectUid)
		{
			_context.Error.AddGeneralErrorTag(913733491u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectCannotAdd);
			return;
		}
		if (project.Rows.Count == 1 || dataset.Task.Rows.Count != 0 || dataset.Assignment.Rows.Count != 0)
		{
			int num3 = 1024;
			if (dataset.Assignment.Rows.Count != 0)
			{
				num3 |= 0x800;
			}
			projectDataSet = _context.Dal.Working.Project.ReadProject((project.Rows.Count == 1) ? Guid.Empty : _existenceData.projectUid, num3);
		}
		if (project.Rows.Count == 1)
		{
			short num4 = 480;
			short num5 = 1020;
			if (projectDataSet != null && projectDataSet.Project != null && projectDataSet.Project.Rows.Count > 0)
			{
				num4 = (short)projectDataSet.Project[0].PROJ_OPT_DEF_START_TIME.TimeOfDay.TotalMinutes;
				num5 = (short)projectDataSet.Project[0].PROJ_OPT_DEF_FINISH_TIME.TimeOfDay.TotalMinutes;
			}
			DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, (short)(num4 / 60), num4 % 60, 0);
			DateTime dateTime3 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, (short)(num5 / 60), num5 % 60, 0);
			projectRow = project[0];
			bool flag2 = true;
			if (!projectRow.IsPROJ_INFO_SCHED_FROMNull())
			{
				flag2 = projectRow.PROJ_INFO_SCHED_FROM;
			}
			if (projectRow.IsPROJ_OPT_DEF_START_TIMENull())
			{
				dataset.Project.Columns["PROJ_OPT_DEF_START_TIME"].ReadOnly = false;
				projectRow["PROJ_OPT_DEF_START_TIME"] = dateTime2;
			}
			if (projectRow.IsPROJ_OPT_DEF_FINISH_TIMENull())
			{
				dataset.Project.Columns["PROJ_OPT_DEF_FINISH_TIME"].ReadOnly = false;
				projectRow["PROJ_OPT_DEF_FINISH_TIME"] = dateTime3;
			}
			if (projectRow.IsPROJ_PROP_AUTHORNull())
			{
				projectRow.PROJ_PROP_AUTHOR = userName;
			}
			if (flag2)
			{
				if (projectRow.IsPROJ_INFO_START_DATENull())
				{
					projectRow.PROJ_INFO_START_DATE = dateTime2;
				}
				if (projectRow.IsPROJ_INFO_FINISH_DATENull())
				{
					projectRow.PROJ_INFO_FINISH_DATE = projectRow.PROJ_INFO_START_DATE;
				}
			}
			else
			{
				if (projectRow.IsPROJ_INFO_FINISH_DATENull())
				{
					projectRow.PROJ_INFO_FINISH_DATE = dateTime3;
				}
				if (projectRow.IsPROJ_INFO_START_DATENull())
				{
					projectRow.PROJ_INFO_START_DATE = projectRow.PROJ_INFO_FINISH_DATE;
				}
			}
			if (projectRow.IsPROJ_PROP_TITLENull())
			{
				projectRow.PROJ_PROP_TITLE = projectRow.PROJ_NAME;
			}
			projectRow["WRES_UID"] = (projectRow.IsProjectOwnerIDNull() ? userUid : projectRow.ProjectOwnerID);
			projectRow["PROJ_DEF_CAL"] = WebProjDataReader.CreateStandardWeek((WorkDefinition)(object)_schedulingData.DefaultCalendar.StandardWeek).Data;
			ProjectDataSet.ProjectDataTable projectDataTable = null;
			if (projectDataSet != null)
			{
				projectDataTable = projectDataSet.Project;
			}
			bool flag3 = projectRow.IsNull("PROJ_NEW_TASKS_ARE_MANUAL");
			if (flag3)
			{
				projectRow["PROJ_NEW_TASKS_ARE_MANUAL"] = _context.Dal.Operational.Admin.GetServerDefaultTaskMode();
			}
			SetEntityDefaults(project, projectRow, EntityData.Project.Info, projectDataTable);
			if (projectRow.IsWPROJ_TRACKING_METHODNull())
			{
				if (projectDataTable != null && projectDataTable.Rows.Count > 0)
				{
					num = (int)projectDataTable.Rows[0]["WPROJ_TRACKING_METHOD"];
				}
			}
			else
			{
				num = (int)projectRow["WPROJ_TRACKING_METHOD"];
			}
			if (num == 0)
			{
				StatusingSettingsDataSet statusingSettingsDataSet = new Admin(_context).ReadStatusingSettings();
				num2 = statusingSettingsDataSet.StatusingSettings[0].WADMIN_DEFAULT_TRACKING_METHOD;
				num = num2;
			}
			if (projectRow.IsWPROJ_TRACKING_METHODNull())
			{
				projectRow["WPROJ_TRACKING_METHOD"] = num;
			}
			if (project.Columns.Contains("PROJ_NEW_TASKS_ARE_MANUAL") && !flag3)
			{
				flag = projectRow.PROJ_NEW_TASKS_ARE_MANUAL;
			}
		}
		else
		{
			projectDataSet = _context.Dal.Working.Project.ReadProject(_existenceData.projectUid, 1024);
			if (projectDataSet != null && projectDataSet.Project != null && projectDataSet.Project.Rows.Count == 1)
			{
				num = (int)projectDataSet.Project.Rows[0]["WPROJ_TRACKING_METHOD"];
				flag = (bool)projectDataSet.Project.Rows[0]["PROJ_NEW_TASKS_ARE_MANUAL"];
			}
		}
		if (num == 0)
		{
			if (num2 == 0)
			{
				StatusingSettingsDataSet statusingSettingsDataSet2 = new Admin(_context).ReadStatusingSettings();
				num2 = statusingSettingsDataSet2.StatusingSettings[0].WADMIN_DEFAULT_TRACKING_METHOD;
			}
			num = num2;
		}
		ProjectDataSet.ProjectResourceDataTable projectResource = dataset.ProjectResource;
		for (int i = 0; i < projectResource.Rows.Count; i++)
		{
			ProjectDataSet.ProjectResourceRow projectResourceRow = projectResource[i];
			SetEntityDefaults(projectResource, projectResourceRow, EntityData.Resource.Info, null);
			if (projectResourceRow.IsRES_INITIALSNull())
			{
				projectResourceRow.RES_INITIALS = projectResourceRow.RES_NAME.Substring(0, 1);
			}
		}
		if (projectRow == null && (dataset.Task.Rows.Count != 0 || dataset.Assignment.Rows.Count != 0))
		{
			if (projectDataSet == null || projectDataSet.Project.Rows.Count == 0)
			{
				_context.Error.AddGeneralErrorTag(913060916u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectNotFound);
				return;
			}
			projectRow = projectDataSet.Project[0];
		}
		IDictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
		if (dataset.Task.Rows.Count != 0)
		{
			bool tASK_IS_EFFORT_DRIVEN = true;
			int tASK_TYPE = 0;
			if (!projectRow.IsPROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVENNull())
			{
				tASK_IS_EFFORT_DRIVEN = projectRow.PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN;
			}
			if (!projectRow.IsPROJ_OPT_DEF_TASK_TYPENull())
			{
				tASK_TYPE = projectRow.PROJ_OPT_DEF_TASK_TYPE;
			}
			ProjectDataSet.TaskDataTable task = dataset.Task;
			for (int j = 0; j < task.Rows.Count; j++)
			{
				ProjectDataSet.TaskRow taskRow = task[j];
				if (!taskRow.IsStatusManagerNull())
				{
					dictionary.Add(taskRow.TASK_UID, taskRow.StatusManager);
				}
				bool flag4 = ((task.Columns.Contains("TASK_IS_MANUAL") && !taskRow.IsTASK_IS_MANUALNull()) ? taskRow.TASK_IS_MANUAL : flag);
				if (task.Columns.Contains("TASK_SCHED_DUR_FMT") && !taskRow.IsTASK_SCHED_DUR_FMTNull() && !flag4)
				{
					taskRow.TASK_DUR_FMT = taskRow.TASK_SCHED_DUR_FMT;
				}
				if (task.Columns.Contains("TASK_SCHED_DUR") && !taskRow.IsTASK_SCHED_DURNull())
				{
					if (!flag4)
					{
						taskRow.TASK_DUR = taskRow.TASK_SCHED_DUR;
					}
					taskRow.SetTASK_SCHED_DURNull();
				}
				bool flag5 = taskRow.IsTASK_DUR_FMTNull();
				bool flag6 = taskRow.IsTASK_DUR_IS_ESTNull();
				SetEntityDefaults(task, taskRow, EntityData.Task.Info, null);
				if (taskRow.IsTASK_IS_EFFORT_DRIVENNull())
				{
					taskRow.TASK_IS_EFFORT_DRIVEN = tASK_IS_EFFORT_DRIVEN;
				}
				if (taskRow.IsTASK_TYPENull())
				{
					taskRow.TASK_TYPE = tASK_TYPE;
				}
				if (!flag5)
				{
					taskRow.DurationType = (Microsoft.Office.Project.Conversion.Utilities.DurationIsElapsed(taskRow.TASK_DUR_FMT) ? 1 : 0);
					taskRow.TASK_DUR_IS_EST = Microsoft.Office.Project.Conversion.Utilities.DurationIsEstimated(taskRow.TASK_DUR_FMT);
				}
				else
				{
					taskRow.TASK_DUR_FMT = (projectRow.PROJ_OPT_NEW_TASK_EST ? 39 : 7);
					if (!taskRow.IsDurationTypeNull())
					{
						bool flag7 = taskRow.DurationType != 0;
						bool flag8 = Microsoft.Office.Project.Conversion.Utilities.DurationIsElapsed(taskRow.TASK_DUR_FMT);
						if (flag8 != flag7)
						{
							if (flag7)
							{
								taskRow.TASK_DUR_FMT++;
							}
							else
							{
								taskRow.TASK_DUR_FMT--;
							}
						}
					}
					if (!flag6)
					{
						bool flag9 = Microsoft.Office.Project.Conversion.Utilities.DurationIsEstimated(taskRow.TASK_DUR_FMT);
						if (flag9 != taskRow.TASK_DUR_IS_EST)
						{
							if (flag9)
							{
								taskRow.TASK_DUR_FMT -= 32;
							}
							else
							{
								taskRow.TASK_DUR_FMT += 32;
							}
						}
					}
					else
					{
						taskRow.TASK_DUR_IS_EST = Microsoft.Office.Project.Conversion.Utilities.DurationIsEstimated(taskRow.TASK_DUR_FMT);
					}
				}
				if (task.Columns.Contains("TASK_SCHED_DUR_FMT") && !taskRow.IsTASK_SCHED_DUR_FMTNull())
				{
					taskRow.SetTASK_SCHED_DUR_FMTNull();
				}
				taskRow["TASK_LEVELING_DELAY_FMT"] = (projectRow.PROJ_OPT_NEW_TASK_EST ? 8 : 7);
				taskRow["TASK_PUBLISHED_UID"] = taskRow.TASK_UID;
			}
		}
		ProjectDataSet.AssignmentDataTable assignment = dataset.Assignment;
		for (int k = 0; k < assignment.Rows.Count; k++)
		{
			ProjectDataSet.AssignmentRow assignmentRow = assignment[k];
			if (!dictionary.TryGetValue(assignmentRow.TASK_UID, out var value))
			{
				value = _context.ResId;
			}
			SetAssignmentDefaults(assignment, assignmentRow, value);
			assignmentRow["WASSN_UPDATE_TRACKING_MODE"] = num;
		}
	}

	public static void SetAssignmentDefaults(ProjectDataSet.AssignmentDataTable assignmentTable, ProjectDataSet.AssignmentRow assignmentRow, Guid managerUid)
	{
		SetEntityDefaults(assignmentTable, assignmentRow, EntityData.Assignment.Info, null);
		assignmentRow["WRES_UID_MANAGER"] = managerUid;
	}

	private static void SetProjectSummaryTask(SchedulingData schedulingData, ProjectOutline outline)
	{
		IProject val = schedulingData.EngineData.Projects[schedulingData.ProjectUid];
		val.ProjectSummaryTaskGuid = outline.GetProjectSummaryTask(schedulingData.ProjectUid);
	}

	private static bool HasCustomFieldsChanged(DataTable dataTable)
	{
		if (dataTable == null)
		{
			return false;
		}
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			DataRow dataRow = dataTable.Rows[i];
			if (dataRow.RowState == DataRowState.Added || dataRow.RowState == DataRowState.Deleted)
			{
				return true;
			}
			if (dataRow.RowState != DataRowState.Modified)
			{
				continue;
			}
			for (int j = 0; j < dataTable.Columns.Count; j++)
			{
				if (dataRow[j] != null && !dataRow[j].Equals(dataRow[j, DataRowVersion.Original]))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool HasCustomFieldsChanged(ProjectDataSet dataset)
	{
		if (!HasCustomFieldsChanged(dataset.Tables["ProjectCustomFields"]) && !HasCustomFieldsChanged(dataset.Tables["TaskCustomFields"]) && !HasCustomFieldsChanged(dataset.Tables["ProjectResourceCustomFields"]))
		{
			return HasCustomFieldsChanged(dataset.Tables["AssignmentCustomFields"]);
		}
		return true;
	}

	private static bool IsCalcNeeded(ProjectDataSet dataset)
	{
		for (int i = 0; i < dataset.Project.Rows.Count; i++)
		{
			ProjectDataSet.ProjectRow projectRow = dataset.Project[i];
			if (!projectRow.IsCAL_UIDNull() || !projectRow.IsPROJ_INFO_FINISH_DATENull() || !projectRow.IsPROJ_INFO_SCHED_FROMNull() || !projectRow.IsPROJ_INFO_START_DATENull() || !projectRow.IsPROJ_INFO_STATUS_DATENull() || !projectRow.IsPROJ_INFO_CURRENT_DATENull() || !projectRow.IsPROJ_OPT_CRITICAL_SLACK_LIMITNull() || !projectRow.IsPROJ_OPT_MULT_CRITICAL_PATHSNull() || !projectRow.IsPROJ_OPT_HONOR_CONSTRAINTSNull() || !projectRow.IsPROJ_OPT_SPREAD_ACT_COSTSNull() || !projectRow.IsPROJ_OPT_CALC_ACT_COSTSNull() || !projectRow.IsPROJ_OPT_SPREAD_PCT_COMPNull() || !projectRow.IsPROJ_OPT_TASK_UPDATES_RESNull())
			{
				return true;
			}
		}
		for (int j = 0; j < dataset.Task.Rows.Count; j++)
		{
			ProjectDataSet.TaskRow taskRow = dataset.Task[j];
			if (!taskRow.IsTASK_CAL_UIDNull() || !taskRow.IsTASK_DEADLINENull() || !taskRow.IsTASK_START_DATENull() || !taskRow.IsTASK_FINISH_DATENull() || !taskRow.IsTASK_DURNull() || !taskRow.IsTASK_REM_DURNull() || !taskRow.IsTASK_DUR_FMTNull() || !taskRow.IsDurationTypeNull() || !taskRow.IsTASK_DUR_IS_ESTNull() || !taskRow.IsTASK_ACT_FINISHNull() || !taskRow.IsTASK_ACT_STARTNull() || !taskRow.IsTASK_PCT_COMPNull() || !taskRow.IsTASK_PCT_WORK_COMPNull() || !taskRow.IsTASK_WORKNull() || !taskRow.IsTASK_ACT_WORKNull() || !taskRow.IsTASK_REM_WORKNull() || !taskRow.IsTASK_COSTNull() || !taskRow.IsTASK_FIXED_COSTNull() || !taskRow.IsTASK_ACT_COSTNull() || !taskRow.IsTASK_FIXED_COST_ACCRUALNull() || !taskRow.IsTASK_CONSTRAINT_TYPENull() || !taskRow.IsTASK_CONSTRAINT_DATENull() || !taskRow.IsTASK_PRIORITYNull() || !taskRow.IsTASK_TYPENull() || !taskRow.IsTASK_OUTLINE_LEVELNull() || !taskRow.IsTASK_LEVELING_ADJUSTS_ASSNNull() || !taskRow.IsTASK_IS_EFFORT_DRIVENNull() || (taskRow.Table.Columns.Contains("TASK_IS_ACTIVE") && (!taskRow.IsTASK_IS_ACTIVENull() || !taskRow.IsTASK_IS_MANUALNull() || !taskRow.IsTASK_SCHED_STARTNull() || !taskRow.IsTASK_SCHED_FINISHNull() || !taskRow.IsTASK_SCHED_DURNull() || !taskRow.IsTASK_SCHED_DUR_FMTNull() || !taskRow.IsTASK_START_TXTNull() || !taskRow.IsTASK_FINISH_TXTNull() || !taskRow.IsTASK_DUR_TXTNull() || !taskRow.IsStatusManagerNull())))
			{
				return true;
			}
		}
		for (int k = 0; k < dataset.ProjectResource.Rows.Count; k++)
		{
			ProjectDataSet.ProjectResourceRow projectResourceRow = dataset.ProjectResource[k];
			if (!projectResourceRow.IsRES_ACCRUE_ATNull() || !projectResourceRow.IsRES_STD_RATENull() || !projectResourceRow.IsRES_OVT_RATENull() || !projectResourceRow.IsRES_COST_PER_USENull() || !projectResourceRow.IsRES_MAX_UNITSNull() || !projectResourceRow.IsRES_TYPENull())
			{
				return true;
			}
		}
		for (int l = 0; l < dataset.Assignment.Rows.Count; l++)
		{
			ProjectDataSet.AssignmentRow assignmentRow = dataset.Assignment[l];
			if (!assignmentRow.IsASSN_ACT_STARTNull() || !assignmentRow.IsASSN_ACT_FINISHNull() || !assignmentRow.IsASSN_WORK_CONTOURNull() || !assignmentRow.IsASSN_DELAYNull() || !assignmentRow.IsASSN_COST_RATE_TABLENull() || !assignmentRow.IsASSN_UNITSNull() || !assignmentRow.IsASSN_WORKNull() || !assignmentRow.IsASSN_ACT_WORKNull() || !assignmentRow.IsASSN_REG_WORKNull() || !assignmentRow.IsASSN_OVT_WORKNull() || !assignmentRow.IsASSN_REM_WORKNull() || !assignmentRow.IsASSN_ACT_OVT_WORKNull() || !assignmentRow.IsASSN_REM_OVT_WORKNull() || !assignmentRow.IsASSN_PCT_WORK_COMPLETENull() || !assignmentRow.IsASSN_BUDGET_WORKNull() || (assignmentRow.RowState == DataRowState.Modified && !assignmentRow.RES_UID.Equals(assignmentRow["RES_UID", DataRowVersion.Original])) || !assignmentRow.IsASSN_BUDGET_COSTNull())
			{
				return true;
			}
		}
		int num = 0;
		if (num < dataset.Dependency.Rows.Count)
		{
			return true;
		}
		if (HasCustomFieldsChanged(dataset))
		{
			return true;
		}
		return false;
	}

	private void LoadSchedulingData(bool isDelete, ref int revisionCounter, bool scheduledWithPcs)
	{
		_context.Error.SendTraceTag(947091817u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Loading scheduling data.", _existenceData.projectUid);
		ConvertAssignmentContoursToUpdatedCalendars(_context, _existenceData.projectUid, ref revisionCounter);
		_schedulingData.LoadData(isDelete, scheduledWithPcs);
		_context.Error.SendTraceTag(947091818u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Scheduling data loaded.", _existenceData.projectUid);
	}

	private void SaveSchedulingData(Guid projectUid, ModificationData modData, DataRowState operation, ProjectLocks projectLock, int revisionCounter, int revisionRank)
	{
		_context.Error.SendTraceTag(947091819u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Saving data.", projectUid);
		SetManagerUpdatedFlag(modData);
		_schedulingData.SaveData(modData, operation, projectLock, revisionCounter, revisionRank);
		_context.Error.SendTraceTag(947091820u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Data Saved.", projectUid);
	}

	private void SetManagerUpdatedFlag(ModificationData modData)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		if (_schedulingData == null || _schedulingData.NodeConsistencyData == null)
		{
			return;
		}
		HashSet<Guid> hashSet = new HashSet<Guid>();
		if (modData != null && modData.Assignments != null)
		{
			foreach (Modification assignment in modData.Assignments)
			{
				Modification val = assignment;
				if (!hashSet.Contains(val.Guid) && (int)val.State == 1)
				{
					hashSet.Add(val.Guid);
				}
			}
		}
		foreach (ProjectDataSet.AssignmentRow item in _schedulingData.UserData.Assignment)
		{
			if (item.RowState == DataRowState.Modified && !hashSet.Contains(item.ASSN_UID))
			{
				hashSet.Add(item.ASSN_UID);
			}
		}
		foreach (Guid item2 in hashSet)
		{
			IAssignmentNodeConsistency assignmentNodeConsistency = _schedulingData.NodeConsistencyData.Assignments[item2];
			if (assignmentNodeConsistency != null)
			{
				assignmentNodeConsistency.mgrUpdated = true;
			}
		}
	}

	internal static void ConvertAssignmentContoursToUpdatedCalendars(IPlatformContext context, Guid projGuid, ref int revisionCounter)
	{
		if (ConvertAssignmentContoursToUpdatedCalendarsInternal(context, projGuid))
		{
			Project.AcquireNextRevisionCounter(context, projGuid, out var _, out revisionCounter);
		}
		ULS.SendTraceTag(2433220u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Verbose, "Enterprise resources will be updated for project {0}", projGuid);
		UpdateEnterpriseResources(context, projGuid, revisionCounter);
		ULS.SendTraceTag(2433221u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Verbose, "Enterprise resources were updated for project {0}", projGuid);
	}

	private static bool ConvertAssignmentContoursToUpdatedCalendarsInternal(IPlatformContext context, Guid projGuid)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected O, but got Unknown
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected O, but got Unknown
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Expected O, but got Unknown
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Expected O, but got Unknown
		ULS.SendTraceTag(2433222u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Verbose, "Checking for updated calendars for project {0}", projGuid);
		CalendarUpdatesDataSet updatedEnterpriseCalendars = context.Dal.Working.Project.GetUpdatedEnterpriseCalendars(projGuid);
		HashSet<Guid> hashSet = new HashSet<Guid>();
		if (updatedEnterpriseCalendars == null || updatedEnterpriseCalendars.Calendars.Count == 0)
		{
			return false;
		}
		foreach (CalendarUpdatesDataSet.CalendarsRow calendar in updatedEnterpriseCalendars.Calendars)
		{
			hashSet.Add(calendar.CAL_UID);
		}
		ULS.SendTraceTag(2433223u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "Calendars {0} were updated for project {1}", PSDBUtility.GuidArrayToCommaDelimitedString(hashSet.ToArray()), projGuid);
		SvrDoc svrDoc = LoadDataAndGetSvrDocEdit(context, projGuid, out var dalDataAccess, out var dataAccess);
		AssnCntr assnCntr = svrDoc.GetAssnCntr();
		TaskCntr taskCntr = svrDoc.GetTaskCntr();
		Guid elapsedCalGuid = svrDoc.GetElapsedCalGuid();
		List<Guid> list = new List<Guid>();
		foreach (IAssignment item in (IEnumerable)((SchedulingEngineData)dataAccess).Assignments)
		{
			IAssignment val = item;
			AssnNode assnNode = assnCntr.FindAssnNode(val.Guid);
			TaskNode taskNode = taskCntr.FindTaskNode(val.TaskGuid);
			if (assnNode == null || taskNode == null || AssnCntr.IsCostResource(assnNode) || (AssnCntr.IsMaterialResource(assnNode) && assnCntr.ShouldUseMaterialResourceStrategy(assnNode, assnCntr.GetTaskAssignments(taskNode))))
			{
				continue;
			}
			List<Guid> usedCalendarList = assnCntr.GetUsedCalendarList(val.Guid);
			foreach (Guid item2 in usedCalendarList)
			{
				if (!(item2 == elapsedCalGuid))
				{
					if (hashSet.Contains(item2))
					{
						list.Add(val.Guid);
						break;
					}
					ICalData dataForCalendar = dataAccess.GetDataForCalendar(projGuid, item2);
					if (!dataForCalendar.fIsBase && hashSet.Contains(dataForCalendar.calInfo.BaseCalendarGuid))
					{
						list.Add(val.Guid);
						break;
					}
				}
			}
		}
		ULS.SendTraceTag(2433224u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "We need to recompute {0} assignments for project {1}", list.Count, projGuid);
		if (list.Count != 0)
		{
			ULS.SendTraceTag(2433225u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "Assignments {0} will be recomputed for project {1}", PSDBUtility.GuidArrayToCommaDelimitedString(list.ToArray()), projGuid);
			CalendarUpdater calendarUpdater = new CalendarUpdater(projGuid, dataAccess, dalDataAccess, updatedEnterpriseCalendars);
			AssignmentCalendarUpdateHelper assignmentCalendarUpdateHelper = new AssignmentCalendarUpdateHelper(assnCntr, calendarUpdater);
			assignmentCalendarUpdateHelper.RecalcContours(list);
			svrDoc = calendarUpdater.GetUpdatedSvrDoc();
			ModificationData val2 = new ModificationData();
			HashSet<Guid> hashSet2 = new HashSet<Guid>();
			foreach (Guid item3 in list)
			{
				IAssnData dataForAssignment = dataAccess.GetDataForAssignment(projGuid, item3);
				svrDoc.GetDataForAssignment(item3, dataForAssignment);
				val2.Assignments.Add(new Modification(item3, (ChangeState)1, 4611686018427387903L));
				hashSet2.Add(dataForAssignment.taskGuid);
			}
			foreach (Guid item4 in hashSet2)
			{
				svrDoc.GetDataForTask(item4, dataAccess.GetDataForTask(projGuid, item4));
				val2.Tasks.Add(new Modification(item4, (ChangeState)1, 4611686018427387903L, 4611686018427387903L));
			}
			val2.Projects.Add(new Modification(projGuid, (ChangeState)1, 4611686018427387903L));
			dalDataAccess.Save(val2, setAssnTimephasedRevCounter: false);
		}
		int projectRevisionCounter = dalDataAccess.GetProjectRevisionCounter(projGuid);
		SaveUpdatedCalendars(context, projGuid, updatedEnterpriseCalendars, projectRevisionCounter);
		return true;
	}

	private static void SaveUpdatedCalendars(IPlatformContext context, Guid projectUid, CalendarUpdatesDataSet calToUpdDs, int revCounter)
	{
		foreach (CalendarUpdatesDataSet.CalendarsRow calendar in calToUpdDs.Calendars)
		{
			context.Dal.Working.Project.UpdateEnterpriseCalendar(projectUid, calendar, revCounter);
		}
	}

	private static void UpdateEnterpriseResources(IPlatformContext context, Guid projUid, int revisionCounter)
	{
		Guid guid = new Guid("FC0B4C9D-136C-4C3B-ACE2-6BD163294F59");
		if (!SPKillSwitch.IsActivated(guid, "1/19/2018", "ProjectServer_FixCustomFieldsDeletedAfterSave") && FixCustomFieldsDeletedAfterSaveDatabaseUpgrade.IsInstalled(context.Dal))
		{
			context.Dal.Working.Project.UpdateEnterpriseResources(projUid, revisionCounter);
		}
		else
		{
			context.Dal.Working.Project.UpdateEnterpriseResources_Obsolete(projUid, revisionCounter);
		}
	}

	private static SvrDoc LoadDataAndGetSvrDocEdit(IPlatformContext context, Guid projGuid, out SchedulingDalDataAccess dalDataAccess, out SchedulingDataAccess dataAccess)
	{
		dataAccess = new SchedulingDataAccess(context);
		dalDataAccess = new SchedulingDalDataAccess(context, DataStoreEnum.WorkingStore, dataAccess, new CustomFields(context), new Project(context));
		dalDataAccess.AddSchedulingData(projGuid, includeDummyNodes: true);
		Microsoft.Office.Project.SvrDataEdit.SvrDataEdit svrDataEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dataAccess);
		return svrDataEdit.InitSvrEditForDoc(projGuid) as SvrDoc;
	}

	private void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (_projectData != null)
			{
				_projectData.Dispose();
				_projectData = null;
			}
			if (_formulaCalcedData != null)
			{
				_formulaCalcedData.Dispose();
				_formulaCalcedData = null;
			}
			if (_schedulingData != null)
			{
				_schedulingData.Dispose();
				_schedulingData = null;
			}
		}
		_disposed = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
