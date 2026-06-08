using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Util;

internal class CommonFunc
{
	private CommonFunc()
	{
	}

	public static TimeSpan UInt32ToTimeSpan(uint value)
	{
		return new TimeSpan(0, (int)(value / 10), (int)(6 * (value % 10)));
	}

	public static bool IsBadDate(DateTime dt)
	{
		if (!(dt == WinConst.s_bad_date))
		{
			return false;
		}
		return true;
	}

	public static bool IsSameWork(double wrk1, double wrk2)
	{
		bool result = false;
		if (wrk1 > wrk2)
		{
			if (wrk1 - wrk2 < 500.0)
			{
				result = true;
			}
		}
		else if (wrk2 - wrk1 < 500.0)
		{
			result = true;
		}
		return result;
	}

	public static double ComputeUnits(double wrk, RelTime duration, bool relativeDuration)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		int num = RelTime.op_Implicit(duration);
		if (num == 0)
		{
			return 10000.0;
		}
		double num2 = wrk * 100.0;
		num2 /= (double)num;
		if (num2 > 600000000000.0)
		{
			num2 = 600000000000.0;
		}
		return num2;
	}

	public static double ComputeWork(RelTime duration, double units)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		int num = RelTime.op_Implicit(duration);
		double num2 = (double)num * units;
		return num2 / 100.0;
	}

	public static double ComputeLoad(double wrk, RelTime dur, bool relativeDuration)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		double num = ComputeUnits(wrk, dur, relativeDuration);
		double num2 = num * 16.0;
		if (num2 != 0.0)
		{
			return num2;
		}
		if (wrk != 0.0)
		{
			return 1.0;
		}
		return 0.0;
	}

	public static double ComputeUnitsFromLoad(double load)
	{
		return load / 16.0;
	}

	public static RelTime ComputeDuration(double wrk, double units)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (wrk == 0.0 || units == 0.0)
		{
			return RelTime.Zero;
		}
		double num = wrk * 100.0;
		double num2 = num / units;
		num2 = ((!(num2 > (double)RelTime.op_Implicit(WinConst.s_max_duration))) ? (num2 + 0.5) : ((double)WinConst.s_max_duration.Units));
		return new RelTime((int)num2);
	}

	public static bool IsBadWork(double wrk)
	{
		bool result = false;
		if (wrk == -1E-06)
		{
			result = true;
		}
		return result;
	}

	public static bool IsZeroWork(double wrk)
	{
		if (wrk != -1E-06)
		{
			return wrk == 0.0;
		}
		return true;
	}

	public static double ComputeLoad(double units)
	{
		return units * 16.0;
	}

	public static double ComputeUnits(double load)
	{
		return load / 16.0;
	}

	public static double WorkToCost(double wrk, double rate, bool fWorkRsc)
	{
		double result = 0.0;
		if (rate != 0.0)
		{
			result = wrk * rate / 600.0;
		}
		return result;
	}

	public static double CostToWork(double cost, double rate)
	{
		double result = 0.0;
		if (rate != 0.0)
		{
			result = cost * 600.0 / rate;
		}
		return result;
	}

	public static DateTime AddDurToDate(DateTime dt, RelTime dur)
	{
		return dt + ((RelTime)(ref dur)).ToTimeSpan();
	}

	public static bool EnsureValidPctComplete(ref double pct)
	{
		bool result = pct >= 0.0 && pct <= 100.0;
		pct = ((pct < 0.0) ? 0.0 : ((pct > 100.0) ? 100.0 : pct));
		return result;
	}

	public static CalNode CreateBaseCalendar(CalCntr calCntr, bool[] workingDays, string name)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		DayInfo[] array = (DayInfo[])(object)new DayInfo[7];
		for (int i = 0; i < 7; i++)
		{
			if (workingDays[i])
			{
				array[i] = new DayInfo((Shift[])(object)new Shift[2]
				{
					new Shift((short)480, (short)720, false),
					new Shift((short)780, (short)1020, false)
				});
			}
			else
			{
				array[i] = new DayInfo();
			}
		}
		CalNode calNode = new CalNode(PSUtility.NewSequentialUid(), new BasicCalendar(name, array, (CalendarException[])(object)new DailyCalendarException[0], (BasicCalendar)null), fIsBase: true);
		calNode.fIsBaseline = false;
		calNode.fHasResChanges = false;
		CalHelem helem = new CalHelem(calNode);
		calCntr.AddElement(-1, helem);
		return calNode;
	}

	public static CalNode CreateSimpleResourceCalendar(CalCntr calCntr, RscNode rscNode, CalNode baseCalNode)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		CalNode calNode = new CalNode(rscNode.calGuid, new BasicCalendar(rscNode.name, (DayInfo[])null, (CalendarException[])(object)new DailyCalendarException[0], (BasicCalendar)null), fIsBase: false);
		calNode.fIsBaseline = false;
		calNode.fHasResChanges = false;
		CalHelem helem = new CalHelem(calNode);
		calCntr.AddElement(-1, helem);
		if (baseCalNode != null)
		{
			calNode.baseCalGuid = baseCalNode.guid;
			calNode.calInfo.BaseCalendar = baseCalNode.calInfo;
		}
		return calNode;
	}

	public static RscNode CreateSimpleResource(RscCntr rscCntr, string name)
	{
		RscNode rscNode = new RscNode(PSUtility.NewSequentialUid());
		rscNode.name = name;
		rscNode.calGuid = rscNode.guid;
		rscNode.isEnt = true;
		rscNode.dtStart = WinConst.s_min_date;
		rscNode.dtFinish = WinConst.s_max_date;
		rscNode.unitsAvailable = 10000.0;
		RscHelem helem = new RscHelem(rscNode);
		rscCntr.AddElement(-1, helem);
		return rscNode;
	}

	public static double GetValidCost(double cost)
	{
		if (cost < -99999999999999.0)
		{
			return -99999999999999.0;
		}
		if (cost > 99999999999999.0)
		{
			return 99999999999999.0;
		}
		return cost;
	}

	public static DateTime GetIntervalStart(DateTime dtStart, int nIntervalLengthMinutes)
	{
		int minutes = 0;
		int hours = 0;
		if (nIntervalLengthMinutes >= 60)
		{
			minutes = dtStart.Minute;
			if (nIntervalLengthMinutes >= 1440)
			{
				hours = dtStart.Hour;
			}
		}
		return dtStart - new TimeSpan(0, hours, minutes, dtStart.Second, dtStart.Millisecond);
	}

	public static double GetSegmentPartialBaselineValue(SvrDoc doc, CalendarFunctionality calFunc, DateTime contourStartDate, Int64ContourSegment segment, RelTime time)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (time <= segment.SegStart)
		{
			num += (double)segment.Value;
		}
		else if (time < segment.SegEnd)
		{
			RelTime segStart = segment.SegStart;
			DateTime dateTime = contourStartDate + ((RelTime)(ref segStart)).ToTimeSpan();
			RelTime segEnd = segment.SegEnd;
			DateTime dateTime2 = contourStartDate + ((RelTime)(ref segEnd)).ToTimeSpan();
			double num2 = RelTime.op_Implicit(calFunc.WorkTimeBetween(dateTime, dateTime2));
			if (num2 <= 0.0)
			{
				num += (double)segment.Value * (double)RelTime.op_Implicit(segment.SegEnd - time) / (double)RelTime.op_Implicit(segment.SegEnd - segment.SegStart);
			}
			else
			{
				dateTime = contourStartDate + ((RelTime)(ref time)).ToTimeSpan();
				double num3 = RelTime.op_Implicit(calFunc.WorkTimeBetween(dateTime, dateTime2));
				num += (double)segment.Value * num3 / num2;
			}
		}
		return num;
	}

	public static double GetPeriodBaselineValue(SvrDoc doc, CalendarFunctionality calFunc, Int64ContourEx contour, DateTime dtStart, DateTime dtFinish, bool fRound)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		double result = 0.0;
		if (contour == null || calFunc == null)
		{
			return result;
		}
		ULS.ShipAssertTag(926316919u, ULSCat.msoulscat_PS_ProjectOperations, ((Int64Contour)contour).startDate != WinConst.s_bad_date && ((Int64Contour)contour).finishDate != WinConst.s_bad_date, "Baseline contour dates are not set");
		RelTime val = ((dtStart > ((Int64Contour)contour).startDate) ? new RelTime(dtStart - ((Int64Contour)contour).startDate) : new RelTime(0));
		RelTime val2 = default(RelTime);
		((RelTime)(ref val2))._002Ector((dtFinish < ((Int64Contour)contour).finishDate) ? (dtFinish - ((Int64Contour)contour).startDate) : (((Int64Contour)contour).finishDate - ((Int64Contour)contour).startDate));
		if (val >= val2)
		{
			return result;
		}
		int num = contour.FindSegment(val);
		if (num == ((Int64Contour)contour).SegmentCount)
		{
			num--;
		}
		Int64ContourSegment val3 = ((Int64Contour)contour).Segment(num);
		int num2 = contour.FindSegment(val2);
		if (num2 == ((Int64Contour)contour).SegmentCount)
		{
			num2--;
		}
		Int64ContourSegment val4 = ((Int64Contour)contour).Segment(num2);
		result = val4.CumulativeValue - val3.CumulativeValue;
		result += GetSegmentPartialBaselineValue(doc, calFunc, ((Int64Contour)contour).startDate, val3, val);
		result -= GetSegmentPartialBaselineValue(doc, calFunc, ((Int64Contour)contour).startDate, val4, val2);
		if (!fRound)
		{
			return result;
		}
		return Math.Round(result, 0);
	}

	public static List<LookupTableValueData> GetMultiValueList(Guid propertyID, object value, object oldValue)
	{
		HashSet<LookupTableValueData> hashSet = new HashSet<LookupTableValueData>();
		if (oldValue != null)
		{
			if (oldValue is LookupTableValueData)
			{
				hashSet.Add((LookupTableValueData)oldValue);
			}
			else
			{
				if (!(oldValue is List<LookupTableValueData>))
				{
					throw new ArgumentException("Multivalued fields can store lookup table values only.", "value");
				}
				hashSet.UnionWith((List<LookupTableValueData>)oldValue);
			}
		}
		ULS.ShipAssertTag(926316920u, ULSCat.msoulscat_PS_ProjectOperations, hashSet != null, "Multivalue list should not be null.");
		if (value is List<LookupTableValueData>)
		{
			hashSet.UnionWith((List<LookupTableValueData>)value);
		}
		else if (value is LookupTableValueData[])
		{
			hashSet.UnionWith((LookupTableValueData[])value);
		}
		else if (value is LookupTableValueData)
		{
			hashSet.UnionWith(new LookupTableValueData[1] { (LookupTableValueData)value });
		}
		return hashSet.ToList();
	}

	public static DateTime AllignDateTimeToWeekStart(DateTime dtValue, DayOfWeek weekStart)
	{
		return dtValue.AddDays((weekStart - dtValue.DayOfWeek - 7) % 7);
	}

	public static DateTime Max(DateTime a, DateTime b)
	{
		if (!(a > b))
		{
			return b;
		}
		return a;
	}

	public static DateTime Min(DateTime a, DateTime b)
	{
		if (!(a < b))
		{
			return b;
		}
		return a;
	}
}
