using System;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Contours;

[Serializable]
internal class CturRate : ContourInterface, ICloneable
{
	protected RateSeg[] m_segments;

	public int SegmentCount => m_segments.Length;

	public ContourSegmentInterface SegmentInterface(int index)
	{
		return (ContourSegmentInterface)(object)Segment(index);
	}

	public RateSeg Segment(int index)
	{
		return m_segments[index];
	}

	public CturRate()
	{
		m_segments = new RateSeg[0];
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public CturRate Clone()
	{
		CturRate cturRate = new CturRate();
		cturRate.CopyFrom(this);
		return cturRate;
	}

	public void AddSegment(RelTime duration, RateValue value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		RateSeg rateSeg = new RateSeg(RelTime.op_Implicit(0), duration, value);
		if (SegmentCount > 0)
		{
			RateSeg rateSeg2 = Segment(SegmentCount - 1);
			rateSeg.Offset = rateSeg2.Offset + rateSeg2.Duration;
		}
		int segmentCount = SegmentCount;
		RateSeg[] array = new RateSeg[segmentCount + 1];
		ContourArrayHelper.InsertEmptyElement(m_segments, segmentCount, array);
		array[segmentCount] = rateSeg;
		m_segments = array;
	}

	public RateSeg FindSegByDate(DateTime dtStart)
	{
		RateSeg result = null;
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

	public static DateTime GetEndDate(RateSeg rateSeg)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RelTime segEnd = rateSeg.SegEnd;
		return WinConst.s_contour_start_date.Add(((RelTime)(ref segEnd)).ToTimeSpan());
	}

	public RateSeg GetSegmentByOrdinal(int indx)
	{
		RateSeg result = null;
		if (indx < SegmentCount)
		{
			result = Segment(indx);
		}
		return result;
	}

	public void CopyFrom(CturRate contourSrc)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		ClearContour();
		m_segments = new RateSeg[contourSrc.SegmentCount];
		for (int i = 0; i < contourSrc.SegmentCount; i++)
		{
			RateSeg rateSeg = contourSrc.Segment(i);
			m_segments[i] = new RateSeg(rateSeg.Offset, rateSeg.Duration, rateSeg.Value);
		}
	}

	public int GetSegmentCount()
	{
		return SegmentCount;
	}

	public void ClearContour()
	{
		m_segments = new RateSeg[0];
	}
}
