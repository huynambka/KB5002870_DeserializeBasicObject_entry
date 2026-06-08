using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Docs;
using Microsoft.Office.Project.DataEdit.Engagements;
using Microsoft.Office.Project.DataEdit.Links;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.ResourcePlans;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Document;

[Serializable]
internal class SvrDoc : ISvrDocEdit
{
	private ISvrDataAccess m_dataAccess;

	private Guid m_docGuid;

	private DocNode m_docNode;

	private CalCntr m_calCntr;

	private AssnCntr m_assnCntr;

	private TaskCntr m_taskCntr;

	private RscCntr m_rscCntr;

	private LinkCntr m_linkCntr;

	private EngagementContainer m_engagementContainer;

	private DocCntr m_docCntr;

	private SRACntr m_sraCntr;

	private ResourcePlanAssnCntr m_resPlanAssnCntr;

	private bool m_useProjectResources;

	private bool m_fLoggingEnabled;

	private int m_docInitError;

	private Func<Guid, Guid> m_assignmentGuidGenerator;

	public ISvrDataAccess dataAccess
	{
		get
		{
			return m_dataAccess;
		}
		set
		{
			m_dataAccess = value;
		}
	}

	public Guid docGuid => m_docGuid;

	public bool isVisibilityMode { get; set; }

	public bool useProjectResources
	{
		get
		{
			return m_useProjectResources;
		}
		set
		{
			m_useProjectResources = value;
		}
	}

	public string ProjName
	{
		get
		{
			return m_docNode.projName;
		}
		set
		{
			m_docNode.projName = value;
		}
	}

	public Guid projCalendar
	{
		get
		{
			return m_docNode.projCalendar;
		}
		set
		{
			m_docNode.projCalendar = value;
		}
	}

	public Guid baselineCalendar
	{
		get
		{
			return m_docNode.baselineCalendar;
		}
		set
		{
			m_docNode.baselineCalendar = value;
		}
	}

	public Guid elapsedCalendar
	{
		get
		{
			return m_docNode.elapsedCalendar;
		}
		set
		{
			m_docNode.elapsedCalendar = value;
		}
	}

	public bool fSchedFromStart
	{
		get
		{
			return m_docNode.fSchedFromStart;
		}
		set
		{
			m_docNode.fSchedFromStart = value;
		}
	}

	public DateTime dtStart
	{
		get
		{
			return m_docNode.dtStart;
		}
		set
		{
			m_docNode.dtStart = value;
		}
	}

	public DateTime dtCurrent
	{
		get
		{
			return m_docNode.dtCurrent;
		}
		set
		{
			m_docNode.dtCurrent = value;
		}
	}

	public DateTime dtStatus
	{
		get
		{
			return m_docNode.dtStatus;
		}
		set
		{
			m_docNode.dtStatus = value;
		}
	}

	public DateTime dtFinish
	{
		get
		{
			return m_docNode.dtFinish;
		}
		set
		{
			m_docNode.dtFinish = value;
		}
	}

	public bool fEditableActualCosts
	{
		get
		{
			return m_docNode.fEditableActualCosts;
		}
		set
		{
			m_docNode.fEditableActualCosts = value;
		}
	}

	public short durFormat
	{
		get
		{
			return m_docNode.durFormat;
		}
		set
		{
			m_docNode.durFormat = value;
		}
	}

	public short wrkFormat
	{
		get
		{
			return m_docNode.wrkFormat;
		}
		set
		{
			m_docNode.wrkFormat = value;
		}
	}

	public bool fEffortDriven
	{
		get
		{
			return m_docNode.fEffortDriven;
		}
		set
		{
			m_docNode.fEffortDriven = value;
		}
	}

	public bool fNewTasksEstimated
	{
		get
		{
			return m_docNode.fNewTasksEstimated;
		}
		set
		{
			m_docNode.fNewTasksEstimated = value;
		}
	}

	public short fixedCostAccrual
	{
		get
		{
			return m_docNode.fixedCostAccrual;
		}
		set
		{
			m_docNode.fixedCostAccrual = value;
		}
	}

	public short taskType
	{
		get
		{
			return m_docNode.taskType;
		}
		set
		{
			m_docNode.taskType = value;
		}
	}

	public bool fActualCostSpreadToStatus
	{
		get
		{
			return m_docNode.fActualCostSpreadToStatus;
		}
		set
		{
			m_docNode.fActualCostSpreadToStatus = value;
		}
	}

	public int minsPerDay
	{
		get
		{
			return m_docNode.minsPerDay;
		}
		set
		{
			m_docNode.minsPerDay = value;
		}
	}

	public int minsPerWeek
	{
		get
		{
			return m_docNode.minsPerWeek;
		}
		set
		{
			m_docNode.minsPerWeek = value;
		}
	}

	public short daysPerMonth
	{
		get
		{
			return m_docNode.daysPerMonth;
		}
		set
		{
			m_docNode.daysPerMonth = value;
		}
	}

	public DateTime defaultStartTime
	{
		get
		{
			return m_docNode.defaultStartTime;
		}
		set
		{
			m_docNode.defaultStartTime = value;
		}
	}

	public DateTime defaultFinishTime
	{
		get
		{
			return m_docNode.defaultFinishTime;
		}
		set
		{
			m_docNode.defaultFinishTime = value;
		}
	}

	public bool fMoveActualIfLater
	{
		get
		{
			return m_docNode.fMoveActualIfLater;
		}
		set
		{
			m_docNode.fMoveActualIfLater = value;
		}
	}

	public bool fMoveRemainingToStatus
	{
		get
		{
			return m_docNode.fMoveRemainingToStatus;
		}
		set
		{
			m_docNode.fMoveRemainingToStatus = value;
		}
	}

	public bool fMoveRemainingIfEarlier
	{
		get
		{
			return m_docNode.fMoveRemainingIfEarlier;
		}
		set
		{
			m_docNode.fMoveRemainingIfEarlier = value;
		}
	}

	public bool fMoveActualToStatus
	{
		get
		{
			return m_docNode.fMoveActualToStatus;
		}
		set
		{
			m_docNode.fMoveActualToStatus = value;
		}
	}

	public bool fNewTasksAreManual
	{
		get
		{
			return m_docNode.fNewTasksAreManual;
		}
		set
		{
			m_docNode.fNewTasksAreManual = value;
		}
	}

	public bool ApplyLogOnLoad
	{
		get
		{
			return m_docNode.ApplyLogOnLoad;
		}
		set
		{
			m_docNode.ApplyLogOnLoad = value;
		}
	}

	public bool LoadChangeLogOnLoad
	{
		get
		{
			return m_docNode.LoadChangeLogOnLoad;
		}
		set
		{
			m_docNode.LoadChangeLogOnLoad = value;
		}
	}

	public bool LoggingEnabled
	{
		get
		{
			return m_fLoggingEnabled;
		}
		set
		{
			m_fLoggingEnabled = value;
		}
	}

	public virtual bool ShouldUseTaskCalendars => true;

	public CalCntr GetCalCntr()
	{
		return m_calCntr;
	}

	public int initStatus()
	{
		return m_docInitError;
	}

	private void initWebProj()
	{
		if (WebProjAssert.AssertMethod == null)
		{
			WebProjAssert.AssertMethod = GetType().GetMethod("ULSWebProjAssert", new Type[2]
			{
				typeof(bool),
				typeof(string)
			});
		}
	}

	public static void ULSWebProjAssert(bool condition, string message)
	{
		if (!condition)
		{
			ULS.ShipAssertTag(943010928u, ULSCat.msoulscat_PS_ProjectOperations, false, message);
		}
	}

	public static void SetDataEditCaching(IPJContext context, bool enable)
	{
		ProjectDal.DataEditCaching.SetCachingForRequest(context, enable);
	}

	public SvrDoc(Guid docGuid, ISvrDataAccess dataAccess, SvrDoc entDoc)
		: this(docGuid, dataAccess, entDoc, null, bUseProjectResources: false)
	{
	}

