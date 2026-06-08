using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Threading;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.BusinessData.Runtime;

[XmlRoot(Namespace = "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/DynamicType")]
public sealed class DynamicType : MarshalByRefObject, IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IDictionary, ICollection, IEnumerable, IXmlSerializable
{
	internal class DynamicTypeEnumerator : IEnumerator<KeyValuePair<string, object>>, IDisposable, IEnumerator
	{
		private IDictionaryEnumerator enumerator;

		private KeyValuePair<string, object> current;

		private bool isCurrentSet;

		public KeyValuePair<string, object> Current
		{
			get
			{
				if (enumerator == null)
				{
					throw new ObjectDisposedException("this");
				}
				if (!isCurrentSet)
				{
					string key = enumerator.Key as string;
					object value = enumerator.Value;
					current = new KeyValuePair<string, object>(key, value);
					isCurrentSet = true;
				}
				return current;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				if (enumerator == null)
				{
					throw new ObjectDisposedException("this");
				}
				return Current;
			}
		}

		internal DynamicTypeEnumerator(IDictionaryEnumerator enumerator)
		{
			this.enumerator = enumerator;
			isCurrentSet = false;
		}

		public void Dispose()
		{
			enumerator = null;
		}

		public bool MoveNext()
		{
			if (enumerator == null)
			{
				throw new ObjectDisposedException("this");
			}
			isCurrentSet = false;
			return enumerator.MoveNext();
		}

		public void Reset()
		{
			if (enumerator == null)
			{
				throw new ObjectDisposedException("this");
			}
			enumerator.Reset();
		}
	}

	private string name;

	private HybridDictionary store;

	private static Dictionary<Type, XmlSerializer> serializers;

	private static ReaderWriterLock serializerCacheLock = new ReaderWriterLock();

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public ICollection<string> Keys
	{
		get
		{
			Collection<string> collection = new Collection<string>();
			foreach (object key in store.Keys)
			{
				collection.Add((string)key);
			}
			return collection;
		}
	}

	public ICollection<object> Values
	{
		get
		{
			Collection<object> collection = new Collection<object>();
			foreach (object value in store.Values)
			{
				collection.Add(value);
			}
			return collection;
		}
	}

	public object this[string key]
	{
		get
		{
			return store[key];
		}
		set
		{
			store[key] = value;
		}
	}

	public int Count => store.Count;

	public bool IsReadOnly => store.IsReadOnly;

	bool IDictionary.IsFixedSize => store.IsFixedSize;

	bool IDictionary.IsReadOnly => store.IsReadOnly;

	ICollection IDictionary.Keys => store.Keys;

	ICollection IDictionary.Values => store.Values;

