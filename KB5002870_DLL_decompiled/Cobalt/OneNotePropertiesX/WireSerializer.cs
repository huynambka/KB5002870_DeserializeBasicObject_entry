using System;
using System.Collections;
using System.Globalization;
using System.Text;

namespace Cobalt.OneNotePropertiesX;

public class WireSerializer
{
	public delegate void SerializationCallback();

	private struct LevelInfo
	{
		public bool wasFirstElement;

		public bool wasWritingKey;
	}

	private const string _hexForEncoding = "0123456789ABCDEF";

	private const int _initialCapacity = 10240;

	private StringBuilder _serialization;

	private bool _isFirstElementAtCurrentLevel = true;

	protected bool _willWriteKey = true;

	private static readonly ushort[] ScriptCharMap = new ushort[96]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		1, 0, 0, 2, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 3, 0, 0, 4, 5, 6,
		7, 8, 0, 9, 0, 0, 0, 10, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		11, 0, 12, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 13, 0, 0, 0
	};

	public string Serialization => _serialization.ToString();

	public WireSerializer()
	{
		_serialization = new StringBuilder(10240);
	}

	public static string Serialize(object obj)
	{
		if (obj == null)
		{
			return "";
		}
		WireSerializer wireSerializer = new WireSerializer();
		wireSerializer._willWriteKey = false;
		wireSerializer.AddValueFromType("", obj, addAsInheritedObject: false);
		return wireSerializer.Serialization;
	}

	public void AddValue(string key, sbyte value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, byte value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, short value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, ushort value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, int value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, uint value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, long value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, ulong value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, float value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, double value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, bool value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture).ToLower(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, Enum value)
	{
		AddValue(key, Convert.ToInt64(value, CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, string value)
	{
		string encodedString;
		if (value == null)
		{
			InternalAddValue(key, null);
		}
		else if (EncodeString(value, out encodedString))
		{
			InternalAddValue(key, "\"" + encodedString + "\"");
		}
		else
		{
			InternalAddValue(key, "\"" + value + "\"");
		}
	}

	public void AddValue(string key, IWireSerializable objectToSerialize)
	{
		AddValue(key, objectToSerialize, addAsInheritedObject: false);
	}

	public void AddInheritedObject(string key, IWireSerializable objectToSerialize)
	{
		AddValue(key, objectToSerialize, addAsInheritedObject: true);
	}

	public void AddObjectThroughCallback(string key, SerializationCallback handler)
	{
		InternalAddThroughDelegate(key, isList: false, handler);
	}

	public void AddValue(string key, IEnumerable list)
	{
		AddValue(key, list, addAsInheritedObjects: false);
	}

	public void AddInheritedObjects(string key, IList list)
	{
		AddValue(key, list, addAsInheritedObjects: true);
	}

	public void AddListThroughCallback(string key, SerializationCallback handler)
	{
		InternalAddThroughDelegate(key, isList: true, handler);
	}

	public void AddValue(string key, IDictionary dictionary)
	{
		AddValue(key, dictionary, addAsInheritedObject: false);
	}

	public void AddInheritedObjects(string key, IDictionary dictionary)
	{
		AddValue(key, dictionary, addAsInheritedObject: true);
	}

	private void AddValue(string key, IWireSerializable objectToSerialize, bool addAsInheritedObject)
	{
		if (objectToSerialize == null)
		{
			InternalAddValue(key, null);
			return;
		}
		PreAddValue();
		IIdentifiableClass identifiableClass = null;
		if (addAsInheritedObject)
		{
			identifiableClass = objectToSerialize as IIdentifiableClass;
			if (identifiableClass == null)
			{
				throw new ArgumentException("Object should implement IIdentifiableClass");
			}
		}
		if (identifiableClass != null)
		{
			AddKeyValuePair(key, "[");
			LevelInfo oldLevel = StartNewLevel(startingCollection: true);
			InternalAddValue("", identifiableClass.GetClassId().ToString(CultureInfo.InvariantCulture));
			InternalAddValue("", "{");
			LevelInfo oldLevel2 = StartNewLevel(startingCollection: false);
			objectToSerialize.Serialize(this);
			EndNewLevel(oldLevel2);
			_serialization.Append("}");
			EndNewLevel(oldLevel);
			_serialization.Append("]");
		}
		else
		{
			AddKeyValuePair(key, "{");
			LevelInfo oldLevel3 = StartNewLevel(startingCollection: false);
			objectToSerialize.Serialize(this);
			EndNewLevel(oldLevel3);
			_serialization.Append("}");
		}
		PostAddValue();
	}

	private void AddValue(string key, IEnumerable list, bool addAsInheritedObjects)
	{
		PreAddValue();
		AddKeyValuePair(key, "[");
		if (list != null)
		{
			LevelInfo oldLevel = StartNewLevel(startingCollection: true);
			foreach (object item in list)
			{
				AddValueFromType("", item, addAsInheritedObjects);
			}
			EndNewLevel(oldLevel);
		}
		_serialization.Append("]");
		PostAddValue();
	}

	private void AddValue(string key, IDictionary dictionary, bool addAsInheritedObject)
	{
		InternalAddThroughDelegate(key, isList: true, delegate
		{
			if (dictionary != null)
			{
				foreach (object key2 in dictionary.Keys)
				{
					AddValueFromType("", key2, addAsInheritedObject);
					AddValueFromType("", dictionary[key2], addAsInheritedObject);
				}
			}
		});
	}

	private void InternalAddThroughDelegate(string key, bool isList, SerializationCallback handler)
	{
		PreAddValue();
		AddKeyValuePair(key, isList ? "[" : "{");
		LevelInfo oldLevel = StartNewLevel(isList);
		handler();
		EndNewLevel(oldLevel);
		_serialization.Append(isList ? "]" : "}");
		PostAddValue();
	}

	protected void AddValueFromType(string key, object value, bool addAsInheritedObject)
	{
		if (value == null)
		{
			InternalAddValue("", null);
		}
		else if (value.GetType().Equals(typeof(sbyte)))
		{
			AddValue("", Convert.ToSByte(value, CultureInfo.InvariantCulture));
		}
		else if (value.GetType().Equals(typeof(byte)))
		{
			AddValue("", Convert.ToByte(value, CultureInfo.InvariantCulture));
		}
		else if (value.GetType().Equals(typeof(short)))
		{
			AddValue("", Convert.ToInt16(value, CultureInfo.InvariantCulture));
		}
		else if (value.GetType().Equals(typeof(ushort)))
		{
			AddValue("", Convert.ToUInt16(value, CultureInfo.InvariantCulture));
		}
		else if (value.GetType().Equals(typeof(int)))
		{
			AddValue("", Convert.ToInt32(value, CultureInfo.InvariantCulture));
		}
		else if (value.GetType().Equals(typeof(uint)))
		{
			AddValue("", Convert.ToUInt32(value, CultureInfo.InvariantCulture));
		}
		else if (value.GetType().Equals(typeof(long)) || value.GetType().Equals(typeof(Enum)))
		{
			AddValue("", Convert.ToInt64(value, CultureInfo.InvariantCulture));
		}
		else if (value.GetType().Equals(typeof(ulong)))
		{
			AddValue("", Convert.ToUInt64(value, CultureInfo.InvariantCulture));
		}
		else if (value.GetType().Equals(typeof(float)))
		{
			AddValue("", Convert.ToSingle(value, CultureInfo.InvariantCulture));
		}
		else if (value.GetType().Equals(typeof(double)))
		{
			AddValue("", Convert.ToDouble(value, CultureInfo.InvariantCulture));
		}
		else if (value.GetType().Equals(typeof(bool)))
		{
			AddValue("", Convert.ToBoolean(value, CultureInfo.InvariantCulture));
		}
		else if (value.GetType().Equals(typeof(string)))
		{
			AddValue("", Convert.ToString(value, CultureInfo.InvariantCulture));
		}
		else if (value is IWireSerializable objectToSerialize)
		{
			AddValue("", objectToSerialize, addAsInheritedObject);
		}
		else if (value is IDictionary dictionary)
		{
			AddValue("", dictionary);
		}
		else if (value is IEnumerable list)
		{
			AddValue("", list, addAsInheritedObject);
		}
	}

	private void InternalAddValue(string key, string value)
	{
		PreAddValue();
		AddKeyValuePair(key, value);
		PostAddValue();
	}

	private void AddKeyValuePair(string key, string value)
	{
		if (value == null)
		{
			value = "null";
		}
		if (!_willWriteKey)
		{
			_serialization.Append(value);
		}
		else
		{
			_serialization.Append("\"" + key + "\":" + value);
		}
	}

	private void PreAddValue()
	{
		if (!_isFirstElementAtCurrentLevel)
		{
			_serialization.Append(",");
		}
	}

	private void PostAddValue()
	{
		_isFirstElementAtCurrentLevel = false;
	}

	private LevelInfo StartNewLevel(bool startingCollection)
	{
		LevelInfo result = default(LevelInfo);
		result.wasFirstElement = _isFirstElementAtCurrentLevel;
		result.wasWritingKey = _willWriteKey;
		_isFirstElementAtCurrentLevel = true;
		_willWriteKey = !startingCollection;
		return result;
	}

	private void EndNewLevel(LevelInfo oldLevel)
	{
		_isFirstElementAtCurrentLevel = oldLevel.wasFirstElement;
		_willWriteKey = oldLevel.wasWritingKey;
	}

	private bool EncodeString(string str, out string encodedString)
	{
		int length = str.Length;
		int num = length;
		checked
		{
			for (int i = 0; i < length; i++)
			{
				char c = str[i];
				if (CharNeedsUnicodeEscaping(c))
				{
					num += 5;
				}
				else if (c == '\\' || c == '"')
				{
					num++;
				}
			}
			if (num != length)
			{
				char[] array = new char[num];
				int num2 = length - 1;
				int num3 = num - 1;
				while (num2 >= 0)
				{
					char c2 = str[num2];
					if (CharNeedsUnicodeEscaping(c2))
					{
						array[num3 - 5] = '\\';
						array[num3 - 4] = 'u';
						array[num3 - 3] = "0123456789ABCDEF"[(c2 & 0xF000) >> 12];
						array[num3 - 2] = "0123456789ABCDEF"[(c2 & 0xF00) >> 8];
						array[num3 - 1] = "0123456789ABCDEF"[(c2 & 0xF0) >> 4];
						array[num3] = "0123456789ABCDEF"[c2 & 0xF];
						num3 -= 6;
					}
					else if (c2 == '\\' || c2 == '"')
					{
						array[num3 - 1] = '\\';
						array[num3] = c2;
						num3 -= 2;
					}
					else
					{
						array[num3--] = c2;
					}
					num2--;
				}
				encodedString = new string(array);
				return true;
			}
			encodedString = null;
			return false;
		}
	}

	private bool CharNeedsUnicodeEscaping(char ch)
	{
		if (ch < ' ' || (ch >= '\ud800' && (ch <= '\udfff' || ch >= '\ufffe')) || (ch < '_' && ScriptCharMap[(uint)ch] != 0))
		{
			return true;
		}
		return false;
	}
}
