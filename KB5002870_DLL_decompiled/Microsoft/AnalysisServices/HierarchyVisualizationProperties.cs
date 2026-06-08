using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
public class HierarchyVisualizationProperties
{
	private int folderPosition = -1;

	private ContextualNameRule contextualNameRule;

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

	internal static HierarchyVisualizationProperties CopyTo(HierarchyVisualizationProperties from, HierarchyVisualizationProperties to)
	{
		if (from == null)
		{
			return null;
		}
		if (to == null)
		{
			to = new HierarchyVisualizationProperties();
		}
		else if (from == to)
		{
			return to;
		}
		to.FolderPosition = from.FolderPosition;
		to.ContextualNameRule = from.ContextualNameRule;
		return to;
	}
}
