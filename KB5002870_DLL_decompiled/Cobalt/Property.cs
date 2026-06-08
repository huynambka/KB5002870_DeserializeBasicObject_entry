using System;
using System.Xml;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class Property : ICobaltSerializable, ICloneable, IEquatable<Property>, IDiagnosticDumpable
{
	public string Id { get; private set; }

	public PropertyValue Value { get; private set; }

	public FormattedString DiagnosticDumpName => "Property";

	public Property()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		num = checked(num + StringBinarySerializer.GetBinarySerializedSize(Id));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Id);
		if (Value != null)
		{
			Value.Serialize(writer, 1, 0);
		}
		writer.WriteEndElement();
	}

	public static Property Deserialize(SerializationReader reader)
	{
		return new Property(reader);
	}

	private Property(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Id = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 1)
			{
				Value = PropertyValue.Deserialize((BinarySerializationReader)serializationReader);
			}
		}
	}

	protected Property(Property source)
	{
		Id = ((source.Id != null) ? ((string)source.Id.Clone()) : null);
		Value = ((source.Value != null) ? ((PropertyValue)source.Value.Clone()) : null);
	}

	public virtual object Clone()
	{
		return new Property(this);
	}

	[AutoRandomConstructor]
	public Property(string id, PropertyValue value)
	{
		if (id == null)
		{
			throw new ArgumentNullException();
		}
		if (string.IsNullOrWhiteSpace(id))
		{
			throw new ArgumentOutOfRangeException();
		}
		Id = id;
		Value = value;
	}

	public static Property Load(string id, string value)
	{
		return new Property(id, new StringPropertyValue(value));
	}

	public static Property LoadFromXml(XmlReader xmlReader)
	{
		Tuple<PropertyValue, string> tuple = PropertyValue.FromXmlInternal(xmlReader, getId: true);
		return new Property(tuple.Item2, tuple.Item1);
	}

	public T ValueAs<T>() where T : PropertyValue
	{
		return Value.ConvertTo<T>();
	}

	public void WriteToXml(XmlWriter xmlWriter)
	{
		Value.WriteToXml(xmlWriter, Id);
	}

	public override string ToString()
	{
		return $"{Id}:{Value}";
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow(Id, Value);
		return diagnosticDumpTable;
	}

	public bool Equals(Property other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (string.Equals(Id, other.Id))
		{
			return object.Equals(Value, other.Value);
		}
		return false;
	}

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
		return Equals((Property)obj);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(Hashing.Hash(Id), Value.GetHashCode());
	}
}
