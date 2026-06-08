using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmPropertyDate : BpmProperty, ICloneable
{
	private DateTime date = DateTime.MinValue;

	[XmlAttribute]
	public virtual DateTime Date
	{
		get
		{
			return date;
		}
		set
		{
			date = value;
		}
	}

	public override int CompareTo(object obj)
	{
		if (obj == null)
		{
			return 0;
		}
		if (obj is BpmPropertyDate)
		{
			return DateTime.Compare(Date, ((BpmPropertyDate)obj).Date);
		}
		throw new ArgumentException(ClientResources.GetString("ObjType_BpmProperty"), "obj");
	}

	public override string ToString()
	{
		if (!(date == DateTime.MinValue))
		{
			return date.ToString(CultureInfo.CurrentCulture.DateTimeFormat);
		}
		return "";
	}

	public override object Clone()
	{
		return MemberwiseClone();
	}

	public override void CopyFrom(BpmProperty value)
	{
		InternalCopyFrom(value);
		if (value is BpmPropertyDate)
		{
			Date = ((BpmPropertyDate)value).Date;
		}
	}

	protected override Diff DiffProperty(BpmProperty oldProperty)
	{
		if (oldProperty is BpmPropertyDate)
		{
			return Helper.GetDiff(DisplayName, Date, ((BpmPropertyDate)oldProperty).Date);
		}
		return new Diff(DisplayName, oldProperty.ToString(), ToString());
	}

	public override string GetFieldsString()
	{
		return ToString() + ";" + base.GetFieldsString();
	}
}
