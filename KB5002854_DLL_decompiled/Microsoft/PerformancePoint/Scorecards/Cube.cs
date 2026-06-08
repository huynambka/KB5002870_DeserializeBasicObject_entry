using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Cube : NameInfo, ICloneable, IDiffable
{
	private DimensionCollection dimensions = new DimensionCollection();

	private MeasureCollection measures = new MeasureCollection();

	private NamedSetCollection namedSets = new NamedSetCollection();

	private MeasureGroupCollection measureGroups = new MeasureGroupCollection();

	private int version;

	[XmlAttribute]
	public int Version
	{
		get
		{
			return version;
		}
		set
		{
			version = value;
		}
	}

	[XmlArray]
	public DimensionCollection Dimensions => dimensions;

	[XmlArray]
	public MeasureGroupCollection MeasureGroups => measureGroups;

	[XmlArray]
	public MeasureCollection Measures => measures;

	[XmlArray]
	public NamedSetCollection NamedSets
	{
		get
		{
			return namedSets;
		}
		set
		{
			namedSets = value;
		}
	}

	public Cube()
	{
	}

	protected Cube(Cube template)
		: base(template)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		dimensions = (DimensionCollection)template.dimensions.Clone();
		measures = (MeasureCollection)template.measures.Clone();
		measureGroups = (MeasureGroupCollection)template.measureGroups.Clone();
	}

	public Cube(string displayName, string uniqueName, string description)
		: base(displayName, uniqueName, description)
	{
	}

	public override object Clone()
	{
		return new Cube(this);
	}

	public Hierarchy GetHierarchy(string hierarchyUniqueName)
	{
		if (dimensions != null)
		{
			foreach (Dimension dimension in dimensions)
			{
				if (dimension.Hierarchies.Contains(hierarchyUniqueName))
				{
					return dimension.Hierarchies[hierarchyUniqueName];
				}
			}
		}
		return null;
	}

	public Hierarchy GetMeasuresHierarchy()
	{
		foreach (Dimension dimension in dimensions)
		{
			if (dimension.IsMeasureDimension)
			{
				return dimension.Hierarchies[0];
			}
		}
		return null;
	}

	public override void Validate()
	{
		base.Validate();
		foreach (Measure measure in measures)
		{
			measure.Validate();
		}
		foreach (Dimension dimension in dimensions)
		{
			dimension.Validate();
		}
		foreach (NameInfo measureGroup in measureGroups)
		{
			measureGroup.Validate();
		}
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is Cube cube))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		if (cube.Dimensions.Count == Dimensions.Count)
		{
			for (int i = 0; i < cube.Dimensions.Count; i++)
			{
				diffCollection.AddRange(Dimensions[i].Diff(cube.Dimensions[i]));
			}
		}
		else
		{
			diffCollection.Add(new Diff(Helper.GetString("Cube_Dimensions", Helper.GetCurrentUICulture()), Helper.GetString("SeeItem", Helper.GetCurrentUICulture()), Helper.GetString("SeeItem", Helper.GetCurrentUICulture())));
		}
		if (cube.Measures.Count == Measures.Count)
		{
			for (int j = 0; j < cube.Measures.Count; j++)
			{
				diffCollection.AddRange(Measures[j].Diff(cube.Measures[j]));
			}
		}
		else
		{
			diffCollection.Add(new Diff(Helper.GetString("Cube_Measures", Helper.GetCurrentUICulture()), Helper.GetString("SeeItem", Helper.GetCurrentUICulture()), Helper.GetString("SeeItem", Helper.GetCurrentUICulture())));
		}
		if (cube.MeasureGroups.Count == MeasureGroups.Count)
		{
			for (int k = 0; k < cube.MeasureGroups.Count; k++)
			{
				diffCollection.AddRange(MeasureGroups[k].Diff(cube.MeasureGroups[k]));
			}
		}
		else
		{
			diffCollection.Add(new Diff(Helper.GetString("Cube_Measures", Helper.GetCurrentUICulture()), Helper.GetString("SeeItem", Helper.GetCurrentUICulture()), Helper.GetString("SeeItem", Helper.GetCurrentUICulture())));
		}
		return diffCollection;
	}
}
