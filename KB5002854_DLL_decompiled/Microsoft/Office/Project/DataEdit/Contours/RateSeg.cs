using System;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Contours;

[Serializable]
internal class RateSeg : ContourSegmentInterface
{
	private RelTime m_offset;

	private RelTime m_duration;

	private RateValue m_rateValue;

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

	public RateValue Value
	{
		get
		{
			return m_rateValue;
		}
		set
		{
			m_rateValue = value;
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

	public double rateStd => m_rateValue.rateStd;

	public double rateOvt => m_rateValue.rateOvt;

	public double costPerUse => m_rateValue.costPerUse;

	public RateSeg(RelTime offset, RelTime duration, RateValue value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		m_offset = offset;
		m_rateValue = new RateValue(value.rateStd, value.rateOvt, value.costPerUse);
		m_duration = duration;
		m_flags = (ContourSegmentFlags)0;
	}
}