	object IDictionary.this[object key]
	{
		get
		{
			return store[key];
		}
		set
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			store[(string)key] = value;
		}
	}

	bool ICollection.IsSynchronized => store.IsSynchronized;

	object ICollection.SyncRoot => store.SyncRoot;

	public DynamicType()
		: this(string.Empty)
	{
	}

	public DynamicType(string name)
	{
		this.name = name;
		store = new HybridDictionary();
	}

	public DynamicType(int numberOfChildren)
		: this(string.Empty, numberOfChildren)
	{
	}

	public DynamicType(string name, int numberOfChildren)
	{
		this.name = name;
		store = new HybridDictionary(numberOfChildren);
	}

	public void Add(string key, object value)
	{
		store.Add(key, value);
	}

	public bool ContainsKey(string key)
	{
		return store.Contains(key);
	}

	public bool Remove(string key)
	{
		bool flag = store.Contains(key);
		if (flag)
		{
			store.Remove(key);
		}
		return flag;
	}

	public bool TryGetValue(string key, out object value)
	{
		value = null;
		bool flag = store.Contains(key);
		if (flag)
		{
			value = store[key];
		}
		return flag;
	}

	public void Add(KeyValuePair<string, object> item)
	{
		store.Add(item.Key, item.Value);
	}

	public void Clear()
	{
		store.Clear();
	}

	public bool Contains(KeyValuePair<string, object> item)
	{
		object value = null;
		bool flag = TryGetValue(item.Key, out value);
		if (flag)
		{
			flag = value?.Equals(item.Value) ?? (item.Value == null);
		}
		return flag;
	}

	public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0)
		{
			throw new ArgumentOutOfRangeException("arrayIndex");
		}
		int num = arrayIndex;
		using IEnumerator<KeyValuePair<string, object>> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, object> current = enumerator.Current;
			array[num++] = current;
		}
	}

	public bool Remove(KeyValuePair<string, object> item)
	{
		bool flag = Contains(item);
		if (flag)
		{
			store.Remove(item.Key);
		}
		return flag;
	}

	public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		return new DynamicTypeEnumerator(store.GetEnumerator());
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return store.GetEnumerator();
	}

	void IDictionary.Add(object key, object value)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		store.Add((string)key, value);
	}

	bool IDictionary.Contains(object key)
	{
		return store.Contains(key);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return store.GetEnumerator();
	}

	void IDictionary.Remove(object key)
	{
		store.Remove(key);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		store.CopyTo(array, index);
	}

	private static XmlSerializer GetSerializer(Type t)
	{
		XmlSerializer value = null;
		try
		{
			serializerCacheLock.AcquireReaderLock(-1);
			if (serializers == null)
			{
				serializerCacheLock.UpgradeToWriterLock(-1);
				serializers = new Dictionary<Type, XmlSerializer>();
				value = new XmlSerializer(t);
				serializers.Add(t, value);
			}
			else if (!serializers.TryGetValue(t, out value))
			{
				serializerCacheLock.UpgradeToWriterLock(-1);
				value = new XmlSerializer(t);
				serializers.Add(t, value);
			}
		}
		finally
		{
			serializerCacheLock.ReleaseLock();
		}
		return value;
	}

	public XmlSchema GetSchema()
	{
		return null;
	}

	public void ReadXml(XmlReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		reader.ReadStartElement();
		while (reader.Name == "DynamicField" && reader.NamespaceURI == "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/DynamicType")
		{
			bool isEmptyElement = reader.IsEmptyElement;
			string attribute = reader.GetAttribute("Name");
			string attribute2 = reader.GetAttribute("Type");
			reader.ReadStartElement("DynamicField", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/DynamicType");
			if (string.IsNullOrEmpty(attribute2))
			{
				Add(attribute, null);
			}
			else
			{
				if (!Util.IsAllowedForDeserialization(attribute2))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Deserialization of type string {0} is not allowed", new object[1] { attribute2 }));
				}
				Type type = Type.GetType(attribute2);
				object obj;
				if (typeof(ICollection<object>).IsAssignableFrom(type))
				{
					obj = ((!type.IsArray) ? Activator.CreateInstance(type) : new List<object>());
					DeserializeCollection(reader, (ICollection<object>)obj);
					if (type.IsArray)
					{
						obj = ((List<object>)obj).ToArray();
					}
				}
				else
				{
					XmlSerializer serializer = GetSerializer(type);
					obj = serializer.Deserialize(reader);
				}
				Add(attribute, obj);
			}
			if (!isEmptyElement)
			{
				reader.ReadEndElement();
			}
		}
		reader.ReadEndElement();
	}

	public void WriteXml(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		using IEnumerator<KeyValuePair<string, object>> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, object> current = enumerator.Current;
			writer.WriteStartElement("DynamicField", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/DynamicType");
			writer.WriteAttributeString("Name", current.Key);
			Type type = ((current.Value == null) ? null : current.Value.GetType());
			writer.WriteAttributeString("Type", (type == null) ? string.Empty : type.AssemblyQualifiedName);
			if (type != null)
			{
				if (typeof(ICollection<object>).IsAssignableFrom(type))
				{
					SerializeCollection(writer, (ICollection<object>)current.Value);
				}
				else
				{
					XmlSerializer serializer = GetSerializer(type);
					serializer.Serialize(writer, current.Value);
				}
			}
			writer.WriteEndElement();
		}
	}

	private void SerializeCollection(XmlWriter writer, ICollection<object> collection)
	{
		foreach (object item in collection)
		{
			writer.WriteStartElement("CollectionItem", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/DynamicType");
			Type type = item?.GetType();
			writer.WriteAttributeString("Type", (type == null) ? string.Empty : type.AssemblyQualifiedName);
			if (type != null)
			{
				if (typeof(ICollection<object>).IsAssignableFrom(type))
				{
					SerializeCollection(writer, (ICollection<object>)item);
				}
				else
				{
					XmlSerializer serializer = GetSerializer(type);
					serializer.Serialize(writer, item);
				}
			}
			writer.WriteEndElement();
		}
	}

	private void DeserializeCollection(XmlReader reader, ICollection<object> collection)
	{
		while (reader.Name == "CollectionItem" && reader.NamespaceURI == "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/DynamicType")
		{
			bool isEmptyElement = reader.IsEmptyElement;
			string attribute = reader.GetAttribute("Type");
			reader.ReadStartElement("CollectionItem", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/DynamicType");
			if (string.IsNullOrEmpty(attribute))
			{
				collection.Add(null);
			}
			else
			{
				if (!Util.IsAllowedForDeserialization(attribute))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Deserialization of type string {0} is not allowed", new object[1] { attribute }));
				}
				Type type = Type.GetType(attribute);
				object obj;
				if (typeof(ICollection<object>).IsAssignableFrom(type))
				{
					obj = Activator.CreateInstance(type);
					DeserializeCollection(reader, (ICollection<object>)obj);
				}
				else
				{
					XmlSerializer serializer = GetSerializer(type);
					obj = serializer.Deserialize(reader);
				}
				collection.Add(obj);
			}
			if (!isEmptyElement)
			{
				reader.ReadEndElement();
			}
		}
	}
}
