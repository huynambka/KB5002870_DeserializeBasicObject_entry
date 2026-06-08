using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cobalt.Serialization;

namespace Cobalt;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(PropertyBagDebugView))]
public class PropertyBag : ICobaltSerializable, ICloneable, IDictionary<string, Property>, ICollection<KeyValuePair<string, Property>>, IEnumerable<KeyValuePair<string, Property>>, IEnumerable<Property>, IEnumerable, IEquatable<PropertyBag>, IDiagnosticDumpable
{
	internal sealed class PropertyBagDebugView
	{
		private readonly PropertyBag _propertyBag;

		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public Property[] Items => _propertyBag.Values.ToArray();

		public PropertyBagDebugView(PropertyBag propertyBag)
		{
			if (propertyBag == null)
			{
				throw new ArgumentNullException("propertyBag");
			}
			_propertyBag = propertyBag;
		}
	}

	public static PropertyBag Empty = new PropertyBag(isReadOnly: true);

	private readonly Dictionary<string, Property> _dictionary = new Dictionary<string, Property>();

	private readonly bool _isReadOnly;

	public int Count => _dictionary.Count;

	public bool IsReadOnly => _isReadOnly;

	public Property this[string key]
	{
		get
		{
			return _dictionary[key];
		}
		set
		{
			if (_isReadOnly)
			{
				throw new InvalidOperationException("PropertyBag is read only");
			}
			_dictionary[key] = value;
		}
	}

	public ICollection<string> Keys => _dictionary.Keys;

	public ICollection<Property> Values => _dictionary.Values;

	public FormattedString DiagnosticDumpName => "PropertyBag";

