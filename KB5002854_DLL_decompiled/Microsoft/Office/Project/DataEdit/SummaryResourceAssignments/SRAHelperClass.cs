using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;

internal class SRAHelperClass
{
	internal static readonly DateTime BaseSraDate = WinConst.s_min_date.AddDays(-1.0);

	internal static CturWork AddElapsedContours(CturWork firstCtur, CturWork secCtur)
	{
		List<AbsoluteContourSegmentInfo> list = new List<AbsoluteContourSegmentInfo>();
		if (firstCtur != null)
		{
			list.AddRange(ConvertElapsedContourToSegmentList(firstCtur));
		}
		if (secCtur != null)
		{
			list.AddRange(ConvertElapsedContourToSegmentList(secCtur));
		}
		ConstructSRAContour(out var contour, out var _, list);
		return contour;
	}

	internal static CturWork SubtractElapsedContours(CturWork srcCtur, CturWork subCtur)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (srcCtur == null || ((Int64Contour)srcCtur).SegmentCount == 0)
		{
			return new CturWork();
		}
		if (subCtur == null)
		{
			return srcCtur;
		}
		List<AbsoluteContourSegmentInfo> list = ConvertElapsedContourToSegmentList(srcCtur);
		List<AbsoluteContourSegmentInfo> list2 = ConvertElapsedContourToSegmentList(subCtur);
		List<DateTime> list3 = BuildSegmentBreakPoints(list.Union(list2));
		double[] array = BuildSegmentValues(list, list3);
		double[] array2 = BuildSegmentValues(list2, list3);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Math.Max(array[i] - array2[i], 0.0);
		}
		List<Int64ContourSegment> list4 = BuildElapsedSegmentListFromValues(null, list3, array);
		CturWork cturWork = new CturWork(list4.ToArray(), BaseSraDate, list3[list3.Count - 1]);
		cturWork.TrimTrailingZero();
		return cturWork;
	}

	internal static List<AbsoluteContourSegmentInfo> ConvertElapsedContourToSegmentList(CturWork elapsedContour)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		List<AbsoluteContourSegmentInfo> list = new List<AbsoluteContourSegmentInfo>();
		if (elapsedContour != null)
		{
			for (int i = 0; i < ((Int64Contour)elapsedContour).SegmentCount; i++)
			{
				Int64ContourSegment val = ((Int64Contour)elapsedContour).Segment(i);
				if (val.Value > 0)
				{
					DateTime baseSraDate = BaseSraDate;
					RelTime segStart = val.SegStart;
					DateTime start = baseSraDate.Add(((RelTime)(ref segStart)).ToTimeSpan());
					DateTime baseSraDate2 = BaseSraDate;
					RelTime segEnd = val.SegEnd;
					list.Add(new AbsoluteContourSegmentInfo(start, baseSraDate2.Add(((RelTime)(ref segEnd)).ToTimeSpan()), val.Value));
				}
			}
		}
		return list;
	}

	internal static void ConstructSRAContour(out CturWork contour, out List<AbsoluteContourSegmentInfo> simpliedSegmentList, List<AbsoluteContourSegmentInfo> allWorkSegments)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		simpliedSegmentList = new List<AbsoluteContourSegmentInfo>();
		if (allWorkSegments != null && allWorkSegments.Count > 0)
		{
			List<DateTime> list = BuildSegmentBreakPoints(allWorkSegments);
			double[] segmentValues = BuildSegmentValues(allWorkSegments, list);
			List<Int64ContourSegment> list2 = BuildElapsedSegmentListFromValues(simpliedSegmentList, list, segmentValues);
			contour = new CturWork(list2.ToArray(), BaseSraDate, list[list.Count - 1]);
			contour.TrimTrailingZero();
		}
		else
		{
			contour = new CturWork();
		}
	}

	private static List<Int64ContourSegment> BuildElapsedSegmentListFromValues(List<AbsoluteContourSegmentInfo> simpliedSegmentList, List<DateTime> segmentBreakPoints, double[] segmentValues)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		List<Int64ContourSegment> list = new List<Int64ContourSegment>();
		list.Add(new Int64ContourSegment(RelTime.op_Implicit(0), new RelTime(segmentBreakPoints[0].Subtract(BaseSraDate)), 0L));
		for (int i = 0; i < segmentValues.Length; i++)
		{
			int index = list.Count - 1;
			Int64ContourSegment val = new Int64ContourSegment(list[index].SegEnd, new RelTime(segmentBreakPoints[i + 1].Subtract(segmentBreakPoints[i])), (long)segmentValues[i]);
			if (list[index].Units == val.Units)
			{
				RelTime segStart = list[index].SegStart;
				TimeSpan timeSpan = segmentBreakPoints[i + 1].Subtract(BaseSraDate);
				RelTime segStart2 = list[index].SegStart;
				list[index] = new Int64ContourSegment(segStart, new RelTime(timeSpan.Subtract(((RelTime)(ref segStart2)).ToTimeSpan())), list[index].Value + (long)segmentValues[i]);
			}
			else
			{
				list.Add(val);
			}
		}
		if (simpliedSegmentList != null)
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].Value > 0)
				{
					DateTime baseSraDate = BaseSraDate;
					RelTime segStart3 = list[j].SegStart;
					DateTime start = baseSraDate.Add(((RelTime)(ref segStart3)).ToTimeSpan());
					DateTime baseSraDate2 = BaseSraDate;
					RelTime segEnd = list[j].SegEnd;
					simpliedSegmentList.Add(new AbsoluteContourSegmentInfo(start, baseSraDate2.Add(((RelTime)(ref segEnd)).ToTimeSpan()), list[j].Value));
				}
			}
		}
		return list;
	}

	private static List<DateTime> BuildSegmentBreakPoints(IEnumerable<AbsoluteContourSegmentInfo> allActualWorkSegments)
	{
		HashSet<DateTime> segmentBreakPoints = new HashSet<DateTime>();
		allActualWorkSegments.Apply(delegate(AbsoluteContourSegmentInfo segment)
		{
			segmentBreakPoints.Add(segment.Start);
			segmentBreakPoints.Add(segment.Finish);
		});
		List<DateTime> list = segmentBreakPoints.ToList();
		list.Sort();
		return list;
	}

	private static double[] BuildSegmentValues(List<AbsoluteContourSegmentInfo> allWorkSegments, List<DateTime> segmentBreakPoints)
	{
		double[] array = new double[segmentBreakPoints.Count - 1];
		AbsoluteContourSegmentInfo absoluteContourSegmentInfo = allWorkSegments[0];
		absoluteContourSegmentInfo.NormalizeSeconds(60 / Microsoft.Office.Project.Library.Constants.UnitsPerMinute);
		int num = 0;
		int num2 = segmentBreakPoints.BinarySearch(absoluteContourSegmentInfo.Start);
		while (num < allWorkSegments.Count)
		{
			DateTime dateTime = segmentBreakPoints[num2 + 1];
			int num3 = (int)(dateTime.Subtract(absoluteContourSegmentInfo.Start).TotalMinutes * (double)Microsoft.Office.Project.Library.Constants.UnitsPerMinute);
			array[num2] += (double)num3 * absoluteContourSegmentInfo.Rate;
			absoluteContourSegmentInfo.Cut(num3);
			num2++;
			if (absoluteContourSegmentInfo.Duration == 0 && ++num < allWorkSegments.Count)
			{
				absoluteContourSegmentInfo = allWorkSegments[num];
				absoluteContourSegmentInfo.NormalizeSeconds(60 / Microsoft.Office.Project.Library.Constants.UnitsPerMinute);
				if (absoluteContourSegmentInfo.Start != dateTime)
				{
					num2 = segmentBreakPoints.BinarySearch(absoluteContourSegmentInfo.Start);
				}
			}
		}
		return array;
	}
}
