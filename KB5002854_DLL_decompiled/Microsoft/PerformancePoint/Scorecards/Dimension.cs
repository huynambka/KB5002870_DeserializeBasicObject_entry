using System;
using System.Collections;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Dimension : NameInfo, ICloneable, IDiffable, IComparable<Dimension>
{
	private bool isMeasureDimension;

	private LevelCollection levels = new LevelCollection();

	private HierarchyCollection hierarchies = new HierarchyCollection();

	private string defaultMemberName = string.Empty;

	private DimensionTypeEnum type;

	private ArrayList measureGroupNames = new ArrayList();

	[XmlAttribute]
	public bool IsMeasureDimension
	{
		get
		{
			return isMeasureDimension;
		}
		set
		{
			isMeasureDimension = value;
		}
	}

	[XmlAttribute]
	public string DefaultMemberName
	{
		get
		{
			return defaultMemberName;
		}
		set
		{
			defaultMemberName = value;
		}
	}

	[XmlArrayItem(typeof(string))]
	[XmlArray]
	public ArrayList MeasureGroupNames => measureGroupNames;

	public DimensionTypeEnum Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	[XmlArray]
	public HierarchyCollection Hierarchies => hierarchies;

	[XmlArray]
	public LevelCollection Levels => levels;

	public Dimension()
	{
	}

	public Dimension(Dimension template)
		: base(template)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		measureGroupNames = (ArrayList)template.measureGroupNames.Clone();
		defaultMemberName = template.defaultMemberName;
		isMeasureDimension = template.isMeasureDimension;
		levels = (LevelCollection)template.Levels.Clone();
	}

	public Dimension(string displayName, string uniqueName, string description)
		: base(displayName, uniqueName, description)
	{
	}

	public Dimension(string displayName, string uniqueName, string description, DimensionTypeEnum dimensionType)
		: base(displayName, uniqueName, description)
	{
		type = dimensionType;
		if (dimensionType == DimensionTypeEnum.Measure)
		{
			IsMeasureDimension = true;
		}
	}

	public override object Clone()
	{
		return new Dimension(this);
	}

	public override void Validate()
	{
		base.Validate();
		if (defaultMemberName != null && defaultMemberName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_InvalidDefaultMemberName", Helper.GetCurrentUICulture()), new object[2]
			{
				"DefaultMemberName",
				GetType()
			}), ErrorCode.InvalidDefaultMemberName);
		}
		foreach (Level level in levels)
		{
			level.Validate();
		}
	}

	public static Dimension CreateDimensionFromHierarchy(Hierarchy hierarchy, DimensionTypeEnum dimType)
	{
		if (hierarchy == null)
		{
			throw new ArgumentNullException("hierarchy");
		}
		Dimension dimension = new Dimension(hierarchy.DisplayName, hierarchy.UniqueName, hierarchy.Description, dimType);
		dimension.levels = hierarchy.Levels.Clone() as LevelCollection;
		dimension.defaultMemberName = hierarchy.DefaultMemberName;
		dimension.isMeasureDimension = DimensionTypeEnum.Measure == dimType;
		return dimension;
	}

	public override string ToString()
	{
		return base.DisplayName;
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is Dimension dimension))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		Helper.CheckDiff(diffCollection, Helper.GetString("Dimension_DefaultMemberName", Helper.GetCurrentUICulture()), defaultMemberName, dimension.defaultMemberName);
		Helper.CheckDiff(diffCollection, Helper.GetString("Dimension_IsMeasureDimension", Helper.GetCurrentUICulture()), IsMeasureDimension, dimension.IsMeasureDimension);
		for (int i = 0; i < measureGroupNames.Count; i++)
		{
			Helper.CheckDiff(diffCollection, Helper.GetString("Dimension_MeasureGroupName", Helper.GetCurrentUICulture()), measureGroupNames[i].ToString(), dimension.measureGroupNames[i].ToString());
		}
		if (dimension.Levels.Count == Levels.Count)
		{
			for (int j = 0; j < dimension.Levels.Count; j++)
			{
				diffCollection.AddRange(Levels[j].Diff(dimension.Levels[j]));
			}
		}
		else
		{
			diffCollection.Add(new Diff(Helper.GetString("Dimension_Levels", Helper.GetCurrentUICulture()), Helper.GetString("SeeItem", Helper.GetCurrentUICulture()), Helper.GetString("SeeItem", Helper.GetCurrentUICulture())));
		}
		return diffCollection;
	}

	public int CompareTo(Dimension other)
	{
		return CompareTo((NameInfo)other);
	}
}