	public PropertyBag()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		writer.WriteBeginElement(1);
		if (_dictionary != null)
		{
			foreach (KeyValuePair<string, Property> item in _dictionary)
			{
				writer.WriteBeginElement(1);
				ulong num = 0uL;
				num = checked(num + StringBinarySerializer.GetBinarySerializedSize(item.Key));
				((IBinarySerializationWriter)writer).WriteBeginItemGroup(0, num);
				StringBinarySerializer.WriteToBinary(((IBinarySerializationWriter)writer).BinaryWriter, item.Key);
				item.Value.Serialize(writer, 1, 0);
				writer.WriteEndElement();
			}
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public static PropertyBag Deserialize(SerializationReader reader)
	{
		return new PropertyBag(reader);
	}

	private PropertyBag(SerializationReader reader)
	{
		reader.SkipRemainingItemGroups();
		_dictionary = new Dictionary<string, Property>();
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId != 1)
			{
				continue;
			}
			Dictionary<string, Property> dictionary = new Dictionary<string, Property>();
			serializationReader.SkipRemainingItemGroups();
			SerializationReader serializationReader2;
			while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
			{
				if (serializationReader2.ElementId == 1)
				{
					BinaryItemGroupReader binaryItemGroupReader = (BinaryItemGroupReader)serializationReader2.SkipToItemGroup(0);
					string key = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					serializationReader2.SkipRemainingItemGroups();
					SerializationReader serializationReader3 = serializationReader2.ReadAndExpectNextChild(1);
					Property value = Property.Deserialize((BinarySerializationReader)serializationReader3);
					serializationReader2.EnsureReadFinished();
					KeyValuePair<string, Property> keyValuePair = new KeyValuePair<string, Property>(key, value);
					dictionary.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			_dictionary = dictionary;
		}
	}

	protected PropertyBag(PropertyBag source)
	{
	}

	public virtual object Clone()
	{
		return new PropertyBag(this);
	}

	public PropertyBag(bool isReadOnly)
	{
		_isReadOnly = isReadOnly;
	}

	public PropertyBag(IEnumerable<Property> properties)
	{
		foreach (Property item in properties ?? Enumerable.Empty<Property>())
		{
			if (_dictionary.ContainsKey(item.Id))
			{
				throw new ErrorExceptionTag(19178321u, ErrorValue.DuplicateProperty);
			}
			_dictionary.Add(item.Id, item);
		}
	}

	public PropertyBag(IEnumerable<KeyValuePair<string, PropertyValue>> properties)
	{
		foreach (KeyValuePair<string, PropertyValue> item in properties ?? Enumerable.Empty<KeyValuePair<string, PropertyValue>>())
		{
			if (_dictionary.ContainsKey(item.Key))
			{
				throw new ErrorExceptionTag(33850707u, ErrorValue.DuplicateProperty);
			}
			_dictionary.Add(item.Key, new Property(item.Key, item.Value));
		}
	}

	public void NumericIncrement(string id)
	{
		NumericAdd(id, new UInt64PropertyValue(1uL), ignoreIncompatibleTypes: true, ignoreClipOverflowErrors: true);
	}

	public void NumericAdd(string id, ulong value)
	{
		NumericAdd(id, new UInt64PropertyValue(value), ignoreIncompatibleTypes: true, ignoreClipOverflowErrors: true);
	}

	public void NumericAdd(string id, long value)
	{
		NumericAdd(id, new Int64PropertyValue(value), ignoreIncompatibleTypes: true, ignoreClipOverflowErrors: true);
	}

	public void NumericAdd(string id, NumericPropertyValue value, bool ignoreIncompatibleTypes, bool ignoreClipOverflowErrors)
	{
		if (!TryGetValue(id, out var value2))
		{
			Set(id, value);
		}
		else if (!(value2.Value is NumericPropertyValue numericPropertyValue))
		{
			if (!ignoreIncompatibleTypes)
			{
				throw new ErrorExceptionTag(23414084u, ErrorValue.PropertyNotCorrectType);
			}
		}
		else
		{
			Set(id, numericPropertyValue.Add(value, ignoreIncompatibleTypes, ignoreClipOverflowErrors));
		}
	}

	public void NumericAdd(PropertyBag propertyBag, bool skipNonNumericProperties = true, bool ignoreIncompatibleTypes = true, bool ignoreClipOverflowErrors = true)
	{
		foreach (Property item in propertyBag)
		{
			if (item.Value is NumericPropertyValue value)
			{
				NumericAdd(item.Id, value, ignoreIncompatibleTypes, ignoreClipOverflowErrors);
			}
			else if (!skipNonNumericProperties)
			{
				throw new ErrorExceptionTag(23414085u, ErrorValue.PropertyNotCorrectType);
			}
		}
	}

	public void Add(Property property)
	{
		if (_isReadOnly)
		{
			throw new InvalidOperationException("PropertyBag is read only");
		}
		if (_dictionary.ContainsKey(property.Id))
		{
			throw new ErrorExceptionTag(23414086u, ErrorValue.DuplicateProperty);
		}
		_dictionary.Add(property.Id, property);
	}

	public void Add(string id, PropertyValue propertyValue)
	{
		if (_isReadOnly)
		{
			throw new InvalidOperationException("PropertyBag is read only");
		}
		if (_dictionary.ContainsKey(id))
		{
			throw new ErrorExceptionTag(23414087u, ErrorValue.DuplicateProperty);
		}
		_dictionary.Add(id, new Property(id, propertyValue));
	}

	public void Set(Property property)
	{
		if (_isReadOnly)
		{
			throw new InvalidOperationException("PropertyBag is read only");
		}
		_dictionary[property.Id] = property;
	}

	public void Set(string id, PropertyValue propertyValue)
	{
		if (_isReadOnly)
		{
			throw new InvalidOperationException("PropertyBag is read only");
		}
		_dictionary[id] = new Property(id, propertyValue);
	}

	public long? GetInt64PropertyValue(string id)
	{
		if (!TryGetValue(id, out var value))
		{
			return null;
		}
		return value.Value.TryConvertTo<Int64PropertyValue>()?.Value;
	}

	public ulong? GetUInt64PropertyValue(string id)
	{
		if (!TryGetValue(id, out var value))
		{
			return null;
		}
		return value.Value.TryConvertTo<UInt64PropertyValue>()?.Value;
	}

	public IEnumerator<Property> GetEnumerator()
	{
		return _dictionary.Values.GetEnumerator();
	}

	IEnumerator<KeyValuePair<string, Property>> IEnumerable<KeyValuePair<string, Property>>.GetEnumerator()
	{
		return ((IEnumerable<KeyValuePair<string, Property>>)_dictionary).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(KeyValuePair<string, Property> item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		if (_isReadOnly)
		{
			throw new InvalidOperationException("PropertyBag is read only");
		}
		_dictionary.Clear();
	}

	public bool Contains(KeyValuePair<string, Property> item)
	{
		return _dictionary.Contains(item);
	}

	public void CopyTo(KeyValuePair<string, Property>[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(KeyValuePair<string, Property> item)
	{
		if (_isReadOnly)
		{
			throw new InvalidOperationException("PropertyBag is read only");
		}
		throw new NotImplementedException();
	}

	public bool ContainsKey(string key)
	{
		return _dictionary.ContainsKey(key);
	}

	public void Add(string key, Property value)
	{
		if (_isReadOnly)
		{
			throw new InvalidOperationException("PropertyBag is read only");
		}
		_dictionary.Add(key, value);
	}

	public bool Remove(string key)
	{
		if (_isReadOnly)
		{
			throw new InvalidOperationException("PropertyBag is read only");
		}
		return _dictionary.Remove(key);
	}

	public bool TryGetValue(string key, out Property value)
	{
		return _dictionary.TryGetValue(key, out value);
	}

	public bool Equals(PropertyBag other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (_dictionary.Count != other._dictionary.Count)
		{
			return false;
		}
		foreach (KeyValuePair<string, Property> item in _dictionary)
		{
			if (!other._dictionary.TryGetValue(item.Key, out var value) || !item.Value.Equals(value))
			{
				return false;
			}
		}
		return true;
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
		return Equals((PropertyBag)obj);
	}

	public override int GetHashCode()
	{
		int num = 0;
		foreach (KeyValuePair<string, Property> item in _dictionary)
		{
			num = Hashing.CombineHashes(num, item.Value.GetHashCode());
		}
		return num;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		foreach (Property value in Values)
		{
			diagnosticDumpTable.AddRow(value.Id, value.Value);
		}
		return diagnosticDumpTable;
	}
}
