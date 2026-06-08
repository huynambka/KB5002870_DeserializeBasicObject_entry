using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.DataEdit.Contours;

[Serializable]
internal class Int64ContourEx : Int64Contour
{
	internal ContourConst.ContourType m_type;

	internal double m_maxLoad;

	public ContourConst.ContourType Type
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	public double MaxLoad
	{
		get
		{
			return m_maxLoad;
		}
		set
		{
			m_maxLoad = value;
		}
	}

	public RelTime ContourStartTime
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (((Int64Contour)this).SegmentCount > 0)
			{
				return ((Int64Contour)this).Segment(0).Offset;
			}
			return RelTime.op_Implicit(0);
		}
	}

	public RelTime ContourEndTime
	{
		get
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (((Int64Contour)this).SegmentCount > 0)
			{
				Int64ContourSegment val = ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1);
				return val.Offset + val.Duration;
			}
			return RelTime.op_Implicit(0);
		}
	}

	public double TotalValue
	{
		get
		{
			if (((Int64Contour)this).SegmentCount < 1)
			{
				return 0.0;
			}
			return ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1).CumulativeValue;
		}
	}

	public RelTime TotalDuration => ContourEndTime - ContourStartTime;

	public bool IsSimpleContour => ((Int64Contour)this).SegmentCount == 1;

	public Int64ContourEx()
	{
		m_type = ContourConst.ContourType.s_ctur_type_userdefined;
	}

	public void SetTotalValue(double valueNew)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (((Int64Contour)this).SegmentCount <= 0)
		{
			return;
		}
		Int64ContourSegment val = ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1);
		if (val.CumulativeValue != valueNew)
		{
			double num = val.CumulativeValue - (double)val.Value;
			if (valueNew < num)
			{
				valueNew = num;
			}
			val.CumulativeValue = valueNew;
			val.SegValue = valueNew - num;
			val.Load = CommonFunc.ComputeLoad(val.Value, val.Duration, relativeDuration: false);
			RecomputeMaxLoad();
		}
	}

	public Int64ContourSegment GetNthSegment(int j)
	{
		if (((Int64Contour)this).SegmentCount <= j)
		{
			return null;
		}
		return ((Int64Contour)this).Segment(j);
	}

	public int GetSegmentCount()
	{
		return ((Int64Contour)this).SegmentCount;
	}

	public static bool IsNullOrEmpty(Int64ContourEx contour)
	{
		if (contour != null)
		{
			return ((Int64Contour)contour).SegmentCount == 0;
		}
		return true;
	}

	public static RelTime GetSegEndDuration(Int64ContourSegment valueSeg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return valueSeg.Offset + valueSeg.Duration;
	}

	public static Int64ContourSegment CreateNewContourSegment(RelTime offset, RelTime duration, double value)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (duration > RelTime.op_Implicit(0) && value > 0.0)
		{
			num = CommonFunc.ComputeLoad(value, duration, relativeDuration: false);
		}
		return new Int64ContourSegment(offset, duration, (long)(value + 0.5), num);
	}

	public static bool CanCollapse(Int64ContourSegment seg1, Int64ContourSegment seg2)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (seg1.Load == seg2.Load)
		{
			return seg1.Flags == seg2.Flags;
		}
		return false;
	}

	public int FindSegmentAfter(RelTime time)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ContourArrayHelper.FindSegmentAfter((ContourInterface)(object)this, time);
	}

	public int FindSegment(RelTime time)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ContourArrayHelper.FindSegment((ContourInterface)(object)this, time);
	}

	public void AddSegment(RelTime duration, double value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (!(duration == RelTime.op_Implicit(0)))
		{
			Int64ContourSegment val = CreateNewContourSegment(RelTime.op_Implicit(0), duration, value);
			if (((Int64Contour)this).SegmentCount > 0)
			{
				Int64ContourSegment val2 = ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1);
				val.Offset = val2.SegEnd;
				val.CumulativeValue = val2.CumulativeValue + (double)val.Value;
			}
			else
			{
				val.Offset = RelTime.op_Implicit(0);
				val.CumulativeValue = val.Value;
			}
			InsertSegment(val, ((Int64Contour)this).SegmentCount);
		}
	}

	private void InsertSegment(Int64ContourSegment seg, int index)
	{
		base.m_segments.Insert(index, seg);
		if (MaxLoad < seg.Load)
		{
			MaxLoad = seg.Load;
		}
	}

	public void InsertSegment(Int64ContourSegment segEx)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		num = FindSegment(segEx.Offset);
		if (num > ((Int64Contour)this).SegmentCount)
		{
			throw new ArgumentOutOfRangeException("index", num, "Find segment should always return a valid segment index");
		}
		if (num < ((Int64Contour)this).SegmentCount)
		{
			if (segEx.Offset == ((Int64Contour)this).Segment(num).SegStart)
			{
				throw new ArgumentException("A segment already exists at the specified offset");
			}
			if (num < ((Int64Contour)this).SegmentCount && segEx.Offset > ((Int64Contour)this).Segment(num).SegStart)
			{
				num++;
			}
		}
		InsertSegment(segEx, num);
		if (((Int64Contour)this).SegmentCount > 0)
		{
			DateTime startDate = ((Int64Contour)this).startDate;
			RelTime segEndDuration = GetSegEndDuration(((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1));
			((Int64Contour)this).finishDate = startDate + ((RelTime)(ref segEndDuration)).ToTimeSpan();
		}
	}

	[Conditional("DEBUG")]
	public void D_VerifyContour()
	{
		double num = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < ((Int64Contour)this).SegmentCount; i++)
		{
			if (num2 < ((Int64Contour)this).Segment(i).Load)
			{
				num2 = ((Int64Contour)this).Segment(i).Load;
			}
			num += ((Int64Contour)this).Segment(i).SegValue;
			double num3 = ((Int64Contour)this).Segment(i).CumulativeValue - num;
			if (!(num3 > 1.0))
			{
				_ = -1.0;
			}
		}
		if (num2 != MaxLoad)
		{
			double num4 = ((!(num2 > MaxLoad)) ? (MaxLoad - num2) : (num2 - MaxLoad));
			if (num4 > 0.1)
			{
				_ = num4 / MaxLoad;
				_ = 0.01;
			}
		}
	}

	public void RemoveSegments(int start, int end)
	{
		int num = end - start + 1;
		if (num > base.m_segments.Count || start < 0 || end >= base.m_segments.Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		base.m_segments.RemoveRange(start, num);
	}

	public void CreateSimpleContour(double value, RelTime duration)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (((Int64Contour)this).SegmentCount == 0)
		{
			Int64ContourSegment val = CreateNewContourSegment(RelTime.op_Implicit(0), duration, value);
			val.CumulativeValue = value;
			InsertSegment(val);
		}
	}

	public void CopyFrom(Int64ContourEx contourSrc)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		ClearContour();
		if (((Int64Contour)this).SegmentCount > 0)
		{
			throw new ArgumentException("Expecting an empty Contour");
		}
		base.m_segments = new List<Int64ContourSegment>(((Int64Contour)contourSrc).SegmentCount);
		for (int i = 0; i < ((Int64Contour)contourSrc).SegmentCount; i++)
		{
			Int64ContourSegment val = ((Int64Contour)contourSrc).Segment(i);
			Int64ContourSegment val2 = CreateNewContourSegment(val.Offset, val.Duration, val.Value);
			val2.CumulativeValue = ((Int64Contour)contourSrc).Segment(i).CumulativeValue;
			base.m_segments.Add(val2);
		}
		MaxLoad = contourSrc.MaxLoad;
		((Int64Contour)this).startDate = ((Int64Contour)contourSrc).startDate;
		((Int64Contour)this).finishDate = ((Int64Contour)contourSrc).finishDate;
	}

	public double GetValueBetween(RelTime timeStart_, RelTime timeEnd_, RelTime timeShift)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		if (timeShift >= timeEnd_)
		{
			return 0.0;
		}
		if (timeShift > timeStart_)
		{
			timeStart_ = timeShift;
		}
		RelTime val = timeStart_ - timeShift;
		RelTime val2 = timeEnd_ - timeShift;
		if (((Int64Contour)this).SegmentCount == 0 || val == val2)
		{
			return 0.0;
		}
		if (val > val2)
		{
			ULS.ShipAssertTag(926316405u, ULSCat.msoulscat_PS_ProjectOperations, false, "Invalid start and end times");
			return 0.0;
		}
		if (((RelTime)(ref timeStart_)).IsZero && timeEnd_ >= TotalDuration)
		{
			return TotalValue;
		}
		int num = FindSegment(val);
		if (num == ((Int64Contour)this).SegmentCount)
		{
			num--;
		}
		Int64ContourSegment val3 = ((Int64Contour)this).Segment(num);
		if (val < val3.SegStart)
		{
			val = val3.SegStart;
		}
		int num2 = FindSegment(val2);
		if (num2 == ((Int64Contour)this).SegmentCount)
		{
			num2--;
		}
		Int64ContourSegment val4 = ((Int64Contour)this).Segment(num2);
		if (num2 > 0 && val2 == val4.SegStart)
		{
			num2--;
			val4 = ((Int64Contour)this).Segment(num2);
		}
		if (val2 > val4.SegEnd)
		{
			val2 = val4.SegEnd;
		}
		double num3 = val4.CumulativeValue;
		RelTime val5 = val4.SegEnd - val2;
		if (val5 > RelTime.op_Implicit(0))
		{
			num3 -= CommonFunc.ComputeWork(val5, val4.Units);
		}
		if (val3.SegStart == val)
		{
			if (num > 0)
			{
				num--;
				val3 = ((Int64Contour)this).Segment(num);
				num3 -= val3.CumulativeValue;
			}
		}
		else
		{
			num3 -= val3.CumulativeValue;
			val5 = val3.SegEnd - val;
			if (val5 > RelTime.op_Implicit(0))
			{
				num3 += CommonFunc.ComputeWork(val5, val3.Units);
			}
		}
		return num3;
	}

	public double GetMaxUnitsLoadBetween(RelTime timeStart_, RelTime timeEnd_)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		double num = WinConst.ZeroUnits;
		RelTime val = timeStart_;
		RelTime val2 = timeEnd_;
		if (((Int64Contour)this).SegmentCount == 0 || val == val2)
		{
			return WinConst.ZeroUnits;
		}
		if (val > val2)
		{
			ULS.ShipAssertTag(7210699u, ULSCat.msoulscat_PS_ProjectOperations, false, "Invalid start and end times passed for Getting Max Units load for Segment");
			return WinConst.ZeroUnits;
		}
		if (((RelTime)(ref val)).IsZero && val2 >= TotalDuration)
		{
			return GetMaxUnitsLoad();
		}
		double valueBetween = GetValueBetween(val, val2, WinConst.s_zero_duration);
		if (valueBetween == WinConst.s_zero_work)
		{
			return WinConst.ZeroUnits;
		}
		int num2 = FindSegment(val);
		if (num2 == ((Int64Contour)this).SegmentCount)
		{
			num2--;
		}
		Int64ContourSegment val3 = ((Int64Contour)this).Segment(num2);
		if (val < val3.SegStart)
		{
			val = val3.SegStart;
		}
		int num3 = FindSegment(val2);
		if (num3 == ((Int64Contour)this).SegmentCount)
		{
			num3--;
		}
		Int64ContourSegment val4 = ((Int64Contour)this).Segment(num3);
		if (num3 > 0 && val2 == val4.SegStart)
		{
			num3--;
			val4 = ((Int64Contour)this).Segment(num3);
		}
		if (val2 > val4.SegEnd)
		{
			val2 = val4.SegEnd;
		}
		for (int i = num2; i <= num3; i++)
		{
			Int64ContourSegment nthSegment = GetNthSegment(i);
			if (nthSegment.Units > num)
			{
				num = nthSegment.Units;
			}
		}
		return num;
	}

	public void SplitContourAtTime(RelTime timeSplit)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SplitContourAtTime(timeSplit, 0);
	}

	public void SplitContourAtTime(RelTime timeSplit, int direction)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		if (timeSplit == RelTime.op_Implicit(0))
		{
			return;
		}
		int num = FindSegment(timeSplit - RelTime.op_Implicit(1));
		if (num >= ((Int64Contour)this).SegmentCount)
		{
			Int64ContourSegment val = CreateNewContourSegment(RelTime.op_Implicit(0), RelTime.op_Implicit(0), 0.0);
			if (num > 0)
			{
				val.Offset = ((Int64Contour)this).Segment(num - 1).SegEnd;
				val.Duration = timeSplit - val.Offset;
				val.CumulativeValue = ((Int64Contour)this).Segment(num - 1).CumulativeValue;
			}
			else
			{
				val.Duration = timeSplit;
			}
			InsertSegment(val);
			return;
		}
		Int64ContourSegment val2 = ((Int64Contour)this).Segment(num);
		if (!(val2.SegEnd == timeSplit))
		{
			Int64ContourSegment val3 = CreateNewContourSegment(RelTime.op_Implicit(0), RelTime.op_Implicit(0), 0.0);
			val3.Offset = timeSplit;
			val3.Flags = val2.Flags;
			val3.Duration = val2.SegEnd - timeSplit;
			val3.CumulativeValue = val2.CumulativeValue;
			if (direction == 0)
			{
				val3.Load = val2.Load;
				val3.SegValue = CommonFunc.ComputeWork(val3.Duration, val3.Units);
			}
			else if (direction < 0)
			{
				val3.Load = 0.0;
				val3.SegValue = CommonFunc.ComputeWork(val3.Duration, val3.Units);
				val2.Load = CommonFunc.ComputeLoad(val2.Value, val2.Duration, relativeDuration: true);
			}
			else if (direction > 0)
			{
				val3.Value = val2.Value;
				val3.Load = CommonFunc.ComputeLoad(val3.Value, val3.Duration, relativeDuration: true);
				val2.Load = 0.0;
			}
			val2.Duration -= val3.Duration;
			val2.Value -= val3.Value;
			val2.CumulativeValue -= (double)val3.Value;
			RecomputeMaxLoad();
			InsertSegment(val3);
		}
	}

	public void RecomputeMaxLoad()
	{
		double num = 0.0;
		for (int i = 0; i < ((Int64Contour)this).SegmentCount; i++)
		{
			if (num < ((Int64Contour)this).Segment(i).Load)
			{
				num = ((Int64Contour)this).Segment(i).Load;
			}
		}
		MaxLoad = num;
	}

	public RelTime GetDurEndAtValue(RelTime timeStart, double value)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (((Int64Contour)this).SegmentCount == 0)
		{
			throw new ArgumentException("No contour information specified");
		}
		RelTime contourEndTime = ContourEndTime;
		RelTime contourStartTime = ContourStartTime;
		double totalValue = TotalValue;
		if (timeStart >= contourEndTime || value > totalValue)
		{
			return WinConst.s_bad_duration;
		}
		if (IsSimpleContour)
		{
			double num = 1.0 - (double)RelTime.op_Implicit(timeStart - contourStartTime) / (double)RelTime.op_Implicit(contourEndTime - contourStartTime);
			double num2 = num * totalValue;
			if (num2 < value)
			{
				return WinConst.s_bad_duration;
			}
			RelTime val = contourEndTime - timeStart;
			return RelTime.op_Implicit((int)((double)RelTime.op_Implicit(timeStart) + (double)RelTime.op_Implicit(val) * (value / num2) + 0.5));
		}
		double num3 = value;
		if (timeStart > RelTime.op_Implicit(0))
		{
			num3 += GetValueBetween(RelTime.op_Implicit(0), timeStart, RelTime.op_Implicit(0));
		}
		int num4 = FindSegment(timeStart);
		if (num4 == -1)
		{
			ULS.ShipAssertTag(926316406u, ULSCat.msoulscat_PS_ProjectOperations, false, "We should always have a valid segment");
		}
		while (((Int64Contour)this).Segment(num4).CumulativeValue < num3)
		{
			num4++;
			if (num4 == ((Int64Contour)this).SegmentCount)
			{
				return WinConst.s_bad_duration;
			}
		}
		Int64ContourSegment val2 = ((Int64Contour)this).Segment(num4);
		double wrk = val2.CumulativeValue - num3;
		return val2.SegEnd - CommonFunc.ComputeDuration(wrk, val2.Units);
	}

	public RelTime SuperposeContour(RelTime timeStartDst, Int64ContourEx contourSrc, RelTime timeStartSrc, RelTime timeEndSrc, bool fZeroOK)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		if (timeStartDst + (timeEndSrc - timeStartSrc) > WinConst.s_max_duration)
		{
			timeEndSrc = WinConst.s_max_duration + timeStartSrc - timeStartDst;
		}
		double valueBetween = contourSrc.GetValueBetween(timeStartSrc, timeEndSrc, RelTime.op_Implicit(0));
		if (!fZeroOK && valueBetween == 0.0)
		{
			return TotalDuration;
		}
		valueBetween += TotalValue;
		if (valueBetween == 99999999999999.0)
		{
			return TotalDuration;
		}
		Int64ContourEx int64ContourEx = new Int64ContourEx();
		int64ContourEx.CopyFrom(contourSrc);
		if (timeEndSrc != int64ContourEx.TotalDuration)
		{
			int64ContourEx.RemoveValuesBetween(timeEndSrc, int64ContourEx.TotalDuration);
		}
		if (timeStartSrc != RelTime.op_Implicit(0))
		{
			int64ContourEx.RemoveValuesBetween(RelTime.op_Implicit(0), timeStartSrc);
		}
		if (timeStartDst != RelTime.op_Implicit(0))
		{
			int64ContourEx.InsertValue(RelTime.op_Implicit(0), timeStartDst, 0.0, (ContourSegmentFlags)0);
		}
		if (!fZeroOK)
		{
			ULS.ShipAssertTag(926316407u, ULSCat.msoulscat_PS_ProjectOperations, int64ContourEx.TotalValue > 0.0, "Trimming trailing zero on empty contour.");
			int64ContourEx.TrimTrailingZero();
		}
		for (int i = 0; i < ((Int64Contour)this).SegmentCount; i++)
		{
			int64ContourEx.SplitContourAtTime(((Int64Contour)this).Segment(i).SegEnd);
		}
		for (int j = 0; j < ((Int64Contour)int64ContourEx).SegmentCount; j++)
		{
			SplitContourAtTime(((Int64Contour)int64ContourEx).Segment(j).SegEnd);
		}
		_ = ((Int64Contour)this).SegmentCount;
		_ = ((Int64Contour)int64ContourEx).SegmentCount;
		for (int k = 0; k < ((Int64Contour)int64ContourEx).SegmentCount; k++)
		{
			Int64ContourSegment obj = ((Int64Contour)this).Segment(k);
			obj.Load += ((Int64Contour)int64ContourEx).Segment(k).Load;
			Int64ContourSegment obj2 = ((Int64Contour)this).Segment(k);
			obj2.CumulativeValue += ((Int64Contour)int64ContourEx).Segment(k).CumulativeValue;
			Int64ContourSegment obj3 = ((Int64Contour)this).Segment(k);
			obj3.Value += ((Int64Contour)int64ContourEx).Segment(k).Value;
		}
		RecomputeMaxLoad();
		CollapseContour();
		return TotalDuration;
	}

	public RelTime SubtractContours(RelTime timeStartDst, Int64ContourEx contourSrc, RelTime timeStartSrc, RelTime timeEndSrc, bool fZeroOK)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		Int64ContourEx int64ContourEx = new Int64ContourEx();
		int64ContourEx.CopyFrom(contourSrc);
		if (timeEndSrc != int64ContourEx.TotalDuration)
		{
			int64ContourEx.RemoveValuesBetween(timeEndSrc, int64ContourEx.TotalDuration);
		}
		if (timeStartSrc != RelTime.op_Implicit(0))
		{
			int64ContourEx.RemoveValuesBetween(RelTime.op_Implicit(0), timeStartSrc);
		}
		if (timeStartDst != RelTime.op_Implicit(0))
		{
			int64ContourEx.InsertValue(RelTime.op_Implicit(0), timeStartDst, 0.0, (ContourSegmentFlags)0);
		}
		for (int i = 0; i < ((Int64Contour)this).SegmentCount; i++)
		{
			int64ContourEx.SplitContourAtTime(((Int64Contour)this).Segment(i).SegEnd);
		}
		for (int j = 0; j < ((Int64Contour)int64ContourEx).SegmentCount; j++)
		{
			SplitContourAtTime(((Int64Contour)int64ContourEx).Segment(j).SegEnd);
		}
		for (int k = 0; k < ((Int64Contour)int64ContourEx).SegmentCount; k++)
		{
			Int64ContourSegment val = ((Int64Contour)this).Segment(k);
			Int64ContourSegment val2 = ((Int64Contour)int64ContourEx).Segment(k);
			if (val.Load < val2.Load && val.CumulativeValue < val2.CumulativeValue && val.Value < val2.Value)
			{
				ULS.ShipAssertTag(926316408u, ULSCat.msoulscat_PS_ProjectOperations, false, "Each segment in contourDst should be greater than each segment in contourSrc");
				break;
			}
			val.Load -= val2.Load;
			val.CumulativeValue -= val2.CumulativeValue;
			val.Value -= val2.Value;
		}
		RecomputeMaxLoad();
		CollapseContour();
		return TotalDuration;
	}

	public double InsertValue(RelTime timeStart, RelTime timeEnd, double value, ContourSegmentFlags flags)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (timeStart == timeEnd)
		{
			return TotalValue;
		}
		int num = FindSegment(timeStart);
		if (num >= ((Int64Contour)this).SegmentCount)
		{
			SetValueBetween(timeStart, timeEnd, value);
		}
		else
		{
			if (timeStart != RelTime.op_Implicit(0) && timeStart != ((Int64Contour)this).Segment(num).SegStart)
			{
				SplitContourAtTime(timeStart);
				num = FindSegment(timeStart);
			}
			double num2 = 0.0;
			if (num > 0)
			{
				num2 = ((Int64Contour)this).Segment(num - 1).CumulativeValue;
			}
			RelTime val = timeEnd - timeStart;
			for (int i = num; i < ((Int64Contour)this).SegmentCount; i++)
			{
				Int64ContourSegment obj = ((Int64Contour)this).Segment(i);
				obj.CumulativeValue += value;
				Int64ContourSegment obj2 = ((Int64Contour)this).Segment(i);
				obj2.Offset += val;
			}
			Int64ContourSegment val2 = CreateNewContourSegment(timeStart, val, value);
			val2.CumulativeValue = num2 + value;
			val2.Flags = flags;
			InsertSegment(val2);
		}
		RecomputeMaxLoad();
		return TotalValue;
	}

	public void CopySpanToContour(Int64ContourEx contourSrc, RelTime timeStart, RelTime timeEnd, bool fZeroOK)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (timeStart >= timeEnd)
		{
			throw new ArgumentException();
		}
		ClearContour();
		SuperposeContour(WinConst.s_zero_duration, contourSrc, timeStart, timeEnd, fZeroOK);
	}

	public void CutSpanToContour(Int64ContourEx contourSrc, RelTime timeStart, RelTime timeEnd, bool fZeroOK)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!(timeEnd <= timeStart))
		{
			if (timeStart == RelTime.op_Implicit(0) && timeEnd >= contourSrc.TotalDuration)
			{
				CopyFrom(contourSrc);
				contourSrc.ClearContour();
			}
			else
			{
				CopySpanToContour(contourSrc, timeStart, timeEnd, fZeroOK);
				contourSrc.RemoveValuesBetween(timeStart, timeEnd);
			}
		}
	}

	public RelTime PasteContour(Int64ContourEx contourSrc, RelTime timeAt)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		RelTime totalDuration = contourSrc.TotalDuration;
		if (totalDuration > RelTime.op_Implicit(0))
		{
			SetValueBetween(timeAt, timeAt + totalDuration, 0.0);
			SuperposeContour(timeAt, contourSrc, WinConst.s_zero_duration, totalDuration, fZeroOK: false);
		}
		return TotalDuration;
	}

	public RelTime InsertContour(Int64ContourEx contourSrc, RelTime timeAt, bool fZeroOK)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		RelTime totalDuration = contourSrc.TotalDuration;
		InsertValue(timeAt, timeAt + totalDuration, 0.0, (ContourSegmentFlags)0);
		SuperposeContour(timeAt, contourSrc, WinConst.s_zero_duration, totalDuration, fZeroOK);
		return TotalDuration;
	}

	public bool ScaleLoadVSNewDur(RelTime newDuration, bool forceScale)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		RelTime totalDuration = TotalDuration;
		if (newDuration > WinConst.s_max_duration)
		{
			return false;
		}
		if (newDuration == WinConst.s_zero_duration)
		{
			ClearContour();
			return true;
		}
		if (totalDuration == WinConst.s_zero_duration)
		{
			return true;
		}
		double num = (double)newDuration.Units / (double)totalDuration.Units;
		if (num == 1.0)
		{
			return true;
		}
		if (IsSimpleContour)
		{
			((Int64Contour)this).Segment(0).Duration = newDuration;
			((Int64Contour)this).Segment(0).Load = CommonFunc.ComputeLoad(((Int64Contour)this).Segment(0).Value, ((Int64Contour)this).Segment(0).Duration, relativeDuration: false);
			MaxLoad = ((Int64Contour)this).Segment(0).Load;
			return true;
		}
		RelTime val = RelTime.op_Implicit(0);
		RelTime val2 = RelTime.op_Implicit(0);
		for (int i = 0; i < ((Int64Contour)this).SegmentCount; i++)
		{
			if (((Int64Contour)this).Segment(i).Units == 0.0)
			{
				val += ((Int64Contour)this).Segment(i).Duration;
			}
			else
			{
				val2 += ((Int64Contour)this).Segment(i).Duration;
			}
		}
		bool flag = false;
		if (newDuration <= val)
		{
			if (!forceScale)
			{
				return false;
			}
			flag = true;
		}
		if (!flag)
		{
			num = (double)(newDuration.Units - val.Units) / (double)val2.Units;
		}
		if (num == 1.0)
		{
			return true;
		}
		RelTime val3 = ((Int64Contour)this).Segment(0).Offset;
		for (int j = 0; j < ((Int64Contour)this).SegmentCount; j++)
		{
			if (flag || ((Int64Contour)this).Segment(j).Units != 0.0)
			{
				double num2 = num * (double)((Int64Contour)this).Segment(j).Duration.Units + 0.5;
				((Int64Contour)this).Segment(j).Duration = new RelTime((int)num2);
				if (((Int64Contour)this).Segment(j).Duration == WinConst.s_zero_duration)
				{
					((Int64Contour)this).Segment(j).Duration = RelTime.op_Implicit(1);
				}
				((Int64Contour)this).Segment(j).Load = CommonFunc.ComputeLoad(((Int64Contour)this).Segment(j).Value, ((Int64Contour)this).Segment(j).Duration, relativeDuration: false);
			}
			((Int64Contour)this).Segment(j).Offset = val3;
			val3 += ((Int64Contour)this).Segment(j).Duration;
		}
		RecomputeMaxLoad();
		return true;
	}

	public bool ScaleLoadVSNewWork(double valueNew)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		double totalValue = TotalValue;
		if (totalValue == 0.0)
		{
			return true;
		}
		double num = valueNew / totalValue;
		if (num == 1.0)
		{
			return true;
		}
		if (num > 1.0 && totalValue * num > 99999999999999.0)
		{
			num = 99999999989999.0 / totalValue;
			if (num == 1.0)
			{
				return true;
			}
		}
		if (IsSimpleContour)
		{
			Int64ContourSegment obj = ((Int64Contour)this).Segment(0);
			obj.Load *= num;
			((Int64Contour)this).Segment(0).SegValue = valueNew;
			((Int64Contour)this).Segment(0).CumulativeValue = valueNew;
			MaxLoad = ((Int64Contour)this).Segment(0).Load;
			if (MaxLoad == 0.0)
			{
				((Int64Contour)this).Segment(0).Duration = RelTime.Zero;
			}
			return true;
		}
		double num2 = 0.0;
		for (int i = 0; i < ((Int64Contour)this).SegmentCount; i++)
		{
			Int64ContourSegment val = ((Int64Contour)this).Segment(i);
			if (val.Units != 0.0)
			{
				val.Load *= num;
				val.SegValue = CommonFunc.ComputeWork(val.Duration, val.Units);
				num2 += (double)val.Value;
			}
			val.CumulativeValue = num2;
		}
		Int64ContourSegment val2 = ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1);
		if (val2.CumulativeValue != valueNew)
		{
			double num3 = val2.CumulativeValue - (double)val2.Value;
			val2.CumulativeValue = valueNew;
			val2.SegValue = valueNew - num3;
			val2.Load = CommonFunc.ComputeLoad(val2.Value, val2.Duration, relativeDuration: false);
		}
		RecomputeMaxLoad();
		return true;
	}

	public double ScaleWorkVSNewLoad(double unitsNew)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		double num = CommonFunc.ComputeLoad(unitsNew);
		double maxLoad = MaxLoad;
		double num2 = 0.0;
		if (maxLoad != 0.0)
		{
			num2 = num / maxLoad;
		}
		if (num2 == 1.0)
		{
			return TotalValue;
		}
		double totalValue = TotalValue;
		if (num2 > 1.0 && totalValue * num2 > 99999999999999.0)
		{
			num2 = 99999999989999.0 / totalValue;
			if (num2 == 1.0)
			{
				return TotalValue;
			}
		}
		if (IsSimpleContour)
		{
			Int64ContourSegment obj = ((Int64Contour)this).Segment(0);
			obj.SegValue *= num2;
			((Int64Contour)this).Segment(0).CumulativeValue = ((Int64Contour)this).Segment(0).Value;
			((Int64Contour)this).Segment(0).Load = num;
			MaxLoad = num;
			return TotalValue;
		}
		double num3 = 0.0;
		for (int i = 0; i < ((Int64Contour)this).SegmentCount; i++)
		{
			if (((Int64Contour)this).Segment(i).Units != 0.0)
			{
				if (num2 != 0.0)
				{
					Int64ContourSegment obj2 = ((Int64Contour)this).Segment(i);
					obj2.Load *= num2;
				}
				else
				{
					((Int64Contour)this).Segment(i).Load = num;
				}
				((Int64Contour)this).Segment(i).SegValue = CommonFunc.ComputeWork(((Int64Contour)this).Segment(i).Duration, ((Int64Contour)this).Segment(i).Units);
				num3 += (double)((Int64Contour)this).Segment(i).Value;
			}
			((Int64Contour)this).Segment(i).CumulativeValue = num3;
		}
		RecomputeMaxLoad();
		return TotalValue;
	}

	public RelTime ScaleDurVSNewLoad(double unitsNew)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		if (((Int64Contour)this).SegmentCount == 0)
		{
			return RelTime.op_Implicit(0);
		}
		double num = CommonFunc.ComputeLoad(unitsNew);
		double num2 = m_maxLoad / num;
		RelTime totalDuration = TotalDuration;
		if (num2 == 1.0)
		{
			return totalDuration;
		}
		if (num2 < 1.0)
		{
			for (int i = 0; i < ((Int64Contour)this).SegmentCount; i++)
			{
				Int64ContourSegment val = ((Int64Contour)this).Segment(i);
				if (val.Load != 0.0 && (double)RelTime.op_Implicit(val.Duration) * num2 == 0.0)
				{
					RelTime duration = val.Duration;
					int num3 = ((RelTime)(ref duration)).Minutes;
					while (num3 > 0 && (double)num3 * num2 == 0.0)
					{
						num2 = 1.0 / (double)num3;
						num3--;
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < ((Int64Contour)this).SegmentCount; j++)
			{
				Int64ContourSegment val2 = ((Int64Contour)this).Segment(j);
				if (val2.Load != 0.0)
				{
					num2 = ((val2.Load < num2) ? val2.Load : num2);
				}
			}
		}
		RelTime offset = RelTime.op_Implicit(0);
		for (int k = 0; k < ((Int64Contour)this).SegmentCount; k++)
		{
			Int64ContourSegment val3 = ((Int64Contour)this).Segment(k);
			RelTime val4 = val3.Duration;
			if (val3.Load != 0.0)
			{
				val3.Load /= num2;
				val4 = CommonFunc.ComputeDuration(val3.SegValue, val3.Units);
				if (val4 == RelTime.op_Implicit(0))
				{
					val4 = RelTime.op_Implicit(1);
				}
			}
			val3.Offset = offset;
			val3.Duration = val4;
			offset = val3.SegEnd;
		}
		RecomputeMaxLoad();
		return TotalDuration;
	}

	public RelTime ScaleDurVSNewWork(double wrkNew)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (((Int64Contour)this).SegmentCount == 0 || wrkNew == 0.0)
		{
			return RelTime.op_Implicit(0);
		}
		double totalValue = TotalValue;
		double num = wrkNew / totalValue;
		RelTime totalDuration = TotalDuration;
		if (num > 1.0 && totalValue * num > 99999999999999.0)
		{
			num = 99999999989999.0 / totalValue;
		}
		if (num == 1.0)
		{
			return totalDuration;
		}
		if (num < 1.0)
		{
			for (int i = 0; i < ((Int64Contour)this).SegmentCount; i++)
			{
				Int64ContourSegment val = ((Int64Contour)this).Segment(i);
				if (val.Load != 0.0 && (double)RelTime.op_Implicit(val.Duration) * num == 0.0)
				{
					RelTime duration = val.Duration;
					int num2 = ((RelTime)(ref duration)).Minutes;
					while (num2 > 0 && (double)num2 * num == 0.0)
					{
						num = 1.0 / (double)num2;
						num2--;
					}
				}
			}
		}
		RelTime offset = RelTime.op_Implicit(0);
		double num3 = 0.0;
		for (int j = 0; j < ((Int64Contour)this).SegmentCount; j++)
		{
			Int64ContourSegment val2 = ((Int64Contour)this).Segment(j);
			if (val2.Load != 0.0)
			{
				RelTime duration2 = val2.Duration;
				int num4 = (int)((double)((RelTime)(ref duration2)).Minutes * num + 0.5);
				if (num4 == 0)
				{
					num4 = 1;
				}
				val2.Duration = RelTime.FromMinutes(num4);
				val2.SegValue = CommonFunc.ComputeWork(val2.Duration, val2.Units);
				num3 += val2.SegValue;
			}
			val2.Offset = offset;
			val2.CumulativeValue = num3;
			offset = val2.SegEnd;
		}
		return TotalDuration;
	}

	public RelTime SetContourLoadByValue(ContourConst.ContourType type, double units, double value, bool fFixedMaterialUnits)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		RelTime val = RelTime.op_Implicit(0);
		if (units == 0.0)
		{
			value = 0.0;
		}
		else
		{
			double num = 1.0;
			if (fFixedMaterialUnits)
			{
				val = TotalDuration;
				switch (Type)
				{
				case ContourConst.ContourType.s_ctur_type_backloaded:
				case ContourConst.ContourType.s_ctur_type_frontloaded:
					num = 0.6;
					break;
				case ContourConst.ContourType.s_ctur_type_doublepeak:
				case ContourConst.ContourType.s_ctur_type_earlypeak:
				case ContourConst.ContourType.s_ctur_type_latepeak:
				case ContourConst.ContourType.s_ctur_type_bell:
					num = 0.5;
					break;
				case ContourConst.ContourType.s_ctur_type_turtle:
					num = 0.7;
					break;
				}
			}
			else
			{
				val = CommonFunc.ComputeDuration(value, units);
			}
			switch (type)
			{
			case ContourConst.ContourType.s_ctur_type_backloaded:
			case ContourConst.ContourType.s_ctur_type_frontloaded:
				num *= 1.6666666666666667;
				break;
			case ContourConst.ContourType.s_ctur_type_doublepeak:
			case ContourConst.ContourType.s_ctur_type_earlypeak:
			case ContourConst.ContourType.s_ctur_type_latepeak:
			case ContourConst.ContourType.s_ctur_type_bell:
				num *= 2.0;
				break;
			case ContourConst.ContourType.s_ctur_type_turtle:
				num *= 1.4285714285714286;
				break;
			}
			val = RelTime.op_Implicit((int)((double)RelTime.op_Implicit(val) * num));
			if (val > WinConst.s_max_duration)
			{
				val = WinConst.s_max_duration;
			}
		}
		if (val == RelTime.op_Implicit(0))
		{
			value = 0.0;
		}
		if (val > RelTime.op_Implicit(0) && value > 0.0 && val < RelTime.op_Implicit(10))
		{
			val = RelTime.op_Implicit(10);
		}
		SetContourValueBySpan(type, value, val);
		if (!fFixedMaterialUnits && GetMaxUnitsLoad() != units && TotalDuration < WinConst.s_max_duration)
		{
			val = ScaleDurVSNewLoad(units);
		}
		return val;
	}

	public double SetContourSpanByLoad(ContourConst.ContourType type, RelTime durSpan, double units)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		double value = -1E-06;
		if (units != 0.0)
		{
			value = CommonFunc.ComputeWork(durSpan, units);
			double num = 1.0;
			switch (type)
			{
			default:
				num = 1.0;
				break;
			case ContourConst.ContourType.s_ctur_type_backloaded:
			case ContourConst.ContourType.s_ctur_type_frontloaded:
				num = 0.6;
				break;
			case ContourConst.ContourType.s_ctur_type_doublepeak:
			case ContourConst.ContourType.s_ctur_type_earlypeak:
			case ContourConst.ContourType.s_ctur_type_latepeak:
			case ContourConst.ContourType.s_ctur_type_bell:
				num = 0.5;
				break;
			case ContourConst.ContourType.s_ctur_type_turtle:
				num = 0.7;
				break;
			}
			value *= num;
		}
		if (durSpan != RelTime.op_Implicit(0))
		{
			SetContourValueBySpan(type, value, durSpan);
		}
		else
		{
			ClearContour();
			Type = type;
		}
		return TotalValue;
	}

	public double SetContourValueBySpan(ContourConst.ContourType type, double value, RelTime durSpan)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		ClearContour();
		if (value != 0.0 && !(durSpan < RelTime.op_Implicit(10)))
		{
			switch (type)
			{
			default:
				AddSegment(durSpan, value);
				break;
			case ContourConst.ContourType.s_ctur_type_backloaded:
			{
				RelTime val42 = durSpan / 10;
				RelTime val43 = durSpan / 5;
				RelTime val44 = val42 + val43;
				RelTime val45 = durSpan / 2;
				RelTime val46 = val45 + val43;
				double num43 = value / 60.0;
				double num44 = value / 40.0;
				double num45 = value / 24.0;
				double num46 = value / 6.0;
				double num47 = value / 4.0;
				double value7 = value - (num43 + num44 + num45 + num46 + num47);
				SetValueBetween(RelTime.op_Implicit(0), val42, num43);
				SetValueBetween(val42, val43, num44);
				SetValueBetween(val43, val44, num45);
				SetValueBetween(val44, val45, num46);
				SetValueBetween(val45, val46, num47);
				SetValueBetween(val46, durSpan, value7);
				break;
			}
			case ContourConst.ContourType.s_ctur_type_frontloaded:
			{
				RelTime val37 = durSpan / 2 - durSpan / 5;
				RelTime val38 = durSpan / 2;
				RelTime val39 = val38 + durSpan / 5;
				RelTime val40 = durSpan - durSpan / 5;
				RelTime val41 = durSpan - durSpan / 10;
				double num38 = value / 60.0;
				double num39 = value / 40.0;
				double num40 = value / 24.0;
				double num41 = value / 6.0;
				double num42 = value / 4.0;
				double value6 = value - (num42 + num41 + num40 + num39 + num38);
				SetValueBetween(RelTime.op_Implicit(0), val37, value6);
				SetValueBetween(val37, val38, num42);
				SetValueBetween(val38, val39, num41);
				SetValueBetween(val39, val40, num40);
				SetValueBetween(val40, val41, num39);
				SetValueBetween(val41, durSpan, num38);
				break;
			}
			case ContourConst.ContourType.s_ctur_type_doublepeak:
			{
				RelTime val29 = durSpan / 10;
				RelTime val30 = durSpan / 5;
				RelTime val31 = val29 + val30;
				RelTime val32 = val30 * 2;
				RelTime val33 = durSpan - val32;
				RelTime val34 = durSpan - val31;
				RelTime val35 = durSpan - val30;
				RelTime val36 = durSpan - val29;
				double num29 = value / 20.0;
				double num30 = value / 10.0;
				double num31 = value / 5.0;
				double num32 = num30;
				double num33 = num30;
				double num34 = num30;
				double num35 = num31;
				double num36 = num30;
				double num37 = num29;
				num33 += value - (num29 + num30 + num31 + num32 + num33 + num34 + num35 + num36 + num37);
				SetValueBetween(RelTime.op_Implicit(0), val29, num29);
				SetValueBetween(val29, val30, num30);
				SetValueBetween(val30, val31, num31);
				SetValueBetween(val31, val32, num32);
				SetValueBetween(val32, val33, num33);
				SetValueBetween(val33, val34, num34);
				SetValueBetween(val34, val35, num35);
				SetValueBetween(val35, val36, num36);
				SetValueBetween(val36, durSpan, num37);
				break;
			}
			case ContourConst.ContourType.s_ctur_type_earlypeak:
			{
				RelTime val22 = durSpan / 10;
				RelTime val23 = durSpan / 5;
				RelTime val24 = durSpan / 2 - val22;
				RelTime val25 = durSpan / 2;
				RelTime val26 = val25 + val23;
				RelTime val27 = durSpan - val23;
				RelTime val28 = durSpan - val22;
				double num21 = value / 20.0;
				double num22 = value / 10.0;
				double num23 = value / 5.0 * 2.0;
				double num24 = num21 + num22;
				double num25 = value / 5.0;
				double num26 = num21;
				double num27 = num21 - value / 50.0;
				double num28 = value / 50.0;
				num25 += value - (num21 + num22 + num23 + num24 + num25 + num26 + num27 + num28);
				SetValueBetween(RelTime.op_Implicit(0), val22, num21);
				SetValueBetween(val22, val23, num22);
				SetValueBetween(val23, val24, num23);
				SetValueBetween(val24, val25, num24);
				SetValueBetween(val25, val26, num25);
				SetValueBetween(val26, val27, num26);
				SetValueBetween(val27, val28, num27);
				SetValueBetween(val28, durSpan, num28);
				break;
			}
			case ContourConst.ContourType.s_ctur_type_latepeak:
			{
				RelTime val15 = durSpan / 10;
				RelTime val16 = durSpan / 5;
				RelTime val17 = val15 + val16;
				RelTime val18 = durSpan / 2;
				RelTime val19 = val18 + val15;
				RelTime val20 = durSpan - val16;
				RelTime val21 = durSpan - val15;
				double num13 = value / 50.0;
				double num14 = value / 20.0 - num13;
				double num15 = value / 20.0;
				double num16 = value / 5.0;
				double num17 = num15 + value / 10.0;
				double num18 = value / 5.0 * 2.0;
				double num19 = value / 10.0;
				double num20 = num15;
				num16 += value - (num13 + num14 + num15 + num16 + num17 + num18 + num19 + num20);
				SetValueBetween(RelTime.op_Implicit(0), val15, num13);
				SetValueBetween(val15, val16, num14);
				SetValueBetween(val16, val17, num15);
				SetValueBetween(val17, val18, num16);
				SetValueBetween(val18, val19, num17);
				SetValueBetween(val19, val20, num18);
				SetValueBetween(val20, val21, num19);
				SetValueBetween(val21, durSpan, num20);
				break;
			}
			case ContourConst.ContourType.s_ctur_type_bell:
			{
				RelTime val7 = durSpan / 10;
				RelTime val8 = durSpan / 5;
				RelTime val9 = val7 + val8;
				RelTime val10 = durSpan / 2 - val7;
				RelTime val11 = durSpan - val10;
				RelTime val12 = durSpan - val9;
				RelTime val13 = durSpan - val8;
				RelTime val14 = durSpan - val7;
				double num4 = value / 50.0;
				double num5 = value / 25.0;
				double num6 = value / 10.0 - num4;
				double num7 = value / 5.0 - num5;
				double num8 = value / 5.0 * 2.0;
				double num9 = num7;
				double num10 = num6;
				double num11 = num5;
				double num12 = num4;
				num7 += (value - (num4 + num5 + num6 + num7 + num8 + num9 + num10 + num11 + num12)) / 2.0;
				num9 += value - (num4 + num5 + num6 + num7 + num8 + num9 + num10 + num11 + num12);
				SetValueBetween(RelTime.op_Implicit(0), val7, num4);
				SetValueBetween(val7, val8, num5);
				SetValueBetween(val8, val9, num6);
				SetValueBetween(val9, val10, num7);
				SetValueBetween(val10, val11, num8);
				SetValueBetween(val11, val12, num9);
				SetValueBetween(val12, val13, num10);
				SetValueBetween(val13, val14, num11);
				SetValueBetween(val14, durSpan, num12);
				break;
			}
			case ContourConst.ContourType.s_ctur_type_turtle:
			{
				RelTime val = durSpan / 10;
				RelTime val2 = durSpan / 5;
				RelTime val3 = val + val2;
				RelTime val4 = durSpan - val3;
				RelTime val5 = durSpan - val2;
				RelTime val6 = durSpan - val;
				double num = value / 28.0;
				double num2 = value / 14.0;
				double num3 = num + num2;
				double value2 = value - (num * 2.0 + num2 * 2.0 + num3 * 2.0);
				double value3 = num3;
				double value4 = num2;
				double value5 = num;
				SetValueBetween(RelTime.op_Implicit(0), val, num);
				SetValueBetween(val, val2, num2);
				SetValueBetween(val2, val3, num3);
				SetValueBetween(val3, val4, value2);
				SetValueBetween(val4, val5, value3);
				SetValueBetween(val5, val6, value4);
				SetValueBetween(val6, durSpan, value5);
				break;
			}
			}
		}
		Type = type;
		return GetMaxUnitsLoad();
	}

	public double ExtendLastLoadByDuration(RelTime duration)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (duration + TotalDuration > WinConst.s_max_duration)
		{
			duration = WinConst.s_max_duration - TotalDuration;
		}
		if (duration == RelTime.op_Implicit(0))
		{
			return TotalValue;
		}
		if (((Int64Contour)this).SegmentCount == 0)
		{
			double value = CommonFunc.ComputeWork(duration, 10000.0);
			num = InsertValue(RelTime.op_Implicit(0), duration, value, (ContourSegmentFlags)0);
		}
		else
		{
			Int64ContourSegment val = ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1);
			if (val.Load == 0.0 && ((Int64Contour)this).SegmentCount > 1)
			{
				val = ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 2);
			}
			double num2 = val.Units;
			if (num2 == 0.0)
			{
				num2 = 10000.0;
			}
			double value2 = CommonFunc.ComputeWork(duration, num2);
			num = InsertValue(val.SegEnd, val.SegEnd + duration, value2, (ContourSegmentFlags)0);
			CollapseContour();
		}
		return num;
	}

	public double ExtendBySpanAndUnits(RelTime durSpan, double units)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		RelTime totalDuration = TotalDuration;
		if (durSpan + totalDuration > WinConst.s_max_duration)
		{
			durSpan = WinConst.s_max_duration - totalDuration;
		}
		if (durSpan != RelTime.op_Implicit(0))
		{
			InsertValue(totalDuration, totalDuration + durSpan, CommonFunc.ComputeWork(durSpan, units), (ContourSegmentFlags)0);
		}
		return TotalValue;
	}

	public RelTime ExtendByWorkAndUnits(double wrk, double units)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		RelTime totalDuration = TotalDuration;
		RelTime val = CommonFunc.ComputeDuration(wrk, units);
		if (val != RelTime.op_Implicit(0))
		{
			InsertValue(totalDuration, totalDuration + val, wrk, (ContourSegmentFlags)0);
			totalDuration = TotalDuration;
		}
		return totalDuration;
	}

	public RelTime ExtendLastLoadByValue(double value)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		if (((Int64Contour)this).SegmentCount == 0)
		{
			num = 10000.0;
		}
		else
		{
			Int64ContourSegment val = ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1);
			if (val.Load == 0.0 && ((Int64Contour)this).SegmentCount > 1)
			{
				val = ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 2);
			}
			num = val.Units;
			if (num == 0.0)
			{
				num = 10000.0;
			}
		}
		RelTime duration = CommonFunc.ComputeDuration(value, num);
		ExtendLastLoadByDuration(duration);
		return TotalDuration;
	}

	public void XferWork(Int64ContourEx hawdtbDest, double wrkXfer)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (hawdtbDest != null && wrkXfer != 0.0)
		{
			double totalValue = TotalValue;
			if (wrkXfer > totalValue)
			{
				wrkXfer = totalValue;
			}
			Int64ContourEx int64ContourEx = new Int64ContourEx();
			int64ContourEx.CopyFrom(this);
			int64ContourEx.ScaleLoadVSNewWork(wrkXfer);
			ScaleLoadVSNewWork(totalValue - wrkXfer);
			hawdtbDest.SuperposeContour(WinConst.s_zero_duration, int64ContourEx, WinConst.s_zero_duration, int64ContourEx.TotalDuration, fZeroOK: true);
		}
	}

	public void Compact()
	{
	}

	public double GetLastUnitsLoad()
	{
		if (((Int64Contour)this).SegmentCount == 0)
		{
			return 10000.0;
		}
		return CommonFunc.ComputeUnits(((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1).Load);
	}

	public double GetMaxUnitsLoad()
	{
		return CommonFunc.ComputeUnits(MaxLoad);
	}

	public RelTime TrimTrailingZero()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (((Int64Contour)this).SegmentCount > 0 && ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1).Load == 0.0)
		{
			int num = ((Int64Contour)this).SegmentCount - 1;
			while (num >= 0 && ((Int64Contour)this).Segment(num).Load == 0.0)
			{
				num--;
			}
			if (num == ((Int64Contour)this).SegmentCount - 1)
			{
				return WinConst.s_zero_duration;
			}
			RelTime segEnd = ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1).SegEnd;
			RelTime segStart = ((Int64Contour)this).Segment(num + 1).SegStart;
			RelTime result = segEnd - segStart;
			RemoveSegments(num + 1, ((Int64Contour)this).SegmentCount - 1);
			return result;
		}
		return WinConst.s_zero_duration;
	}

	public RelTime TrimInitialZero()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		RelTime val = RelTime.op_Implicit(0);
		if (((Int64Contour)this).SegmentCount > 0 && ((Int64Contour)this).Segment(0).Load == 0.0)
		{
			int i;
			for (i = 1; i < ((Int64Contour)this).SegmentCount && ((Int64Contour)this).Segment(i).Load == 0.0; i++)
			{
			}
			double cumulativeValue = ((Int64Contour)this).Segment(i - 1).CumulativeValue;
			val = ((Int64Contour)this).Segment(i - 1).SegEnd;
			RemoveSegments(0, i - 1);
			for (i = 0; i < ((Int64Contour)this).SegmentCount; i++)
			{
				Int64ContourSegment obj = ((Int64Contour)this).Segment(i);
				obj.CumulativeValue -= cumulativeValue;
				Int64ContourSegment obj2 = ((Int64Contour)this).Segment(i);
				obj2.Offset -= val;
			}
		}
		return val;
	}

	public RelTime GetNonZeroValueDurBetween(RelTime timeStart, RelTime timeEnd)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (IsSimpleContour)
		{
			RelTime totalDuration = TotalDuration;
			return RelTime.op_Implicit(Math.Min(RelTime.op_Implicit(totalDuration), RelTime.op_Implicit(timeEnd)) - Math.Min(RelTime.op_Implicit(totalDuration), RelTime.op_Implicit(timeStart)));
		}
		int num = FindSegment(timeStart);
		if (num == -1 || num >= ((Int64Contour)this).SegmentCount)
		{
			return WinConst.s_zero_duration;
		}
		RelTime val = WinConst.s_zero_duration;
		while (true)
		{
			Int64ContourSegment val2 = ((Int64Contour)this).Segment(num);
			if (val2.Load != 0.0)
			{
				RelTime val3 = RelTime.op_Implicit(Math.Max(RelTime.op_Implicit(timeStart), RelTime.op_Implicit(val2.SegStart)));
				RelTime val4 = RelTime.op_Implicit(Math.Min(RelTime.op_Implicit(timeEnd), RelTime.op_Implicit(val2.SegEnd)));
				val += val4 - val3;
			}
			if (num + 1 >= ((Int64Contour)this).SegmentCount || timeEnd <= val2.SegEnd)
			{
				break;
			}
			num++;
		}
		return val;
	}

	public void SetLastValue(double valueCum)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (((Int64Contour)this).SegmentCount > 0)
		{
			Int64ContourSegment val = ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1);
			double value = (double)val.Value + (valueCum - TotalValue);
			SetValueBetween(val.SegStart, val.SegEnd, value);
		}
		ULS.ShipAssertTag(926316409u, ULSCat.msoulscat_PS_ProjectOperations, valueCum == TotalValue);
	}

	public void SetLastDuration(RelTime durLast)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (((Int64Contour)this).SegmentCount > 0)
		{
			Int64ContourSegment val = ((Int64Contour)this).Segment(((Int64Contour)this).SegmentCount - 1);
			if (durLast < val.Offset)
			{
				ULS.ShipAssertTag(926316410u, ULSCat.msoulscat_PS_ProjectOperations, false, "Can't adjust the last segment to make the total duration equal to durLast");
				return;
			}
			val.Duration = durLast - val.Offset;
			val.Load = CommonFunc.ComputeLoad(val.SegValue, val.Duration, relativeDuration: false);
		}
		else
		{
			SetValueBetween(RelTime.op_Implicit(0), durLast, 0.0);
		}
		RecomputeMaxLoad();
	}

	public void ClearContour()
	{
		base.m_segments = new List<Int64ContourSegment>();
		MaxLoad = 0.0;
	}

	public RelTime ComputeWorkStart(RelTime timeComplete_, double value)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		if (value < 0.001)
		{
			return timeComplete_;
		}
		if (value > TotalValue)
		{
			return WinConst.s_bad_duration;
		}
		if (IsSimpleContour)
		{
			RelTime contourEndTime = ContourEndTime;
			RelTime val = RelTime.op_Implicit(Math.Min(RelTime.op_Implicit(timeComplete_), RelTime.op_Implicit(contourEndTime)));
			double num = (double)RelTime.op_Implicit(val) / (double)RelTime.op_Implicit(contourEndTime) * TotalValue;
			if (value > num)
			{
				return WinConst.s_bad_duration;
			}
			int num2 = (int)((num - value) / num * (double)RelTime.op_Implicit(val));
			return new RelTime(num2);
		}
		int i = FindSegment(timeComplete_);
		ULS.ShipAssertTag(926316592u, ULSCat.msoulscat_PS_ProjectOperations, i != -1);
		if (i > ((Int64Contour)this).SegmentCount - 1)
		{
			i = ((Int64Contour)this).SegmentCount - 1;
		}
		double num3 = 0.0;
		if (timeComplete_ > RelTime.op_Implicit(0))
		{
			num3 = GetValueBetween(RelTime.op_Implicit(0), timeComplete_, RelTime.op_Implicit(0));
		}
		num3 -= value;
		if (num3 < 0.0)
		{
			return WinConst.s_bad_duration;
		}
		while (true)
		{
			if (((Int64Contour)this).Segment(i).CumulativeValue <= num3)
			{
				for (; ((Int64Contour)this).Segment(i).CumulativeValue <= num3; i++)
				{
					if (i >= ((Int64Contour)this).SegmentCount - 1)
					{
						return ContourEndTime;
					}
				}
				break;
			}
			if (i == 0)
			{
				break;
			}
			i--;
		}
		Int64ContourSegment val2 = ((Int64Contour)this).Segment(i);
		return val2.SegEnd - CommonFunc.ComputeDuration(val2.CumulativeValue - num3, val2.Units);
	}

	public RelTime TruncateContour(RelTime newEndTime)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		RelTime contourEndTime = ContourEndTime;
		if (contourEndTime == newEndTime)
		{
			return contourEndTime;
		}
		ULS.ShipAssertTag(926316593u, ULSCat.msoulscat_PS_ProjectOperations, contourEndTime > newEndTime);
		return RemoveValuesBetween(newEndTime, contourEndTime);
	}

	public RelTime RemoveValuesBetween(RelTime timeStart, RelTime timeEnd)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (timeStart == timeEnd)
		{
			return TotalDuration;
		}
		SetValueBetween(timeStart, timeEnd, 0.0);
		int num = FindSegment(timeStart);
		int end = FindSegment(timeEnd) - 1;
		if (num < ((Int64Contour)this).SegmentCount)
		{
			RemoveSegments(num, end);
		}
		RelTime val = timeEnd - timeStart;
		for (int i = num; i < ((Int64Contour)this).SegmentCount; i++)
		{
			Int64ContourSegment obj = ((Int64Contour)this).Segment(i);
			obj.Offset -= val;
		}
		CollapseContour();
		RecomputeMaxLoad();
		return TotalDuration;
	}

	public int CollapseContour(Func<RelTime, RelTime, bool> preventCollapse = null)
	{
		if (!IsSimpleContour)
		{
			for (int i = 1; i < ((Int64Contour)this).SegmentCount; i++)
			{
				if (CanCollapse(i, preventCollapse))
				{
					int num = i;
					int j;
					for (j = i + 1; j < ((Int64Contour)this).SegmentCount && CanCollapse(j, preventCollapse); j++)
					{
					}
					Int64ContourSegment remainingSeg = ((Int64Contour)this).Segment(num - 1);
					Int64ContourSegment lastCollapsedSeg = ((Int64Contour)this).Segment(j - 1);
					CollapseSegments(ref remainingSeg, lastCollapsedSeg);
					RemoveSegments(num, j - 1);
				}
			}
		}
		return ((Int64Contour)this).SegmentCount;
	}

	private bool CanCollapse(int i, Func<RelTime, RelTime, bool> preventCollapse = null)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Int64ContourSegment val = ((Int64Contour)this).Segment(i - 1);
		Int64ContourSegment val2 = ((Int64Contour)this).Segment(i);
		if (preventCollapse != null && (preventCollapse(val.SegStart, val.SegEnd) || preventCollapse(val2.SegStart, val2.SegEnd)))
		{
			return false;
		}
		return CanCollapse(val, val2);
	}

	protected virtual void CollapseSegments(ref Int64ContourSegment remainingSeg, Int64ContourSegment lastCollapsedSeg)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Int64ContourSegment obj = remainingSeg;
		obj.Duration += lastCollapsedSeg.SegEnd - remainingSeg.SegEnd;
		Int64ContourSegment obj2 = remainingSeg;
		obj2.SegValue += lastCollapsedSeg.CumulativeValue - remainingSeg.CumulativeValue;
		remainingSeg.CumulativeValue = lastCollapsedSeg.CumulativeValue;
	}

	public double TruncateValue(double value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (value == 0.0)
		{
			return TotalValue;
		}
		RelTime val = ComputeWorkStart(ContourEndTime, value);
		if (val == WinConst.s_bad_duration)
		{
			ClearContour();
			return 0.0;
		}
		TruncateContour(val);
		TrimTrailingZero();
		return TotalValue;
	}

	public RelTime GetNonZeroValueDur()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (IsSimpleContour)
		{
			return TotalDuration;
		}
		RelTime val = RelTime.op_Implicit(0);
		for (int i = 0; i < ((Int64Contour)this).SegmentCount; i++)
		{
			Int64ContourSegment val2 = ((Int64Contour)this).Segment(i);
			if (val2.Load != 0.0)
			{
				val += val2.SegEnd - val2.SegStart;
			}
		}
		return val;
	}

	public void SetValueBetween(RelTime timeStart, RelTime timeEnd, double value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SetValueBetween(timeStart, timeEnd, value, treatAsUnits: false);
	}

	public void SetValueBetween(RelTime timeStart, RelTime timeEnd, double value, bool treatAsUnits)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		if (!(timeStart == timeEnd))
		{
			if (timeStart > timeEnd)
			{
				throw new ArgumentException("Invalid start and end times");
			}
			SplitContourAtTime(timeStart, treatAsUnits ? (-1) : 0);
			SplitContourAtTime(timeEnd, treatAsUnits ? 1 : 0);
			int num = FindSegment(timeStart);
			Int64ContourSegment val = ((Int64Contour)this).Segment(num);
			ULS.ShipAssertTag(926316594u, ULSCat.msoulscat_PS_ProjectOperations, val.Offset == timeStart, "We called SplitContourAtTime so we should have found the segment that starts at timeStart");
			int num2 = FindSegment(timeEnd);
			double num3 = 0.0;
			num3 = ((num <= 0) ? ((Int64Contour)this).Segment(num2 - 1).CumulativeValue : (((Int64Contour)this).Segment(num2 - 1).CumulativeValue - ((Int64Contour)this).Segment(num - 1).CumulativeValue));
			double num4 = value - num3;
			double totalValue = TotalValue;
			if (num4 > 0.0 && num4 + totalValue > 99999999999999.0)
			{
				throw new OverflowException("overflow in contour value");
			}
			val.CumulativeValue += value - val.SegValue;
			val.SegValue = value;
			val.Duration = timeEnd - timeStart;
			val.Load = CommonFunc.ComputeLoad(val.SegValue, val.Duration, relativeDuration: false);
			for (int i = num2; i < ((Int64Contour)this).SegmentCount; i++)
			{
				Int64ContourSegment obj = ((Int64Contour)this).Segment(i);
				obj.CumulativeValue += num4;
			}
			if (num + 1 < num2)
			{
				RemoveSegments(num + 1, num2 - 1);
			}
			RecomputeMaxLoad();
		}
	}

	public void AddContours(RelTime timeShiftDst, Int64ContourEx contourSrc, RelTime timeShiftSrc)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (contourSrc == null || ((Int64Contour)contourSrc).SegmentCount == 0)
		{
			return;
		}
		if (((Int64Contour)this).SegmentCount == 0)
		{
			CopyFrom(contourSrc);
			return;
		}
		if (timeShiftDst > RelTime.op_Implicit(0))
		{
			InsertValue(WinConst.s_zero_duration, timeShiftDst, 0.0, (ContourSegmentFlags)0);
		}
		SuperposeContour(timeShiftSrc, contourSrc, WinConst.s_zero_duration, contourSrc.TotalDuration, fZeroOK: true);
	}

	public void SubtractContours(RelTime timeShiftDst, Int64ContourEx contourSrc, RelTime timeShiftSrc)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (contourSrc != null && ((Int64Contour)contourSrc).SegmentCount != 0 && ((Int64Contour)this).SegmentCount != 0)
		{
			if (timeShiftDst > RelTime.op_Implicit(0))
			{
				InsertValue(RelTime.op_Implicit(0), timeShiftDst, 0.0, (ContourSegmentFlags)0);
			}
			SubtractContours(timeShiftSrc, contourSrc, RelTime.op_Implicit(0), contourSrc.TotalDuration, fZeroOK: true);
		}
	}

	public static int RemainingWorkChanged(AssnNode assnNode, AssnCntr assnCntr)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		CturWork remainingWorkContour = assnNode.remainingWorkContour;
		if (remainingWorkContour == null)
		{
			return result;
		}
		double totalValue = remainingWorkContour.TotalValue;
		double num = AssnCntr.PeekRegularRemainingWork(assnNode);
		double num2 = ((num > totalValue) ? (num - totalValue) : (totalValue - num));
		if (CommonFunc.IsZeroWork(num2))
		{
			return result;
		}
		if (CommonFunc.IsZeroWork(num))
		{
			ContourConst.ContourType type = remainingWorkContour.Type;
			remainingWorkContour.ClearContour();
			remainingWorkContour.Type = type;
			return result;
		}
		if (assnCntr.GetActualDuration(assnNode) != RelTime.Zero && assnCntr.GetRemainingDuration(assnNode) == RelTime.Zero)
		{
			CturWork actualWorkContour = assnNode.actualWorkContour;
			double num3 = actualWorkContour.GetLastUnitsLoad();
			if (num3 == 0.0)
			{
				num3 = assnNode.units;
			}
			remainingWorkContour.SetContourLoadByValue(ContourConst.ContourType.s_ctur_type_flat, num3, num, fFixedMaterialUnits: false);
			assnNode.dtActualFinish = WinConst.s_bad_date;
			assnCntr.RecomputeAssnFromTaskStartDate(assnNode);
			return result;
		}
		if (assnCntr.IsFixedDuration(assnNode) || assnCntr.IsAnchoredDuration(assnNode))
		{
			if (remainingWorkContour.TotalDuration != RelTime.Zero)
			{
				remainingWorkContour.ScaleLoadVSNewWork(num);
				assnCntr.AdjustWorkForMaxUnits(assnNode);
			}
			else
			{
				remainingWorkContour.SetContourLoadByValue(remainingWorkContour.Type, assnNode.units, num, fFixedMaterialUnits: false);
			}
			assnCntr.RecomputeUnits(assnNode);
			return result;
		}
		if (AssnCntr.HasDynamicContour(assnNode))
		{
			remainingWorkContour.SetContourLoadByValue(remainingWorkContour.Type, assnNode.units, num, fFixedMaterialUnits: false);
		}
		else if (num < totalValue)
		{
			remainingWorkContour.TruncateValue(num2);
		}
		else
		{
			remainingWorkContour.ExtendLastLoadByValue(num2);
		}
		return result;
	}

	public override string ToString()
	{
		string[] array = new string[((Int64Contour)this).SegmentCount];
		for (int i = 0; i < ((Int64Contour)this).SegmentCount; i++)
		{
			array[i] = ((object)((Int64Contour)this).Segment(i)).ToString();
		}
		return string.Join(", ", array);
	}
}
