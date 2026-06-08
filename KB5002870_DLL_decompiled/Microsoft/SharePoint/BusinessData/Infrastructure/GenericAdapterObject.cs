using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.BusinessData;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal sealed class GenericAdapterObject : IDictionary, ICollection, IEnumerable, IDataRecord
{
	private const int threshold = 10;

	private IList<object> values;

	private IList<string> keys;

	private IDictionary<string, object> hash;

	internal object this[string key]
	{
		get
		{
			if (hash == null)
			{
				for (int i = 0; i < keys.Count; i++)
				{
					if (keys[i].Equals(key))
					{
						return values[i];
					}
				}
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAdapterObject_NoSuchColumn"), new object[1] { key }));
			}
			object value = null;
			if (hash.TryGetValue(key, out value))
			{
				return value;
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAdapterObject_NoSuchColumn"), new object[1] { key }));
		}
		set
		{
			if (hash == null)
			{
				for (int i = 0; i < keys.Count; i++)
				{
					if (keys[i].Equals(key))
					{
						values[i] = value;
						return;
					}
				}
				keys.Add(key);
				values.Add(value);
			}
			else
			{
				hash[key] = value;
			}
		}
	}

	bool IDictionary.IsFixedSize
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	bool IDictionary.IsReadOnly
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	ICollection IDictionary.Keys
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	ICollection IDictionary.Values
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	object IDictionary.this[object key]
	{
		get
		{
			return this[key.ToString()];
		}
		set
		{
			this[key.ToString()] = value;
		}
	}

	public int Count
	{
		get
		{
			if (hash != null)
			{
				return hash.Count;
			}
			return keys.Count;
		}
	}

	bool ICollection.IsSynchronized
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	object ICollection.SyncRoot
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	int IDataRecord.FieldCount => Count;

	object IDataRecord.this[int i]
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	object IDataRecord.this[string name] => this[name];

	internal GenericAdapterObject(int initialCapacity)
	{
		if (initialCapacity < 10)
		{
			keys = new List<string>(initialCapacity);
			values = new List<object>(initialCapacity);
		}
		else
		{
			hash = new Dictionary<string, object>(initialCapacity);
		}
	}

	void IDictionary.Add(object key, object value)
	{
		throw new NotSupportedException();
	}

	void IDictionary.Clear()
	{
		throw new NotSupportedException();
	}

	bool IDictionary.Contains(object key)
	{
		if (hash != null)
		{
			return hash.ContainsKey((string)key);
		}
		foreach (string key2 in keys)
		{
			if (key2.Equals(key))
			{
				return true;
			}
		}
		return false;
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		throw new NotSupportedException();
	}

	void IDictionary.Remove(object key)
	{
		throw new NotSupportedException();
	}

	void ICollection.CopyTo(Array array, int index)
	{
		throw new NotSupportedException();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		throw new NotSupportedException();
	}

	bool IDataRecord.GetBoolean(int i)
	{
		throw new NotSupportedException();
	}

	byte IDataRecord.GetByte(int i)
	{
		throw new NotSupportedException();
	}

	long IDataRecord.GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
	{
		throw new NotSupportedException();
	}

	char IDataRecord.GetChar(int i)
	{
		throw new NotSupportedException();
	}

	long IDataRecord.GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
	{
		throw new NotSupportedException();
	}

	IDataReader IDataRecord.GetData(int i)
	{
		throw new NotSupportedException();
	}

	string IDataRecord.GetDataTypeName(int i)
	{
		throw new NotSupportedException();
	}

	DateTime IDataRecord.GetDateTime(int i)
	{
		throw new NotSupportedException();
	}

	decimal IDataRecord.GetDecimal(int i)
	{
		throw new NotSupportedException();
	}

	double IDataRecord.GetDouble(int i)
	{
		throw new NotSupportedException();
	}

	Type IDataRecord.GetFieldType(int i)
	{
		throw new NotSupportedException();
	}

	float IDataRecord.GetFloat(int i)
	{
		throw new NotSupportedException();
	}

	Guid IDataRecord.GetGuid(int i)
	{
		throw new NotSupportedException();
	}

	short IDataRecord.GetInt16(int i)
	{
		throw new NotSupportedException();
	}

	int IDataRecord.GetInt32(int i)
	{
		throw new NotSupportedException();
	}

	long IDataRecord.GetInt64(int i)
	{
		throw new NotSupportedException();
	}

	string IDataRecord.GetName(int i)
	{
		if (hash == null)
		{
			return keys[i];
		}
		string result = string.Empty;
		foreach (string key in hash.Keys)
		{
			if (i == 0)
			{
				result = key;
				break;
			}
			i--;
		}
		return result;
	}

	int IDataRecord.GetOrdinal(string name)
	{
		throw new NotSupportedException();
	}

	string IDataRecord.GetString(int i)
	{
		throw new NotSupportedException();
	}

	object IDataRecord.GetValue(int i)
	{
		if (hash == null)
		{
			return values[i];
		}
		foreach (object value in hash.Values)
		{
			if (i == 0)
			{
				return value;
			}
			i--;
		}
		return null;
	}

	int IDataRecord.GetValues(object[] valuesArray)
	{
		throw new NotSupportedException();
	}

	bool IDataRecord.IsDBNull(int i)
	{
		throw new NotSupportedException();
	}
}
