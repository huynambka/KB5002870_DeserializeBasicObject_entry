using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.DataWarehouse.Design.EmptyComponentDesigner, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", typeof(IDesigner))]
[Guid("1D04DE03-0954-496f-B122-EE66C2DE653A")]
public sealed class AggregationDesignAttribute : ModelComponent, ICloneable
{
	private string attributeID;

	private long estimatedCount;

	protected internal override string KeyForCollection => AttributeID;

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
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("AttributeID", typeof(AggregationDesignAttribute).Name));
				}
				attributeID = Utils.Trim(value);
			}
		}
	}

	[DefaultValue(0L)]
	public long EstimatedCount
	{
		get
		{
			return estimatedCount;
		}
		set
		{
			estimatedCount = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public CubeAttribute CubeAttribute
	{
		get
		{
			if (attributeID != null)
			{
				return CubeAttributeOrException;
			}
			return null;
		}
	}

	internal CubeAttribute CubeAttributeOrException => ParentOrException.CubeDimensionOrException.Attributes[attributeID];

	internal CubeAttribute CubeAttributeOrNull => ParentOrNull?.CubeDimensionOrNull?.Attributes.Find(attributeID);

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

	internal AggregationDesignDimension ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(AggregationDesignDimension));
			}
			return (AggregationDesignDimension)(object)parent;
		}
	}

	internal AggregationDesignDimension ParentOrNull => (AggregationDesignDimension)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public AggregationDesignDimension Parent => ParentOrNull;

	internal AggregationDesign ParentAggregationDesignOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(AggregationDesignDimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(AggregationDesign));
			}
			return (AggregationDesign)(object)parent;
		}
	}

	internal AggregationDesign ParentAggregationDesignOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (AggregationDesign)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public AggregationDesign ParentAggregationDesign => ParentAggregationDesignOrNull;

	internal MeasureGroup ParentMeasureGroupOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(AggregationDesignDimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(AggregationDesign));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
			}
			return (MeasureGroup)(object)parent;
		}
	}

	internal MeasureGroup ParentMeasureGroupOrNull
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
			return (MeasureGroup)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public MeasureGroup ParentMeasureGroup => ParentMeasureGroupOrNull;

	internal Cube ParentCubeOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(AggregationDesignDimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(AggregationDesign));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(AggregationDesignDimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(AggregationDesign));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(AggregationDesignDimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(AggregationDesign));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(MeasureGroup));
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
		return CopyTo(new AggregationDesignAttribute());
	}

	public AggregationDesignAttribute()
	{
	}

	public AggregationDesignAttribute(string attributeId)
	{
		AttributeID = attributeId;
	}

	public AggregationDesignAttribute CopyTo(AggregationDesignAttribute obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.AttributeID = AttributeID;
		obj.EstimatedCount = EstimatedCount;
		return obj;
	}

	public AggregationDesignAttribute Clone()
	{
		return CopyTo(new AggregationDesignAttribute());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		if (CubeAttributeOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.CubeAttribute, attributeID, "AttributeID"));
			return false;
		}
		return true;
	}
}
