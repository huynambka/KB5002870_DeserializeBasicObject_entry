using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmPropertyDecimal : BpmProperty, ICloneable
{
	private decimal decimalValue;

	[XmlAttribute]
	public virtual decimal Decimal
	{
		get
		{
			return decimalValue;
		}
		set
		{
			decimalValue = value;
		}
	}

	public override string ToString()
	{
		return decimalValue.ToString(CultureInfo.CurrentCulture.NumberFormat);
	}

	public override object Clone()
	{
		return MemberwiseClone();
	}

	public override void CopyFrom(BpmProperty value)
	{
		InternalCopyFrom(value);
		if (value is BpmPropertyDecimal)
		{
			Decimal = ((BpmPropertyDecimal)value).Decimal;
		}
	}

	protected override Diff DiffProperty(BpmProperty oldProperty)
	{
		if (oldProperty is BpmPropertyDecimal)
		{
			return Helper.GetDiff(DisplayName, Decimal, ((BpmPropertyDecimal)oldProperty).Decimal);
		}
		return new Diff(DisplayName, oldProperty.ToString(), ToString());
	}

	public override string GetFieldsString()
	{
		return ToString() + ";" + base.GetFieldsString();
	}
}