	public SvrDoc(Guid docGuid, ISvrDataAccess dataAccess, SvrDoc entDoc, bool bUseProjectResources, IProjData projData = null)
		: this(docGuid, dataAccess, entDoc, null, bUseProjectResources, projData)
	{
	}

	public SvrDoc(Guid docGuid, ISvrDataAccess dataAccess, SvrDoc entDoc, SvrDoc resourcePool, bool bUseProjectResources, IProjData projData = null)
	{
		initWebProj();
		m_docGuid = docGuid;
		m_dataAccess = dataAccess;
		m_docInitError = 0;
		if (m_dataAccess != null)
		{
			if (projData == null)
			{
				projData = m_dataAccess.GetProjData(docGuid);
			}
			if (projData != null)
			{
				m_docNode = new DocNode(projData);
				isVisibilityMode = projData.isVisibilityMode;
			}
			else
			{
				m_docNode = new DocNode(docGuid);
			}
		}
		RscCntr rscCntr = ((resourcePool != null) ? resourcePool.GetRscCntr() : new RscCntr(this, entDoc));
		CalCntr calCntr = ((resourcePool != null) ? resourcePool.GetCalCntr() : new CalCntr(this, entDoc));
		SetContainers(new TaskCntr(this, entDoc), rscCntr, calCntr, new AssnCntr(this, entDoc), new LinkCntr(this, entDoc), new DocCntr(this, entDoc), new EngagementContainer(this, entDoc));
		if (entDoc != null)
		{
			GetCalCntr().DefaultCalendar = entDoc.GetCalCntr().DefaultCalendar;
		}
		if (m_dataAccess != null)
		{
			if (projData != null)
			{
				SetProjData(projData);
			}
			else
			{
				m_docInitError = 134217743;
			}
		}
		m_docNode.LoadChangeLogOnLoad = true;
		m_docNode.ApplyLogOnLoad = true;
		m_useProjectResources = bUseProjectResources;
	}

	public SvrDoc()
	{
		initWebProj();
	}

	public void SetContainers(TaskCntr taskCntr, RscCntr rscCntr, CalCntr calCntr, AssnCntr assnCntr = null, LinkCntr linkCntr = null, DocCntr docCntr = null, EngagementContainer engagementContainer = null)
	{
		m_assnCntr = assnCntr;
		m_rscCntr = rscCntr;
		m_taskCntr = taskCntr;
		m_calCntr = calCntr;
		m_linkCntr = linkCntr;
		m_docCntr = docCntr;
		m_engagementContainer = engagementContainer;
		if (m_docNode == null)
		{
			m_docNode = new DocNode(Guid.Empty);
		}
		CalNode calNode = m_calCntr.FindCalNode(m_calCntr.ElapsedCalendarNode.guid);
		if (calNode == null)
		{
			m_calCntr.AddElement(-1, new CalHelem(m_calCntr.ElapsedCalendarNode));
		}
		m_docNode.elapsedCalendar = m_calCntr.ElapsedCalendarNode.guid;
	}

	public int SetProjData(IProjData data)
	{
		m_docGuid = data.projGuid;
		DocNode docNode = (DocNode)GetDocCntr().FindProjNode(docGuid);
		if (docNode == null)
		{
			m_docCntr.AddElement(-1, new DocHelem(m_docNode));
		}
		else
		{
			SetDataForDocument(docGuid, data);
		}
		CalNode calNode = new CalNode(PSUtility.NewSequentialUid(), data.defaultCalendar, fIsBase: true);
		calNode.fHasResChanges = false;
		calNode.fIsBaseline = false;
		m_calCntr.DefaultCalendar = calNode;
		CalHelem helem = new CalHelem(calNode);
		m_calCntr.AddElement(-1, helem);
		return 0;
	}

	public IProjData GetProjData()
	{
		ULS.ShipAssertTag(926316851u, ULSCat.msoulscat_PS_ProjectOperations, m_calCntr != null);
		IProjData projData = new ProjData();
		projData.projGuid = m_docNode.docGuid;
		projData.projName = m_docNode.projName;
		projData.fSchedFromStart = m_docNode.fSchedFromStart;
		projData.dtStart = m_docNode.dtStart;
		projData.dtCurrent = m_docNode.dtCurrent;
		projData.dtStatus = m_docNode.dtStatus;
		projData.dtFinish = m_docNode.dtFinish;
		projData.projCalendar = m_docNode.projCalendar;
		projData.baselineCalendar = m_docNode.baselineCalendar;
		projData.minsPerDay = m_docNode.minsPerDay;
		projData.minsPerWeek = m_docNode.minsPerWeek;
		projData.daysPerMonth = m_docNode.daysPerMonth;
		projData.defaultStartTime = m_docNode.defaultStartTime;
		projData.defaultFinishTime = m_docNode.defaultFinishTime;
		projData.fMoveActualIfLater = m_docNode.fMoveActualIfLater;
		projData.fMoveRemainingToStatus = m_docNode.fMoveRemainingToStatus;
		projData.fMoveRemainingIfEarlier = m_docNode.fMoveRemainingIfEarlier;
		projData.fMoveActualToStatus = m_docNode.fMoveActualToStatus;
		projData.fNewTasksAreManual = m_docNode.fNewTasksAreManual;
		projData.defaultCalendar = m_calCntr.DefaultCalendar.calInfo;
		projData.fEditableActualCosts = m_docNode.fEditableActualCosts;
		projData.fActualCostSpreadToStatus = m_docNode.fActualCostSpreadToStatus;
		projData.durFormat = m_docNode.durFormat;
		projData.wrkFormat = m_docNode.wrkFormat;
		projData.fEffortDriven = m_docNode.fEffortDriven;
		projData.fNewTasksEstimated = m_docNode.fNewTasksEstimated;
		projData.fixedCostAccrual = m_docNode.fixedCostAccrual;
		projData.taskType = m_docNode.taskType;
		projData.currencySymbol = m_docNode.currencySymbol;
		projData.currencyDigits = m_docNode.currencyDigits;
		projData.currencyPosition = m_docNode.currencyPosition;
		projData.currencyCode = m_docNode.currencyCode;
		projData.trackingMode = m_docNode.trackingMode;
		projData.managerGuid = m_docNode.managerGuid;
		return projData;
	}

	public void Release()
	{
	}

	public TaskCntr GetTaskCntr()
	{
		return m_taskCntr;
	}

	public RscCntr GetRscCntr()
	{
		return m_rscCntr;
	}

	public AssnCntr GetAssnCntr()
	{
		return m_assnCntr;
	}

	public LinkCntr GetLinkCntr()
	{
		return m_linkCntr;
	}

	public EngagementContainer GetEngagementContainer()
	{
		return m_engagementContainer;
	}

	public DocCntr GetDocCntr()
	{
		return m_docCntr;
	}

	public SRACntr GetSRACntr()
	{
		return m_sraCntr;
	}

	public void SetSRACntr(SRACntr sraCntr)
	{
		m_sraCntr = sraCntr;
	}

	public ResourcePlanAssnCntr GetResourcePlanAssnCntr()
	{
		return m_resPlanAssnCntr;
	}

	public void SetResourcePlanAssnCntr(ResourcePlanAssnCntr resPlanAssnCntr)
	{
		m_resPlanAssnCntr = resPlanAssnCntr;
	}

	public bool IsScheduleFromStart()
	{
		return fSchedFromStart;
	}

	public bool IsEditableActualCosts()
	{
		return fEditableActualCosts;
	}

	public bool IncreaseActualWorkOnCompletedTaskDurationIncrease()
	{
		return false;
	}

	public bool ActualCostsSpreadsToStatus()
	{
		return fActualCostSpreadToStatus;
	}

	public DateTime GetStatusDate()
	{
		DateTime now = DateTime.Now;
		if (dtStatus != WinConst.s_bad_date && dtStatus > now)
		{
			now = m_docNode.dtStatus;
		}
		return now;
	}

	public DateTime GetStatusIfNotCurrentDate()
	{
		DateTime now = DateTime.Now;
		if (now != dtStatus && dtStatus != WinConst.s_bad_date)
		{
			now = dtStatus;
		}
		return now;
	}

