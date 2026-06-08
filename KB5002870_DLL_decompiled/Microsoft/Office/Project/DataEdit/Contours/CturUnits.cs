using System;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.DataEdit.Contours;

[Serializable]
internal class CturUnits : ContourInterface, ICloneable
{
	protected UnitsSeg[] m_segments;

	public int SegmentCount => m_segments.Length;

	public CturUnits()
	{
		m_segments = new UnitsSeg[0];
	}

	public ContourSegmentInterface SegmentInterface(int index)
	{
		return (ContourSegmentInterface)(object)Segment(index);
	}

	public UnitsSeg Segment(int index)
	{
		return m_segments[index];
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public CturUnits Clone()
	{
		CturUnits cturUnits = new CturUnits();
		cturUnits.CopyFrom(this);
		return cturUnits;
	}

	public void CopyFrom(CturUnits contourSrc)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		ClearContour();
		m_segments = new UnitsSeg[contourSrc.SegmentCount];
		for (int i = 0; i < contourSrc.SegmentCount; i++)
		{
			UnitsSeg unitsSeg = contourSrc.Segment(i);
			m_segments[i] = new UnitsSeg(unitsSeg.Offset, unitsSeg.Duration, unitsSeg.Value);
		}
	}

	public void ClearContour()
	{
		m_segments = new UnitsSeg[0];
	}

	public int GetSegmentCount()
	{
		return SegmentCount;
	}

	public UnitsSeg GetNthSegment(int j)
	{
		if (SegmentCount <= j)
		{
			return null;
		}
		return Segment(j);
	}

	public UnitsSeg FindSegByDate(DateTime dtStart)
	{
		UnitsSeg result = null;
		int num = FindOrdinalByDate(dtStart);
		if (num >= 0 && num < SegmentCount)
		{
			result = Segment(num);
		}
		return result;
	}

	public int FindOrdinalByDate(DateTime dtStart)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RelTime time = default(RelTime);
		((RelTime)(ref time))._002Ector(dtStart - WinConst.s_contour_start_date);
		return ContourArrayHelper.FindSegment((ContourInterface)(object)this, time);
	}

	public void CreateSimpleContour(double value, RelTime duration)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (SegmentCount == 0)
		{
			AddSegment(duration, value);
		}
	}

	public int CollapseContour()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 1; i < SegmentCount; i++)
		{
			int num = i;
			for (; i < SegmentCount && Segment(i - 1).Value == Segment(i).Value && Segment(i - 1).Flags == Segment(i).Flags; i++)
			{
			}
			if (num < i)
			{
				UnitsSeg unitsSeg = Segment(num - 1);
				UnitsSeg unitsSeg2 = Segment(i - 1);
				unitsSeg.Duration += unitsSeg2.SegEnd - unitsSeg.SegEnd;
				RemoveSegments(num, i - 1);
			}
		}
		if (SegmentCount == 1 && Segment(0).Value == 0.0)
		{
			ClearContour();
		}
		return SegmentCount;
	}

	public int FindSegment(RelTime time)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ContourArrayHelper.FindSegment((ContourInterface)(object)this, time);
	}

	public void AddSegment(RelTime duration, double value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		UnitsSeg unitsSeg = new UnitsSeg(RelTime.op_Implicit(0), duration, value);
		if (SegmentCount > 0)
		{
			UnitsSeg unitsSeg2 = Segment(SegmentCount - 1);
			unitsSeg.Offset = unitsSeg2.Offset + unitsSeg2.Duration;
		}
		int segmentCount = SegmentCount;
		UnitsSeg[] array = new UnitsSeg[segmentCount + 1];
		ContourArrayHelper.InsertEmptyElement(m_segments, segmentCount, array);
		array[segmentCount] = unitsSeg;
		m_segments = array;
	}

	public void RemoveSegments(int start, int end)
	{
		int num = end - start + 1;
		if (num > SegmentCount)
		{
			throw new ArgumentOutOfRangeException();
		}
		UnitsSeg[] array = new UnitsSeg[m_segments.Length - num];
		ContourArrayHelper.RemoveElements(m_segments, array, start, end);
		m_segments = array;
	}

	public void SplitContourAtTime(RelTime timeSplit)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (timeSplit == RelTime.op_Implicit(0))
		{
			return;
		}
		int num = FindSegment(timeSplit - RelTime.op_Implicit(1));
		if (num > SegmentCount)
		{
			throw new ArgumentOutOfRangeException("index", num, "Find segment should always return a valid segment index");
		}
		if (num == SegmentCount)
		{
			UnitsSeg unitsSeg = new UnitsSeg(RelTime.op_Implicit(0), RelTime.op_Implicit(0), 0.0);
			if (num > 0)
			{
				unitsSeg.Offset = Segment(num - 1).SegEnd;
				unitsSeg.Duration = timeSplit - unitsSeg.Offset;
			}
			else
			{
				unitsSeg.Duration = timeSplit;
			}
			InsertSegment(unitsSeg, num);
			return;
		}
		UnitsSeg unitsSeg2 = Segment(num);
		if (!(unitsSeg2.SegEnd == timeSplit))
		{
			RelTime duration = unitsSeg2.SegEnd - timeSplit;
			UnitsSeg unitsSeg3 = new UnitsSeg(timeSplit, duration, unitsSeg2.Value);
			unitsSeg3.Flags = unitsSeg2.Flags;
			unitsSeg2.Duration -= unitsSeg3.Duration;
			if (unitsSeg3.Offset > Segment(num).Offset)
			{
				num++;
			}
			InsertSegment(unitsSeg3, num);
		}
	}

	private void InsertSegment(UnitsSeg seg, int index)
	{
		UnitsSeg[] array = new UnitsSeg[m_segments.Length + 1];
		ContourArrayHelper.InsertEmptyElement(m_segments, index, array);
		array[index] = seg;
		m_segments = array;
	}

	public void SetValueBetween(RelTime timeStart, RelTime timeEnd, double value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (!(timeStart == timeEnd))
		{
			if (timeStart > timeEnd)
			{
				throw new ArgumentException("Invalid start and end times");
			}
			SplitContourAtTime(timeStart);
			SplitContourAtTime(timeEnd);
			int num = FindSegment(timeStart);
			int num2 = FindSegment(timeEnd);
			UnitsSeg unitsSeg = Segment(num);
			ULS.ShipAssertTag(926316402u, ULSCat.msoulscat_PS_ProjectOperations, unitsSeg.Offset == timeStart, "We called SplitContourAtTime so we should have found the segment that starts at timeStart");
			unitsSeg.Value = value;
			unitsSeg.Duration = timeEnd - timeStart;
			if (num + 1 < num2)
			{
				RemoveSegments(num + 1, num2 - 1);
			}
		}
	}
}
