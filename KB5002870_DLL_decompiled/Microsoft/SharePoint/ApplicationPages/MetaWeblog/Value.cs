using System;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.MetaWeblog;

[Serializable]
[XmlRoot("value", Namespace = "")]
public class Value
{
	[XmlChoiceIdentifier("ItemElementName")]
	[XmlElement("array", typeof(ValueArray))]
	[XmlElement("base64", typeof(byte[]), DataType = "base64Binary")]
	[XmlElement("boolean", typeof(XmlRpcBool))]
	[XmlElement("dateTime.iso8601", typeof(DateTimeISO8601))]
	[XmlElement("double", typeof(double))]
	[XmlElement("i4", typeof(int))]
	[XmlElement("int", typeof(int))]
	[XmlElement("string", typeof(string))]
	[XmlElement("struct", typeof(Struct))]
	[XmlElement("value", typeof(Value))]
	public object Item;

	[XmlIgnore]
	public ItemChoiceType ItemElementName;

	[XmlText]
	public string[] Text;

	public Value value => (Value)Object;

	public object Object
	{
		get
		{
			Value value = this;
			while (value.Item != null && value.Item.GetType() == typeof(Value))
			{
				value = (Value)value.Item;
			}
			if (value.Item == null)
			{
				value.Item = ((value.Text == null || value.Text.Length == 0) ? null : value.Text[0]);
			}
			return value.Item;
		}
	}

	public static ItemChoiceType ElementNameFromType(Type type)
	{
		if (type == typeof(ValueArray))
		{
			return ItemChoiceType.array;
		}
		if (type == typeof(byte[]))
		{
			return ItemChoiceType.base64;
		}
		if (type == typeof(bool))
		{
			return ItemChoiceType.boolean;
		}
		if (type == typeof(string))
		{
			return ItemChoiceType.@string;
		}
		if (type == typeof(int))
		{
			return ItemChoiceType.@int;
		}
		if (type == typeof(StructMember[]))
		{
			return ItemChoiceType.@struct;
		}
		if (type == typeof(Struct))
		{
			return ItemChoiceType.@struct;
		}
		if (type == typeof(DateTimeISO8601))
		{
			return ItemChoiceType.dateTimeiso8601;
		}
		if (type == typeof(Value))
		{
			return ItemChoiceType.value;
		}
		return ItemChoiceType.@string;
	}

	public Value(object o)
	{
		Type type = o?.GetType();
		if (type == typeof(string))
		{
			Item = null;
			Text = new string[1];
			Text[0] = (string)o;
		}
		else if (type == typeof(bool))
		{
			Item = new XmlRpcBool((bool)o);
			ItemElementName = ItemChoiceType.boolean;
		}
		else
		{
			Item = o;
			ItemElementName = ElementNameFromType(type);
		}
	}

	public Value()
	{
	}

	public static explicit operator string(Value value)
	{
		if (value == null)
		{
			return null;
		}
		return (string)value.Object;
	}

	public static explicit operator int(Value value)
	{
		if (value == null)
		{
			throw new ArgumentNullException();
		}
		object obj = value.Object;
		Type type = obj.GetType();
		if (type == typeof(int))
		{
			return (int)obj;
		}
		if (type != typeof(string))
		{
			throw new FormatException();
		}
		return int.Parse((string)obj);
	}

	public static explicit operator bool(Value value)
	{
		if (value == null)
		{
			throw new ArgumentNullException();
		}
		object obj = value.Object;
		Type type = obj.GetType();
		if (type == typeof(bool))
		{
			return (bool)obj;
		}
		if (type == typeof(XmlRpcBool))
		{
			return (bool)(XmlRpcBool)obj;
		}
		if (type != typeof(string))
		{
			throw new FormatException();
		}
		return XmlRpcBool.Parse((string)obj);
	}
}
