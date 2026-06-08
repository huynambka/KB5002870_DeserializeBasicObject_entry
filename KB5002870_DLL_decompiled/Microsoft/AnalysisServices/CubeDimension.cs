using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("D245D11D-C3DD-4d75-9AF0-C90DB5094BCB")]
[XmlType("Cube/Dimension")]
public sealed class CubeDimension : NamedComponent, ICloneable
{
	private TranslationCollection translations;

	private string dimensionID;

	private bool visible = true;

	private CubeAttributeCollection attributes;

	private CubeHierarchyCollection hierarchies;

	private HierarchyUniqueNameStyle hierarchyUniqueNameStyle;

	private MemberUniqueNameStyle memberUniqueNameStyle;

	private AggregationUsage allMemberAggregationUsage = AggregationUsage.Default;

	[Browsable(false)]
	[XmlArray]
	public TranslationCollection Translations => translations;

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_CubeDimension_DimensionID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string DimensionID
	{
		get
		{
			return dimensionID;
		}
		set
		{
			dimensionID = Utils.Trim(value);
		}
	}

	[DefaultValue(true)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_CubeDimension_Visible")]
	public bool Visible
	{
		get
		{
			return visible;
		}
		set
		{
			visible = value;
		}
	}

	[Browsable(false)]
	[XmlArrayItem("Attribute")]
	[XmlArray]
	public CubeAttributeCollection Attributes => attributes;

	[Browsable(false)]
	[XmlArrayItem("Hierarchy")]
	[XmlArray]
	public CubeHierarchyCollection Hierarchies => hierarchies;

	[DefaultValue(HierarchyUniqueNameStyle.IncludeDimensionName)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_CubeDimension_HierarchyUniqueNameStyle")]
	public HierarchyUniqueNameStyle HierarchyUniqueNameStyle
	{
		get
		{
			return hierarchyUniqueNameStyle;
		}
		set
		{
			hierarchyUniqueNameStyle = value;
		}
	}

	[DefaultValue(MemberUniqueNameStyle.Native)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_CubeDimension_MemberUniqueNameStyle")]
	public MemberUniqueNameStyle MemberUniqueNameStyle
	{
		get
		{
			return memberUniqueNameStyle;
		}
		set
		{
			memberUniqueNameStyle = value;
		}
	}

	[DefaultValue(AggregationUsage.Default)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_CubeDimension_AllMemberAggregationUsage")]
	public AggregationUsage AllMemberAggregationUsage
	{
		get
		{
			return allMemberAggregationUsage;
		}
		set
		{
			allMemberAggregationUsage = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Dimension Dimension
	{
		get
		{
			if (dimensionID != null)
			{
				return DimensionOrException;
			}
			return null;
		}
	}

	internal Dimension DimensionOrException => ParentDatabaseOrException.Dimensions[dimensionID];

	internal Dimension DimensionOrNull
	{
		get
		{
			if (dimensionID != null)
			{
				return ParentDatabaseOrNull?.Dimensions.Find(dimensionID);
			}
			return null;
		}
	}

	internal Cube ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			return (Cube)(object)parent;
		}
	}

	internal Cube ParentOrNull => (Cube)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Cube Parent => ParentOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			return (Database)(object)parent;
		}
	}

	internal Database ParentDatabaseOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Database)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Database ParentDatabase => ParentDatabaseOrNull;

	internal Server ParentServerOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Server));
			}
			return (Server)(object)parent;
		}
	}

	internal Server ParentServerOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			parent = parent.Parent;
			if (parent == null)
			{
				return null;
			}
			return (Server)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Server ParentServer => ParentServerOrNull;

	private void Initialize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		translations = new TranslationCollection((ModelComponent)(object)this);
		attributes = new CubeAttributeCollection(this);
		hierarchies = new CubeHierarchyCollection(this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new CubeDimension());
	}

	public CubeDimension()
	{
		Initialize();
	}

	public CubeDimension(string dimensionId)
	{
		Initialize();
		DimensionID = dimensionId;
	}

	public CubeDimension(string dimensionId, string name, string id)
	{
		Initialize();
		DimensionID = dimensionId;
		((NamedComponent)this).ID = id;
		((NamedComponent)this).Name = name;
	}

	public CubeDimension CopyTo(CubeDimension obj)
	{
		((NamedComponent)this).CopyTo((NamedComponent)(object)obj);
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		obj.DimensionID = DimensionID;
		obj.Visible = Visible;
		((ModelComponentCollection)Attributes).CopyTo((ModelComponentCollection)(object)obj.Attributes);
		((ModelComponentCollection)Hierarchies).CopyTo((ModelComponentCollection)(object)obj.Hierarchies);
		obj.HierarchyUniqueNameStyle = HierarchyUniqueNameStyle;
		obj.MemberUniqueNameStyle = MemberUniqueNameStyle;
		obj.AllMemberAggregationUsage = AllMemberAggregationUsage;
		return obj;
	}

	public CubeDimension Clone()
	{
		return CopyTo(new CubeDimension());
	}

	internal void UpdateDependents()
	{
		Dimension dimensionOrNull = DimensionOrNull;
		if (dimensionOrNull == null)
		{
			return;
		}
		HierarchyCollection hierarchyCollection = dimensionOrNull.Hierarchies;
		CubeHierarchyCollection cubeHierarchyCollection = Hierarchies;
		int i = 0;
		for (int count = ((ModelComponentCollection)hierarchyCollection).Count; i < count; i++)
		{
			string iD = ((NamedComponent)hierarchyCollection[i]).ID;
			if (cubeHierarchyCollection.Contains(iD))
			{
				cubeHierarchyCollection.Move(iD, i);
			}
			else
			{
				cubeHierarchyCollection.Insert(i, iD);
			}
		}
		int count2 = ((ModelComponentCollection)hierarchyCollection).Count;
		for (int num = ((ModelComponentCollection)cubeHierarchyCollection).Count - count2; num > 0; num--)
		{
			((ModelComponentCollection)cubeHierarchyCollection).RemoveAt(count2, true);
		}
		DimensionAttributeCollection dimensionAttributeCollection = dimensionOrNull.Attributes;
		CubeAttributeCollection cubeAttributeCollection = Attributes;
		int j = 0;
		for (int count3 = ((ModelComponentCollection)dimensionAttributeCollection).Count; j < count3; j++)
		{
			string iD2 = ((NamedComponent)dimensionAttributeCollection[j]).ID;
			if (cubeAttributeCollection.Contains(iD2))
			{
				cubeAttributeCollection.Move(iD2, j);
			}
			else
			{
				cubeAttributeCollection.Insert(j, iD2);
			}
		}
		int count4 = ((ModelComponentCollection)dimensionAttributeCollection).Count;
		for (int num2 = ((ModelComponentCollection)cubeAttributeCollection).Count - count4; num2 > 0; num2--)
		{
			((ModelComponentCollection)cubeAttributeCollection).RemoveAt(count4, true);
		}
		if (((ModelComponentCollection)Translations).Count == 0 && ((ModelComponentCollection)dimensionOrNull.Translations).Count > 0 && ((NamedComponent)this).Name == ((NamedComponent)dimensionOrNull).Name)
		{
			((ModelComponentCollection)dimensionOrNull.Translations).CopyTo((ModelComponentCollection)(object)Translations);
		}
	}

	protected internal override void AfterInsert(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Cube parentOrNull = ParentOrNull;
		if (parentOrNull != null && (int)((MajorObject)parentOrNull).InternalState == 0)
		{
			UpdateDependents();
		}
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		IContainer container = ((Component)this).Container;
		if (container != null)
		{
			((ModelComponent)this).RemoveFromContainer(container);
		}
		Cube parent = Parent;
		if (parent == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		StringCollection stringCollection = new StringCollection();
		foreach (MeasureGroup item in (ModelComponentCollection)parent.MeasureGroups)
		{
			MeasureGroupDimensionCollection dimensions = item.Dimensions;
			((ModelComponentCollection)dimensions).Remove(iD, true, false);
			foreach (MeasureGroupDimension item2 in (ModelComponentCollection)dimensions)
			{
				if (item2 is ReferenceMeasureGroupDimension && Utils.AreIDsEqual(((ReferenceMeasureGroupDimension)item2).IntermediateCubeDimensionID, iD))
				{
					stringCollection.Add(item2.CubeDimensionID);
				}
			}
			int i = 0;
			for (int count = stringCollection.Count; i < count; i++)
			{
				((ModelComponentCollection)dimensions).Remove(stringCollection[i], true, false);
			}
			stringCollection.Clear();
		}
		foreach (Perspective item3 in (ModelComponentCollection)parent.Perspectives)
		{
			((ModelComponentCollection)item3.Dimensions).Remove(iD, true, false);
		}
		foreach (CubePermission item4 in (ModelComponentCollection)parent.CubePermissions)
		{
			((ModelComponentCollection)item4.DimensionPermissions).Remove(iD, true, false);
		}
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		if (DimensionOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.CubeDimension, dimensionID, "DimensionID"));
			return false;
		}
		foreach (CubeAttribute item in (ModelComponentCollection)Attributes)
		{
			((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
		}
		foreach (CubeHierarchy item2 in (ModelComponentCollection)Hierarchies)
		{
			((ModelComponent)item2).Validate(errors, includeDetailedErrors, serverEdition);
		}
		return count == errors.Count;
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, out error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, out error);
	}
}
