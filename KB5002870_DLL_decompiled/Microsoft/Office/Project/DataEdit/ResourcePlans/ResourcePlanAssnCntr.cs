using System;
using System.Data;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.ResourcePlans;

[Serializable]
internal class ResourcePlanAssnCntr : SRACntr
{
	private CalCntr m_enterpriseCalCntr;

	private bool m_bComputingSRAs;

	private bool m_fIsNewResourcePlan;

	private ResourcePlanConst.UtilizationType m_utilizationType;

	private DateTime m_utilizationDate;

	private DateTime m_startDate;

	private DateTime m_finishDate;

	public bool isNewResourcePlan => m_fIsNewResourcePlan;

	public ResourcePlanConst.UtilizationType utilizationType
	{
		get
		{
			return m_utilizationType;
		}
		set
		{
			m_utilizationType = value;
		}
	}

	public DateTime utilizationDate
	{
		get
		{
			return m_utilizationDate;
		}
		set
		{
			m_utilizationDate = value;
		}
	}

	public DateTime startDate
	{
		get
		{
			return m_startDate;
		}
		set
		{
			m_startDate = value;
		}
	}

	public DateTime finishDate
	{
		get
		{
			return m_finishDate;
		}
		set
		{
			m_finishDate = value;
		}
	}

	public ResourcePlanAssnCntr(SvrDoc doc, SvrDoc global, bool bComputingSRAs = false)
		: base(doc, global)
	{
		m_utilizationDate = WinConst.s_bad_date;
		m_bComputingSRAs = bComputingSRAs;
		if (m_bComputingSRAs)
		{
			m_enterpriseCalCntr = new CalCntr(doc, global);
			m_enterpriseCalCntr.DefaultCalendar = doc.GetCalCntr().DefaultCalendar;
		}
	}

