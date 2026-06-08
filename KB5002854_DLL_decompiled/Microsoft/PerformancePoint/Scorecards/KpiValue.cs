using System;
using System.Globalization;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.ScoringEngine;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class KpiValue : ICloneable
{
	private RepositoryLocation baseKpiLocation = new RepositoryLocation();

	private Kpi baseKpi;

	private ActualValueCollection actuals = new ActualValueCollection();

	private TargetValueCollection targets = new TargetValueCollection();

	private decimal weight = 1m;

	private bool isInError;

	private static KpiValue errorValue = InitializeErrorValue();

	private IGlobalCache localCache;

	[XmlIgnore]
	public IGlobalCache LocalCache
	{
		get
		{
			return localCache;
		}
		set
		{
			localCache = value;
		}
	}

	[XmlIgnore]
	public static KpiValue ErrorValue => errorValue;

	[XmlIgnore]
	public Kpi BaseKpi
	{
		get
		{
			if (localCache == null)
			{
				return null;
			}
			if (baseKpi == null)
			{
				baseKpi = localCache.GetKpi(baseKpiLocation);
			}
			return baseKpi;
		}
		set
		{
			baseKpi = value;
		}
	}

	[XmlAttribute]
	public bool IsInError
	{
		get
		{
			return isInError;
		}
		set
		{
			isInError = value;
		}
	}

	[XmlElement]
	public RepositoryLocation BaseKpiLocation
	{
		get
		{
			return baseKpiLocation;
		}
		set
		{
			baseKpiLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlElement]
	public KpiMeasureValue Actual
	{
		get
		{
			if (actuals.Count <= 0)
			{
				actuals.Add(new KpiMeasureValue(localCache));
			}
			return actuals[0];
		}
		set
		{
			if (actuals.Count > 0)
			{
				actuals[0] = value;
			}
			else
			{
				actuals.Add(value);
			}
		}
	}

	[XmlArray]
	public ActualValueCollection Actuals => actuals;

	[XmlArray]
	public TargetValueCollection Targets => targets;

	[XmlAttribute]
	public decimal Weight
	{
		get
		{
			return weight;
		}
		set
		{
			weight = value;
		}
	}

	public KpiValue()
	{
	}

	public KpiValue(IGlobalCache localCache)
	{
		this.localCache = localCache;
	}

	private static KpiValue InitializeErrorValue()
	{
		KpiValue kpiValue = new KpiValue(null);
		kpiValue.isInError = true;
		return kpiValue;
	}

	public virtual object Clone()
	{
		KpiValue kpiValue = new KpiValue(localCache);
		kpiValue.CopyFrom(this);
		return kpiValue;
	}

	protected virtual void CopyFrom(KpiValue element)
	{
		actuals = (ActualValueCollection)element.actuals.Clone();
		targets = (TargetValueCollection)element.targets.Clone();
		weight = element.weight;
		BaseKpiLocation = element.baseKpiLocation;
	}

	public virtual void Validate()
	{
		if (Actuals != null)
		{
			Actuals.Validate();
			if (Targets != null)
			{
				Targets.Validate();
			}
			Helper.ValidateDecimalField(weight, 0m, decimal.MinValue, decimal.MaxValue, "Weight", GetType().ToString(), RepositoryLocation.Empty(), ClientResources.GetString("ErrorCode_InvalidKpiValue"), ErrorCode.InvalidKpiValue);
			return;
		}
		string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidKpiValue"), new object[2]
		{
			"Actual",
			GetType()
		});
		throw new BpmException(msg, ErrorCode.InvalidKpiValue);
	}

	public void ComputeScore(bool isLeaf)
	{
		Scoring.ComputeScores(targets);
	}
}
