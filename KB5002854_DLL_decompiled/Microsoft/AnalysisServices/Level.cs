using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("449F0533-E601-4c13-9841-4946FB641699")]
public sealed class Level : NamedComponent, ICloneable
{
	private string sourceAttributeID;

	private HideIfValue hideMemberIf;

	private TranslationCollection translations;

	[Browsable(false)]
	[XmlElement(IsNullable = false)]
	public string SourceAttributeID
	{
		get
		{
			return sourceAttributeID;
		}
		set
		{
			sourceAttributeID = Utils.Trim(value);
		}
	}

	[DefaultValue(HideIfValue.Never)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Level_HideMemberIf")]
	public HideIfValue HideMemberIf
	{
		get
		{
			return hideMemberIf;
		}
		set
		{
			hideMemberIf = value;
		}
	}

	[Browsable(false)]
	[XmlArrayItem("Translation")]
	[XmlArray]
	public TranslationCollection Translations => translations;

	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_Level_SourceAttribute")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.LevelAttributeTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlIgnore]
	public DimensionAttribute SourceAttribute
	{
		get
		{
			if (sourceAttributeID != null)
			{
				return SourceAttributeOrException;
			}
			return null;
		}
		set
		{
			if (value == null)
			{
				SourceAttributeID = null;
			}
			else
			{
				SourceAttributeID = ((NamedComponent)value).ID;
			}
		}
	}

	internal DimensionAttribute SourceAttributeOrException => ParentDimensionOrException.Attributes[sourceAttributeID];

	internal DimensionAttribute SourceAttributeOrNull => ParentDimensionOrNull?.Attributes.Find(sourceAttributeID);

	internal Hierarchy ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Hierarchy));
			}
			return (Hierarchy)(object)parent;
		}
	}

	internal Hierarchy ParentOrNull => (Hierarchy)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Hierarchy Parent => ParentOrNull;

	internal Dimension ParentDimensionOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Hierarchy));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			return (Dimension)(object)parent;
		}
	}

	internal Dimension ParentDimensionOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Dimension)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Dimension ParentDimension => ParentDimensionOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Hierarchy));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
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
			parent = parent.Parent;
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Hierarchy));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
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
	}

	object ICloneable.Clone()
	{
		return CopyTo(new Level());
	}

	public Level()
	{
		Initialize();
	}

	public Level(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
		Initialize();
	}

	public Level(string name, string id)
		: base(name, id)
	{
		Initialize();
	}

	public Level CopyTo(Level obj)
	{
		((NamedComponent)this).CopyTo((NamedComponent)(object)obj);
		obj.SourceAttributeID = SourceAttributeID;
		obj.HideMemberIf = HideMemberIf;
		((ModelComponentCollection)Translations).CopyTo((ModelComponentCollection)(object)obj.Translations);
		return obj;
	}

	public Level Clone()
	{
		return CopyTo(new Level());
	}

	internal void UpdateDependents(int index)
	{
		IContainer container = ((Component)this).Container;
		if (container != null)
		{
			((ModelComponent)this).AddToContainer(container);
		}
	}

	protected internal override void AfterInsert(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Dimension parentDimensionOrNull = ParentDimensionOrNull;
		if (parentDimensionOrNull != null && (int)((MajorObject)parentDimensionOrNull).InternalState == 0)
		{
			UpdateDependents(index);
		}
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		if (!cleanUp)
		{
			return;
		}
		Hierarchy parent = Parent;
		if (parent == null)
		{
			return;
		}
		Dimension parent2 = parent.Parent;
		if (parent2 == null)
		{
			return;
		}
		Database parentOrNull = parent2.ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		_ = ((NamedComponent)this).ID;
		_ = ((NamedComponent)parent).ID;
		string iD = ((NamedComponent)parent2).ID;
		foreach (Cube item in (ModelComponentCollection)parentOrNull.Cubes)
		{
			foreach (CubeDimension item2 in (ModelComponentCollection)item.Dimensions)
			{
				if (item2.DimensionID == iD)
				{
					CubeHierarchyCollection hierarchies = item2.Hierarchies;
					hierarchies.Contains(((NamedComponent)parent).ID);
				}
			}
		}
	}

	protected internal override void AfterMove(int fromIndex, int toIndex)
	{
		Hierarchy parentOrNull = ParentOrNull;
		Dimension parentDimensionOrNull = ParentDimensionOrNull;
		Database parentDatabaseOrNull = ParentDatabaseOrNull;
		if (parentDatabaseOrNull != null)
		{
			_ = ((NamedComponent)this).ID;
			_ = ((NamedComponent)parentOrNull).ID;
			_ = ((NamedComponent)parentDimensionOrNull).ID;
		}
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (Utils.IsStandardEdition(serverEdition) && ((ModelComponentCollection)Translations).Count > 0)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Translation_NotAllow);
		}
		DimensionAttribute sourceAttributeOrNull = SourceAttributeOrNull;
		if (sourceAttributeOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Level_SourceAttributeIsUnknown);
		}
		else if (!sourceAttributeOrNull.AttributeHierarchyEnabled)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.Level_SourceAttributeDoesntHaveAttributeHierarchyEnabled);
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
