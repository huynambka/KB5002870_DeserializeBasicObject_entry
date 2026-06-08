using System;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TargetValue : KpiMeasureValue
{
	private decimal bandByValue;

	private int inBand;

	private int statusInBand;

	private decimal normalizedBandValue;

	private decimal statedScoreValue;

	private Indicator baseIndicator;

	private KpiMeasureValue relatedActual;

	private bool isStatedScoreInError;

	private bool isStatedScoreNull;

	[XmlAttribute]
	public decimal BandByValue
	{
		get
		{
			return bandByValue;
		}
		set
		{
			bandByValue = value;
		}
	}

	[XmlAttribute]
	public decimal NormalizedBandValue
	{
		get
		{
			return normalizedBandValue;
		}
		set
		{
			normalizedBandValue = value;
		}
	}

	[XmlAttribute]
	public int InBand
	{
		get
		{
			return inBand;
		}
		set
		{
			inBand = value;
		}
	}

	[XmlAttribute]
	public int StatusInBand
	{
		get
		{
			return statusInBand;
		}
		set
		{
			statusInBand = value;
		}
	}

	[XmlAttribute]
	public decimal StatedScoreValue
	{
		get
		{
			return statedScoreValue;
		}
		set
		{
			statedScoreValue = value;
		}
	}

	[XmlIgnore]
	public Target BaseTarget => base.BaseKpiMeasure as Target;

	[XmlIgnore]
	public Indicator Indicator
	{
		get
		{
			if (base.LocalCache == null)
			{
				return null;
			}
			if (baseIndicator == null)
			{
				baseIndicator = base.LocalCache.GetIndicator(BaseTarget.IndicatorLocation);
			}
			return baseIndicator;
		}
	}

	[XmlAttribute]
	public bool IsStatedScoreInError
	{
		get
		{
			return isStatedScoreInError;
		}
		set
		{
			isStatedScoreInError = value;
		}
	}

	[XmlAttribute]
	public bool IsStatedScoreNull
	{
		get
		{
			return isStatedScoreNull;
		}
		set
		{
			isStatedScoreNull = value;
		}
	}

	public KpiMeasureValue RelatedActual
	{
		get
		{
			if (relatedActual == null)
			{
				relatedActual = new KpiMeasureValue();
				relatedActual.IsNull = true;
			}
			return relatedActual;
		}
		set
		{
			relatedActual = value;
		}
	}

	public TargetValue()
	{
	}

	public TargetValue(IGlobalCache localCache)
		: base(localCache)
	{
	}

	public TargetValue(KpiMeasureValue init)
		: base(init)
	{
	}

	public override void Validate()
	{
		base.Validate();
		Helper.ValidateIntField(inBand, 0, int.MinValue, int.MaxValue, "InBand", GetType().ToString(), RepositoryLocation.Empty(), ClientResources.GetString("ErrorCode_InvalidTargetValue"), ErrorCode.InvalidTargetValue);
		Helper.ValidateIntField(statusInBand, 0, int.MinValue, int.MaxValue, "StatusInBand", GetType().ToString(), RepositoryLocation.Empty(), ClientResources.GetString("ErrorCode_InvalidTargetValue"), ErrorCode.InvalidTargetValue);
	}
}
