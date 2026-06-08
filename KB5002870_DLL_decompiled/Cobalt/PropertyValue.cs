using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomFromDerived(new Type[]
{
	typeof(UInt64PropertyValue),
	typeof(StringPropertyValue),
	typeof(BinaryPropertyValue),
	typeof(BoolPropertyValue),
	typeof(DateTimePropertyValue),
	typeof(GuidPropertyValue),
	typeof(ExtendedGuidPropertyValue)
})]
public abstract class PropertyValue : ICobaltSerializable, ICloneable, IEquatable<PropertyValue>, IDiagnosticDumpable
{
	private static readonly Dictionary<string, Type> XmlTypeToPropertyValueType;

	public abstract uint TypeId { get; }

	public abstract object ValueAsObject { get; }

	public FormattedString DiagnosticDumpName => "PropertyValue";

	public PropertyValue()
	{
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		PolymorphicTypeSerializationWriter polymorphicTypeSerializationWriter = new PolymorphicTypeSerializationWriter((IBinarySerializationWriter)writer, idOfRootElement, TypeId);
		Serialize(polymorphicTypeSerializationWriter);
		polymorphicTypeSerializationWriter.Finish();
	}

	protected virtual void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		writer.Finish();
	}

	public static PropertyValue Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (PropertyValue)TypeFactoryRegistry.CreateInstance(typeof(PropertyValue), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public PropertyValue(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}

	protected PropertyValue(PropertyValue source)
	{
	}

	public abstract object Clone();

	public static PropertyValue FromObject(object obj, bool nullIfNotCompatible = false)
	{
		if (obj is bool)
		{
			return new BoolPropertyValue((bool)obj);
		}
		if (obj is string)
		{
			return new StringPropertyValue((string)obj);
		}
		if (obj is Guid)
		{
			return new GuidPropertyValue(new ArrayGuid((Guid)obj));
		}
		if (obj is ArrayGuid)
		{
			return new GuidPropertyValue((ArrayGuid)obj);
		}
		if (obj is ulong)
		{
			return new UInt64PropertyValue((ulong)obj);
		}
		if (obj is DateTime)
		{
			return new DateTimePropertyValue((DateTime)obj);
		}
		if (obj is Atom)
		{
			return new BinaryPropertyValue((Atom)obj);
		}
		if (nullIfNotCompatible)
		{
			return null;
		}
		throw new ErrorExceptionTag(19178322u, ErrorValue.PropertyNotCorrectType);
	}

	public static PropertyValue LoadFromXml(XmlReader xmlReader)
	{
		Tuple<PropertyValue, string> tuple = FromXmlInternal(xmlReader, getId: false);
		return tuple.Item1;
	}

	public virtual T ConvertTo<T>() where T : PropertyValue
	{
		T val = TryConvertTo<T>();
		if (val != null)
		{
			return val;
		}
		throw new ErrorExceptionTag(19178323u, ErrorValue.PropertyNotCorrectType);
	}

	public virtual T TryConvertTo<T>() where T : PropertyValue
	{
		if (typeof(T) == GetType())
		{
			return (T)this;
		}
		if (typeof(T) == typeof(string))
		{
			return (T)(PropertyValue)new StringPropertyValue(SerializeToXmlText());
		}
		return null;
	}

	public abstract string SerializeToXmlText();

	public virtual void WriteToXml(XmlWriter xmlWriter, string propertyId = null)
	{
		PropertyAttribute customAttribute = GetType().GetCustomAttribute<PropertyAttribute>();
		xmlWriter.WriteStartElement("Property");
		if (!string.IsNullOrEmpty(propertyId))
		{
			xmlWriter.WriteAttributeString("id", propertyId);
		}
		xmlWriter.WriteAttributeString("type", customAttribute.XmlPropertyType);
		xmlWriter.WriteAttributeString("value", SerializeToXmlText());
		xmlWriter.WriteEndElement();
	}

	public object ToDiagnosticDump()
	{
		return ValueAsObject;
	}

	public override string ToString()
	{
		return ValueAsObject.ToString();
	}

	public abstract bool Equals(PropertyValue other);

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != GetType())
		{
			return false;
		}
		return Equals((PropertyValue)obj);
	}

	public override int GetHashCode()
	{
		return GetHashCode2();
	}

	public abstract int GetHashCode2();

	internal static Tuple<PropertyValue, string> FromXmlInternal(XmlReader xmlReader, bool getId)
	{
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.Name.Equals("Property", StringComparison.OrdinalIgnoreCase))
		{
			throw new ErrorExceptionTag(36455394u, ErrorValue.InvalidSerialization);
		}
		XmlReaderIterator xmlReaderIterator = new XmlReaderIterator(xmlReader);
		XmlAttributeCache elementAttributes = xmlReaderIterator.GetElementAttributes(ignoreNullValues: false);
		string item = (getId ? elementAttributes.AttributeAsString("id") : null);
		if (!XmlTypeToPropertyValueType.TryGetValue(elementAttributes.AttributeAsString("type"), out var value))
		{
			throw new ErrorExceptionTag(36455395u, ErrorValue.UnknownPropertyType);
		}
		PropertyValue item2 = (PropertyValue)Activator.CreateInstance(value, elementAttributes.AttributeAsString("value"));
		xmlReaderIterator.EnsureAtElementEnd();
		return new Tuple<PropertyValue, string>(item2, item);
	}

	static PropertyValue()
	{
		XmlTypeToPropertyValueType = new Dictionary<string, Type>();
		foreach (Type item in from t in typeof(PropertyValue).Assembly.GetTypes()
			where t.IsDerivedFrom<PropertyValue>() && !t.IsAbstract
			select t)
		{
			PropertyAttribute customAttribute = item.GetCustomAttribute<PropertyAttribute>();
			if (customAttribute == null)
			{
				throw new ShipAssertFailedException();
			}
			XmlTypeToPropertyValueType.Add(customAttribute.XmlPropertyType, item);
		}
	}
}
