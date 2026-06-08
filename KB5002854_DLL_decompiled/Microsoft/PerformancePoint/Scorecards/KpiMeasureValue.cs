using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class KpiMeasureValue : ICloneable
{
	private decimal currentValue;

	private string displayValue;

	private decimal overrideValue;

	private RepositoryLocation baseKpiLocation = new RepositoryLocation();

	private Guid baseKpiMeasureId = Guid.Empty;

	private bool isInError;

	private bool isNull = true;

	private int isInfinity;

	private KpiMeasure baseKpiMeasure;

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

	[XmlAttribute]
	public decimal CurrentValue
	{
		get
		{
			return currentValue;
		}
		set
		{
			isNull = false;
			currentValue = value;
		}
	}

	[XmlAttribute]
	public decimal OverrideValue
	{
		get
		{
			if (BaseKpiMeasure != null && BaseKpiMeasure.OverrideDisplayFormat)
			{
				if (!isNull)
				{
					return BaseKpiMeasure.GetOverrideValue(currentValue);
				}
				return 0m;
			}
			return currentValue;
		}
		set
		{
			overrideValue = value;
		}
	}

	[XmlAttribute]
	public string DisplayValue
	{
		get
		{
			if (BaseKpiMeasure.OverrideDisplayFormat)
			{
				if (!isNull)
				{
					return BaseKpiMeasure.GetOverrideFormattedValue(currentValue);
				}
				return "";
			}
			if (!string.IsNullOrEmpty(displayValue))
			{
				return displayValue;
			}
			if (!isNull)
			{
				return currentValue.ToString(CultureInfo.CurrentCulture);
			}
			return "";
		}
		set
		{
			displayValue = value;
		}
	}

	[XmlIgnore]
	public string Name => BaseKpiMeasure?.Name.Text;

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

	[XmlAttribute]
	public Guid BaseKpiMeasureId
	{
		get
		{
			return baseKpiMeasureId;
		}
		set
		{
			baseKpiMeasureId = value;
		}
	}

	[XmlIgnore]
	public KpiMeasure BaseKpiMeasure
	{
		get
		{
			if (localCache == null)
			{
				return null;
			}
			if (baseKpiMeasure == null)
			{
				baseKpiMeasure = localCache.GetKpiMeasure(baseKpiLocation, baseKpiMeasureId);
			}
			return baseKpiMeasure;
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

	[XmlAttribute]
	public bool IsNull
	{
		get
		{
			return isNull;
		}
		set
		{
			isNull = value;
		}
	}

	[XmlAttribute]
	public int IsInfinity
	{
		get
		{
			return isInfinity;
		}
		set
		{
			isInfinity = value;
		}
	}

	public KpiMeasureValue()
	{
	}

	public KpiMeasureValue(IGlobalCache localCache)
	{
		this.localCache = localCache;
	}

	public KpiMeasureValue(KpiMeasureValue init)
	{
		if (init == null)
		{
			throw new ArgumentNullException("init");
		}
		currentValue = init.currentValue;
		displayValue = init.displayValue;
		BaseKpiLocation = init.baseKpiLocation;
		baseKpiMeasureId = init.baseKpiMeasureId;
		isInError = init.isInError;
		isNull = init.isNull;
		IsInfinity = init.IsInfinity;
		localCache = init.localCache;
		overrideValue = init.overrideValue;
	}

	public virtual object Clone()
	{
		KpiMeasureValue kpiMeasureValue = new KpiMeasureValue(localCache);
		kpiMeasureValue.CopyFrom(this);
		return kpiMeasureValue;
	}

	protected void CopyFrom(KpiMeasureValue element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		currentValue = element.currentValue;
		displayValue = element.displayValue;
		BaseKpiLocation = element.baseKpiLocation;
		baseKpiMeasureId = element.baseKpiMeasureId;
		isInError = element.isInError;
		isNull = element.isNull;
		isInfinity = element.isInfinity;
		localCache = element.localCache;
	}

	public virtual void Validate()
	{
		if (displayValue != null && displayValue.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidKpiMeasureValue"), new object[2]
			{
				"DisplayValue",
				GetType().ToString()
			}), ErrorCode.InvalidKpiMeasureValue);
		}
	}
}
