using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.InfoPath.Server.Serialization;

internal sealed class EnhancedBinaryReader : BinaryReader
{
	internal delegate void ItemReaderDelegate<ValueT>(EnhancedBinaryReader reader, out ValueT newValue);

	private VersionTable _versionTable;

	private static readonly SafeSerialization.ExplicitReferenceSerializationBinder<object> serializationBinder = new SafeSerialization.ExplicitReferenceSerializationBinder<object>("EnhancedBinaryReader Deserialization", new Type[3]
	{
		typeof(HybridDictionary),
		typeof(ConverterLog),
		typeof(List<string>)
	});

	internal VersionTable VersionTable
	{
		get
		{
			return _versionTable;
		}
		set
		{
			_versionTable = value;
		}
	}

	internal EnhancedBinaryReader(Stream input)
		: base(input)
	{
	}

	internal EnhancedBinaryReader(Stream input, Encoding encoding)
		: base(input, encoding)
	{
	}

	[Conditional("DEBUG")]
	internal void ReadStartTag(string s)
	{
	}

	[Conditional("DEBUG")]
	internal void ReadEndTag(string s)
	{
	}

	internal int ReadCompressedInt()
	{
		return Read7BitEncodedInt();
	}

	internal string ReadStringOrNull()
	{
		string result = null;
		if (ReadBoolean())
		{
			result = ReadString();
		}
		return result;
	}

	internal int? ReadIntOrNull()
	{
		if (ReadBoolean())
		{
			return ReadCompressedInt();
		}
		return null;
	}

	internal bool? ReadBooleanOrNull()
	{
		if (ReadBoolean())
		{
			return ReadBoolean();
		}
		return null;
	}

	internal Guid ReadGuid()
	{
		byte[] array = new byte[16];
		Read(array, 0, array.Length);
		return new Guid(array);
	}

	internal static void ItemReaderDelegateForIBinaryDeserializable<ValueT>(EnhancedBinaryReader reader, out ValueT value) where ValueT : IBinarySerializable, IBinaryDeserializable, new()
	{
		value = new ValueT();
		value.Deserialize(reader);
	}

	internal static void ItemReaderDelegateForString(EnhancedBinaryReader reader, out string newValue)
	{
		newValue = reader.ReadString();
	}

	internal static void ItemReaderDelegateForInt(EnhancedBinaryReader reader, out int newValue)
	{
		newValue = reader.ReadInt32();
	}

	internal void ReadObjectList<ValueT>(List<ValueT> list, ItemReaderDelegate<ValueT> readItem)
	{
		int num = (list.Capacity = Read7BitEncodedInt());
		for (int i = 0; i < num; i++)
		{
			readItem(this, out var newValue);
			list.Add(newValue);
		}
	}

	internal void ReadObjectList<ValueT>(List<ValueT> list) where ValueT : IBinaryDeserializable, new()
	{
		ReadObjectList(list, ItemReaderDelegateForIBinaryDeserializable);
	}

	internal ValueT[] ReadObjectArray<ValueT>(ItemReaderDelegate<ValueT> readItem)
	{
		int num = Read7BitEncodedInt();
		ValueT[] array = new ValueT[num];
		for (int i = 0; i < num; i++)
		{
			readItem(this, out var newValue);
			array[i] = newValue;
		}
		return array;
	}

	internal void ReadObjectMap<KeyT, ValueT>(Dictionary<KeyT, ValueT> map, ItemReaderDelegate<KeyT> readKey, ItemReaderDelegate<ValueT> readValue)
	{
		int num = Read7BitEncodedInt();
		for (int i = 0; i < num; i++)
		{
			readKey(this, out var newValue);
			readValue(this, out var newValue2);
			map.Add(newValue, newValue2);
		}
	}

	internal void ReadList(List<int> list)
	{
		ReadObjectList(list, ItemReaderDelegateForInt);
	}

	internal void ReadList(List<string> list)
	{
		ReadObjectList(list, ItemReaderDelegateForString);
	}

	internal int[] ReadIntArray()
	{
		return ReadObjectArray<int>(ItemReaderDelegateForInt);
	}

	internal string[] ReadStringArray()
	{
		return ReadObjectArray<string>(ItemReaderDelegateForString);
	}

	internal byte[] ReadByteArray()
	{
		int num = Read7BitEncodedInt();
		byte[] array = new byte[num];
		Read(array, 0, num);
		return array;
	}

	internal BitArray ReadBitArray()
	{
		int length = ReadInt32();
		BitArray bitArray = new BitArray(length);
		for (int i = 0; i < bitArray.Length; i++)
		{
			bitArray[i] = ReadBoolean();
		}
		return bitArray;
	}

	internal void ReadMap(Dictionary<string, string> map)
	{
		ReadObjectMap(map, ItemReaderDelegateForString, ItemReaderDelegateForString);
	}

	internal void ReadObjectMap<ValueT>(Dictionary<int, ValueT> map) where ValueT : IBinaryDeserializable, new()
	{
		ReadObjectMap(map, ItemReaderDelegateForInt, ItemReaderDelegateForIBinaryDeserializable);
	}

	internal void ReadObjectMap<ValueT>(Dictionary<string, ValueT> map) where ValueT : IBinaryDeserializable, new()
	{
		ReadObjectMap(map, ItemReaderDelegateForString, ItemReaderDelegateForIBinaryDeserializable);
	}

	internal void ReadObjectMap<ValueT>(Dictionary<string, ValueT> map, ItemReaderDelegate<ValueT> readValue) where ValueT : IBinarySerializable
	{
		ReadObjectMap(map, ItemReaderDelegateForString, readValue);
	}

	internal void ReadObjectMap<ValueT>(Dictionary<int, ValueT> map, ItemReaderDelegate<ValueT> readValue) where ValueT : IBinarySerializable
	{
		ReadObjectMap(map, ItemReaderDelegateForInt, readValue);
	}

	internal object ReadSerializable()
	{
		object result = null;
		if (ReadBoolean())
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Binder = serializationBinder;
			int num = Read7BitEncodedInt();
			byte[] buffer = new byte[num];
			Read(buffer, 0, num);
			using MemoryStream serializationStream = new MemoryStream(buffer);
			result = binaryFormatter.Deserialize(serializationStream);
		}
		return result;
	}
}
