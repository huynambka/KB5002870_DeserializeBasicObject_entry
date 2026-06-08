using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Contours;

[Serializable]
internal class CturWork : Int64ContourEx, ICloneable
{
	public CturWork()
	{
	}

	public CturWork(Int64ContourSegment[] contour, DateTime dtStart, DateTime dtFinish)
	{
		InitializeContourSegments(contour);
		((Int64Contour)this).startDate = dtStart;
		((Int64Contour)this).finishDate = dtFinish;
	}

	public CturWork(Int64Contour contour)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Int64ContourSegment[] array = (Int64ContourSegment[])(object)new Int64ContourSegment[contour.SegmentCount];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = contour.Segment(i);
		}
		InitializeContourSegments(array);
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

	private void InitializeContourSegments(Int64ContourSegment[] contour)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		m_type = ContourConst.ContourType.s_ctur_type_userdefined;
		m_maxLoad = 0.0;
		if (contour == null)
		{
			return;
		}
		List<Int64ContourSegment> list = new List<Int64ContourSegment>();
		RelTime val = RelTime.Zero;
		double num = 0.0;
		foreach (Int64ContourSegment val2 in contour)
		{
			Int64ContourSegment val3 = Int64ContourEx.CreateNewContourSegment(val, val2.Duration, val2.Value);
			Int64ContourSegment val4 = ((list.Count > 0) ? list[list.Count - 1] : null);
			num += (double)val3.Value;
			if (val4 != null && val4.Units == val3.Units && val4.Load == val3.Load)
			{
				val4.Value += val3.Value;
				val4.CumulativeValue = num;
				val4.Duration += val3.Duration;
			}
			else
			{
				val3.CumulativeValue = num;
				list.Add(val3);
			}
			val += val3.Duration;
			if (m_maxLoad < val3.Load)
			{
				m_maxLoad = val3.Load;
			}
		}
		((Int64Contour)this).m_segments = list;
	}

	public WorkContour ToWorkContour()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		if (((Int64Contour)this).m_segments != null)
		{
			Int64ContourSegment[] array = (Int64ContourSegment[])(object)new Int64ContourSegment[((Int64Contour)this).m_segments.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new Int64ContourSegment(((Int64Contour)this).m_segments[i].Offset, ((Int64Contour)this).m_segments[i].Duration, ((Int64Contour)this).m_segments[i].Value);
				array[i].CumulativeValue = ((i == 0) ? ((double)array[i].Value) : (array[i - 1].CumulativeValue + (double)array[i].Value));
			}
			return new WorkContour(array);
		}
		return new WorkContour();
	}

	public FixedWorkContour ToFixedWorkContour(DateTime start)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		if (((Int64Contour)this).m_segments != null)
		{
			Int64ContourSegment[] array = (Int64ContourSegment[])(object)new Int64ContourSegment[((Int64Contour)this).m_segments.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new Int64ContourSegment(((Int64Contour)this).m_segments[i].Offset, ((Int64Contour)this).m_segments[i].Duration, ((Int64Contour)this).m_segments[i].Value);
				array[i].CumulativeValue = ((i == 0) ? ((double)array[i].Value) : (array[i - 1].CumulativeValue + (double)array[i].Value));
			}
			return new FixedWorkContour(new AbsDateTime(start), (IEnumerable<Int64ContourSegment>)array);
		}
		return new FixedWorkContour();
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public CturWork Clone()
	{
		CturWork cturWork = new CturWork();
		cturWork.CopyFrom(this);
		return cturWork;
	}
}
