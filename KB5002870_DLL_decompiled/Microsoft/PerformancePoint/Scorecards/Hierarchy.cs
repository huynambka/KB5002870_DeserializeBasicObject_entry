using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Hierarchy : NameInfo, ICloneable, IDiffable, IComparable<Hierarchy>
{
	private LevelCollection levels = new LevelCollection();

	private string defaultMemberName;

	private string dimensionUniqueName;

	private string displayFolder;

	private HierarchyOrigin hierarchyOrigin;

	[XmlArray]
	public LevelCollection Levels => levels;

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
	public HierarchyOrigin HierarchyOrigin
	{
		get
		{
			return hierarchyOrigin;
		}
		set
		{
			hierarchyOrigin = value;
		}
	}

	public Hierarchy()
	{
	}

	public Hierarchy(string displayName, string uniqueName, string description, string defaultMember, string dimensionUniqueName, HierarchyOrigin origin)
		: base(displayName, uniqueName, description)
	{
		defaultMemberName = defaultMember;
		hierarchyOrigin = origin;
		this.dimensionUniqueName = dimensionUniqueName;
	}

	public Hierarchy(Hierarchy template)
		: base(template)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		defaultMemberName = template.DefaultMemberName;
		dimensionUniqueName = template.DimensionUniqueName;
		displayFolder = template.DisplayFolder;
		hierarchyOrigin = template.HierarchyOrigin;
		levels = template.levels.Clone() as LevelCollection;
	}

	public override object Clone()
	{
		return new Hierarchy(this);
	}

	public override void Validate()
	{
		throw new NotImplementedException();
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is Hierarchy))
		{
			throw new NotSupportedException();
		}
		return base.Diff(oldValue);
	}

	public int CompareTo(Hierarchy other)
	{
		return CompareTo((NameInfo)other);
	}
}
