using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Level : NameInfo, ICloneable, IDiffable
{
	private string dimensionUniqueName;

	private string hierarchyUniqueName;

	private bool isAllLevel;

	private int levelNumber;

	[XmlAttribute]
	public string DimensionUniqueName
	{
		get
		{
			return dimensionUniqueName;
		}
		set
		{
			dimensionUniqueName = value;
		}
	}

	[XmlAttribute]
	public string HierarchyUniqueName
	{
		get
		{
			return hierarchyUniqueName;
		}
		set
		{
			hierarchyUniqueName = value;
		}
	}

	[XmlAttribute]
	public bool IsAllLevel
	{
		get
		{
			return isAllLevel;
		}
		set
		{
			isAllLevel = value;
		}
	}

	[XmlAttribute]
	public int LevelNumber
	{
		get
		{
			return levelNumber;
		}
		set
		{
			levelNumber = value;
		}
	}

	public Level()
	{
	}

	protected Level(Level template)
		: base(template)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		dimensionUniqueName = template.dimensionUniqueName;
		hierarchyUniqueName = template.hierarchyUniqueName;
		isAllLevel = template.isAllLevel;
		levelNumber = template.levelNumber;
	}

	public Level(string displayName, string uniqueName, string description)
		: base(displayName, uniqueName, description)
	{
	}

	public override object Clone()
	{
		return new Level(this);
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is Level level))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Level_DimensionUniqueName"), dimensionUniqueName, level.dimensionUniqueName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Level_IsAllLevel"), isAllLevel, level.isAllLevel);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Member_LevelDepth"), levelNumber, level.levelNumber);
		return diffCollection;
	}
}
