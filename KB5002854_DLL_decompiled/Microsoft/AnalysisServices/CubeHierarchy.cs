using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("91C12D80-3018-4e79-AB9B-3DA2A2EFE79B")]
[XmlType("Cube/Dimension/Hierarchy")]
public sealed class CubeHierarchy : ModelComponent, ICloneable
{
	private string hierarchyID;

	private OptimizationType optimizedState;

	private bool visible = true;

	private bool enabled = true;

	protected internal override string KeyForCollection => HierarchyID;

	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_CubeHierarchy_HierarchyID")]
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
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("HierarchyID", typeof(CubeHierarchy).Name));
				}
				hierarchyID = Utils.Trim(value);
			}
		}
	}

	[DefaultValue(OptimizationType.FullyOptimized)]
	[LocalizedDescription("PropertyDescription_CubeHierarchy_OptimizedState")]
	public OptimizationType OptimizedState
	{
		get
		{
			return optimizedState;
		}
		set
		{
			optimizedState = value;
		}
	}

	[DefaultValue(true)]
	[LocalizedDescription("PropertyDescription_CubeHierarchy_Visible")]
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

	[DefaultValue(true)]
	[LocalizedDescription("PropertyDescription_CubeHierarchy_Enabled")]
	public bool Enabled
	{
		get
		{
			return enabled;
		}
		set
		{
			enabled = value;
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

	internal CubeDimension ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(CubeDimension));
			}
			return (CubeDimension)(object)parent;
		}
	}

	internal CubeDimension ParentOrNull => (CubeDimension)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public CubeDimension Parent => ParentOrNull;

	internal Cube ParentCubeOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(CubeDimension));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(CubeDimension));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(CubeDimension));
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

	object ICloneable.Clone()
	{
		return CopyTo(new CubeHierarchy());
	}

	protected internal override void AfterInsert(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Cube parentCubeOrNull = ParentCubeOrNull;
		if (parentCubeOrNull != null && (int)((MajorObject)parentCubeOrNull).InternalState == 0)
		{
			UpdateDependents(index);
		}
	}

	protected internal override void AfterMove(int fromIndex, int toIndex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Cube parentCubeOrNull = ParentCubeOrNull;
		if (parentCubeOrNull != null && (int)((MajorObject)parentCubeOrNull).InternalState == 0)
		{
			UpdateDependents(toIndex);
		}
	}

	protected internal override void BeforeRemove(bool cleanUp)
	{
		if (!cleanUp)
		{
			return;
		}
		CubeDimension parentOrNull = ParentOrNull;
		if (parentOrNull == null)
		{
			return;
		}
		Cube parentOrNull2 = parentOrNull.ParentOrNull;
		if (parentOrNull2 == null)
		{
			return;
		}
		string iD = ((NamedComponent)parentOrNull).ID;
		string text = HierarchyID;
		foreach (Perspective item in (ModelComponentCollection)parentOrNull2.Perspectives)
		{
			PerspectiveDimension perspectiveDimension = item.Dimensions.Find(iD);
			if (perspectiveDimension != null)
			{
				((ModelComponentCollection)perspectiveDimension.Hierarchies).Remove(text, true, false);
			}
		}
	}

	internal void UpdateDependents(int index)
	{
	}

	public CubeHierarchy()
	{
	}

	public CubeHierarchy(string hierarchyId)
	{
		HierarchyID = hierarchyId;
	}

	public CubeHierarchy CopyTo(CubeHierarchy obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.HierarchyID = HierarchyID;
		obj.OptimizedState = OptimizedState;
		obj.Visible = Visible;
		obj.Enabled = Enabled;
		return obj;
	}

	public CubeHierarchy Clone()
	{
		return CopyTo(new CubeHierarchy());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		if (HierarchyOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.Hierarchy, hierarchyID, "HierarchyID"));
			return false;
		}
		return true;
	}
}
