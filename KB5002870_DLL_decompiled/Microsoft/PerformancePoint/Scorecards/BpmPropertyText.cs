using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmPropertyText : BpmProperty, ICloneable
{
	private string text;

	[XmlAttribute]
	public virtual string Text
	{
		get
		{
			return text;
		}
		set
		{
			text = value;
		}
	}

	public override string ToString()
	{
		if (text != null)
		{
			return text.ToString();
		}
		return null;
	}

	public override object Clone()
	{
		return MemberwiseClone();
	}

	public override void CopyFrom(BpmProperty value)
	{
		InternalCopyFrom(value);
		if (value is BpmPropertyText)
		{
			Text = ((BpmPropertyText)value).Text;
		}
	}

	protected override Diff DiffProperty(BpmProperty oldProperty)
	{
		if (oldProperty is BpmPropertyText)
		{
			return Helper.GetDiff(DisplayName, Text, ((BpmPropertyText)oldProperty).Text);
		}
		return new Diff(DisplayName, oldProperty.ToString(), ToString());
	}

	public override void Validate()
	{
		base.Validate();
		if (Required && (Text == null || Text.Trim().Length == 0))
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidBpmPropertyText"), new object[2]
			{
				"Text",
				GetType()
			}), ErrorCode.InvalidBpmPropertyText);
		}
		if (Text != null && Text.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidTextLength"), new object[2]
			{
				"Text",
				GetType()
			}), ErrorCode.InvalidTextLength);
		}
	}

	public override string GetFieldsString()
	{
		string text = "";
		if (Text != null)
		{
			text = text + Text + ";";
		}
		return text + base.GetFieldsString();
	}
}
