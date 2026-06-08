using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("6AD99CE6-D74C-4d95-9222-4BE09FC9F052")]
public sealed class PerspectiveHierarchy : ModelComponent, ICloneable
{
	private string hierarchyID;

	protected internal override string FriendlyName
	{
		get
		{
			Hierarchy hierarchyOrNull = HierarchyOrNull;
			if (hierarchyOrNull != null)
			{
				return ((NamedComponent)hierarchyOrNull).Name;
			}
			return hierarchyID;
		}
	}

	internal PerspectiveDimension ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(PerspectiveDimension));
			}
			return (PerspectiveDimension)(object)parent;
		}
	}

	internal PerspectiveDimension ParentOrNull => (PerspectiveDimension)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public PerspectiveDimension Parent => ParentOrNull;

	internal Perspective ParentPerspectiveOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(PerspectiveDimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Perspective));
			}
			return (Perspective)(object)parent;
		}
	}

	internal Perspective ParentPerspectiveOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Perspective)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Perspective ParentPerspective => ParentPerspectiveOrNull;

	internal Cube ParentCubeOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(PerspectiveDimension));
			}
			parent = parent.Parent;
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
			parent = parent.Parent;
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(PerspectiveDimension));
			}
			parent = parent.Parent;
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(PerspectiveDimension));
			}
			parent = parent.Parent;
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

	protected internal override string KeyForCollection => HierarchyID;

	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string HierarchyID
	{
		get
		{
			return hierarchyID;
		}
		set
		{
			if (value != hierarchyID)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("HierarchyID", typeof(PerspectiveHierarchy).Name));
				}
				hierarchyID = Utils.Trim(value);
			}
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Hierarchy Hierarchy
	{
		get
		{
			if (hierarchyID != null)
			{
				return HierarchyOrException;
			}
			return null;
		}
	}

	internal Hierarchy HierarchyOrException => ParentOrException.DimensionOrException.Hierarchies[hierarchyID];

	internal Hierarchy HierarchyOrNull => ParentOrNull?.DimensionOrNull?.Hierarchies.Find(hierarchyID);

	[Browsable(false)]
	[XmlIgnore]
	public CubeHierarchy CubeHierarchy
	{
		get
		{
			if (hierarchyID != null)
			{
				return CubeHierarchyOrException;
			}
			return null;
		}
	}

	internal CubeHierarchy CubeHierarchyOrException => ParentOrException.CubeDimensionOrException.Hierarchies[hierarchyID];

	internal CubeHierarchy CubeHierarchyOrNull => ParentOrNull?.CubeDimensionOrNull?.Hierarchies.Find(hierarchyID);

	object ICloneable.Clone()
	{
		return CopyTo(new PerspectiveHierarchy());
	}

	public PerspectiveHierarchy()
	{
	}

	public PerspectiveHierarchy(string hierarchyId)
	{
		HierarchyID = hierarchyId;
	}

	public PerspectiveHierarchy CopyTo(PerspectiveHierarchy obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.HierarchyID = HierarchyID;
		return obj;
	}

	public PerspectiveHierarchy Clone()
	{
		return CopyTo(new PerspectiveHierarchy());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		if (CubeHierarchyOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.CubeHierarchy, hierarchyID, "HierarchyID"));
			return false;
		}
		return true;
	}
}
