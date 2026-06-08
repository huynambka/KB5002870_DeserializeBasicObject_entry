using System;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ConvertToDataEditFromWebProj
{
	public object Convert(MspConversionType conversionType, object value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected I4, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		switch (conversionType - 3)
		{
		default:
			if ((int)conversionType != 20)
			{
				if ((int)conversionType != 27)
				{
					break;
				}
				goto case 1;
			}
			return System.Convert.ToInt16(value);
		case 5:
			return Work(value);
		case 6:
			return Cost(value);
		case 8:
			return Rate(value);
		case 9:
			return Units(value);
		case 1:
		{
			AbsDateTime val = (AbsDateTime)value;
			return ((AbsDateTime)(ref val)).ToDateTime();
		}
		case 0:
			return ConstraintType(value);
		case 2:
		case 3:
		case 4:
		case 7:
			break;
		}
		if (value is TaskConstraintType)
		{
			return ConstraintType(value);
		}
		if (value is AbsDateTime val2)
		{
			return ((AbsDateTime)(ref val2)).ToDateTime();
		}
		return value;
	}

	public short ConstraintType(object constraintType)
	{
		return System.Convert.ToInt16(constraintType);
	}

	public double Cost(object cost)
	{
		return System.Convert.ToDouble(cost);
	}

	public RelTime Duration(RelTime duration)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return duration;
	}

	public double Work(object work)
	{
		return System.Convert.ToDouble(work) * (double)Microsoft.Office.Project.Server.BusinessLayer.Convert.DataEditWorkPerWebProj;
	}

	public double Rate(object rate)
	{
		return System.Convert.ToDouble(rate);
	}

	public CturRate CostRateTable(CostRateTableExternalData webProjRateTable)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		CturRate cturRate = new CturRate();
		if (webProjRateTable != null)
		{
			for (int i = 0; i < webProjRateTable.SegmentCount; i++)
			{
				RateTableSegment val = webProjRateTable.RateTableSegment(i);
				double standardRate = val.StandardRate;
				double overtimeRate = val.OvertimeRate;
				double costPerUse = val.PerUseCost;
				RelTime val2 = val.Duration;
				if (i == 0)
				{
					val2 += new RelTime(WinConst.s_min_date - WinConst.s_contour_start_date);
				}
				RateValue value = new RateValue(standardRate, overtimeRate, costPerUse);
				cturRate.AddSegment(val2, value);
			}
		}
		return cturRate;
	}

	public double Units(object units)
	{
		return System.Convert.ToDouble(units) * 10000.0;
	}

	public DateTime Date(AbsDateTime date)
	{
		if (!((AbsDateTime)(ref date)).IsNA)
		{
			return ((AbsDateTime)(ref date)).ToDateTime();
		}
		return WinConst.s_bad_date;
	}

	public static CturWork EmptyCturWork()
	{
		CturWork cturWork = new CturWork();
		cturWork.MaxLoad = 0.0;
		return cturWork;
	}

	public static CturCost EmptyCturCost()
	{
		CturCost cturCost = new CturCost();
		cturCost.MaxLoad = 0.0;
		return cturCost;
	}

	public CturWork ToCturWork(FixedWorkContour fixedWorkContour)
	{
		if (fixedWorkContour == null)
		{
			return EmptyCturWork();
		}
		FixedWorkContour contour = ((Microsoft.Office.Project.Server.BusinessLayer.Convert.DataEditWorkPerWebProj == 1) ? fixedWorkContour : fixedWorkContour.Scale((double)Microsoft.Office.Project.Server.BusinessLayer.Convert.DataEditWorkPerWebProj));
		return new CturWork((Int64Contour)(object)contour);
	}

	public CturWork ToCturWork(WorkContour workContour)
	{
		if (workContour == null)
		{
			return EmptyCturWork();
		}
		WorkContour contour = ((Microsoft.Office.Project.Server.BusinessLayer.Convert.DataEditWorkPerWebProj == 1) ? workContour : workContour.Scale((double)Microsoft.Office.Project.Server.BusinessLayer.Convert.DataEditWorkPerWebProj));
		return new CturWork((Int64Contour)(object)contour);
	}

	public CturCost ToCturCost(FixedCostContour fixedCostContour)
	{
		if (fixedCostContour == null)
		{
			return EmptyCturCost();
		}
		FixedCostContour contour = ((Microsoft.Office.Project.Server.BusinessLayer.Convert.DataEditWorkPerWebProj == 1) ? fixedCostContour : fixedCostContour.Scale((double)Microsoft.Office.Project.Server.BusinessLayer.Convert.DataEditWorkPerWebProj));
		return new CturCost(contour);
	}

	public CturUnits ConvertWorkContourToCturUnits(UnitsContour contour)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		CturUnits cturUnits = null;
		if (contour != null && ((Int64Contour)contour).SegmentCount != 0)
		{
			cturUnits = new CturUnits();
			if (((Int64Contour)contour).SegmentCount != 0)
			{
				for (int i = 0; i < ((Int64Contour)contour).SegmentCount; i++)
				{
					Int64ContourSegment val = ((Int64Contour)contour).Segment(i);
					cturUnits.AddSegment(val.Duration, val.Value);
				}
			}
		}
		return cturUnits;
	}

	public short RateScale(DurationFormatType rateScale)
	{
		switch (rateScale)
		{
		case DurationFormatType.Seconds:
		case DurationFormatType.ElapsedSeconds:
			return 0;
		case DurationFormatType.Minutes:
		case DurationFormatType.ElapsedMinutes:
			return 1;
		case DurationFormatType.Hours:
		case DurationFormatType.ElapsedHours:
			return 2;
		case DurationFormatType.Days:
		case DurationFormatType.ElapsedDays:
			return 3;
		case DurationFormatType.Weeks:
		case DurationFormatType.ElapsedWeeks:
			return 4;
		case DurationFormatType.Months:
		case DurationFormatType.ElapsedMonths:
			return 5;
		case DurationFormatType.Quarters:
		case DurationFormatType.ElapsedQuarters:
			return 6;
		case DurationFormatType.Years:
		case DurationFormatType.ElapsedYears:
			return 7;
		default:
			return 0;
		}
	}
}
