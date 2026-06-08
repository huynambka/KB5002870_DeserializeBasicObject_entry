using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.DataWarehouse.Design.EmptyComponentDesigner, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", typeof(IDesigner))]
[Guid("90643750-CFB4-43F2-9192-88E7B5C1075B")]
public class AggregationInstanceDimension : ModelComponent, ICloneable
{
	private string cubeDimensionID;

	private AggregationInstanceAttributeCollection attributes;

	protected internal override string KeyForCollection => cubeDimensionID;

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
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("CubeDimensionID", typeof(AggregationInstanceDimension).Name));
				}
				cubeDimensionID = Utils.Trim(value);
			}
		}
	}

	[Browsable(false)]
	[XmlArrayItem("Attribute", typeof(AggregationInstanceAttribute))]
	[XmlArray]
	public AggregationInstanceAttributeCollection Attributes => attributes;

	internal Dimension DimensionOrNull => null;

	protected internal override string FriendlyName
	{
		get
		{
			Dimension dimensionOrNull = DimensionOrNull;
			if (dimensionOrNull != null)
			{
				return ((NamedComponent)dimensionOrNull).Name;
			}
			return cubeDimensionID;
		}
	}

	public AggregationInstanceDimension()
	{
		attributes = new AggregationInstanceAttributeCollection(this);
	}

	public AggregationInstanceDimension(string cubeDimensionId)
	{
		attributes = new AggregationInstanceAttributeCollection(this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new AggregationInstanceDimension());
	}

	public AggregationInstanceDimension CopyTo(AggregationInstanceDimension obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.CubeDimensionID = CubeDimensionID;
		((ModelComponentCollection)Attributes).CopyTo((ModelComponentCollection)(object)obj.Attributes);
		return obj;
	}

	public AggregationInstanceDimension Clone()
	{
		return CopyTo(new AggregationInstanceDimension());
	}
}
