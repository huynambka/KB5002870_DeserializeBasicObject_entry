using System;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Contours;

[Serializable]
internal class UnitsSeg : ContourSegmentInterface, ICloneable
{
	private RelTime m_offset;

	private RelTime m_duration;

	private double m_value;

	private ContourSegmentFlags m_flags;

	public RelTime SegStart => Offset;

	public RelTime SegEnd => Offset + Duration;

	public RelTime Offset
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_offset;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_offset = value;
		}
	}

	public RelTime Duration
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_duration;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_duration = value;
		}
	}

	public double Value
	{
		get
		{
			return m_value;
		}
		set
		{
			m_value = value;
		}
	}

	public ContourSegmentFlags Flags
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_flags;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_flags = value;
		}
	}

	public UnitsSeg(RelTime offset, RelTime duration, double value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		m_offset = offset;
		m_duration = duration;
		m_value = value;
		m_flags = (ContourSegmentFlags)0;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public UnitsSeg Clone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UnitsSeg unitsSeg = new UnitsSeg(m_offset, m_duration, m_value);
		unitsSeg.Flags = Flags;
		return unitsSeg;
	}
}
