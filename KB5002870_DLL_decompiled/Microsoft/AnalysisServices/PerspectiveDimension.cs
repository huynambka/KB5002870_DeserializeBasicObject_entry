using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("C442A40A-EF2C-496e-AED9-24C865DF2738")]
public sealed class PerspectiveDimension : ModelComponent, ICloneable
{
	private string cubeDimensionID;

	private PerspectiveAttributeCollection attributes;

	private PerspectiveHierarchyCollection hierarchies;

	protected internal override string FriendlyName
	{
		get
		{
			CubeDimension cubeDimensionOrNull = CubeDimensionOrNull;
			if (cubeDimensionOrNull != null)
			{
				return ((NamedComponent)cubeDimensionOrNull).Name;
			}
			return cubeDimensionID;
		}
	}

	internal Perspective ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Perspective));
			}
			return (Perspective)(object)parent;
		}
	}

	internal Perspective ParentOrNull => (Perspective)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Perspective Parent => ParentOrNull;

	internal Cube ParentCubeOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Perspective));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			return (Cube)(object)parent;
		}
	}

	internal Cube ParentCubeOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Cube)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Cube ParentCube => ParentCubeOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Perspective));
			}
			parent = parent.Parent;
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Perspective));
			}
			parent = parent.Parent;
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

	protected internal override string KeyForCollection => CubeDimensionID;

	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string CubeDimensionID
	{
		get
		{
			return cubeDimensionID;
		}
		set
		{
			if (value != cubeDimensionID)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("CubeDimensionID", typeof(PerspectiveDimension).Name));
				}
				cubeDimensionID = Utils.Trim(value);
			}
		}
	}

	[Browsable(false)]
	[XmlArrayItem("Attribute")]
	[XmlArray]
	public PerspectiveAttributeCollection Attributes => attributes;

	[Browsable(false)]
	[XmlArrayItem("Hierarchy")]
	[XmlArray]
	public PerspectiveHierarchyCollection Hierarchies => hierarchies;

	[Browsable(false)]
	[XmlIgnore]
	public CubeDimension CubeDimension
	{
		get
		{
			if (cubeDimensionID != null)
			{
				return CubeDimensionOrException;
			}
			return null;
		}
	}

	internal CubeDimension CubeDimensionOrException => ParentCubeOrException.Dimensions[cubeDimensionID];

	internal CubeDimension CubeDimensionOrNull => ParentCubeOrNull?.Dimensions.Find(cubeDimensionID);

	[Browsable(false)]
	[XmlIgnore]
	public Dimension Dimension
	{
		get
		{
			if (cubeDimensionID != null)
			{
				return DimensionOrException;
			}
			return null;
		}
	}

	internal Dimension DimensionOrException => CubeDimensionOrException.DimensionOrException;

	internal Dimension DimensionOrNull => CubeDimensionOrNull?.DimensionOrNull;

	private void Initialize()
	{
		attributes = new PerspectiveAttributeCollection(this);
		hierarchies = new PerspectiveHierarchyCollection(this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new PerspectiveDimension());
	}

	public PerspectiveDimension()
	{
		Initialize();
	}

	public PerspectiveDimension(string cubeDimensionId)
	{
		Initialize();
		CubeDimensionID = cubeDimensionId;
	}

	internal void UpdateDependents()
	{
		CubeDimension cubeDimensionOrNull = CubeDimensionOrNull;
		if (cubeDimensionOrNull == null)
		{
			return;
		}
		PerspectiveAttributeCollection perspectiveAttributeCollection = Attributes;
		CubeAttributeCollection cubeAttributeCollection = cubeDimensionOrNull.Attributes;
		int i = 0;
		for (int count = ((ModelComponentCollection)cubeAttributeCollection).Count; i < count; i++)
		{
			string attributeID = cubeAttributeCollection[i].AttributeID;
			if (perspectiveAttributeCollection.Contains(attributeID))
			{
				perspectiveAttributeCollection.Move(attributeID, i);
			}
			else
			{
				perspectiveAttributeCollection.Insert(i, attributeID);
			}
		}
		int j = ((ModelComponentCollection)cubeAttributeCollection).Count;
		for (int count2 = ((ModelComponentCollection)perspectiveAttributeCollection).Count; j < count2; j++)
		{
			((ModelComponentCollection)perspectiveAttributeCollection).RemoveAt(j, true);
		}
	}

	protected internal override void AfterInsert(int index)
	{
		Perspective parentOrNull = ParentOrNull;
	}

	public PerspectiveDimension CopyTo(PerspectiveDimension obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.CubeDimensionID = CubeDimensionID;
		((ModelComponentCollection)Attributes).CopyTo((ModelComponentCollection)(object)obj.Attributes);
		((ModelComponentCollection)Hierarchies).CopyTo((ModelComponentCollection)(object)obj.Hierarchies);
		return obj;
	}

	public PerspectiveDimension Clone()
	{
		return CopyTo(new PerspectiveDimension());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (CubeDimensionOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.CubeDimension, cubeDimensionID, "CubeDimensionID"));
			return false;
		}
		PerspectiveHierarchyCollection perspectiveHierarchyCollection = Hierarchies;
		int i = 0;
		for (int count2 = ((ModelComponentCollection)perspectiveHierarchyCollection).Count; i < count2; i++)
		{
			((ModelComponent)perspectiveHierarchyCollection[i]).Validate(errors, includeDetailedErrors, serverEdition);
		}
		return count == errors.Count;
	}
}
