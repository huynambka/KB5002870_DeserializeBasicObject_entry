using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.DataWarehouse.Design.EmptyComponentDesigner, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", typeof(IDesigner))]
[Guid("7B5E1329-C951-4dbd-A404-11050D15280A")]
public sealed class AggregationDimension : ModelComponent, ICloneable
{
	private string cubeDimensionID;

	private AggregationAttributeCollection attributes;

	protected internal override string KeyForCollection => CubeDimensionID;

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
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("CubeDimensionID", typeof(AggregationDimension).Name));
				}
				cubeDimensionID = Utils.Trim(value);
			}
		}
	}

	[Browsable(false)]
	[XmlArrayItem("Attribute")]
	[XmlArray]
	public AggregationAttributeCollection Attributes => attributes;

	[Browsable(false)]
	[XmlIgnore]
	public MeasureGroupDimension MeasureGroupDimension
	{
		get
		{
			if (cubeDimensionID != null)
			{
				return MeasureGroupDimensionOrException;
			}
			return null;
		}
	}

	internal MeasureGroupDimension MeasureGroupDimensionOrException => ParentMeasureGroupOrException.Dimensions[cubeDimensionID];

	internal MeasureGroupDimension MeasureGroupDimensionOrNull => ParentMeasureGroupOrNull?.Dimensions.Find(CubeDimensionID);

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

	internal CubeDimension CubeDimensionOrNull => ParentCubeOrNull?.Dimensions.Find(CubeDimensionID);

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

	internal Aggregation ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Aggregation));
			}
			return (Aggregation)(object)parent;
		}
	}

	internal Aggregation ParentOrNull => (Aggregation)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Aggregation Parent => ParentOrNull;

	internal AggregationDesign ParentAggregationDesignOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Aggregation));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Aggregation));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Aggregation));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Aggregation));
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Aggregation));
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

	private void Initialize()
	{
		attributes = new AggregationAttributeCollection(this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new AggregationDimension());
	}

	public AggregationDimension()
	{
		Initialize();
	}

	public AggregationDimension(string cubeDimensionID)
	{
		Initialize();
		CubeDimensionID = cubeDimensionID;
	}

	public AggregationDimension CopyTo(AggregationDimension obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.CubeDimensionID = CubeDimensionID;
		((ModelComponentCollection)Attributes).CopyTo((ModelComponentCollection)(object)obj.Attributes);
		return obj;
	}

	public AggregationDimension Clone()
	{
		return CopyTo(new AggregationDimension());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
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
		foreach (AggregationAttribute item in (ModelComponentCollection)Attributes)
		{
			((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
		}
		return count == errors.Count;
	}
}
