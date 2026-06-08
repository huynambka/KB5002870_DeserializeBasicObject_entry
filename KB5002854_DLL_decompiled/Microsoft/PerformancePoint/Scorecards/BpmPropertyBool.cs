using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmPropertyBool : BpmProperty, ICloneable
{
	private bool propertyValue;

	[XmlAttribute]
	public virtual bool Value
	{
		get
		{
			return propertyValue;
		}
		set
		{
			propertyValue = value;
		}
	}

	public override string ToString()
	{
		return propertyValue.ToString();
	}

	public override object Clone()
	{
		return MemberwiseClone();
	}

	public override void CopyFrom(BpmProperty value)
	{
		InternalCopyFrom(value);
		if (value is BpmPropertyBool)
		{
			propertyValue = ((BpmPropertyBool)value).Value;
		}
	}

	protected override Diff DiffProperty(BpmProperty oldProperty)
	{
		if (oldProperty is BpmPropertyBool)
		{
			return Helper.GetDiff(DisplayName, Value, ((BpmPropertyBool)oldProperty).Value);
		}
		return new Diff(DisplayName, oldProperty.ToString(), ToString());
	}

	public override string GetFieldsString()
	{
		return ToString() + ";" + base.GetFieldsString();
	}
}
