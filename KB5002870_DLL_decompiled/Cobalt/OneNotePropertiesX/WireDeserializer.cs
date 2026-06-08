using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Cobalt.OneNotePropertiesX;

public class WireDeserializer
{
	private delegate void ComplexTypeThroughFactoryCallback(IWireDeserializable obj);

	public delegate IWireDeserializable ClassInstanceCreator(int classId);

	public delegate void ListItemCallback();

	public delegate void ObjectDeserializationCallback();

	public delegate void KeyValueCallback();

	private delegate void GetListItemsHandler();

	private int _index;

	private string _serialization;

	private int _cachedLength;

	public string Current => ExpectKeyAndAdvanceToValue();

	public WireDeserializer(string serialization)
	{
		SetSerialization(serialization);
	}

	public WireDeserializer(Stream stream)
	{
		using StreamReader streamReader = new StreamReader(stream);
		SetSerialization(streamReader.ReadToEnd());
	}

	public static void Deserialize<T>(string serialization, out T objectToDeserialize) where T : IWireDeserializable, new()
	{
		WireDeserializer wireDeserializer = new WireDeserializer(serialization);
		objectToDeserialize = wireDeserializer.GetObject<T>();
	}

	public sbyte GetSByte()
	{
		string value = InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToSByte(value, CultureInfo.InvariantCulture);
		}
		catch (ArgumentNullException e)
		{
			throw new InvalidSerializationException(AddIndexDetails("Argument null exception"), e);
		}
		catch (FormatException e2)
		{
			throw new InvalidSerializationException(AddIndexDetails("Invalid format exception"), e2);
		}
		catch (OverflowException e3)
		{
			throw new InvalidSerializationException(AddIndexDetails("Overflow exception"), e3);
		}
	}

	public byte GetByte()
	{
		string value = InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToByte(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException(AddIndexDetails("Invalid format exception"), e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException(AddIndexDetails("Overflow exception"), e2);
		}
	}

	public short GetShort()
	{
		string value = InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToInt16(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException(AddIndexDetails("Invalid format exception"), e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException(AddIndexDetails("Overflow exception"), e2);
		}
	}

	public ushort GetUShort()
	{
		string value = InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToUInt16(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException(AddIndexDetails("Invalid format exception"), e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException(AddIndexDetails("Overflow exception"), e2);
		}
	}

	public int GetInt()
	{
		string value = InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException(AddIndexDetails("Invalid format exception"), e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException(AddIndexDetails("Overflow exception"), e2);
		}
	}

	public uint GetUInt()
	{
		string value = InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException(AddIndexDetails("Invalid format exception"), e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException(AddIndexDetails("Overflow exception"), e2);
		}
	}

	public long GetLong()
	{
		string value = InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToInt64(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException(AddIndexDetails("Invalid format exception"), e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException(AddIndexDetails("Overflow exception"), e2);
		}
	}

	public ulong GetUlong()
	{
		string value = InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException(AddIndexDetails("Invalid format exception"), e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException(AddIndexDetails("Overflow exception"), e2);
		}
	}

	public float GetFloat()
	{
		string value = InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToSingle(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException(AddIndexDetails("Invalid format exception"), e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException(AddIndexDetails("Overflow exception"), e2);
		}
	}

	public double GetDouble()
	{
		string value = InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException(AddIndexDetails("Invalid format exception"), e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException(AddIndexDetails("Overflow exception"), e2);
		}
	}

	public bool GetBoolean()
	{
		string value = InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException(AddIndexDetails("Invalid format exception"), e);
		}
	}

	public long GetEnum()
	{
		string value = InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToInt64(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException(AddIndexDetails("Invalid format exception"), e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException(AddIndexDetails("Overflow exception"), e2);
		}
	}

	public string GetString()
	{
		return InternalGetValueAsSimpleType();
	}

	public T GetObject<T>() where T : IWireDeserializable, new()
	{
		T obj = new T();
		InternalGetValueAsComplexType(delegate
		{
			ref T reference = ref obj;
			WireDeserializer deserializer = this;
			reference.Deserialize(deserializer);
		});
		return obj;
	}

	public IWireDeserializable GetObjectThroughFactory(ClassInstanceCreator creator)
	{
		return InternalGetValueAsComplexTypeWithFactory(creator, delegate(IWireDeserializable objectCreated)
		{
			InternalGetValueAsComplexType(delegate
			{
				objectCreated.Deserialize(this);
			});
		});
	}

	public void GetObjectThroughCallback(ObjectDeserializationCallback handler)
	{
		InternalGetValueAsComplexType(delegate
		{
			handler();
		});
	}

	public void GetList<T>(IList<T> list)
	{
		if (!typeof(T).IsPrimitive && typeof(T) != typeof(string))
		{
			throw new NotSupportedException("List elements are of an unsupported type");
		}
		GetListItems(delegate
		{
			string value = InternalGetValueAsSimpleType();
			T item = (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
			list.Add(item);
		});
	}

	public void GetListOfObjects<T>(IList<T> list) where T : IWireDeserializable, new()
	{
		GetListItems(delegate
		{
			T newValue = new T();
			InternalGetValueAsComplexType(delegate
			{
				ref T reference = ref newValue;
				WireDeserializer deserializer = this;
				reference.Deserialize(deserializer);
			});
			list.Add(newValue);
		});
	}

	public void GetListOfObjectsThroughFactory(IList list, ClassInstanceCreator creator)
	{
		GetListItems(delegate
		{
			IWireDeserializable objectThroughFactory = GetObjectThroughFactory(creator);
			list.Add(objectThroughFactory);
		});
	}

	public void GetListOfObjectsThroughCallback(ListItemCallback handler)
	{
		GetListItems(delegate
		{
			handler();
		});
	}

	public void GetDictionary<TKey, TValue>(IDictionary<TKey, TValue> dictionary)
	{
		TKey newKey = default(TKey);
		TValue newValue = default(TValue);
		GetDictionaryThroughCallback(delegate
		{
			if (!typeof(TKey).IsPrimitive && !(typeof(TKey) == typeof(string)))
			{
				throw new InvalidSerializationException("Dictionary key is of an unsupported type");
			}
			string value = InternalGetValueAsSimpleType();
			try
			{
				newKey = (TKey)Convert.ChangeType(value, typeof(TKey), CultureInfo.InvariantCulture);
			}
			catch (InvalidCastException e)
			{
				throw new InvalidSerializationException("Dictionary key is of an unsupported type", e);
			}
			catch (ArgumentNullException e2)
			{
				throw new InvalidSerializationException(AddIndexDetails("Invalid key"), e2);
			}
			if (!typeof(TValue).IsPrimitive && !(typeof(TValue) == typeof(string)))
			{
				throw new InvalidSerializationException("Dictionary value is of an unsupported type");
			}
			string value2 = InternalGetValueAsSimpleType();
			try
			{
				newValue = (TValue)Convert.ChangeType(value2, typeof(TValue), CultureInfo.InvariantCulture);
			}
			catch (InvalidCastException e3)
			{
				throw new InvalidSerializationException("Dictionary key is of an unsupported type", e3);
			}
			catch (ArgumentNullException e4)
			{
				throw new InvalidSerializationException(AddIndexDetails("Invalid value"), e4);
			}
			KeyValuePair<TKey, TValue> item = new KeyValuePair<TKey, TValue>(newKey, newValue);
			dictionary.Add(item);
		});
	}

	public void GetDictionaryThroughCallback(KeyValueCallback keyValueCallback)
	{
		GetListItems(delegate
		{
			keyValueCallback();
		});
	}

	public WireDeserializerKeysCollection GetKeys()
	{
		return new WireDeserializerKeysCollection(this);
	}

	public string GetNextKey()
	{
		if (MoveNext())
		{
			return Current;
		}
		return null;
	}

	public bool MoveNext()
	{
		checked
		{
			if (_serialization[_index] == '}')
			{
				_index++;
				return false;
			}
			return true;
		}
	}

	private void SetSerialization(string serialization)
	{
		_serialization = serialization;
		_cachedLength = serialization.Length;
	}

	private void MoveToNextElement()
	{
		checked
		{
			if (_index < _cachedLength - 1)
			{
				SkipOverWhitespace();
				if (_serialization[_index] == ',')
				{
					_index++;
				}
				SkipOverWhitespace();
			}
		}
	}

	private bool IsStartNewLevelDelimiter(char c)
	{
		if (c != '{')
		{
			return c == '[';
		}
		return true;
	}

	private bool IsEndNewLevelDelimiter(char c)
	{
		if (c != '}')
		{
			return c == ']';
		}
		return true;
	}

	private bool IsNewLevelDelimiter(char c)
	{
		if (!IsStartNewLevelDelimiter(c))
		{
			return IsEndNewLevelDelimiter(c);
		}
		return true;
	}

	private bool IsValuesSeparator(char c)
	{
		return c == ',';
	}

	private bool IsKeyValueSeparator(char c)
	{
		return c == ':';
	}

	private bool IsWhiteSpace(char c)
	{
		return char.IsWhiteSpace(c);
	}

	private void SkipOverWhitespace()
	{
		checked
		{
			while (IsWhiteSpace(_serialization[_index]))
			{
				_index++;
			}
		}
	}

	private string AddIndexDetails(string expecting)
	{
		string text = _serialization.Substring(_index, Math.Min(10, checked(_cachedLength - _index)));
		return string.Format(CultureInfo.InvariantCulture, "{0} at index {1}, found {2}", new object[3]
		{
			expecting,
			_index,
			string.IsNullOrEmpty(text) ? "nothing" : text
		});
	}

	private string ExpectKeyAndAdvanceToValue()
	{
		SkipOverWhitespace();
		if (_serialization[_index] != '"')
		{
			throw new InvalidSerializationException(AddIndexDetails("Expecting \"") + " (did you forget to retrieve the value?)");
		}
		checked
		{
			int num = _index++;
			try
			{
				while (_serialization[_index] != '"')
				{
					_index++;
				}
			}
			catch (IndexOutOfRangeException e)
			{
				throw new InvalidSerializationException(AddIndexDetails("Index out of range"), e);
			}
			string result = _serialization.Substring(num + 1, _index - num - 1);
			_index++;
			SkipOverWhitespace();
			if (!IsKeyValueSeparator(_serialization[_index]))
			{
				throw new InvalidSerializationException(AddIndexDetails("Expecting : between key and value"));
			}
			_index++;
			SkipOverWhitespace();
			return result;
		}
	}

	private string InternalGetValueAsSimpleType()
	{
		bool flag = _serialization[_index] == '"';
		int index = _index;
		checked
		{
			try
			{
				while (true)
				{
					if (!flag && IsStartNewLevelDelimiter(_serialization[_index]))
					{
						throw new InvalidSerializationException(AddIndexDetails("Not expecting " + _serialization[_index]));
					}
					_index++;
					char c = _serialization[_index];
					if (c == '\\')
					{
						_index++;
						continue;
					}
					if (flag && c == '"')
					{
						_index++;
						break;
					}
					if (flag || (!IsValuesSeparator(c) && !IsEndNewLevelDelimiter(c)))
					{
						continue;
					}
					break;
				}
			}
			catch (IndexOutOfRangeException e)
			{
				throw new InvalidSerializationException(AddIndexDetails("Index out of range"), e);
			}
			string text = _serialization.Substring(index, _index - index);
			string result = (flag ? DecodeString(text) : ((text.ToUpperInvariant().CompareTo("NULL") != 0) ? text : null));
			MoveToNextElement();
			return result;
		}
	}

	private void InternalGetValueAsComplexType(ObjectDeserializationCallback handler)
	{
		checked
		{
			try
			{
				SkipOverWhitespace();
				if (_serialization[_index] != '{')
				{
					if (_serialization.Substring(_index, 4).ToUpperInvariant().CompareTo("NULL") != 0)
					{
						throw new InvalidSerializationException(AddIndexDetails("Expecting { or null during object deserialization"));
					}
					_index += 4;
				}
				else
				{
					_index++;
					SkipOverWhitespace();
					handler();
				}
				MoveToNextElement();
			}
			catch (ArgumentOutOfRangeException e)
			{
				throw new InvalidSerializationException(AddIndexDetails("Serialization is not long enough"), e);
			}
			catch (IndexOutOfRangeException e2)
			{
				throw new InvalidSerializationException(AddIndexDetails("Index out of range"), e2);
			}
		}
	}

	private string DecodeString(string deserValue)
	{
		checked
		{
			try
			{
				int num = deserValue.Length - 1;
				char[] array = new char[num];
				int num2 = 1;
				int num3 = 0;
				while (num2 < num)
				{
					if (deserValue[num2] == '\\')
					{
						switch (deserValue[num2 + 1])
						{
						case '"':
						case '/':
						case '\\':
							array[num3] = deserValue[num2 + 1];
							num2++;
							break;
						case 'u':
						{
							char c = Convert.ToChar(int.Parse(deserValue.Substring(num2 + 2, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture));
							array[num3] = c;
							num2 += 5;
							break;
						}
						case 'b':
							array[num3] = '\b';
							num2++;
							break;
						case 'f':
							array[num3] = '\f';
							num2++;
							break;
						case 'n':
							array[num3] = '\n';
							num2++;
							break;
						case 'r':
							array[num3] = '\r';
							num2++;
							break;
						case 't':
							array[num3] = '\t';
							num2++;
							break;
						default:
							throw new InvalidSerializationException(AddIndexDetails("Encountered unexpected encoded character"));
						}
					}
					else
					{
						array[num3] = deserValue[num2];
					}
					num2++;
					num3++;
				}
				return new string(array, 0, num3);
			}
			catch (OverflowException e)
			{
				throw new InvalidSerializationException(string.Format(CultureInfo.InvariantCulture, "Overflow exception decoding {0}", new object[1] { deserValue }), e);
			}
		}
	}

	private IWireDeserializable InternalGetValueAsComplexTypeWithFactory(ClassInstanceCreator creator, ComplexTypeThroughFactoryCallback handler)
	{
		checked
		{
			try
			{
				SkipOverWhitespace();
				IWireDeserializable wireDeserializable = null;
				if (_serialization[_index] != '[')
				{
					if (_serialization.Substring(_index, 4).ToUpperInvariant().CompareTo("NULL") != 0)
					{
						throw new InvalidSerializationException(AddIndexDetails("Expecting [ or null during 'object with inheritance' deserialization"));
					}
					_index += 4;
				}
				else
				{
					_index++;
					SkipOverWhitespace();
					int classId = GetInt();
					wireDeserializable = creator(classId);
					handler(wireDeserializable);
					_index++;
				}
				MoveToNextElement();
				return wireDeserializable;
			}
			catch (ArgumentOutOfRangeException e)
			{
				throw new InvalidSerializationException(AddIndexDetails("Serialization is not long enough"), e);
			}
			catch (IndexOutOfRangeException e2)
			{
				throw new InvalidSerializationException(AddIndexDetails("Index out of range"), e2);
			}
		}
	}

	private void GetListItems(GetListItemsHandler handlerForEachItem)
	{
		checked
		{
			try
			{
				SkipOverWhitespace();
				if (_serialization[_index] != '[')
				{
					if (_serialization.Substring(_index, 4).ToUpperInvariant().CompareTo("NULL") != 0)
					{
						throw new InvalidSerializationException(AddIndexDetails("Execting [ or null during list deserialization"));
					}
					_index += 4;
				}
				else
				{
					_index++;
					SkipOverWhitespace();
					while (_serialization[_index] != ']')
					{
						handlerForEachItem();
						MoveToNextElement();
					}
					_index++;
				}
				MoveToNextElement();
			}
			catch (ArgumentOutOfRangeException e)
			{
				throw new InvalidSerializationException(AddIndexDetails("Serialization is not long enough"), e);
			}
			catch (IndexOutOfRangeException e2)
			{
				throw new InvalidSerializationException(AddIndexDetails("Index out of range"), e2);
			}
		}
	}
}