	public DateTime GetProjStart()
	{
		return (dtStart != WinConst.s_bad_date) ? dtStart : (dtStart = DateTime.Now);
	}

	public DateTime GetProjFinish()
	{
		return (dtFinish != WinConst.s_bad_date) ? dtFinish : (dtFinish = DateTime.Now);
	}

	public int GetMinsPerDay()
	{
		return minsPerDay;
	}

	public Guid GetProjectCalGuid()
	{
		return projCalendar;
	}

	public Guid GetBaselineCalGuid()
	{
		return baselineCalendar;
	}

	public CalNode GetProjectCal()
	{
		CalNode calNode = GetCalCntr().FindCalNode(GetProjectCalGuid());
		if (calNode == null)
		{
			calNode = GetCalCntr().StandardCalendar;
			projCalendar = calNode.guid;
		}
		return calNode;
	}

	public Guid GetElapsedCalGuid()
	{
		return elapsedCalendar;
	}

	public void SetDataAccess(ISvrDataAccess dataAccess)
	{
		m_dataAccess = dataAccess;
	}

	public int InitDocument(Guid docGuid)
	{
		int result = 0;
		m_docGuid = docGuid;
		if (m_dataAccess != null)
		{
			IProjData projData = m_dataAccess.GetProjData(docGuid);
			if (projData != null)
			{
				SetProjData(projData);
			}
		}
		return result;
	}

	private static int GetPropertyIndex(uint[] setdataOrdering, uint propertyID)
	{
		for (int i = 0; i < setdataOrdering.Length; i++)
		{
			if (setdataOrdering[i] == propertyID)
			{
				return i;
			}
		}
		return -1;
	}

	private static void OrderProperties(uint[] setdataOrdering, uint[] propertyID, uint[] orderedPropertyID)
	{
		int num = setdataOrdering.Length;
		for (int i = 0; i < orderedPropertyID.Length; i++)
		{
			orderedPropertyID[i] = uint.MaxValue;
		}
		for (uint num2 = 0u; num2 < propertyID.Length; num2++)
		{
			int propertyIndex = GetPropertyIndex(setdataOrdering, propertyID[num2]);
			if (propertyIndex == -1)
			{
				orderedPropertyID[num++] = num2;
			}
			else
			{
				orderedPropertyID[propertyIndex] = num2;
			}
		}
	}

