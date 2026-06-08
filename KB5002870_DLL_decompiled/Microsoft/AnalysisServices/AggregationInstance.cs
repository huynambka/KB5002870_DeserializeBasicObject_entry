using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.DataWarehouse.Design.EmptyComponentDesigner, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", typeof(IDesigner))]
[Guid("22940FE2-7C38-4243-9996-2FC8054500B2")]
public class AggregationInstance : NamedComponent, ICloneable
{
	private AggregationType aggregationType = AggregationType.Table;

	private TabularBinding source;

	private AggregationInstanceDimensionCollection dimensions;

	private AggregationInstanceMeasureCollection measures;

	public AggregationType AggregationType
	{
		get
		{
			return aggregationType;
		}
		set
		{
			aggregationType = value;
		}
	}

	[XmlElement(IsNullable = false)]
	public TabularBinding Source
	{
		get
		{
			return source;
		}
		set
		{
			source = (TabularBinding)Binding.ChangeValue(this, source, value);
		}
	}

	[Browsable(false)]
	[XmlArrayItem("Dimension", typeof(AggregationInstanceDimension))]
	[XmlArray]
	public AggregationInstanceDimensionCollection Dimensions => dimensions;

	[Browsable(false)]
	[XmlArrayItem("Measure", typeof(AggregationInstanceMeasure))]
	[XmlArray]
	public AggregationInstanceMeasureCollection Measures => measures;

	private void Initialize()
	{
		dimensions = new AggregationInstanceDimensionCollection(this);
		measures = new AggregationInstanceMeasureCollection(this);
	}

	public AggregationInstance()
	{
		Initialize();
	}

	public AggregationInstance(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
		Initialize();
	}

	public AggregationInstance(string name, string id)
		: base(name, id)
	{
		Initialize();
	}

	object ICloneable.Clone()
	{
		return CopyTo(new AggregationInstance());
	}

	public AggregationInstance CopyTo(AggregationInstance obj)
	{
		((NamedComponent)this).CopyTo((NamedComponent)(object)obj);
		obj.AggregationType = AggregationType;
		obj.Source = ((Source == null) ? null : ((TabularBinding)Source.Clone()));
		((ModelComponentCollection)Dimensions).CopyTo((ModelComponentCollection)(object)obj.Dimensions);
		((ModelComponentCollection)Measures).CopyTo((ModelComponentCollection)(object)obj.Measures);
		return obj;
	}

	public AggregationInstance Clone()
	{
		return CopyTo(new AggregationInstance());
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
