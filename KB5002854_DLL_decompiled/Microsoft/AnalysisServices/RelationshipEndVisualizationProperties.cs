using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
public class RelationshipEndVisualizationProperties
{
	private int folderPosition = -1;

	private ContextualNameRule contextualNameRule;

	private int defaultDetailsPosition = -1;

	private int displayKeyPosition = -1;

	private int commonIdentifierPosition = -1;

	private bool isDefaultMeasure;

	private bool isDefaultImage;

	private int sortPropertiesPosition = -1;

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

	[DefaultValue(false)]
	public bool IsDefaultMeasure
	{
		get
		{
			return isDefaultMeasure;
		}
		set
		{
			isDefaultMeasure = value;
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

	internal static RelationshipEndVisualizationProperties CopyTo(RelationshipEndVisualizationProperties from, RelationshipEndVisualizationProperties to)
	{
		if (from == null)
		{
			return null;
		}
		if (to == null)
		{
			to = new RelationshipEndVisualizationProperties();
		}
		else if (from == to)
		{
			return to;
		}
		to.FolderPosition = from.FolderPosition;
		to.ContextualNameRule = from.ContextualNameRule;
		to.DefaultDetailsPosition = from.DefaultDetailsPosition;
		to.DisplayKeyPosition = from.DisplayKeyPosition;
		to.CommonIdentifierPosition = from.CommonIdentifierPosition;
		to.IsDefaultMeasure = from.IsDefaultMeasure;
		to.IsDefaultImage = from.IsDefaultImage;
		to.SortPropertiesPosition = from.SortPropertiesPosition;
		return to;
	}
}
