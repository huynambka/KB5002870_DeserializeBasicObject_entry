using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("B9D7DFD8-43B0-4d72-9D7E-1D1352B99196")]
public sealed class CubeAttribute : ModelComponent, ICloneable
{
	private string attributeID;

	private AggregationUsage aggregationUsage = AggregationUsage.Default;

	private bool attributeHierarchyEnabled = true;

	private OptimizationType attributeHierarchyOptimizedState;

	private bool attributeHierarchyVisible = true;

	protected internal override string KeyForCollection => AttributeID;

	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_CubeAttribute_AttributeID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string AttributeID
	{
		get
		{
			return attributeID;
		}
		set
		{
			if (value != attributeID)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("AttributeID", typeof(CubeAttribute).Name));
				}
				attributeID = Utils.Trim(value);
			}
		}
	}

	[DefaultValue(AggregationUsage.Default)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_CubeAttribute_AggregationUsage")]
	public AggregationUsage AggregationUsage
	{
		get
		{
			return aggregationUsage;
		}
		set
		{
			aggregationUsage = value;
		}
	}

	[DefaultValue(true)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_CubeAttribute_AttributeHierarchyEnabled")]
	public bool AttributeHierarchyEnabled
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Cube parentCubeOrNull = ParentCubeOrNull;
			if (parentCubeOrNull == null || (int)((MajorObject)parentCubeOrNull).internalState != 0)
			{
				return attributeHierarchyEnabled;
			}
			DimensionAttribute attributeOrNull = AttributeOrNull;
			if (attributeOrNull != null && !attributeOrNull.AttributeHierarchyEnabled)
			{
				return false;
			}
			return attributeHierarchyEnabled;
		}
		set
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (value)
			{
				Cube parentCubeOrNull = ParentCubeOrNull;
				if (parentCubeOrNull == null || (int)((MajorObject)parentCubeOrNull).internalState != 0)
				{
					attributeHierarchyEnabled = value;
					return;
				}
				DimensionAttribute attributeOrNull = AttributeOrNull;
				if (attributeOrNull != null && !attributeOrNull.AttributeHierarchyEnabled)
				{
					throw new ArgumentException(SR.CubeAttribute_AttributeHierarchyEnabled_CannotBeTrueIfSourceDisabled(((NamedComponent)attributeOrNull).Name));
				}
				attributeHierarchyEnabled = value;
			}
			else
			{
				attributeHierarchyEnabled = value;
			}
		}
	}

	[DefaultValue(OptimizationType.FullyOptimized)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_CubeAttribute_AttributeHierarchyOptimizedState")]
	public OptimizationType AttributeHierarchyOptimizedState
	{
		get
		{
			return attributeHierarchyOptimizedState;
		}
		set
		{
			attributeHierarchyOptimizedState = value;
		}
	}

	[DefaultValue(true)]
	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_CubeAttribute_AttributeHierarchyVisible")]
	public bool AttributeHierarchyVisible
	{
		get
		{
			return attributeHierarchyVisible;
		}
		set
		{
			attributeHierarchyVisible = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public DimensionAttribute Attribute
	{
		get
		{
			if (attributeID != null)
			{
				return AttributeOrException;
			}
			return null;
		}
	}

	internal DimensionAttribute AttributeOrException => ParentOrException.DimensionOrException.Attributes[attributeID];

	internal DimensionAttribute AttributeOrNull => ParentOrNull?.DimensionOrNull?.Attributes.Find(attributeID);

	protected internal override string FriendlyName
	{
		get
		{
			DimensionAttribute attributeOrNull = AttributeOrNull;
			if (attributeOrNull != null)
			{
				return ((NamedComponent)attributeOrNull).Name;
			}
			return attributeID;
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
		return CopyTo(new CubeAttribute());
	}

	public override string ToString()
	{
		DimensionAttribute attributeOrNull = AttributeOrNull;
		if (attributeOrNull != null)
		{
			return ((NamedComponent)attributeOrNull).Name;
		}
		return attributeID;
	}

	protected internal override void AfterInsert(int index)
	{
		Cube parentCubeOrNull = ParentCubeOrNull;
	}

	protected internal override void AfterMove(int fromIndex, int toIndex)
	{
		Cube parentCubeOrNull = ParentCubeOrNull;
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
		string text = AttributeID;
		foreach (CubePermission item in (ModelComponentCollection)parentOrNull2.CubePermissions)
		{
			CubeDimensionPermission cubeDimensionPermission = item.DimensionPermissions.Find(iD);
			if (cubeDimensionPermission != null)
			{
				((ModelComponentCollection)cubeDimensionPermission.AttributePermissions).Remove(text, true, false);
			}
		}
		foreach (Perspective item2 in (ModelComponentCollection)parentOrNull2.Perspectives)
		{
			PerspectiveDimension perspectiveDimension = item2.Dimensions.Find(iD);
			if (perspectiveDimension != null)
			{
				((ModelComponentCollection)perspectiveDimension.Attributes).Remove(text, true, false);
			}
		}
		foreach (MeasureGroup item3 in (ModelComponentCollection)parentOrNull2.MeasureGroups)
		{
			MeasureGroupDimensionCollection dimensions = item3.Dimensions;
			if (dimensions.Find(iD) is RegularMeasureGroupDimension { Attributes: var attributes } && attributes.Contains(text))
			{
				attributes.Remove(text, cleanUp: true);
			}
			int i = 0;
			for (int num = ((ModelComponentCollection)dimensions).Count; i < num; i++)
			{
				if (dimensions[i] is ReferenceMeasureGroupDimension referenceMeasureGroupDimension && referenceMeasureGroupDimension.IntermediateGranularityAttributeOrNull == this)
				{
					((ModelComponentCollection)dimensions).RemoveAt(i, true);
					num--;
					i--;
				}
			}
			foreach (AggregationDesign item4 in (ModelComponentCollection)item3.AggregationDesigns)
			{
				foreach (Aggregation item5 in (ModelComponentCollection)item4.Aggregations)
				{
					AggregationDimension aggregationDimension = item5.Dimensions.Find(iD);
					if (aggregationDimension != null)
					{
						((ModelComponentCollection)aggregationDimension.Attributes).Remove(text, true, false);
					}
				}
				AggregationDesignDimension aggregationDesignDimension = item4.Dimensions.Find(iD);
				if (aggregationDesignDimension != null)
				{
					((ModelComponentCollection)aggregationDesignDimension.Attributes).Remove(text, true, false);
				}
			}
		}
	}

	public CubeAttribute()
	{
	}

	public CubeAttribute(string attributeId)
	{
		AttributeID = attributeId;
	}

	public CubeAttribute CopyTo(CubeAttribute obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.AttributeID = AttributeID;
		obj.AggregationUsage = AggregationUsage;
		obj.AttributeHierarchyEnabled = AttributeHierarchyEnabled;
		obj.AttributeHierarchyOptimizedState = AttributeHierarchyOptimizedState;
		obj.AttributeHierarchyVisible = AttributeHierarchyVisible;
		return obj;
	}

	public CubeAttribute Clone()
	{
		return CopyTo(new CubeAttribute());
	}

	internal void UpdateDependents(int index)
	{
		CubeDimension parentOrNull = ParentOrNull;
		Cube parentCubeOrNull = ParentCubeOrNull;
		if (parentCubeOrNull == null || parentOrNull == null)
		{
			return;
		}
		string iD = ((NamedComponent)parentOrNull).ID;
		string attributeId = AttributeID;
		foreach (Perspective item in (ModelComponentCollection)parentCubeOrNull.Perspectives)
		{
			PerspectiveDimension perspectiveDimension = item.Dimensions.Find(iD);
			if (perspectiveDimension != null)
			{
				PerspectiveAttributeCollection attributes = perspectiveDimension.Attributes;
				if (attributes.Contains(attributeId))
				{
					attributes.Move(attributeId, index);
				}
				else
				{
					attributes.Insert(index, attributeId);
				}
			}
		}
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		if (AttributeOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.DimensionAttribute, attributeID, "AttributeID"));
			return false;
		}
		return true;
	}
}
