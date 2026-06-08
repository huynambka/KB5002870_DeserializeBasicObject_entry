using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.DataWarehouse.Design.EmptyComponentDesigner, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", typeof(IDesigner))]
[Guid("3BC1F152-081A-42D4-9154-96B8F1E2E9C9")]
public class AggregationInstanceMeasure : ModelComponent, ICloneable
{
	private string measureID;

	private DataItem source;

	protected internal override string KeyForCollection => MeasureID;

	[XmlElement(IsNullable = false)]
	public string MeasureID
	{
		get
		{
			return measureID;
		}
		set
		{
			if (value != measureID)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("MeasureID", typeof(AggregationInstanceMeasure).Name));
				}
				measureID = Utils.Trim(value);
			}
		}
	}

	[XmlElement(IsNullable = false)]
	public DataItem Source
	{
		get
		{
			return source;
		}
		set
		{
			source = DataItem.ChangeValue((ModelComponent)(object)this, source, value);
		}
	}

	internal Measure MeasureOrNull => null;

	protected internal override string FriendlyName
	{
		get
		{
			Measure measureOrNull = MeasureOrNull;
			if (measureOrNull != null)
			{
				return ((NamedComponent)measureOrNull).Name;
			}
			return measureID;
		}
	}

	public AggregationInstanceMeasure()
	{
	}

	public AggregationInstanceMeasure(string measureId)
	{
		MeasureID = measureId;
	}

	object ICloneable.Clone()
	{
		return CopyTo(new AggregationInstanceMeasure());
	}

	public AggregationInstanceMeasure CopyTo(AggregationInstanceMeasure obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.MeasureID = MeasureID;
		obj.Source = ((source == null) ? null : source.Clone());
		return obj;
	}

	public AggregationInstanceMeasure Clone()
	{
		return CopyTo(new AggregationInstanceMeasure());
	}
}