	public int SetData(int entityID, Guid guid, uint[] propertyID, object[] obj, out uint failedPid)
	{
		int num = 0;
		uint[] array = null;
		failedPid = 0u;
		if (propertyID == null || obj == null || propertyID.Length != obj.Length || propertyID.Length == 0)
		{
			return num;
		}
		switch (entityID)
		{
		case 1:
			array = new uint[TaskConst.SetDataOrdering.Length + propertyID.Length];
			OrderProperties(TaskConst.SetDataOrdering, propertyID, array);
			break;
		case 3:
			array = new uint[AssnConst.SetDataOrdering.Length + propertyID.Length];
			OrderProperties(AssnConst.SetDataOrdering, propertyID, array);
			break;
		default:
		{
			array = new uint[propertyID.Length];
			for (uint num2 = 0u; num2 < propertyID.Length; num2++)
			{
				array[num2] = num2;
			}
			break;
		}
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != uint.MaxValue)
			{
				num = SetData(entityID, guid, propertyID[array[i]], obj[array[i]]);
				if (num != 0 && num != 134217732 && num != 134217730)
				{
					failedPid = propertyID[array[i]];
					break;
				}
			}
		}
		return num;
	}

	public int SetData(int entityID, Guid guid, uint propertyID, object obj)
	{
		int num = 0;
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityID);
		return cntrFromEntity.SetData(guid, propertyID, obj);
	}

	public int SetCustomFieldData(int entityID, Guid guid, Guid propertyID, object obj)
	{
		return SetCustomFieldData(entityID, guid, propertyID, obj, isMultiValued: false);
	}

	public int SetCustomFieldData(int entityID, Guid guid, Guid propertyID, object obj, bool isMultiValued)
	{
		int num = 0;
		switch (entityID)
		{
		case 1:
		{
			TaskCntr taskCntr = GetTaskCntr();
			return taskCntr.SetCustomFieldData(guid, propertyID, obj, isMultiValued);
		}
		case 2:
		{
			RscCntr rscCntr = GetRscCntr();
			return rscCntr.SetCustomFieldData(guid, propertyID, obj, isMultiValued);
		}
		case 3:
		{
			AssnCntr assnCntr = GetAssnCntr();
			return assnCntr.SetCustomFieldData(guid, propertyID, obj, isMultiValued);
		}
		case 7:
		{
			DocCntr docCntr = GetDocCntr();
			return docCntr.SetCustomFieldData(guid, propertyID, obj, isMultiValued);
		}
		default:
			throw new ArgumentException("assert - invalid argument ");
		}
	}

	public int SetCustomFieldName(int entityID, Guid propertyID, string name)
	{
		int num = 0;
		switch (entityID)
		{
		case 1:
		{
			TaskCntr taskCntr = GetTaskCntr();
			return taskCntr.SetCustomFieldName(propertyID, name);
		}
		case 2:
		{
			RscCntr rscCntr = GetRscCntr();
			return rscCntr.SetCustomFieldName(propertyID, name);
		}
		case 3:
		{
			AssnCntr assnCntr = GetAssnCntr();
			return assnCntr.SetCustomFieldName(propertyID, name);
		}
		case 7:
		{
			DocCntr docCntr = GetDocCntr();
			return docCntr.SetCustomFieldName(propertyID, name);
		}
		default:
			throw new ArgumentException("assert - invalid argument ");
		}
	}

	public int GetCustomFieldName(int entityID, Guid propertyID, out string name)
	{
		int num = 0;
		switch (entityID)
		{
		case 1:
		{
			TaskCntr taskCntr = GetTaskCntr();
			return taskCntr.GetCustomFieldName(propertyID, out name);
		}
		case 2:
		{
			RscCntr rscCntr = GetRscCntr();
			return rscCntr.GetCustomFieldName(propertyID, out name);
		}
		case 3:
		{
			AssnCntr assnCntr = GetAssnCntr();
			return assnCntr.GetCustomFieldName(propertyID, out name);
		}
		case 7:
		{
			DocCntr docCntr = GetDocCntr();
			return docCntr.GetCustomFieldName(propertyID, out name);
		}
		default:
			throw new ArgumentException("assert - invalid argument ");
		}
	}

	public int SetCustomFieldType(int entityID, Guid propertyID, CustomField.LocalType cfType)
	{
		int num = 0;
		switch (entityID)
		{
		case 1:
		{
			TaskCntr taskCntr = GetTaskCntr();
			return taskCntr.SetCustomFieldType(propertyID, cfType);
		}
		case 2:
		{
			RscCntr rscCntr = GetRscCntr();
			return rscCntr.SetCustomFieldType(propertyID, cfType);
		}
		case 3:
		{
			AssnCntr assnCntr = GetAssnCntr();
			return assnCntr.SetCustomFieldType(propertyID, cfType);
		}
		case 7:
		{
			DocCntr docCntr = GetDocCntr();
			return docCntr.SetCustomFieldType(propertyID, cfType);
		}
		default:
			throw new ArgumentException("assert - invalid argument ");
		}
	}

	public int GetCustomFieldType(int entityID, Guid propertyID, out CustomField.LocalType cfType)
	{
		int num = 0;
		switch (entityID)
		{
		case 1:
		{
			TaskCntr taskCntr = GetTaskCntr();
			return taskCntr.GetCustomFieldType(propertyID, out cfType);
		}
		case 2:
		{
			RscCntr rscCntr = GetRscCntr();
			return rscCntr.GetCustomFieldType(propertyID, out cfType);
		}
		case 3:
		{
			AssnCntr assnCntr = GetAssnCntr();
			return assnCntr.GetCustomFieldType(propertyID, out cfType);
		}
		case 7:
		{
			DocCntr docCntr = GetDocCntr();
			return docCntr.GetCustomFieldType(propertyID, out cfType);
		}
		default:
			throw new ArgumentException("assert - invalid argument ");
		}
	}

	public int SetPeriodData(int entityID, Guid guid, uint propertyID, DateTime dtStart, DateTime dtEnd, object obj, bool fRollup, bool fDisableSlowTaskRecompution)
	{
		int num = 0;
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityID);
		return cntrFromEntity.SetPeriodData(guid, propertyID, dtStart, dtEnd, obj, fRollup, fDisableSlowTaskRecompution);
	}

	public void DoesChangeAffectTask(uint propertyID, out bool fRecomputeWork, out bool fRecomputeDur)
	{
		fRecomputeWork = false;
		fRecomputeDur = false;
		switch (propertyID)
		{
		case 251658246u:
		case 251658247u:
		case 251658248u:
		case 251658249u:
		case 251658250u:
		case 251658251u:
			fRecomputeWork = true;
			fRecomputeDur = true;
			break;
		case 251658252u:
		case 251658253u:
		case 251658254u:
		case 251658255u:
		case 251658256u:
		case 251658257u:
		case 251658258u:
			fRecomputeDur = true;
			break;
		}
	}

	public void RecomputeTask(Guid taskGuid, bool fRecomputeWork, bool fRecomputeDur, bool bSetDirty, bool fAssignmentsChanging)
	{
		TaskCntr taskCntr = GetTaskCntr();
		if (fRecomputeWork)
		{
			taskCntr.RecomputeTaskWork(taskGuid, fAssignmentsChanging);
		}
		if (fRecomputeDur)
		{
			taskCntr.RecomputeTaskDur(taskGuid, fSetAssnDirty: false);
		}
		TaskNode taskNode = taskCntr.FindTaskNode(taskGuid);
		if (bSetDirty)
		{
			taskCntr.SetNodeDirty(taskNode, fDirty: true);
		}
		taskCntr.ComputeCosts(taskNode);
	}

	public object GetData(int entityID, Guid guid, uint propertyID)
	{
		object obj = null;
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityID);
		return cntrFromEntity.GetData(guid, propertyID);
	}

	public object GetCustomFieldData(int entityID, Guid guid, Guid propertyID)
	{
		object obj = null;
		switch (entityID)
		{
		case 1:
		{
			TaskCntr taskCntr = GetTaskCntr();
			return taskCntr.GetCustomFieldData(guid, propertyID);
		}
		case 2:
		{
			RscCntr rscCntr = GetRscCntr();
			return rscCntr.GetCustomFieldData(guid, propertyID);
		}
		case 3:
		{
			AssnCntr assnCntr = GetAssnCntr();
			return assnCntr.GetCustomFieldData(guid, propertyID);
		}
		case 7:
		{
			DocCntr docCntr = GetDocCntr();
			return docCntr.GetCustomFieldData(guid, propertyID);
		}
		default:
			throw new ArgumentException("assert - invalid argument ");
		}
	}

	public ArrayList GetAllLoadedData(int entityID)
	{
		return GetLoadedData(entityID, changedOnly: false);
	}

	public ArrayList GetAllEntitiesChanged(int entityID)
	{
		return GetLoadedData(entityID, changedOnly: true);
	}

	public List<Guid> GetGuidsOfAllEntitiesChanged(int entityID)
	{
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityID);
		List<Guid> list = new List<Guid>(cntrFromEntity.NumHelems());
		for (int i = 0; i < cntrFromEntity.NumHelems(); i++)
		{
			if (!(cntrFromEntity.GetGuid(i) == Guid.Empty))
			{
				ProjHelem helem = cntrFromEntity.GetHelem(i);
				ULS.ShipAssertTag(1768319346u, ULSCat.msoulscat_PS_ProjectOperations, helem != null);
				ProjNode node = helem.node;
				ULS.ShipAssertTag(1768319347u, ULSCat.msoulscat_PS_ProjectOperations, node != null);
				if (node.fNodeDirty && !node.fdeleted)
				{
					list.Add(node.guid);
				}
			}
		}
		return list;
	}

	public List<Guid> GetGuidsOfAllEntitiesDeleted(int entityID)
	{
		return GetAllNodesDeleted(entityID)?.Select((ProjNode node) => node.guid).ToList();
	}

	public List<Guid> GetGuidsOfAllEntitiesCreated(int entityID)
	{
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityID);
		List<Guid> list = new List<Guid>(cntrFromEntity.NumHelems());
		for (int i = 0; i < cntrFromEntity.NumHelems(); i++)
		{
			ProjHelem helem = cntrFromEntity.GetHelem(i);
			ULS.ShipAssertTag(1953722480u, ULSCat.msoulscat_PS_ProjectOperations, helem != null);
			ProjNode node = helem.node;
			ULS.ShipAssertTag(1953722481u, ULSCat.msoulscat_PS_ProjectOperations, node != null);
			if (node.fnew && !node.fdeleted)
			{
				list.Add(node.guid);
			}
		}
		return list;
	}

	public int SetDirty(int entityId, Guid guid, bool fDirty)
	{
		ProjNode projNode = null;
		ProjCntr projCntr = null;
		switch (entityId)
		{
		case 1:
		{
			TaskCntr taskCntr = GetTaskCntr();
			projNode = taskCntr.FindTaskNode(guid);
			projCntr = taskCntr;
			break;
		}
		case 2:
		{
			RscCntr rscCntr = GetRscCntr();
			projNode = rscCntr.FindRscNode(guid);
			projCntr = rscCntr;
			break;
		}
		case 3:
		{
			AssnCntr assnCntr = GetAssnCntr();
			projNode = assnCntr.FindAssnNode(guid);
			projCntr = assnCntr;
			break;
		}
		case 8:
		{
			EngagementContainer engagementContainer = GetEngagementContainer();
			projNode = engagementContainer.FindEngagementNode(guid);
			projCntr = engagementContainer;
			break;
		}
		}
		if (projCntr == null)
		{
			throw new ArgumentException("assert - invalid argument ");
		}
		if (projNode == null)
		{
			return 134217734;
		}
		projCntr.SetNodeDirty(projNode, fDirty);
		return 0;
	}

	public ArrayList GetLoadedData(int entityID, bool changedOnly)
	{
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityID);
		ArrayList arrayList = new ArrayList(cntrFromEntity.NumHelems());
		for (int i = 0; i < cntrFromEntity.NumHelems(); i++)
		{
			if (cntrFromEntity.GetGuid(i) == Guid.Empty)
			{
				continue;
			}
			ProjHelem helem = cntrFromEntity.GetHelem(i);
			ULS.ShipAssertTag(926316852u, ULSCat.msoulscat_PS_ProjectOperations, helem != null);
			switch (entityID)
			{
			case 1:
			{
				TaskNode taskNode = helem.node as TaskNode;
				ULS.ShipAssertTag(926316853u, ULSCat.msoulscat_PS_ProjectOperations, taskNode != null);
				if (!changedOnly || cntrFromEntity.IsNodeDirty(taskNode))
				{
					arrayList.Add(taskNode.GetTaskData());
				}
				break;
			}
			case 2:
			{
				RscNode rscNode = helem.node as RscNode;
				ULS.ShipAssertTag(926316854u, ULSCat.msoulscat_PS_ProjectOperations, rscNode != null);
				if (!changedOnly || cntrFromEntity.IsNodeDirty(rscNode))
				{
					arrayList.Add(rscNode.GetRscData());
				}
				break;
			}
			case 3:
			{
				AssnNode assnNode = helem.node as AssnNode;
				ULS.ShipAssertTag(926316855u, ULSCat.msoulscat_PS_ProjectOperations, assnNode != null);
				if (!changedOnly || cntrFromEntity.IsNodeDirty(assnNode))
				{
					arrayList.Add(assnNode.GetAssnData());
				}
				break;
			}
			case 4:
			{
				CalNode calNode = helem.node as CalNode;
				ULS.ShipAssertTag(926316856u, ULSCat.msoulscat_PS_ProjectOperations, calNode != null);
				if (!changedOnly || cntrFromEntity.IsNodeDirty(calNode))
				{
					arrayList.Add(calNode.GetCalData());
				}
				break;
			}
			case 6:
			{
				LinkNode linkNode = helem.node as LinkNode;
				ULS.ShipAssertTag(1768319348u, ULSCat.msoulscat_PS_ProjectOperations, linkNode != null);
				if (!changedOnly || cntrFromEntity.IsNodeDirty(linkNode))
				{
					arrayList.Add(linkNode.GetLinkData());
				}
				break;
			}
			case 8:
			{
				EngagementNode engagementNode = helem.node as EngagementNode;
				ULS.ShipAssertTag(6867082u, ULSCat.msoulscat_PS_ProjectOperations, engagementNode != null);
				if (!changedOnly || cntrFromEntity.IsNodeDirty(engagementNode))
				{
					arrayList.Add(engagementNode.GetEngagementData());
				}
				break;
			}
			case 7:
			{
				DocNode docNode = helem.node as DocNode;
				ULS.ShipAssertTag(1920493666u, ULSCat.msoulscat_PS_ProjectOperations, docNode != null);
				if (!changedOnly || cntrFromEntity.IsNodeDirty(docNode))
				{
					arrayList.Add(docNode.GetDocData());
				}
				break;
			}
			}
		}
		return arrayList;
	}

	public ITaskData GetDataForTask(Guid guidTask)
	{
		if (GetTaskCntr().FindTaskNode(guidTask) == null)
		{
			return null;
		}
		ITaskData taskData = new TaskData();
		GetDataForTask(guidTask, taskData);
		return taskData;
	}

	public void GetDataForTask(Guid guidTask, ITaskData taskData)
	{
		TaskCntr taskCntr = GetTaskCntr();
		TaskNode taskNode = taskCntr.FindTaskNode(guidTask);
		if (taskNode != null)
		{
			taskNode.GetTaskData(taskData);
			taskData.wrkRegular = TaskCntr.PeekRegularWork(taskNode);
			taskData.wrkOvt = TaskCntr.PeekOvtWork(taskNode);
			taskData.costRegular = TaskCntr.PeekRegularCost(taskNode);
			taskData.costOvt = TaskCntr.PeekOvtCost(taskNode);
		}
	}

	public IRscData GetDataForResource(Guid guidRsc)
	{
		if (GetRscCntr().FindRscNode(guidRsc) == null)
		{
			return null;
		}
		IRscData rscData = new RscData();
		GetDataForResource(guidRsc, rscData);
		return rscData;
	}

	public void GetDataForResource(Guid guidRsc, IRscData rscData)
	{
		RscCntr rscCntr = GetRscCntr();
		RscNode rscNode = rscCntr.FindRscNode(guidRsc);
		if (rscNode != null)
		{
			rscNode.GetRscData(rscData);
			rscData.wrkRegular = RscCntr.PeekRegularWork(rscNode);
			rscData.wrkOvt = RscCntr.PeekOvtWork(rscNode);
			rscData.costRegular = RscCntr.PeekRegularCost(rscNode);
			rscData.costOvt = RscCntr.PeekOvtCost(rscNode);
		}
	}

	public ICalData GetDataForCalendar(Guid calGuid)
	{
		CalNode calNode = GetCalCntr().FindCalNode(calGuid);
		if (calNode != null)
		{
			return calNode.GetCalData();
		}
		if (m_dataAccess == null)
		{
			return null;
		}
		return m_dataAccess.GetDataForCalendar(docGuid, calGuid);
	}

	public void GetDataForCalendar(Guid calGuid, ICalData calData)
	{
		GetCalCntr().FindCalNode(calGuid)?.GetCalData(calData);
	}

	public IAssnData GetDataForAssignment(Guid guidAssn)
	{
		if (GetAssnCntr().FindAssnNode(guidAssn) == null)
		{
			return null;
		}
		IAssnData assnData = new AssnData();
		GetDataForAssignment(guidAssn, assnData);
		return assnData;
	}

	public void GetDataForAssignment(Guid guidAssn, IAssnData assnData)
	{
		AssnCntr assnCntr = GetAssnCntr();
		AssnNode assnNode = assnCntr.FindAssnNode(guidAssn);
		if (assnNode != null)
		{
			assnNode.GetAssnData(assnData);
			assnData.wrkRegular = AssnCntr.PeekRegularWork(assnNode);
			assnData.wrkOvt = AssnCntr.PeekOvtWork(assnNode);
			assnData.costRegular = AssnCntr.PeekRegularCost(assnNode);
			assnData.costOvt = AssnCntr.PeekOvtCost(assnNode);
		}
	}

	public ILinkData GetDataForLink(Guid guidLink)
	{
		if (GetLinkCntr().FindLinkNode(guidLink) == null)
		{
			return null;
		}
		ILinkData linkData = new LinkData();
		GetDataForLink(guidLink, linkData);
		return linkData;
	}

	public void GetDataForLink(Guid guidLink, ILinkData linkData)
	{
		LinkCntr linkCntr = GetLinkCntr();
		linkCntr.FindLinkNode(guidLink)?.GetLinkData(linkData);
	}

	public IEngagementData GetDataForEngagement(Guid guidEngagement)
	{
		if (GetEngagementContainer().FindEngagementNode(guidEngagement) == null)
		{
			return null;
		}
		IEngagementData engagementData = new EngagementData();
		GetDataForEngagement(guidEngagement, engagementData);
		return engagementData;
	}

	public void GetDataForEngagement(Guid guidEngagement, IEngagementData engagementData)
	{
		EngagementContainer engagementContainer = GetEngagementContainer();
		engagementContainer.FindEngagementNode(guidEngagement)?.GetEngagementData(engagementData);
	}

	public IProjData GetDataForDoc(Guid guidDoc)
	{
		if (GetDocCntr().FindProjNode(guidDoc) == null)
		{
			return null;
		}
		IProjData projData = new ProjData();
		GetDataForDoc(guidDoc, projData);
		return projData;
	}

	public void GetDataForDoc(Guid guidDoc, IProjData docData)
	{
		DocCntr docCntr = GetDocCntr();
		((DocNode)docCntr.FindProjNode(guidDoc))?.GetDocData(docData);
	}

	public void LoadAssignment(Guid guidAssn)
	{
		AssnCntr assnCntr = GetAssnCntr();
		assnCntr.FindAssnNode(guidAssn);
	}

	public void LoadTask(Guid guidTask)
	{
		TaskCntr taskCntr = GetTaskCntr();
		taskCntr.FindTaskNode(guidTask);
	}

	public void LoadResource(Guid guidRsc)
	{
		RscCntr rscCntr = GetRscCntr();
		rscCntr.FindRscNode(guidRsc);
	}

	public void LoadDocument(Guid guidDoc)
	{
		DocCntr docCntr = GetDocCntr();
		docCntr.FindProjNode(guidDoc);
	}

	public void LoadEngagement(Guid guidEngagement)
	{
		EngagementContainer engagementContainer = GetEngagementContainer();
		engagementContainer.FindEngagementNode(guidEngagement);
	}

	public int SetDataForTask(Guid guidTask, ITaskData taskData)
	{
		TaskCntr taskCntr = GetTaskCntr();
		int result = 0;
		if (taskCntr != null)
		{
			TaskNode taskNode = taskCntr.FindTaskNode(guidTask);
			if (taskNode == null)
			{
				result = 134217734;
			}
			taskNode = new TaskNode(taskData);
			taskCntr.SetProjNode(guidTask, taskNode);
		}
		return result;
	}

	public int SetDataForResource(Guid guidRsc, IRscData rscData)
	{
		RscCntr rscCntr = GetRscCntr();
		int result = 0;
		if (rscCntr != null)
		{
			RscNode rscNode = rscCntr.FindRscNode(guidRsc);
			if (rscNode == null)
			{
				result = 134217734;
			}
			rscNode = new RscNode(rscData);
			rscCntr.SetProjNode(guidRsc, rscNode);
		}
		return result;
	}

	public int SetDataForAssignment(Guid guidAssn, IAssnData assnData)
	{
		AssnCntr assnCntr = GetAssnCntr();
		int result = 0;
		if (assnCntr != null)
		{
			AssnNode assnNode = assnCntr.FindAssnNode(guidAssn);
			if (assnNode == null)
			{
				result = 134217734;
			}
			bool sysIgnoreResourceCalendar = assnNode.SysIgnoreResourceCalendar;
			assnNode = new AssnNode(assnData);
			assnCntr.FixAssnRscData(assnNode);
			assnCntr.FixAssnNode(assnNode);
			assnCntr.SetProjNode(guidAssn, assnNode);
			if (sysIgnoreResourceCalendar)
			{
				assnNode.SetInternalIgnoreResourceCalendar(assnCntr, sysIgnoreResourceCalendar);
			}
		}
		return result;
	}

	public int SetDataForCalendar(Guid guidCal, ICalData calData)
	{
		CalCntr calCntr = GetCalCntr();
		int result = 0;
		if (calCntr != null)
		{
			CalNode calNode = calCntr.FindCalNode(guidCal);
			if (calNode == null)
			{
				result = 134217734;
			}
			calNode = new CalNode(calData);
			calCntr.SetProjNode(guidCal, calNode);
		}
		return result;
	}

	public int SetDataForDocument(Guid guidDoc, IProjData docData)
	{
		DocCntr docCntr = GetDocCntr();
		int result = 0;
		if (docCntr != null)
		{
			DocNode docNode = (DocNode)docCntr.FindProjNode(guidDoc);
			if (docNode == null)
			{
				result = 134217734;
			}
			docNode = new DocNode(docData);
			docCntr.SetProjNode(guidDoc, docNode);
			m_docNode = docNode;
		}
		return result;
	}

	public int SetDataForEngagement(Guid guidEngagement, IEngagementData engagementData)
	{
		int result = 0;
		EngagementContainer engagementContainer = GetEngagementContainer();
		if (engagementContainer != null)
		{
			EngagementNode node = engagementContainer.FindEngagementNode(guidEngagement);
			node = engagementContainer.SetEngagementData(node, engagementData);
			engagementContainer.SetProjNode(guidEngagement, node);
		}
		return result;
	}

	public ProjCntr GetCntrFromEntity(int entityID)
	{
		ProjCntr projCntr = null;
		switch (entityID)
		{
		case 1:
			return GetTaskCntr();
		case 2:
			return GetRscCntr();
		case 3:
			return GetAssnCntr();
		case 4:
			return GetCalCntr();
		case 6:
			return GetLinkCntr();
		case 8:
			return GetEngagementContainer();
		case 7:
			return GetDocCntr();
		default:
			projCntr = null;
			throw new ArgumentException("assert - invalid argument ");
		}
	}

	public object GetPeriodData(int entityID, Guid guid, uint propertyID, DateTime dtStart, DateTime dtEnd)
	{
		object obj = null;
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityID);
		return cntrFromEntity.GetPeriodData(guid, propertyID, dtStart, dtEnd);
	}

	public bool HasChanges()
	{
		bool flag = false;
		ProjCntr taskCntr = GetTaskCntr();
		flag |= taskCntr.IsCntrDirty();
		taskCntr = GetRscCntr();
		flag |= taskCntr.IsCntrDirty();
		taskCntr = GetAssnCntr();
		flag |= taskCntr.IsCntrDirty();
		taskCntr = GetCalCntr();
		flag |= taskCntr.IsCntrDirty();
		taskCntr = GetDocCntr();
		flag |= taskCntr.IsCntrDirty();
		taskCntr = GetEngagementContainer();
		return flag | taskCntr.IsCntrDirty();
	}

	public bool HasChanges(int entityID, Guid guid)
	{
		bool result = false;
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityID);
		if (cntrFromEntity != null)
		{
			ProjNode projNode = cntrFromEntity.FindProjNode(guid);
			if (projNode != null)
			{
				result = cntrFromEntity.IsNodeDirty(projNode);
			}
		}
		return result;
	}

	public bool IsPropertyChanged(int entityID, Guid guid, uint propertyID)
	{
		bool flag = true;
		return GetCntrFromEntity(entityID)?.IsPropDirty(guid, propertyID) ?? flag;
	}

	public uint[] GetAllPropertiesChanged(int entityID, Guid guid)
	{
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityID);
		uint[] result = null;
		if (cntrFromEntity != null)
		{
			result = cntrFromEntity.GetAllPropertiesChanged(guid);
		}
		return result;
	}

	public void ClearAllPropertiesForEntity(int entityID, Guid guid)
	{
		GetCntrFromEntity(entityID)?.ClearHelemDirty(guid);
	}

	public void ClearAllDocProperties()
	{
		ProjCntr taskCntr = GetTaskCntr();
		taskCntr.ClearAllHelemDirty();
		taskCntr = GetRscCntr();
		taskCntr.ClearAllHelemDirty();
		taskCntr = GetAssnCntr();
		taskCntr.ClearAllHelemDirty();
		taskCntr = GetCalCntr();
		taskCntr.ClearAllHelemDirty();
		taskCntr = GetDocCntr();
		taskCntr.ClearAllHelemDirty();
		taskCntr = GetEngagementContainer();
		taskCntr.ClearAllHelemDirty();
	}

	public ChangeLog GetChangeLog(int entityID, Guid guid)
	{
		ChangeLog changeLog = null;
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityID);
		return cntrFromEntity.GetChangeLog(guid);
	}

	public void ClearChangeLog(int entityID, Guid guid)
	{
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityID);
		cntrFromEntity.ClearChangeLog(guid);
	}

	public void ClearAllChangeLogs()
	{
		ProjCntr taskCntr = GetTaskCntr();
		taskCntr.ClearAllChangeLogs();
		taskCntr = GetRscCntr();
		taskCntr.ClearAllChangeLogs();
		taskCntr = GetAssnCntr();
		taskCntr.ClearAllChangeLogs();
		taskCntr = GetCalCntr();
		taskCntr.ClearAllChangeLogs();
		taskCntr = GetDocCntr();
		taskCntr.ClearAllChangeLogs();
		taskCntr = GetEngagementContainer();
		taskCntr.ClearAllChangeLogs();
	}

	public ChangeLogApplyResult Apply(int entityID, Guid guid, ChangeLog log)
	{
		int num = 0;
		int num2 = 0;
		if (log != null)
		{
			bool flag = true;
			bool flag2 = false;
			AssnNode assnNode = null;
			if (entityID == 3)
			{
				assnNode = GetAssnCntr().FindAssnNode(guid);
			}
			int count = log.Count;
			while (num < count && num2 == 0)
			{
				Change change = log[num];
				if (change.Value is CustomFieldChangeData)
				{
					CustomFieldChangeData customFieldChangeData = (CustomFieldChangeData)change.Value;
					_ = (CustomFieldChangeData)change.PreviousValue;
					SetCustomFieldName(entityID, customFieldChangeData.Pid, customFieldChangeData.CFName);
					SetCustomFieldType(entityID, customFieldChangeData.Pid, customFieldChangeData.CFType);
					num2 = SetCustomFieldData(entityID, guid, customFieldChangeData.Pid, customFieldChangeData.Value);
				}
				else if (change.Value is PeriodData)
				{
					PeriodData periodData = (PeriodData)change.Value;
					num2 = SetPeriodData(entityID, guid, change.Pid, periodData.Start, periodData.End, periodData.Value, fRollup: false, fDisableSlowTaskRecompution: true);
					bool fRecomputeWork = false;
					bool fRecomputeDur = false;
					DoesChangeAffectTask(change.Pid, out fRecomputeWork, out fRecomputeDur);
					if (!flag)
					{
						flag = fRecomputeWork;
					}
					if (!flag2)
					{
						flag2 = fRecomputeDur;
					}
				}
				else
				{
					num2 = SetData(entityID, guid, change.Pid, change.Value);
				}
				if (num2 == 0)
				{
					num++;
				}
			}
			if (flag && assnNode != null)
			{
				GetTaskCntr().RecomputeTaskWork(assnNode.taskGuid);
			}
			if (flag2 && assnNode != null)
			{
				GetTaskCntr().RecomputeTaskDur(assnNode.taskGuid, fSetAssnDirty: false);
			}
		}
		return new ChangeLogApplyResult(num2, num);
	}

	public List<Guid> GetCustomFieldsChanged(int entityType, Guid guid)
	{
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityType);
		Dictionary<Guid, bool> customFieldDirty = cntrFromEntity.FindProjNode(guid).CustomFieldDirty;
		List<Guid> list = new List<Guid>();
		foreach (Guid key in customFieldDirty.Keys)
		{
			if (customFieldDirty[key])
			{
				list.Add(key);
			}
		}
		return list;
	}

	public void CreateTask(ITaskData taskData)
	{
		TaskCntr taskCntr = GetTaskCntr();
		TaskNode taskNode = taskCntr.CreateTask(taskData.taskGuid, taskData.parentGuid);
		taskNode.GetTaskData(taskData);
	}

	public ITaskData CreateTask(Guid guid, Guid guidParent)
	{
		TaskCntr taskCntr = GetTaskCntr();
		ITaskData taskData = new TaskData();
		TaskNode taskNode = taskCntr.CreateTask(guid, guidParent);
		if (taskCntr.GetTaskNode(guid) == null)
		{
			taskCntr.AddElement(-1, new TaskHelem(taskNode));
		}
		taskNode.GetTaskData(taskData);
		return taskData;
	}

	public void SetCreated(int entityType, Guid guid)
	{
		ProjNode projNode = null;
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityType);
		projNode = cntrFromEntity.FindProjNode(guid);
		projNode.fnew = true;
	}

	public int DeleteData(int entityType, Guid guid)
	{
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityType);
		int num = -1;
		switch (entityType)
		{
		case 1:
		{
			Guid[] allAssnForTask = dataAccess.GetAllAssnForTask(docGuid, guid);
			ProjCntr assnCntr2 = GetAssnCntr();
			if (allAssnForTask != null)
			{
				Guid[] array2 = allAssnForTask;
				foreach (Guid guid3 in array2)
				{
					if (GetDataForAssignment(guid3) == null)
					{
						return 120;
					}
					num = assnCntr2.DeleteElement(guid3);
					if (num == -1)
					{
						return 120;
					}
					dataAccess.DeleteAssignment(docGuid, guid3);
				}
			}
			TaskNode taskNode = GetTaskCntr().FindTaskNode(guid);
			TaskNode[] taskChildren = GetTaskCntr().GetTaskChildren(taskNode);
			TaskNode[] array3 = taskChildren;
			foreach (TaskNode taskNode2 in array3)
			{
				DeleteData(1, taskNode2.guid);
			}
			LinkCntr linkCntr = GetLinkCntr();
			if (linkCntr != null)
			{
				LinkNode[] taskDependencies = linkCntr.GetTaskDependencies(guid);
				if (taskDependencies != null && taskDependencies.Length > 0)
				{
					for (int l = 0; l < taskDependencies.Length; l++)
					{
						if (taskDependencies[l] != null)
						{
							DeleteData(6, taskDependencies[l].guid);
						}
					}
				}
			}
			num = cntrFromEntity.DeleteElement(guid);
			if (num == -1)
			{
				return 7021;
			}
			break;
		}
		case 2:
		{
			Guid[] allAssnForRsc = dataAccess.GetAllAssnForRsc(docGuid, guid);
			ProjCntr assnCntr = GetAssnCntr();
			if (allAssnForRsc != null)
			{
				Guid[] array = allAssnForRsc;
				foreach (Guid guid2 in array)
				{
					if (GetDataForAssignment(guid2) == null)
					{
						return 120;
					}
					num = assnCntr.DeleteElement(guid2);
					if (num == -1)
					{
						return 120;
					}
					dataAccess.DeleteAssignment(docGuid, guid2);
				}
			}
			num = cntrFromEntity.DeleteElement(guid);
			if (num == -1)
			{
				return 2000;
			}
			break;
		}
		case 3:
			num = cntrFromEntity.DeleteElement(guid);
			if (num == -1)
			{
				return 120;
			}
			dataAccess.DeleteAssignment(docGuid, guid);
			break;
		case 6:
			num = cntrFromEntity.DeleteElement(guid);
			if (num == -1)
			{
				return 1159;
			}
			break;
		case 8:
			num = cntrFromEntity.DeleteElement(guid);
			if (num == -1)
			{
				return 33000;
			}
			break;
		default:
			num = -1;
			break;
		}
		return num;
	}

	public int DeleteCustomFieldData(int entityType, Guid guid, Guid propertyID)
	{
		return DeleteCustomFieldData(entityType, guid, propertyID, isMultiValue: false, Guid.Empty);
	}

	public int DeleteCustomFieldDataMultiValue(int entityType, Guid guid, Guid propertyID, Guid codeValue)
	{
		return DeleteCustomFieldData(entityType, guid, propertyID, isMultiValue: true, codeValue);
	}

	private int DeleteCustomFieldData(int entityType, Guid guid, Guid propertyID, bool isMultiValue, Guid codeValue)
	{
		ProjCntr projCntr = null;
		int num = -1;
		switch (entityType)
		{
		case 1:
			projCntr = GetTaskCntr();
			break;
		case 2:
			projCntr = GetRscCntr();
			break;
		case 3:
			projCntr = GetAssnCntr();
			break;
		case 7:
			projCntr = GetDocCntr();
			break;
		}
		if (projCntr == null)
		{
			throw new ArgumentException("assert - invalid argument ");
		}
		num = projCntr.DeleteCustomFieldData(guid, propertyID, isMultiValue, codeValue);
		if (num == -1)
		{
			return 11526;
		}
		return num;
	}

	public void RollupTaskWork(Guid guid, ITaskData taskData, bool fRollupChildren)
	{
		TaskCntr taskCntr = GetTaskCntr();
		TaskNode taskNode = null;
		taskNode = taskCntr.FindTaskNode(guid);
		if (taskNode != null)
		{
			taskCntr.RollupTaskWork(taskNode, fRollupChildren);
			taskNode.GetTaskData(taskData);
		}
	}

	public ITaskData RollupTaskWork(Guid guid, bool fRollupChildren)
	{
		TaskCntr taskCntr = GetTaskCntr();
		TaskNode taskNode = null;
		ITaskData taskData = new TaskData();
		taskNode = taskCntr.FindTaskNode(guid);
		if (taskNode != null)
		{
			taskCntr.RollupTaskWork(taskNode, fRollupChildren);
			taskNode.GetTaskData(taskData);
		}
		return taskData;
	}

	public void RollupRscWork(Guid guid, IRscData rscData)
	{
		RscCntr rscCntr = GetRscCntr();
		RscNode rscNode = null;
		rscNode = rscCntr.FindRscNode(guid);
		if (rscNode != null)
		{
			rscCntr.RollupAssnWork(guid);
			rscNode.GetRscData(rscData);
		}
	}

	public IRscData RollupRscWork(Guid guid)
	{
		RscCntr rscCntr = GetRscCntr();
		RscNode rscNode = null;
		IRscData rscData = new RscData();
		rscNode = rscCntr.FindRscNode(guid);
		if (rscNode != null)
		{
			rscCntr.RollupAssnWork(guid);
			rscNode.GetRscData(rscData);
		}
		return rscData;
	}

	public RelTime GetWorktimeBetween(Guid guid, DateTime dtStart, DateTime dtFinish)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		AssnCntr assnCntr = GetAssnCntr();
		AssnNode assnNode = null;
		RelTime result = WinConst.s_zero_duration;
		assnNode = assnCntr.FindAssnNode(guid);
		if (assnNode != null)
		{
			result = assnCntr.WorkTimeBetween(assnNode, dtStart, dtFinish);
		}
		return result;
	}

	public void ComputeCosts(int entityID, Guid guid)
	{
		switch (entityID)
		{
		case 2:
		{
			RscCntr rscCntr = GetRscCntr();
			RscNode rscNode = rscCntr.FindRscNode(guid);
			if (rscNode != null)
			{
				rscCntr.ComputeCosts(rscNode);
			}
			break;
		}
		case 3:
		{
			AssnCntr assnCntr = GetAssnCntr();
			AssnNode assnNode = assnCntr.FindAssnNode(guid);
			if (assnNode != null)
			{
				assnCntr.ComputeCosts(assnNode);
			}
			break;
		}
		case 1:
		{
			TaskCntr taskCntr = GetTaskCntr();
			TaskNode taskNode = taskCntr.FindTaskNode(guid);
			if (taskNode != null)
			{
				taskCntr.ComputeCosts(taskNode);
			}
			break;
		}
		default:
			ULS.ShipAssertTag(926316857u, ULSCat.msoulscat_PS_ProjectOperations, false, "Unexpected entity");
			break;
		}
	}

	public void RollupAssignmentCosts(Guid taskGuid)
	{
		TaskNode taskNode = GetTaskCntr().FindTaskNode(taskGuid);
		if (taskNode != null)
		{
			GetTaskCntr().RollupAssnCost(taskNode, fSummaryOK: false);
		}
	}

	public void CreateResource(IRscData rscData)
	{
		RscNode rscNode = RscCntr.InitRsc(rscData.rscGuid);
		rscNode.GetRscData(rscData);
	}

	public IRscData CreateResource(Guid guid)
	{
		RscCntr rscCntr = GetRscCntr();
		IRscData rscData = new RscData();
		RscNode rscNode = RscCntr.InitRsc(guid);
		if (rscCntr.GetRscNode(guid) == null)
		{
			rscCntr.AddElement(-1, new RscHelem(rscNode));
		}
		rscNode.GetRscData(rscData);
		return rscData;
	}

	public void CreateAssignment(IAssnData assnData)
	{
		AssnCntr assnCntr = GetAssnCntr();
		assnCntr.CreateAssignment(assnData.assnGuid, assnData.taskGuid, assnData.rscGuid, assnData.projGuid)?.GetAssnData(assnData);
	}

	public IAssnData CreateAssignmentForStatusing(Guid guid, Guid taskGuid, Guid rscGuid, Guid projGuid)
	{
		AssnCntr assnCntr = GetAssnCntr();
		IAssnData assnData = new AssnData();
		AssnNode assnNode = assnCntr.CreateAssignment(guid, taskGuid, rscGuid, projGuid);
		if (assnCntr.GetAssnNode(guid) == null)
		{
			assnCntr.AddElement(-1, new AssnHelem(assnNode));
		}
		assnNode.GetAssnData(assnData);
		return assnData;
	}

	public void CreateLink(ILinkData linkData)
	{
		LinkCntr linkCntr = GetLinkCntr();
		LinkNode linkNode = linkCntr.CreateLink(linkData.linkGuid, linkData.predecessorTaskGuid, linkData.successorTaskGuid);
		if (linkNode != null)
		{
			linkNode.linkType = linkData.linkType;
			linkNode.linkLag = linkData.linkLag;
			linkNode.linkLagFormat = linkData.linkLagFormat;
			CreateLink(linkNode, linkData);
		}
	}

	public ILinkData CreateLink(Guid linkGuid, Guid predecessorTaskGuid, Guid successorTaskGuid)
	{
		ILinkData result = null;
		LinkCntr linkCntr = GetLinkCntr();
		LinkNode linkNode = linkCntr.CreateLink(linkGuid, predecessorTaskGuid, successorTaskGuid);
		if (linkNode != null)
		{
			result = CreateLink(linkNode, null);
		}
		return result;
	}

	private ILinkData CreateLink(LinkNode linkNode, ILinkData linkData)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		LinkCntr linkCntr = GetLinkCntr();
		if (linkCntr.GetLinkNode(linkNode.guid) == null)
		{
			linkCntr.AddElement(-1, new LinkHelem(linkNode));
			GetTaskCntr().SetTaskDelay(linkNode.successorTaskGuid, WinConst.s_zero_duration);
		}
		if (linkData == null)
		{
			linkData = new LinkData();
		}
		linkNode.GetLinkData(linkData);
		return linkData;
	}

	public void CreateEngagement(IEngagementData engagementData)
	{
		EngagementContainer engagementContainer = GetEngagementContainer();
		engagementContainer.CreateEngagement(engagementData.engagementGuid, engagementData.resourceGuid, engagementData.projectGuid);
	}

	public IEngagementData CreateEngagement(Guid engagementGuid, Guid resourceGuid, Guid projectGuid)
	{
		EngagementContainer engagementContainer = GetEngagementContainer();
		EngagementNode engagementNode = engagementContainer.CreateEngagement(engagementGuid, resourceGuid, projectGuid);
		IEngagementData engagementData = new EngagementData();
		engagementNode.GetEngagementData(engagementData);
		return engagementData;
	}

	public Guid[] DelegateAssignment(Guid guid, DateTime dtFrom, Guid[] rgRsc, Guid[] newRgAssn, int[] rgDist)
	{
		AssnCntr assnCntr = GetAssnCntr();
		Guid[] array = null;
		array = assnCntr.DelegateAssignment(guid, dtFrom, rgRsc, newRgAssn, rgDist);
		if (m_fLoggingEnabled)
		{
			ChangeLog changeLog = GetChangeLog(3, guid);
			if (changeLog != null)
			{
				changeLog.DelegationID = array;
			}
		}
		return array;
	}

	public static Guid GetDocGuidFromName(ISvrDataAccess dataAccess, string szName)
	{
		Guid result = Guid.Empty;
		IProjData[] allProjects = dataAccess.GetAllProjects();
		if (allProjects == null)
		{
			return result;
		}
		for (int i = 0; i < allProjects.Length; i++)
		{
			if (string.Compare(allProjects[i].projName, szName, StringComparison.Ordinal) == 0)
			{
				result = allProjects[i].projGuid;
				break;
			}
		}
		return result;
	}

	public int IndentTask(Guid taskGuid, bool indentOut)
	{
		TaskCntr taskCntr = GetTaskCntr();
		return taskCntr.IndentTask(taskGuid, indentOut);
	}

	public IEnumerable<object> GetAllEntitiesDeleted(int entityID)
	{
		return GetAllNodesDeleted(entityID)?.Select((ProjNode node) => entityID switch
		{
			1 => (node as TaskNode).GetTaskData(), 
			2 => (node as RscNode).GetRscData(), 
			3 => (node as AssnNode).GetAssnData(), 
			6 => (node as LinkNode).GetLinkData(), 
			8 => (node as EngagementNode).GetEngagementData(), 
			_ => null, 
		});
	}

	private List<ProjNode> GetAllNodesDeleted(int entityID)
	{
		ProjCntr cntrFromEntity = GetCntrFromEntity(entityID);
		List<ProjNode> list = new List<ProjNode>(cntrFromEntity.NumHelems());
		for (int i = 0; i < cntrFromEntity.NumHelems(); i++)
		{
			ProjHelem helem = cntrFromEntity.GetHelem(i);
			ULS.ShipAssertTag(1953722478u, ULSCat.msoulscat_PS_ProjectOperations, helem != null);
			ProjNode node = helem.node;
			ULS.ShipAssertTag(1953722479u, ULSCat.msoulscat_PS_ProjectOperations, node != null);
			if (node.fdeleted)
			{
				list.Add(node);
			}
		}
		return list;
	}

	public void SetAssignmentGuidGenerator(Func<Guid, Guid> assignmentGuidGenerator)
	{
		m_assignmentGuidGenerator = assignmentGuidGenerator;
	}

	internal Guid CreateNewAssignmentGuidForTask(Guid taskGuid)
	{
		if (m_assignmentGuidGenerator == null)
		{
			return PSUtility.NewSequentialUid();
		}
		return m_assignmentGuidGenerator(taskGuid);
	}

	public int GetPctCompleteDate(Guid taskGuid, out DateTime pctCompDate)
	{
		return GetTaskCntr().GetPctCompleteDate(taskGuid, out pctCompDate);
	}
}
