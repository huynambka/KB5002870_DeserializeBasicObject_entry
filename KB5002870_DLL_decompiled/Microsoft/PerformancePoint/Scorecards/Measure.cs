using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Measure : NameInfo, ICloneable, IDiffable, IComparable<Measure>
{
	private const int MDMEASURE_AGGR_SUM = 1;

	private const int MDMEASURE_AGGR_COUNT = 2;

	private const int MDMEASURE_AGGR_MIN = 3;

	private const int MDMEASURE_AGGR_MAX = 4;

	private const int MDMEASURE_AGGR_AVG = 5;

	private const int MDMEASURE_AGGR_VAR = 6;

	private const int MDMEASURE_AGGR_STD = 7;

	private const int MDMEASURE_AGGR_NONE = 9;

	private const int MDMEASURE_AGGR_AVGCHILDREN = 10;

	private const int MDMEASURE_AGGR_FIRSTCHILD = 11;

	private const int MDMEASURE_AGGR_LASTCHILD = 12;

	private const int MDMEASURE_AGGR_FIRSTNONEMPTY = 13;

	private const int MDMEASURE_AGGR_LASTNONEMPTY = 14;

	private const int MDMEASURE_AGGR_BYACCOUNT = 15;

	private const int MDMEASURE_AGGR_CALCULATED = 127;

	private const int MDMEASURE_AGGR_UNKNOWN = 0;

	private string displayFolder;

	private string hierarchyName;

	private string measureGroup;

	private int aggregator;

	public bool IsSumAggregationType => aggregator switch
	{
		1 => true, 
		2 => true, 
		127 => true, 
		_ => false, 
	};

	[XmlAttribute]
	public int AggregatorValue
	{
		get
		{
			return aggregator;
		}
		set
		{
			aggregator = value;
		}
	}

	[XmlAttribute]
	public string MeasureGroup
	{
		get
		{
			return measureGroup;
		}
		set
		{
			measureGroup = value;
		}
	}

	[XmlAttribute]
	public string DisplayFolder
	{
		get
		{
			return displayFolder;
		}
		set
		{
			displayFolder = value;
		}
	}

	[XmlAttribute]
	public string HierarchyName
	{
		get
		{
			return hierarchyName;
		}
		set
		{
			hierarchyName = value;
		}
	}

	public Measure()
	{
		displayFolder = string.Empty;
		hierarchyName = string.Empty;
		measureGroup = string.Empty;
	}

	protected Measure(Measure template)
		: base(template)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		displayFolder = template.DisplayFolder;
		hierarchyName = template.HierarchyName;
		measureGroup = template.MeasureGroup;
		aggregator = template.AggregatorValue;
	}

	public Measure(string displayName, string uniqueName, string description)
		: base(displayName, uniqueName, description)
	{
		displayFolder = string.Empty;
		hierarchyName = string.Empty;
		measureGroup = string.Empty;
	}

	public override object Clone()
	{
		return new Measure(this);
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is Measure))
		{
			throw new NotSupportedException();
		}
		return base.Diff(oldValue);
	}

	public int CompareTo(Measure other)
	{
		if (other != null)
		{
			return string.Compare(base.DisplayName, other.DisplayName, StringComparison.CurrentCulture);
		}
		return 1;
	}
}
