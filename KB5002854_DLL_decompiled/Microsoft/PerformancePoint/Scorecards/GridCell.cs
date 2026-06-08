using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridCell : ICloneable
{
	private GridFormatInfo formatInfo;

	private GridFormatInfo resolvedFormatInfo;

	private PropertyBag properties = new PropertyBag();

	private List<GridDisplayElement> displayElements = new List<GridDisplayElement>();

	private decimal actualValue;

	private decimal value;

	private decimal score;

	private decimal weight = 1m;

	private decimal bestChildScore;

	private decimal worstChildScore;

	private RepositoryLocation indicatorLocation = new RepositoryLocation();

	private int inBand = -1;

	[NonSerialized]
	private object tag;

	private bool isValueInError;

	private bool isValidScore = true;

	private bool hasAnnotation;

	private bool isRollupScore;

	private ValueSources valueSource;

	private Annotation cellAnnotation;

	[XmlIgnore]
	public string PathHash { get; set; }

	[XmlElement]
	public GridFormatInfo FormatInfo
	{
		get
		{
			return formatInfo;
		}
		set
		{
			formatInfo = value;
		}
	}

	[XmlIgnore]
	public GridFormatInfo ResolvedFormatInfo
	{
		get
		{
			return resolvedFormatInfo;
		}
		set
		{
			resolvedFormatInfo = value;
		}
	}

	[XmlElement]
	public PropertyBag Properties
	{
		get
		{
			return properties;
		}
		set
		{
			properties = value;
		}
	}

	[XmlArray]
	public List<GridDisplayElement> DisplayElements => displayElements;

	[XmlAttribute]
	public decimal Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
		}
	}

	[XmlAttribute]
	public decimal ActualValue
	{
		get
		{
			return actualValue;
		}
		set
		{
			actualValue = value;
		}
	}

	[XmlAttribute]
	public decimal Score
	{
		get
		{
			return score;
		}
		set
		{
			score = value;
		}
	}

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

	[XmlAttribute]
	public decimal BestChildScore
	{
		get
		{
			return bestChildScore;
		}
		set
		{
			bestChildScore = value;
		}
	}

	[XmlAttribute]
	public decimal WorstChildScore
	{
		get
		{
			return worstChildScore;
		}
		set
		{
			worstChildScore = value;
		}
	}

	public RepositoryLocation IndicatorLocation
	{
		get
		{
			return indicatorLocation;
		}
		set
		{
			indicatorLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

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

	[XmlIgnore]
	public object Tag
	{
		get
		{
			return tag;
		}
		set
		{
			tag = value;
		}
	}

	[XmlAttribute]
	public bool IsValueInError
	{
		get
		{
			return isValueInError;
		}
		set
		{
			isValueInError = value;
		}
	}

	[XmlAttribute]
	public bool HasAnnotation
	{
		get
		{
			return hasAnnotation;
		}
		set
		{
			hasAnnotation = value;
		}
	}

	[XmlElement]
	public Annotation CellAnnotation
	{
		get
		{
			return cellAnnotation;
		}
		set
		{
			cellAnnotation = value;
		}
	}

	[XmlAttribute]
	public bool IsRollupScore
	{
		get
		{
			return isRollupScore;
		}
		set
		{
			isRollupScore = value;
		}
	}

	[XmlAttribute]
	public ValueSources ValueSource
	{
		get
		{
			return valueSource;
		}
		set
		{
			valueSource = value;
		}
	}

	[XmlAttribute]
	public bool IsValidScore
	{
		get
		{
			return isValidScore;
		}
		set
		{
			isValidScore = value;
		}
	}

	public bool IsCellEmpty
	{
		get
		{
			if (DisplayElements == null || DisplayElements.Count == 0)
			{
				return true;
			}
			foreach (GridDisplayElement displayElement in DisplayElements)
			{
				if (displayElement.Status != GridCellElmentStatus.InError && displayElement.Status != GridCellElmentStatus.IsNull)
				{
					return false;
				}
			}
			return true;
		}
	}

	public GridCell()
	{
	}

	public GridCell(GridCell template)
	{
		if (template != null)
		{
			if (template.FormatInfo != null)
			{
				FormatInfo = new GridFormatInfo(template.FormatInfo);
			}
			Properties = new PropertyBag(template.Properties);
			CollectionUtils.DeepCopyList(template.DisplayElements, DisplayElements);
			Value = template.Value;
			ActualValue = template.ActualValue;
			Score = template.Score;
			Weight = template.Weight;
			BestChildScore = template.BestChildScore;
			WorstChildScore = template.WorstChildScore;
			IndicatorLocation = template.IndicatorLocation;
			InBand = template.InBand;
			Tag = template.Tag;
			IsValueInError = template.IsValueInError;
			IsValidScore = template.IsValidScore;
			HasAnnotation = template.HasAnnotation;
			IsRollupScore = template.IsRollupScore;
			ValueSource = template.ValueSource;
			CellAnnotation = template.CellAnnotation;
			PathHash = template.PathHash;
		}
	}

	public object Clone()
	{
		return new GridCell(this);
	}
}
