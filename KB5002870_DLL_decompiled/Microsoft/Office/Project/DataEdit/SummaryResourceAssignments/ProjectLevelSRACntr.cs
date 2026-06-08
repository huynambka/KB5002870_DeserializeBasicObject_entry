using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.ResourcePlans;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;

[Serializable]
internal class ProjectLevelSRACntr : SRACntr
{
	internal ProjectLevelSRACntr(SvrDoc doc, SvrDoc global)
		: base(doc, global)
	{
	}

	public override IAssnData LoadAssnData(ISvrDataAccess dataAccess, Guid docGuid, Guid assnGuid)
	{
		IAssnData assnData = null;
		try
		{
			return dataAccess.GetDataForSummaryResourceAssignment(docGuid, assnGuid);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(863399733u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading Project Level SRA. projUid={0}, assnUid={1}", docGuid, assnGuid);
			throw;
		}
	}

	protected override CalendarFunctionality GetCalendarFunctionality(AssnNode assnNode, List<Guid> usedCalendars, bool fIgnoreFreeform)
	{
		return (CalendarFunctionality)(object)base.doc.GetCalCntr().ElapsedCalendarNode.calInfo;
	}

	protected override RelTime GetOffsetFromContourStartToAssnStart(AssnNode assnNode)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return new RelTime(assnNode.dtStart - SRAHelperClass.BaseSraDate);
	}

	public void CreateProjectLevelSRAs(SRATimephasedData sraTimePhasedData, short bookingType, CalCntr entCalCntr, bool usesEngagements)
	{
		SvrDoc svrDoc = base.doc;
		if (svrDoc == null || svrDoc.GetRscCntr() == null || svrDoc.GetAssnCntr() == null)
		{
			throw new ArgumentNullException();
		}
		RscCntr rscCntr = svrDoc.GetRscCntr();
		int num = rscCntr.NumHelems();
		for (int i = 0; i < num; i++)
		{
			RscNode rscNode = (RscNode)rscCntr.GetHelem(i).node;
			CreateProjectLevelSRAsForResource(sraTimePhasedData, rscNode, bookingType, entCalCntr, usesEngagements);
		}
	}

