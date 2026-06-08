using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmPropertyListItem : ICloneable
{
	private string itemName;

	private string itemValue;

	[XmlAttribute]
	public virtual string Name
	{
		get
		{
			return itemName;
		}
		set
		{
			itemName = value;
		}
	}

	[XmlAttribute]
	public virtual string Value
	{
		get
		{
			return itemValue;
		}
		set
		{
			itemValue = value;
		}
	}

	public BpmPropertyListItem()
	{
	}

	public BpmPropertyListItem(string name, string value)
	{
		itemName = name;
		itemValue = value;
	}

	public virtual object Clone()
	{
		return MemberwiseClone();
	}

	public virtual void Validate()
	{
		if (Name != null && (Name.Trim().Length == 0 || Name.Length > Constants.TextLength))
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidTextLength"), new object[2] { "Name", "BpmPropertyListItem" }), ErrorCode.InvalidTextLength);
		}
		if (Value != null && (Value.Trim().Length == 0 || Value.Trim().Length > Constants.TextLength))
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidTextLength"), new object[2] { "Value", "BpmPropertyListItem" }), ErrorCode.InvalidTextLength);
		}
	}
}
