using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.DataWarehouse.Design.EmptyComponentDesigner, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", typeof(IDesigner))]
[Guid("91F2336D-3E5C-4CA5-A6E7-658AC0DE87A1")]
public class AggregationInstanceAttribute : ModelComponent, ICloneable
{
	private string attributeID;

	private DataItemCollection keyColumns;

	protected internal override string KeyForCollection => attributeID;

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
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("AttributeID", typeof(AggregationInstanceAttribute).Name));
				}
				attributeID = Utils.Trim(value);
			}
		}
	}

	[Browsable(true)]
	[LocalizedCategory("PropertyCategory_SourceRelated")]
	[MergableProperty(false)]
	[TypeConverter("Microsoft.AnalysisServices.Design.KeyColumnsTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlArrayItem("KeyColumn", typeof(DataItem))]
	[XmlArray]
	public DataItemCollection KeyColumns => keyColumns;

	internal DimensionAttribute AttributeOrNull => null;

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

	public AggregationInstanceAttribute()
	{
		attributeID = null;
		keyColumns = new DataItemCollection((ModelComponent)(object)this);
	}

	public AggregationInstanceAttribute(string attributeId)
	{
		attributeID = Utils.Trim(attributeId);
		keyColumns = new DataItemCollection((ModelComponent)(object)this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new AggregationInstanceAttribute());
	}

	public AggregationInstanceAttribute CopyTo(AggregationInstanceAttribute obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.AttributeID = AttributeID;
		KeyColumns.CopyTo(obj.KeyColumns);
		return obj;
	}

	public AggregationInstanceAttribute Clone()
	{
		return CopyTo(new AggregationInstanceAttribute());
	}
}
