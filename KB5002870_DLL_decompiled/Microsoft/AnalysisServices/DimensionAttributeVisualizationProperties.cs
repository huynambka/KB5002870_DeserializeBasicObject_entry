using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
public class DimensionAttributeVisualizationProperties
{
	private int defaultDetailsPosition = -1;

	private int sortPropertiesPosition = -1;

	private bool isDefaultImage;

	private int folderPosition = -1;

	private DefaultAggregateFunction defaultAggregateFunction;

	private Alignment alignment;

	private ContextualNameRule contextualNameRule;

	private bool isFolderDefault;

	private bool isRightToLeft;

	private SortDirection sortDirection;

	private string units;

	private int width = -1;

	private int commonIdentifierPosition = -1;

	private int displayKeyPosition = -1;

	[DefaultValue(-1)]
	public int DefaultDetailsPosition
	{
		get
		{
			return defaultDetailsPosition;
		}
		set
		{
			defaultDetailsPosition = value;
		}
	}

	[DefaultValue(-1)]
	public int SortPropertiesPosition
	{
		get
		{
			return sortPropertiesPosition;
		}
		set
		{
			sortPropertiesPosition = value;
		}
	}

	[DefaultValue(false)]
	public bool IsDefaultImage
	{
		get
		{
			return isDefaultImage;
		}
		set
		{
			isDefaultImage = value;
		}
	}

	[DefaultValue(-1)]
	public int FolderPosition
	{
		get
		{
			return folderPosition;
		}
		set
		{
			folderPosition = value;
		}
	}

	[DefaultValue(DefaultAggregateFunction.Default)]
	public DefaultAggregateFunction DefaultAggregateFunction
	{
		get
		{
			return defaultAggregateFunction;
		}
		set
		{
			defaultAggregateFunction = value;
		}
	}

	[DefaultValue(Alignment.Default)]
	public Alignment Alignment
	{
		get
		{
			return alignment;
		}
		set
		{
			alignment = value;
		}
	}

	[DefaultValue(ContextualNameRule.None)]
	public ContextualNameRule ContextualNameRule
	{
		get
		{
			return contextualNameRule;
		}
		set
		{
			contextualNameRule = value;
		}
	}

	[DefaultValue(false)]
	public bool IsFolderDefault
	{
		get
		{
			return isFolderDefault;
		}
		set
		{
			isFolderDefault = value;
		}
	}

	[DefaultValue(false)]
	public bool IsRightToLeft
	{
		get
		{
			return isRightToLeft;
		}
		set
		{
			isRightToLeft = value;
		}
	}

	[DefaultValue(SortDirection.Default)]
	public SortDirection SortDirection
	{
		get
		{
			return sortDirection;
		}
		set
		{
			sortDirection = value;
		}
	}

	[XmlElement(IsNullable = false)]
	public string Units
	{
		get
		{
			return units;
		}
		set
		{
			units = value;
		}
	}

	[DefaultValue(-1)]
	public int Width
	{
		get
		{
			return width;
		}
		set
		{
			width = value;
		}
	}

	[DefaultValue(-1)]
	public int CommonIdentifierPosition
	{
		get
		{
			return commonIdentifierPosition;
		}
		set
		{
			commonIdentifierPosition = value;
		}
	}

	[DefaultValue(-1)]
	public int DisplayKeyPosition
	{
		get
		{
			return displayKeyPosition;
		}
		set
		{
			displayKeyPosition = value;
		}
	}

	internal static DimensionAttributeVisualizationProperties CopyTo(DimensionAttributeVisualizationProperties from, DimensionAttributeVisualizationProperties to)
	{
		if (from == null)
		{
			return null;
		}
		if (to == null)
		{
			to = new DimensionAttributeVisualizationProperties();
		}
		else if (from == to)
		{
			return to;
		}
		to.DefaultDetailsPosition = from.DefaultDetailsPosition;
		to.SortPropertiesPosition = from.SortPropertiesPosition;
		to.IsDefaultImage = from.IsDefaultImage;
		to.FolderPosition = from.FolderPosition;
		to.DefaultAggregateFunction = from.DefaultAggregateFunction;
		to.Alignment = from.Alignment;
		to.ContextualNameRule = from.ContextualNameRule;
		to.IsFolderDefault = from.IsFolderDefault;
		to.IsRightToLeft = from.IsRightToLeft;
		to.SortDirection = from.SortDirection;
		to.Units = from.Units;
		to.Width = from.Width;
		to.CommonIdentifierPosition = from.CommonIdentifierPosition;
		to.DisplayKeyPosition = from.DisplayKeyPosition;
		return to;
	}
}