	internal void CreateProjectLevelSRAsForResource(SRATimephasedData sraTimePhasedData, RscNode rscNode, short bookingType, CalCntr entCalCntr, bool usesEngagements)
	{
		if (rscNode == null || !rscNode.isEnt)
		{
			return;
		}
		try
		{
			AssnNode assnNode = null;
			int nextLoadedAssn = GetNextLoadedAssn(rscNode.guid, -1);
			if (nextLoadedAssn != -1)
			{
				assnNode = GetNode(nextLoadedAssn);
			}
			if (assnNode != null)
			{
				assnNode.fIsNew = false;
				assnNode.name = base.doc.ProjName;
			}
			else
			{
				assnNode = NewSRANode(PSUtility.NewSequentialUid(), rscNode.guid, base.doc.ProjName);
			}
			ComputeProjectLevelSRA(rscNode, assnNode, sraTimePhasedData, usesEngagements);
			assnNode.bookingType = bookingType;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(863399734u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception creating Project Level SRA. projUid={0}, resUid={1}", base.doc.docGuid, rscNode.guid);
			throw;
		}
	}

	private bool ComputeProjectLevelSRA(RscNode rscNode, AssnNode sraNode, SRATimephasedData sraTimePhasedData, bool usesEngagements)
	{
		bool flag = false;
		if (sraTimePhasedData != null)
		{
			flag = sraTimePhasedData.IsValid() && ComputeProjectLevelSRAFromTimephasedData(sraNode, sraTimePhasedData);
		}
		else if (usesEngagements)
		{
			flag = ComputeProjectLevelSRAFromAssignments(sraNode);
		}
		else if (base.doc.GetResourcePlanAssnCntr() == null || base.doc.GetResourcePlanAssnCntr().utilizationType == ResourcePlanConst.UtilizationType.s_utilization_from_assignments)
		{
			flag = ComputeProjectLevelSRAFromAssignments(sraNode);
		}
		else if (base.doc.GetResourcePlanAssnCntr().utilizationType == ResourcePlanConst.UtilizationType.s_utilization_from_resourceplan)
		{
			ResourcePlanAssnCntr resourcePlanAssnCntr = base.doc.GetResourcePlanAssnCntr();
			AssnNode assnNode = resourcePlanAssnCntr.FindResourcePlanAssnNode(rscNode.guid);
			if (assnNode != null)
			{
				flag = ComputeProjectLevelSRAFromResourcePlan(resourcePlanAssnCntr, sraNode, assnNode);
				if (assnNode.remainingExceptions != null)
				{
					assnNode.remainingExceptions.RemoveExceptionsBetween(WinConst.s_min_date, assnNode.dtStart);
					assnNode.remainingExceptions.RemoveExceptionsBetween(assnNode.dtFinish, WinConst.s_max_date);
				}
			}
		}
		else
		{
			flag = ComputeProjectLevelSRAFromBothAssignmentsAndResourcePlan(sraNode, rscNode.guid);
		}
		if (!flag)
		{
			ClearSRANode(sraNode);
		}
		return flag;
	}

	protected bool ComputeProjectLevelSRAFromResourcePlan(ResourcePlanAssnCntr resPlanAssnCntr, AssnNode sraNode, AssnNode resPlanNode)
	{
		ClearSRANode(sraNode);
		if (resPlanNode.remainingWorkContour != null)
		{
			CturWork cturWork = (sraNode.remainingWorkContour = BuildElapsedContourForResourcePlan(resPlanAssnCntr, resPlanNode));
			double wrkRemaining = (sraNode.wrkTotal = cturWork.TotalValue);
			sraNode.wrkRemaining = wrkRemaining;
			sraNode.dtStart = resPlanNode.dtStart;
			sraNode.dtFinish = resPlanNode.dtFinish;
		}
		sraNode.name = base.doc.ProjName;
		if (sraNode.wrkRemaining < 0.0)
		{
			ULS.SendTraceTag(19214416u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.High, "Negative work/act work values observed on SRA computed from resource plan. [WorkRemaining={0}][ResPlanGuid={1}][ResourceGuid={2}][ProjectGuid={3}][Start={4}][Finish={5}]", sraNode.wrkRemaining, resPlanNode.guid, sraNode.rscGuid, sraNode.projGuid, sraNode.dtStart, sraNode.dtFinish);
		}
		return true;
	}

	private CturWork BuildElapsedContourForResourcePlan(ResourcePlanAssnCntr resPlanAssnCntr, AssnNode resPlanNode)
	{
		base.doc.useProjectResources = false;
		CalendarFunctionality calendarFunctionality = resPlanAssnCntr.GetCalendarFunctionality(resPlanNode);
		base.doc.useProjectResources = true;
		if (calendarFunctionality == null)
		{
			return new CturWork();
		}
		CalendarShiftReader workTimeMap = new CalendarShiftReader(calendarFunctionality, resPlanNode.remainingExceptions);
		List<AbsoluteContourSegmentInfo> allWorkSegments = AssignmentCalendarUpdateHelper.ConvertWorkContourToElapsed(resPlanNode.remainingWorkContour, resPlanNode.dtStart, workTimeMap);
		SRAHelperClass.ConstructSRAContour(out var contour, out var _, allWorkSegments);
		return contour;
	}

	protected bool ComputeProjectLevelSRAFromBothAssignmentsAndResourcePlan(AssnNode sraNode, Guid rscGuid)
	{
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		ClearSRANode(sraNode);
		DateTime utilizationDate = base.doc.GetResourcePlanAssnCntr().utilizationDate;
		if (utilizationDate == WinConst.s_bad_date && utilizationDate > WinConst.s_min_date)
		{
			return false;
		}
		ResourcePlanAssnCntr resourcePlanAssnCntr = base.doc.GetResourcePlanAssnCntr();
		ComputeProjectLevelSRAFromAssignments(sraNode);
		AssnNode assnNode = resourcePlanAssnCntr.FindResourcePlanAssnNode(rscGuid);
		if (sraNode.remainingWorkContour == null || utilizationDate <= sraNode.dtStart)
		{
			ClearSRANode(sraNode);
			if (assnNode != null && assnNode.remainingWorkContour != null && assnNode.remainingWorkContour.TotalValue > 0.0 && utilizationDate < assnNode.dtFinish)
			{
				ComputeProjectLevelSRAFromResourcePlan(resourcePlanAssnCntr, sraNode, assnNode);
				if (sraNode.remainingWorkContour != null && sraNode.remainingWorkContour.TotalValue > 0.0)
				{
					RelTime timeEnd = default(RelTime);
					((RelTime)(ref timeEnd))._002Ector(utilizationDate.Subtract(SRAHelperClass.BaseSraDate));
					sraNode.remainingWorkContour.SetValueBetween(RelTime.Zero, timeEnd, 0.0);
					double wrkRemaining = (sraNode.wrkTotal = sraNode.remainingWorkContour.TotalValue);
					sraNode.wrkRemaining = wrkRemaining;
					sraNode.dtStart = utilizationDate;
				}
			}
		}
		else
		{
			RelTime val = default(RelTime);
			((RelTime)(ref val))._002Ector(utilizationDate.Subtract(SRAHelperClass.BaseSraDate));
			if (sraNode.remainingWorkContour != null)
			{
				RelTime totalDuration = sraNode.remainingWorkContour.TotalDuration;
				if (totalDuration > val)
				{
					sraNode.remainingWorkContour.SetValueBetween(val, totalDuration, 0.0);
					sraNode.remainingWorkContour.TrimTrailingZero();
					DateTime baseSraDate = SRAHelperClass.BaseSraDate;
					RelTime totalDuration2 = sraNode.remainingWorkContour.TotalDuration;
					sraNode.dtFinish = baseSraDate.Add(((RelTime)(ref totalDuration2)).ToTimeSpan());
				}
			}
			if (sraNode.actualWorkContourForSRA != null)
			{
				RelTime totalDuration3 = sraNode.actualWorkContourForSRA.TotalDuration;
				if (totalDuration3 > val)
				{
					sraNode.actualWorkContourForSRA.SetValueBetween(val, totalDuration3, 0.0);
					sraNode.actualWorkContourForSRA.TrimTrailingZero();
				}
			}
			if (sraNode.actualOvtWorkContourForSRA != null)
			{
				RelTime totalDuration4 = sraNode.actualOvtWorkContourForSRA.TotalDuration;
				if (totalDuration4 > val)
				{
					sraNode.actualOvtWorkContourForSRA.SetValueBetween(val, totalDuration4, 0.0);
					sraNode.actualOvtWorkContourForSRA.TrimTrailingZero();
				}
			}
			if (assnNode != null && utilizationDate < assnNode.dtFinish)
			{
				CturWork cturWork = BuildElapsedContourForResourcePlan(resourcePlanAssnCntr, assnNode);
				cturWork.SetValueBetween(RelTime.op_Implicit(0), val, 0.0);
				sraNode.remainingWorkContour = SRAHelperClass.AddElapsedContours(cturWork, sraNode.remainingWorkContour);
				SetSRADateAndWorkFromContours(sraNode);
			}
		}
		if (sraNode.remainingWorkContour == null || sraNode.remainingWorkContour.TotalValue == 0.0)
		{
			return false;
		}
		return true;
	}

	internal bool ComputeProjectLevelSRAFromAssignments(AssnNode sraNode)
	{
		ClearSRANode(sraNode);
		if (sraNode.name != base.doc.ProjName)
		{
			sraNode.name = base.doc.ProjName;
		}
		Guid rscGuid = sraNode.rscGuid;
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		int nextLoadedAssn = assnCntr.GetNextLoadedAssn(rscGuid, -1);
		if (nextLoadedAssn == -1)
		{
			return false;
		}
		List<AbsoluteContourSegmentInfo> allWorkSegments = new List<AbsoluteContourSegmentInfo>();
		InsertElapsedContourSegments(rscGuid, allWorkSegments, (AssnNode assnNode) => assnNode.actualOvtWorkContour, (AssnNode assnNode) => assnNode.dtActualStart);
		SRAHelperClass.ConstructSRAContour(out var contour, out var simpliedSegmentList, allWorkSegments);
		sraNode.actualOvtWorkContourForSRA = contour;
		allWorkSegments = simpliedSegmentList;
		InsertElapsedContourSegments(rscGuid, allWorkSegments, (AssnNode assnNode) => assnNode.actualWorkContour, (AssnNode assnNode) => assnNode.dtActualStart);
		SRAHelperClass.ConstructSRAContour(out contour, out simpliedSegmentList, allWorkSegments);
		sraNode.actualWorkContourForSRA = contour;
		allWorkSegments = simpliedSegmentList;
		InsertElapsedContourSegments(rscGuid, allWorkSegments, (AssnNode assnNode) => assnNode.remainingWorkContour, (AssnNode assnNode) => assnNode.dtResume);
		SRAHelperClass.ConstructSRAContour(out contour, out simpliedSegmentList, allWorkSegments);
		sraNode.remainingWorkContour = contour;
		SetSRADateAndWorkFromContours(sraNode);
		return true;
	}

	private void InsertElapsedContourSegments(Guid rscGuid, List<AbsoluteContourSegmentInfo> allWorkSegments, Func<AssnNode, CturWork> getAssnContour, Func<AssnNode, DateTime> getContourStart)
	{
		AssnCntr assnCntr = base.doc.GetAssnCntr();
		for (int nextLoadedAssn = assnCntr.GetNextLoadedAssn(rscGuid, -1); nextLoadedAssn != -1; nextLoadedAssn = assnCntr.GetNextLoadedAssn(rscGuid, nextLoadedAssn))
		{
			AssnNode assnNode = (AssnNode)assnCntr.GetHelem(nextLoadedAssn).node;
			CalendarFunctionality calendarFunctionality = assnCntr.GetCalendarFunctionality(assnNode);
			if (calendarFunctionality != null)
			{
				CalendarShiftReader workTimeMap = new CalendarShiftReader(calendarFunctionality, assnNode.actualExceptions);
				List<AbsoluteContourSegmentInfo> list = AssignmentCalendarUpdateHelper.ConvertWorkContourToElapsed(getAssnContour(assnNode), getContourStart(assnNode), workTimeMap);
				if (list != null && list.Count > 0)
				{
					allWorkSegments.AddRange(list);
				}
			}
		}
	}

	protected bool ComputeProjectLevelSRAFromTimephasedData(AssnNode sraNode, SRATimephasedData sraTimePhasedData)
	{
		short bookingType = sraNode.bookingType;
		ClearSRANode(sraNode);
		sraNode.bookingType = bookingType;
		sraNode.name = sraTimePhasedData.assignmentName;
		List<AbsoluteContourSegmentInfo> allWorkSegments = sraTimePhasedData.timephasedActualWork.SelectMany((TimephasedValue tpdWork) => CreateShiftBasedOnResourceCalendar(sraNode.rscGuid, tpdWork.dtStart, tpdWork.dtFinish, tpdWork.value)).ToList();
		SRAHelperClass.ConstructSRAContour(out var contour, out var simpliedSegmentList, allWorkSegments);
		sraNode.actualWorkContourForSRA = contour;
		allWorkSegments = sraTimePhasedData.timephasedTotalWork.SelectMany((TimephasedValue tpdWork) => CreateShiftBasedOnResourceCalendar(sraNode.rscGuid, tpdWork.dtStart, tpdWork.dtFinish, tpdWork.value)).ToList();
		SRAHelperClass.ConstructSRAContour(out contour, out simpliedSegmentList, allWorkSegments);
		sraNode.remainingWorkContour = contour;
		SetSRADateAndWorkFromContours(sraNode);
		return true;
	}

	private IEnumerable<AbsoluteContourSegmentInfo> CreateShiftBasedOnResourceCalendar(Guid rscGuid, DateTime dtStart, DateTime dtFinish, double wrkValue)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		CalCntr calCntr = base.doc.GetCalCntr();
		CalendarFunctionality calendarFunctionality = calCntr.GetCalendarFunctionality(rscGuid);
		if (calendarFunctionality != null)
		{
			RelTime val = calendarFunctionality.WorkTimeBetween(dtStart, dtFinish);
			if (val != RelTime.Zero)
			{
				List<AbsoluteContourSegmentInfo> list = new List<AbsoluteContourSegmentInfo>();
				CalendarShiftReader calendarShiftReader = new CalendarShiftReader(calendarFunctionality, null);
				RelTime val2 = val;
				while (val2 > RelTime.op_Implicit(0))
				{
					WorkTimeShift workTimeShift = calendarShiftReader.NextShift(dtStart);
					DateTime dateTime = workTimeShift.Finish;
					RelTime val3 = RelTime.op_Implicit(workTimeShift.Duration);
					if (dateTime > dtFinish)
					{
						dateTime = dtFinish;
						val3 = val2;
					}
					list.Add(new AbsoluteContourSegmentInfo(workTimeShift.Start, dateTime, wrkValue * (double)RelTime.op_Implicit(val3) / (double)RelTime.op_Implicit(val)));
					dtStart = workTimeShift.Finish;
					val2 -= val3;
				}
				return list;
			}
			if (dtStart == dtStart.Date && dtFinish == dtStart.AddDays(1.0))
			{
				DayInfo freeformDefaultDayInfo = calendarFunctionality.GetFreeformDefaultDayInfo();
				RelTime workTime = freeformDefaultDayInfo.GetWorkTime(RelTime.Zero, false);
				List<AbsoluteContourSegmentInfo> list2 = new List<AbsoluteContourSegmentInfo>();
				for (int i = 0; i < freeformDefaultDayInfo.ShiftCount; i++)
				{
					Shift shift = freeformDefaultDayInfo.GetShift(i);
					list2.Add(new AbsoluteContourSegmentInfo(dtStart + new TimeSpan(0, shift.ShiftStart, 0), dtStart + new TimeSpan(0, shift.ShiftEnd, 0), wrkValue * (double)shift.Duration * 10.0 / (double)RelTime.op_Implicit(workTime)));
				}
				return list2;
			}
		}
		return new AbsoluteContourSegmentInfo[1]
		{
			new AbsoluteContourSegmentInfo(dtStart, dtFinish, wrkValue)
		};
	}

