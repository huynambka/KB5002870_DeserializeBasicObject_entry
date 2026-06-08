using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.DataEdit.Assignments;

internal class AssignmentCalendarUpdateHelper
{
	internal class ElapsedActualContours
	{
		private List<AbsoluteContourSegmentInfo> m_actContour;

		private List<AbsoluteContourSegmentInfo> m_actOvtContour;

		public List<AbsoluteContourSegmentInfo> ActualContour => m_actContour;

		public List<AbsoluteContourSegmentInfo> ActualOvertimeContour => m_actOvtContour;

		public ElapsedActualContours(List<AbsoluteContourSegmentInfo> actContour, List<AbsoluteContourSegmentInfo> actOvtContour)
		{
			m_actContour = actContour;
			m_actOvtContour = actOvtContour;
		}
	}

	private class RelativeContourSegmentInfo
	{
		private int m_duration;

		private double m_work;

		public int Duration => m_duration;

		public double Work => m_work;

		public RelativeContourSegmentInfo(int duration, double work)
		{
			m_duration = duration;
			m_work = work;
		}

		public void Cut(int durationToRemove)
		{
			double num = Work * (double)durationToRemove / (double)Duration;
			m_work -= num;
			m_duration -= durationToRemove;
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "Duration: {0} - Work: {1}", new object[2] { Duration, Work });
		}
	}

	private AssnCntr m_assnCntr;

	private ICalendarUpdater m_calendarUpdater;

	public AssignmentCalendarUpdateHelper(AssnCntr assnCntr, ICalendarUpdater calendarUpdater)
	{
		m_assnCntr = assnCntr;
		m_calendarUpdater = calendarUpdater;
	}

	public void RecalcContours(IEnumerable<Guid> assnUids)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Guid, ElapsedActualContours> dictionary = new Dictionary<Guid, ElapsedActualContours>();
		foreach (Guid assnUid in assnUids)
		{
			dictionary.Add(assnUid, ConvertActualContourToElapsed(assnUid));
		}
		m_calendarUpdater.UpdateCalendars();
		m_assnCntr = m_calendarUpdater.GetUpdatedAssnCntr();
		HashSet<Guid> hashSet = new HashSet<Guid>();
		TaskCntr updatedTaskCntr = m_calendarUpdater.GetUpdatedTaskCntr();
		foreach (KeyValuePair<Guid, ElapsedActualContours> item in dictionary)
		{
			ConvertElapsedContourToActual(item.Key, item.Value);
			AssnNode assnNode = m_assnCntr.FindAssnNode(item.Key);
			if (assnNode == null)
			{
				continue;
			}
			if (!IsBadAssignment(assnNode))
			{
				assnNode.dtResume = m_assnCntr.GetNextStartDate(assnNode, assnNode.dtStop);
				if (!m_assnCntr.IsFreeform(assnNode) && !AssnCntr.HasStarted(assnNode))
				{
					assnNode.dtStart = m_assnCntr.GetNextStartDate(assnNode, assnNode.dtStart);
				}
				m_assnCntr.RecomputeAssnFromStartDate(assnNode);
				TaskNode taskNode = updatedTaskCntr.FindTaskNode(assnNode.taskGuid);
				if (taskNode != null)
				{
					assnNode.durDelay = m_assnCntr.WorkTimeBetween(assnNode, taskNode.dtStart, assnNode.dtStart);
				}
				hashSet.Add(assnNode.taskGuid);
			}
			else
			{
				ULS.SendTraceTag(2433219u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Could not recalc assignment {0} because it has bad data", item.Key);
			}
		}
		foreach (Guid item2 in hashSet)
		{
			updatedTaskCntr.RecomputeTaskWork(item2);
			updatedTaskCntr.RecomputeTaskDur(item2, fSetAssnDirty: false);
		}
	}

	private ElapsedActualContours ConvertActualContourToElapsed(Guid assnUid)
	{
		AssnNode assnNode = m_assnCntr.FindAssnNode(assnUid);
		if (assnNode == null)
		{
			return null;
		}
		if (assnNode.wrkActual == 0.0 && assnNode.wrkActualOvt == 0.0)
		{
			return null;
		}
		CalendarFunctionality calendarFunctionality = m_assnCntr.GetCalendarFunctionality(assnNode);
		CalendarShiftReader workTimeMap = new CalendarShiftReader(calendarFunctionality, assnNode.actualExceptions);
		List<AbsoluteContourSegmentInfo> actWorkSegments = ConvertWorkContourToElapsed(assnNode.actualWorkContour, assnNode.dtActualStart, workTimeMap);
		List<AbsoluteContourSegmentInfo> actOvtWorkSegments = ConvertWorkContourToElapsed(assnNode.actualOvtWorkContour, assnNode.dtActualStart, workTimeMap);
		if (actWorkSegments == null)
		{
			actWorkSegments = new List<AbsoluteContourSegmentInfo>();
		}
		if (actOvtWorkSegments == null)
		{
			actOvtWorkSegments = new List<AbsoluteContourSegmentInfo>();
		}
		NormalizeElapsedContours(ref actWorkSegments, ref actOvtWorkSegments);
		List<AbsoluteContourSegmentInfo> list = new List<AbsoluteContourSegmentInfo>(actWorkSegments.Count);
		List<AbsoluteContourSegmentInfo> list2 = new List<AbsoluteContourSegmentInfo>(actOvtWorkSegments.Count);
		for (int i = 0; i < actWorkSegments.Count; i++)
		{
			if (actWorkSegments[i].Work != 0.0 || actOvtWorkSegments[i].Work != 0.0)
			{
				list.Add(actWorkSegments[i]);
				list2.Add(actOvtWorkSegments[i]);
			}
		}
		return new ElapsedActualContours(list, list2);
	}

	private void NormalizeElapsedContours(ref List<AbsoluteContourSegmentInfo> actWorkSegments, ref List<AbsoluteContourSegmentInfo> actOvtWorkSegments)
	{
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		List<AbsoluteContourSegmentInfo> list = new List<AbsoluteContourSegmentInfo>();
		List<AbsoluteContourSegmentInfo> list2 = new List<AbsoluteContourSegmentInfo>();
		int count = actWorkSegments.Count;
		int count2 = actOvtWorkSegments.Count;
		actWorkSegments.Add(new AbsoluteContourSegmentInfo(DateTime.MaxValue, DateTime.MaxValue, 0.0));
		actOvtWorkSegments.Add(new AbsoluteContourSegmentInfo(DateTime.MaxValue, DateTime.MaxValue, 0.0));
		int num = 0;
		int num2 = 0;
		AbsoluteContourSegmentInfo absoluteContourSegmentInfo = actWorkSegments[0];
		AbsoluteContourSegmentInfo absoluteContourSegmentInfo2 = actOvtWorkSegments[0];
		RelTime val = default(RelTime);
		RelTime val2 = default(RelTime);
		while (num < count || num2 < count2)
		{
			DateTime start;
			DateTime dateTime;
			double work;
			double work2;
			if (absoluteContourSegmentInfo.Start < absoluteContourSegmentInfo2.Start)
			{
				start = absoluteContourSegmentInfo.Start;
				if (absoluteContourSegmentInfo.Finish <= absoluteContourSegmentInfo2.Start)
				{
					dateTime = absoluteContourSegmentInfo.Finish;
					work = absoluteContourSegmentInfo.Work;
					work2 = 0.0;
					absoluteContourSegmentInfo = actWorkSegments[++num];
				}
				else
				{
					dateTime = absoluteContourSegmentInfo2.Start;
					((RelTime)(ref val))._002Ector(dateTime - start);
					work = (double)val.Units * absoluteContourSegmentInfo.Rate;
					work2 = 0.0;
					absoluteContourSegmentInfo.Cut(val.Units);
				}
			}
			else if (absoluteContourSegmentInfo2.Start < absoluteContourSegmentInfo.Start)
			{
				start = absoluteContourSegmentInfo2.Start;
				if (absoluteContourSegmentInfo2.Finish <= absoluteContourSegmentInfo.Start)
				{
					dateTime = absoluteContourSegmentInfo2.Finish;
					work = 0.0;
					work2 = absoluteContourSegmentInfo2.Work;
					absoluteContourSegmentInfo2 = actOvtWorkSegments[++num2];
				}
				else
				{
					dateTime = absoluteContourSegmentInfo.Start;
					((RelTime)(ref val2))._002Ector(dateTime - start);
					work = 0.0;
					work2 = (double)val2.Units * absoluteContourSegmentInfo2.Rate;
					absoluteContourSegmentInfo2.Cut(val2.Units);
				}
			}
			else
			{
				start = absoluteContourSegmentInfo.Start;
				if (absoluteContourSegmentInfo.Finish < absoluteContourSegmentInfo2.Finish)
				{
					dateTime = absoluteContourSegmentInfo.Finish;
					RelTime val3 = RelTime.op_Implicit(absoluteContourSegmentInfo.Duration);
					work = absoluteContourSegmentInfo.Work;
					work2 = (double)val3.Units * absoluteContourSegmentInfo2.Rate;
					absoluteContourSegmentInfo = actWorkSegments[++num];
					absoluteContourSegmentInfo2.Cut(val3.Units);
				}
				else if (absoluteContourSegmentInfo2.Finish < absoluteContourSegmentInfo.Finish)
				{
					dateTime = absoluteContourSegmentInfo2.Finish;
					RelTime val4 = RelTime.op_Implicit(absoluteContourSegmentInfo2.Duration);
					work = (double)val4.Units * absoluteContourSegmentInfo.Rate;
					work2 = absoluteContourSegmentInfo2.Work;
					absoluteContourSegmentInfo.Cut(val4.Units);
					absoluteContourSegmentInfo2 = actOvtWorkSegments[++num2];
				}
				else
				{
					dateTime = absoluteContourSegmentInfo.Finish;
					work = absoluteContourSegmentInfo.Work;
					work2 = absoluteContourSegmentInfo2.Work;
					absoluteContourSegmentInfo = actWorkSegments[++num];
					absoluteContourSegmentInfo2 = actOvtWorkSegments[++num2];
				}
			}
			list.Add(new AbsoluteContourSegmentInfo(start, dateTime, work));
			list2.Add(new AbsoluteContourSegmentInfo(start, dateTime, work2));
		}
		actWorkSegments = list;
		actOvtWorkSegments = list2;
	}

	public static List<AbsoluteContourSegmentInfo> ConvertWorkContourToElapsed(CturWork workContour, DateTime dtStart, CalendarShiftReader workTimeMap)
	{
		if (workContour == null || ((Int64Contour)workContour).SegmentCount == 0 || dtStart == WinConst.s_bad_date)
		{
			return null;
		}
		if (!workTimeMap.HasWorkTimeAfter(dtStart))
		{
			return null;
		}
		WorkTimeShift workTimeShift = workTimeMap.NextShift(dtStart);
		int num = 0;
		RelativeContourSegmentInfo segment = GetSegment(workContour, num++);
		List<AbsoluteContourSegmentInfo> list = new List<AbsoluteContourSegmentInfo>();
		while (segment != null && workTimeShift != null)
		{
			if (segment.Duration <= workTimeShift.Duration)
			{
				list.Add(new AbsoluteContourSegmentInfo(workTimeShift.Start, workTimeShift.Start.AddMinutes(1.0 * (double)segment.Duration / 10.0), segment.Work));
				if (segment.Duration < workTimeShift.Duration)
				{
					workTimeShift.Cut(segment.Duration);
				}
				else
				{
					workTimeShift = workTimeMap.NextShift(workTimeShift.Finish);
				}
				segment = GetSegment(workContour, num++);
			}
			else
			{
				list.Add(new AbsoluteContourSegmentInfo(workTimeShift.Start, workTimeShift.Finish, (double)workTimeShift.Duration * segment.Work / (double)segment.Duration));
				segment.Cut(workTimeShift.Duration);
				workTimeShift = workTimeMap.NextShift(workTimeShift.Finish);
			}
		}
		return list;
	}

	private static RelativeContourSegmentInfo GetSegment(CturWork contour, int index)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (index >= ((Int64Contour)contour).SegmentCount)
		{
			return null;
		}
		Int64ContourSegment val = ((Int64Contour)contour).Segment(index);
		return new RelativeContourSegmentInfo(RelTime.op_Implicit(val.Duration), val.Value);
	}

	private void ConvertElapsedContourToActual(Guid assnUid, ElapsedActualContours elapsedContours)
	{
		AssnNode assnNode = m_assnCntr.FindAssnNode(assnUid);
		if (assnNode != null && elapsedContours != null)
		{
			CalendarFunctionality calendarFunctionality = m_assnCntr.GetCalendarFunctionality(assnNode);
			assnNode.actualExceptions = new ContourExceptions();
			CalendarShiftReader workTimeMap = new CalendarShiftReader(calendarFunctionality, assnNode.actualExceptions);
			assnNode.actualWorkContour = ConvertElapsedContourToActual(workTimeMap, assnNode.actualExceptions, elapsedContours.ActualContour, assnNode.dtActualStart, assnNode.dtStop);
			assnNode.actualOvtWorkContour = ConvertElapsedContourToActual(workTimeMap, assnNode.actualExceptions, elapsedContours.ActualOvertimeContour, assnNode.dtActualStart, assnNode.dtStop);
		}
	}

	public static CturWork ConvertElapsedContourToActual(CalendarShiftReader workTimeMap, ContourExceptions actualExceptions, List<AbsoluteContourSegmentInfo> workContour, DateTime contourStart, DateTime contourFinish)
	{
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		if (workContour == null || workContour.Count == 0)
		{
			return null;
		}
		int num = 0;
		AbsoluteContourSegmentInfo absoluteContourSegmentInfo = workContour[num];
		WorkTimeShift workTimeShift = workTimeMap.NextShift(contourStart);
		CturWork cturWork = new CturWork();
		RelTime duration = default(RelTime);
		RelTime duration2 = default(RelTime);
		RelTime val = default(RelTime);
		RelTime val2 = default(RelTime);
		RelTime val3 = default(RelTime);
		RelTime duration3 = default(RelTime);
		while (num < workContour.Count)
		{
			absoluteContourSegmentInfo.NormalizeSeconds(60 / Microsoft.Office.Project.Library.Constants.UnitsPerMinute);
			workTimeShift.NormalizeSeconds(60 / Microsoft.Office.Project.Library.Constants.UnitsPerMinute);
			if (absoluteContourSegmentInfo.Start < workTimeShift.Start)
			{
				if (absoluteContourSegmentInfo.Finish <= workTimeShift.Start)
				{
					actualExceptions.AddException(absoluteContourSegmentInfo.Start, absoluteContourSegmentInfo.Finish);
					AddSegmentToContour(cturWork, RelTime.op_Implicit(absoluteContourSegmentInfo.Duration), absoluteContourSegmentInfo.Work);
					if (++num < workContour.Count)
					{
						absoluteContourSegmentInfo = workContour[num];
					}
				}
				else
				{
					actualExceptions.AddException(absoluteContourSegmentInfo.Start, workTimeShift.Start);
					((RelTime)(ref duration))._002Ector(workTimeShift.Start - absoluteContourSegmentInfo.Start);
					AddSegmentToContour(cturWork, duration, (double)duration.Units * absoluteContourSegmentInfo.Rate);
					absoluteContourSegmentInfo.Cut(duration.Units);
				}
			}
			else if (absoluteContourSegmentInfo.Start > workTimeShift.Start)
			{
				if (absoluteContourSegmentInfo.Start >= workTimeShift.Finish)
				{
					((RelTime)(ref duration2))._002Ector(workTimeShift.Finish - workTimeShift.Start);
					AddSegmentToContour(cturWork, duration2, 0.0);
					workTimeShift = workTimeMap.NextShift(workTimeShift.Finish);
				}
				else
				{
					((RelTime)(ref val))._002Ector(absoluteContourSegmentInfo.Start - workTimeShift.Start);
					AddSegmentToContour(cturWork, val, 0.0);
					workTimeShift.Cut(RelTime.op_Implicit(val));
				}
			}
			else if (absoluteContourSegmentInfo.Finish < workTimeShift.Finish)
			{
				((RelTime)(ref val2))._002Ector(absoluteContourSegmentInfo.Finish - absoluteContourSegmentInfo.Start);
				AddSegmentToContour(cturWork, val2, absoluteContourSegmentInfo.Work);
				workTimeShift.Cut(RelTime.op_Implicit(val2));
				if (++num < workContour.Count)
				{
					absoluteContourSegmentInfo = workContour[num];
				}
			}
			else if (absoluteContourSegmentInfo.Finish > workTimeShift.Finish)
			{
				((RelTime)(ref val3))._002Ector(workTimeShift.Finish - workTimeShift.Start);
				AddSegmentToContour(cturWork, val3, (double)val3.Units * absoluteContourSegmentInfo.Rate);
				absoluteContourSegmentInfo.Cut(RelTime.op_Implicit(val3));
				workTimeShift = workTimeMap.NextShift(workTimeShift.Finish);
			}
			else
			{
				((RelTime)(ref duration3))._002Ector(workTimeShift.Finish - workTimeShift.Start);
				AddSegmentToContour(cturWork, duration3, (double)duration3.Units * absoluteContourSegmentInfo.Rate);
				workTimeShift = workTimeMap.NextShift(workTimeShift.Finish);
				if (++num < workContour.Count)
				{
					absoluteContourSegmentInfo = workContour[num];
				}
			}
		}
		RelTime val4 = workTimeMap.GetCalendar().WorkTimeBetween(workContour[workContour.Count - 1].Finish, contourFinish);
		if (val4 > RelTime.op_Implicit(0))
		{
			cturWork.AddSegment(val4, 0.0);
		}
		return cturWork;
	}

	private static void AddSegmentToContour(CturWork contour, RelTime duration, double work)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (((Int64Contour)contour).SegmentCount == 0)
		{
			contour.AddSegment(duration, work);
			return;
		}
		Int64ContourSegment val = ((Int64Contour)contour).Segment(((Int64Contour)contour).SegmentCount - 1);
		double num = 1.0 * (double)val.Value / (double)val.Duration.Units;
		double num2 = work / (double)RelTime.op_Implicit(duration);
		if (Math.Abs(num - num2) < 1E-09)
		{
			contour.RemoveSegments(((Int64Contour)contour).SegmentCount - 1, ((Int64Contour)contour).SegmentCount - 1);
			contour.AddSegment(duration + val.Duration, work + (double)val.Value);
		}
		else
		{
			contour.AddSegment(duration, work);
		}
	}

	private bool IsBadAssignment(AssnNode assnNode)
	{
		if (CommonFunc.IsBadDate(assnNode.dtStart) || CommonFunc.IsBadDate(assnNode.dtStop))
		{
			return true;
		}
		return false;
	}
}
