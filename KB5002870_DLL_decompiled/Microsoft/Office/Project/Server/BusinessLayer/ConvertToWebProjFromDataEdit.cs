using System;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ConvertToWebProjFromDataEdit
{
	public TaskConstraintType ConstraintType(object constraintType)
	{
		return (TaskConstraintType)System.Convert.ToInt32(constraintType);
	}

	public long Cost(object cost)
	{
		return System.Convert.ToInt64(cost);
	}

	public long Work(double work)
	{
		return System.Convert.ToInt64(work / (double)Convert.DataEditWorkPerWebProj);
	}

	public double Rate(object rate)
	{
		return System.Convert.ToDouble(rate);
	}

	public double Units(object rate)
	{
		return System.Convert.ToDouble(rate) / 10000.0;
	}

	public RelTime Duration(RelTime duration)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return duration;
	}

	public AbsDateTime Date(DateTime date)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return new AbsDateTime(CommonFunc.IsBadDate(date) ? WinConst.s_bad_date : date);
	}

	public FixedWorkContour ToFixedWorkContour(AbsDateTime start, CturWork contour)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (contour == null)
		{
			return null;
		}
		return contour.ToFixedWorkContour(AbsDateTime.op_Implicit(start)).Scale(1.0 / (double)Convert.DataEditWorkPerWebProj);
	}

	public WorkContour ToWorkContour(CturWork contour)
	{
		if (contour == null)
		{
			return null;
		}
		return contour.ToWorkContour().Scale(1.0 / (double)Convert.DataEditWorkPerWebProj);
	}

	public FixedCostContour ToFixedCostContour(DateTime start, CturCost contour)
	{
		return contour?.ToFixedCostContour(start);
	}

	public UnitsContour ConvertCturUnitsToWorkContour(CturUnits ctur)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		UnitsContour result = null;
		if (ctur != null && ctur.SegmentCount != 0)
		{
			AbsDateTime[] array = (AbsDateTime[])(object)new AbsDateTime[ctur.SegmentCount];
			AbsDateTime[] array2 = (AbsDateTime[])(object)new AbsDateTime[ctur.SegmentCount];
			double[] array3 = new double[ctur.SegmentCount];
			for (int i = 0; i < ctur.SegmentCount; i++)
			{
				ref AbsDateTime reference = ref array[i];
				RelTime segStart = ctur.Segment(i).SegStart;
				reference = new AbsDateTime(((RelTime)(ref segStart)).Minutes, 0, 0, 0);
				ref AbsDateTime reference2 = ref array2[i];
				RelTime segEnd = ctur.Segment(i).SegEnd;
				reference2 = new AbsDateTime(((RelTime)(ref segEnd)).Minutes, 0, 0, 0);
				array3[i] = ctur.Segment(i).Value;
			}
			result = new UnitsContour(array, array2, array3);
		}
		return result;
	}

	public CostRateTableExternalData CostRateTable(CturRate cturRate)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		RateTableSegment[] array = (RateTableSegment[])(object)new RateTableSegment[cturRate.SegmentCount];
		RelTime val3 = default(RelTime);
		for (int i = 0; i < cturRate.SegmentCount; i++)
		{
			RateSeg rateSeg = cturRate.Segment(i);
			RelTime val = rateSeg.Duration;
			RelTime val2 = rateSeg.Offset;
			((RelTime)(ref val3))._002Ector(WinConst.s_min_date - WinConst.s_contour_start_date);
			if (i == 0)
			{
				val -= val3;
			}
			else
			{
				val2 -= val3;
			}
			array[i] = new RateTableSegment(val2, val, Rate(rateSeg.rateStd), Rate(rateSeg.rateOvt), Cost(rateSeg.costPerUse));
		}
		return new CostRateTableExternalData(PSUtility.NewSequentialUid(), new AbsDateTime(WinConst.s_min_date), array);
	}

	public DurationFormatType RateScale(short rateScale)
	{
		return rateScale switch
		{
			0 => DurationFormatType.Seconds, 
			1 => DurationFormatType.Minutes, 
			2 => DurationFormatType.Hours, 
			3 => DurationFormatType.Days, 
			4 => DurationFormatType.Weeks, 
			5 => DurationFormatType.Months, 
			6 => DurationFormatType.Quarters, 
			7 => DurationFormatType.Years, 
			_ => DurationFormatType.Invalid, 
		};
	}
}