	public override IAssnData GetSRAToSave()
	{
		IAssnData sRAToSave = base.GetSRAToSave();
		if (sRAToSave == null)
		{
			return null;
		}
		if (sRAToSave.wrkTotal == 0.0)
		{
			if (sRAToSave.fIsNew)
			{
				return null;
			}
			sRAToSave.fIsDeleted = true;
		}
		return sRAToSave;
	}

	internal void ConvertRemainingWorkContourToElapsed(Guid rscGuid, out List<IAssnData> srasToSave, out List<Guid> srasToDelete)
	{
		srasToSave = new List<IAssnData>();
		srasToDelete = new List<Guid>();
		for (int nextLoadedAssn = GetNextLoadedAssn(rscGuid, -1); nextLoadedAssn != -1; nextLoadedAssn = GetNextLoadedAssn(rscGuid, nextLoadedAssn))
		{
			AssnNode node = GetNode(nextLoadedAssn);
			SvrDoc svrDoc = new SvrDoc(node.projGuid, base.doc.dataAccess, null, bUseProjectResources: true);
			CalendarFunctionality calendarFunctionality = svrDoc.GetCalCntr().GetCalendarFunctionality(rscGuid);
			if (calendarFunctionality != null)
			{
				CalendarShiftReader workTimeMap = new CalendarShiftReader(calendarFunctionality, node.remainingExceptions);
				List<AbsoluteContourSegmentInfo> allWorkSegments = AssignmentCalendarUpdateHelper.ConvertWorkContourToElapsed(node.remainingWorkContour, node.dtStart, workTimeMap);
				SRAHelperClass.ConstructSRAContour(out var contour, out var _, allWorkSegments);
				node.remainingWorkContour = contour;
				srasToSave.Add(node.GetAssnData());
			}
			else
			{
				srasToDelete.Add(node.projGuid);
			}
		}
	}
}
