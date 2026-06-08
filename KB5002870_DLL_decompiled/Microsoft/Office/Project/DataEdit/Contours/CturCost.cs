using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Contours;

[Serializable]
internal class CturCost : Int64ContourEx, ICloneable
{
	public CturCost()
	{
	}

	public CturCost(FixedCostContour contour)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		m_type = ContourConst.ContourType.s_ctur_type_userdefined;
		m_maxLoad = 0.0;
		if (contour == null)
		{
			return;
		}
		RelTime val = default(RelTime);
		((RelTime)(ref val))._002Ector(0);
		for (int i = 0; i < ((Int64Contour)contour).SegmentCount; i++)
		{
			Int64ContourSegment val2 = ((Int64Contour)contour).Segment(i);
			if (val < val2.SegStart)
			{
				AddSegment(val2.SegStart - val, 0.0);
				val = val2.SegStart;
			}
			if (m_maxLoad < val2.Load)
			{
				m_maxLoad = val2.Load;
			}
			AddSegment(val2.Duration, val2.Value);
			val += val2.Duration;
		}
		((Int64Contour)this).startDate = ((Int64Contour)contour).startDate;
		((Int64Contour)this).finishDate = ((Int64Contour)this).startDate + ((RelTime)(ref val)).ToTimeSpan();
	}

	public CturCost(Int64Contour contour)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		m_type = ContourConst.ContourType.s_ctur_type_userdefined;
		m_maxLoad = 0.0;
		if (contour == null)
		{
			return;
		}
		((Int64Contour)this).m_segments = new List<Int64ContourSegment>(contour.SegmentCount);
		RelTime val = RelTime.Zero;
		for (int i = 0; i < contour.SegmentCount; i++)
		{
			Int64ContourSegment val2 = contour.Segment(i);
			((Int64Contour)this).m_segments.Add(Int64ContourEx.CreateNewContourSegment(val, val2.Duration, val2.Value));
			val += val2.Duration;
			((Int64Contour)this).m_segments[i].CumulativeValue = ((i == 0) ? ((double)((Int64Contour)this).m_segments[i].Value) : (((Int64Contour)this).m_segments[i - 1].CumulativeValue + (double)((Int64Contour)this).m_segments[i].Value));
			if (m_maxLoad < ((Int64Contour)this).m_segments[i].Load)
			{
				m_maxLoad = ((Int64Contour)this).m_segments[i].Load;
			}
		}
		((Int64Contour)this).startDate = contour.startDate;
		if (contour is FixedInt64Contour)
		{
			((Int64Contour)this).finishDate = AbsDateTime.op_Implicit(((FixedInt64Contour)contour).Finish);
		}
		else
		{
			((Int64Contour)this).finishDate = contour.finishDate;
		}
	}

	public FixedCostContour ToFixedCostContour(DateTime start)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		if (((Int64Contour)this).m_segments == null)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < ((Int64Contour)this).m_segments.Count; i++)
		{
			if (((Int64Contour)this).m_segments[i].Value > 0)
			{
				arrayList.Add((object)new Int64ContourSegment(((Int64Contour)this).m_segments[i].Offset, ((Int64Contour)this).m_segments[i].Duration, ((Int64Contour)this).m_segments[i].Value));
			}
		}
		return new FixedCostContour(new AbsDateTime(((Int64Contour)this).startDate), (Int64ContourSegment[])arrayList.ToArray(typeof(Int64ContourSegment)));
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public CturCost Clone()
	{
		CturCost cturCost = new CturCost();
		cturCost.CopyFrom(this);
		return cturCost;
	}
}