	public override IAssnData LoadAssnData(ISvrDataAccess dataAccess, Guid docGuid, Guid assnGuid)
	{
		ULS.SendTraceTag(959805042u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Resource Plan Assignment Load. AssnUid={0}", assnGuid);
		try
		{
			return base.doc.dataAccess.GetDataForResourcePlanAssignment(docGuid, assnGuid, byResourceUid: false);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(959805043u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading Resource Plan Assignment. AssnUid={0}", assnGuid);
			throw;
		}
	}

	public IAssnData LoadAssnDataByRscGuid(ISvrDataAccess dataAccess, Guid docGuid, Guid rscGuid)
	{
		ULS.SendTraceTag(959805044u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Resource Plan Assignment Load. RscUid={0}", rscGuid);
		try
		{
			return base.doc.dataAccess.GetDataForResourcePlanAssignment(docGuid, rscGuid, byResourceUid: true);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(959805045u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading Resource Plan Assignment. RscUid={0}", rscGuid);
			throw;
		}
	}

	public AssnNode LoadResourcePlanAssnNodeByRscGuid(Guid rscGuid)
	{
		ULS.SendTraceTag(959805046u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Resource Plan Assignment Load. RscUid={0}", rscGuid);
		ULS.ShipAssertTag(926316666u, ULSCat.msoulscat_PS_ProjectOperations, GetIndex(rscGuid) == -1, "LoadNode called for existing node");
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			return null;
		}
		IAssnData assnData = LoadAssnDataByRscGuid(dataAccess, base.doc.docGuid, rscGuid);
		if (assnData == null)
		{
			return null;
		}
		AssnNode node = new AssnNode(assnData.assnGuid);
		AddElement(-1, new AssnHelem(node));
		return SetAssnData(node, assnData);
	}

	public AssnNode FindResourcePlanAssnNode(Guid rscGuid)
	{
		AssnNode assnNode = null;
		int nextLoadedAssn = GetNextLoadedAssn(rscGuid, -1);
		if (nextLoadedAssn != -1)
		{
			return GetNode(nextLoadedAssn);
		}
		return LoadResourcePlanAssnNodeByRscGuid(rscGuid);
	}

	public bool UpdateResourcePlanAssignment(Guid assnGuid, Guid rscGuid, short bookingType, SRATimephasedData sraTimePhasedData, DataRowState rowState)
	{
		AssnNode assnNode = FindResourcePlanAssnNode(rscGuid);
		ULS.ShipAssertTag(103963u, ULSCat.msoulscat_PS_ProjectOperations, sraTimePhasedData.timephasedActualWork == null || sraTimePhasedData.timephasedActualWork.Length == 0, "Resource plans should not have actual work");
		bool flag;
		if (assnNode == null)
		{
			assnNode = NewSRANode(assnGuid, rscGuid, "");
			flag = CreateResPlanFromTimephasedData(assnNode, sraTimePhasedData);
		}
		else
		{
			flag = UpdateResPlanFromTimephasedData(assnNode, sraTimePhasedData);
		}
		assnNode.bookingType = bookingType;
		if (rowState != DataRowState.Deleted && !flag)
		{
			DeleteElement(assnNode.guid);
			return false;
		}
		switch (rowState)
		{
		case DataRowState.Deleted:
			assnNode.fIsDeleted = true;
			break;
		case DataRowState.Modified:
			assnNode.fIsNew = false;
			break;
		case DataRowState.Added:
			assnNode.fIsNew = true;
			break;
		default:
			ULS.ShipAssertTag(926316848u, ULSCat.msoulscat_PS_ProjectOperations, false, "Unexpected row state");
			return false;
		}
		if (assnNode.wrkTotal > 0.0)
		{
			if (startDate == WinConst.s_bad_date || assnNode.dtStart < startDate)
			{
				startDate = assnNode.dtStart;
			}
			if (finishDate == WinConst.s_bad_date || assnNode.dtFinish > finishDate)
			{
				finishDate = assnNode.dtFinish;
			}
		}
		return true;
	}

	private bool UpdateResPlanFromTimephasedData(AssnNode sraNode, SRATimephasedData sraTimePhasedData)
	{
		if (sraTimePhasedData == null || sraNode == null)
		{
			return true;
		}
		short bookingType = sraNode.bookingType;
		sraNode.bookingType = bookingType;
		sraNode.name = sraTimePhasedData.assignmentName;
		if (!GenerateRemainingExceptions(sraNode, sraTimePhasedData))
		{
			return false;
		}
		for (int i = 0; i < sraTimePhasedData.timephasedTotalWork.Length; i++)
		{
			TimephasedValue timephasedValue = sraTimePhasedData.timephasedTotalWork[i];
			SetPeriodRemainingWork(sraNode, null, timephasedValue.dtStart, timephasedValue.dtFinish, timephasedValue.value, fRollup: false);
		}
		if (sraTimePhasedData.timephasedActualWork != null)
		{
			for (int j = 0; j < sraTimePhasedData.timephasedActualWork.Length; j++)
			{
				TimephasedValue timephasedValue2 = sraTimePhasedData.timephasedActualWork[j];
				SetPeriodSRAActualWork(sraNode, timephasedValue2.dtStart, timephasedValue2.dtFinish, timephasedValue2.value);
			}
		}
		return true;
	}

	private bool CreateResPlanFromTimephasedData(AssnNode sraNode, SRATimephasedData sraTimePhasedData)
	{
		short bookingType = sraNode.bookingType;
		ClearSRANode(sraNode);
		sraNode.bookingType = bookingType;
		sraNode.dtStart = WinConst.s_bad_date;
		sraNode.dtStart = GetNextStartDate(sraNode, sraTimePhasedData.timephasedTotalWork[0].dtStart);
		sraNode.dtFinish = sraNode.dtStart;
		sraNode.name = sraTimePhasedData.assignmentName;
		if (!GenerateRemainingExceptions(sraNode, sraTimePhasedData))
		{
			return false;
		}
		for (int i = 0; i < sraTimePhasedData.timephasedTotalWork.Length; i++)
		{
			TimephasedValue timephasedValue = sraTimePhasedData.timephasedTotalWork[i];
			SetPeriodRemainingWork(sraNode, null, timephasedValue.dtStart, timephasedValue.dtFinish.Subtract(timephasedValue.dtFinish.TimeOfDay), timephasedValue.value, fRollup: false);
		}
		if (sraTimePhasedData.timephasedActualWork != null)
		{
			for (int j = 0; j < sraTimePhasedData.timephasedActualWork.Length; j++)
			{
				TimephasedValue timephasedValue2 = sraTimePhasedData.timephasedActualWork[j];
				SetPeriodSRAActualWork(sraNode, timephasedValue2.dtStart, timephasedValue2.dtFinish.Subtract(timephasedValue2.dtFinish.TimeOfDay), timephasedValue2.value);
			}
		}
		return true;
	}

	public bool UpdateResourcePlanDates(Guid assnGuid, Guid rscGuid)
	{
		AssnNode assnNode = FindResourcePlanAssnNode(rscGuid);
		if (assnNode != null && assnNode.wrkTotal > 0.0)
		{
			if (startDate == WinConst.s_bad_date || assnNode.dtStart < startDate)
			{
				startDate = assnNode.dtStart;
			}
			if (finishDate == WinConst.s_bad_date || assnNode.dtFinish > finishDate)
			{
				finishDate = assnNode.dtFinish;
			}
			return true;
		}
		return false;
	}

	private void SetPeriodSRAActualWork(AssnNode assnNode, DateTime dtStart, DateTime dtEnd, double wrk)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		dtStart = GetNextStartDate(assnNode, dtStart);
		dtEnd = GetPrevFinishDate(assnNode, dtEnd);
		if (!(dtStart < assnNode.dtStart) && !(dtEnd > assnNode.dtFinish) && !(dtEnd <= dtStart))
		{
			RelTime timeStart = default(RelTime);
			((RelTime)(ref timeStart))._002Ector(dtStart.Subtract(WinConst.s_min_date));
			RelTime timeEnd = default(RelTime);
			((RelTime)(ref timeEnd))._002Ector(dtEnd.Subtract(WinConst.s_min_date));
			timeStart = ((RelTime)(ref timeStart)).AddDays(1);
			timeEnd = ((RelTime)(ref timeEnd)).AddDays(1);
			if (assnNode.actualWorkContourForSRA == null)
			{
				assnNode.actualWorkContourForSRA = new CturWork();
			}
			assnNode.actualWorkContourForSRA.SetValueBetween(timeStart, timeEnd, wrk);
			assnNode.wrkActualForSRA += wrk;
		}
	}

	private bool GenerateRemainingExceptions(AssnNode sraNode, SRATimephasedData sraTimePhasedData)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		DateTime dateTime = WinConst.s_min_date;
		for (int i = 0; i < sraTimePhasedData.timephasedTotalWork.Length; i++)
		{
			TimephasedValue timephasedValue = sraTimePhasedData.timephasedTotalWork[i];
			if (dateTime > timephasedValue.dtStart || timephasedValue.dtStart >= timephasedValue.dtFinish)
			{
				return false;
			}
			if (timephasedValue.value == 0.0)
			{
				continue;
			}
			RelTime val = WorkTimeBetween(sraNode, timephasedValue.dtStart, timephasedValue.dtFinish);
			if (val == RelTime.op_Implicit(0))
			{
				if (sraNode.remainingExceptions == null)
				{
					sraNode.remainingExceptions = new ContourExceptions();
				}
				if (timephasedValue.dtFinish == timephasedValue.dtStart.AddDays(1.0) && timephasedValue.dtStart.TimeOfDay == TimeSpan.Zero)
				{
					DayInfo defaultDay = ((CalendarFunctionality)base.doc.GetCalCntr().DefaultCalendar.calInfo).GetDefaultDay();
					DateTime date = timephasedValue.dtStart.Date;
					for (int j = 0; j < defaultDay.ShiftCount; j++)
					{
						short shiftStart = defaultDay.GetShift(j).ShiftStart;
						short shiftEnd = defaultDay.GetShift(j).ShiftEnd;
						bool flag = shiftEnd == WinConst.s_mins_per_day;
						ULS.ShipAssertTag(103966u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, shiftStart < shiftEnd, "we expect non-zero shifts here");
						if (!flag)
						{
							sraNode.remainingExceptions.AddException(date.AddMinutes(shiftStart), date.AddMinutes(shiftEnd));
						}
						else
						{
							sraNode.remainingExceptions.AddException(date.AddMinutes(shiftStart), date.AddDays(1.0));
						}
					}
				}
				else
				{
					sraNode.remainingExceptions.AddException(timephasedValue.dtStart, timephasedValue.dtFinish);
				}
			}
			dateTime = timephasedValue.dtFinish;
		}
		dateTime = WinConst.s_min_date;
		if (sraTimePhasedData.timephasedActualWork != null)
		{
			for (int k = 0; k < sraTimePhasedData.timephasedActualWork.Length; k++)
			{
				TimephasedValue timephasedValue2 = sraTimePhasedData.timephasedActualWork[k];
				if (dateTime > timephasedValue2.dtStart || timephasedValue2.dtStart >= timephasedValue2.dtFinish)
				{
					return false;
				}
				RelTime val2 = WorkTimeBetween(sraNode, timephasedValue2.dtStart, timephasedValue2.dtFinish);
				if (val2 == RelTime.op_Implicit(0))
				{
					return false;
				}
				dateTime = timephasedValue2.dtFinish;
			}
		}
		return true;
	}

	public IAssnData[] GetAssnToSave()
	{
		IAssnData[] array = null;
		int num = NumHelems();
		if (num > 0)
		{
			array = new IAssnData[num];
			for (int i = 0; i < num; i++)
			{
				AssnNode node = GetNode(i);
				array[i] = node.GetAssnData();
			}
		}
		return array;
	}

	public bool LoadResourcePlanHeader()
	{
		Guid guid = Guid.Empty;
		if (base.doc != null)
		{
			guid = base.doc.docGuid;
		}
		ULS.SendTraceTag(959805047u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Resource Plan Header Load. ProjUid={0}", guid);
		try
		{
			base.doc.SetResourcePlanAssnCntr(this);
			IResourcePlanHeaderData dataForResourcePlanHeader = base.doc.dataAccess.GetDataForResourcePlanHeader(base.doc.docGuid);
			if (dataForResourcePlanHeader == null)
			{
				return false;
			}
			m_fIsNewResourcePlan = true;
			m_utilizationType = (ResourcePlanConst.UtilizationType)dataForResourcePlanHeader.utilizationType;
			m_utilizationDate = dataForResourcePlanHeader.utilizationDate;
			m_startDate = dataForResourcePlanHeader.startDate;
			m_finishDate = dataForResourcePlanHeader.finishDate;
			return true;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(959805048u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading Resource Plan Header. ProjUid={0}", guid);
			throw;
		}
	}

	protected override CalCntr GetCalCntr()
	{
		if (m_bComputingSRAs)
		{
			return m_enterpriseCalCntr;
		}
		return base.GetCalCntr();
	}

	public override bool IsSRA(AssnNode assnNode)
	{
		return false;
	}

	public override bool IsResPlan(AssnNode assnNode)
	{
		return true;
	}
}
