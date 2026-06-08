using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace Microsoft.Office.InfoPath.Server.Serialization;

internal sealed class EnhancedBinaryWriter : BinaryWriter
{
	internal delegate void ItemWriterDelegate<ValueT>(EnhancedBinaryWriter writer, ValueT value);

	private VersionTable _versionTable;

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

	internal EnhancedBinaryWriter(Stream output)
		: base(output)
	{
	}

	internal EnhancedBinaryWriter(Stream output, Encoding encoding)
		: base(output, encoding)
	{
	}

	[Conditional("DEBUG")]
	internal void WriteStartTag(string s)
	{
	}

	[Conditional("DEBUG")]
	internal void WriteEndTag(string s)
	{
	}

	internal void WriteCompressedInt(int i)
	{
		Write7BitEncodedInt(i);
	}

	internal void WriteStringOrNull(string s)
	{
		Write(s != null);
		if (s != null)
		{
			Write(s);
		}
	}

	internal void WriteIntOrNull(int? i)
	{
		Write(i.HasValue);
		if (i.HasValue)
		{
			WriteCompressedInt(i.Value);
		}
	}

	internal void WriteBooleanOrNull(bool? i)
	{
		Write(i.HasValue);
		if (i.HasValue)
		{
			Write(i.Value);
		}
	}

	internal void Write(Guid value)
	{
		byte[] array = value.ToByteArray();
		Write(array, 0, array.Length);
	}

	internal void Write(IBinarySerializable o)
	{
		o.Serialize(this);
	}

	internal static void ItemWriterDelegateForIBinarySerializable<ValueT>(EnhancedBinaryWriter writer, ValueT value) where ValueT : IBinarySerializable
	{
		writer.Write(value);
	}

	internal static void ItemWriterDelegateForString(EnhancedBinaryWriter writer, string value)
	{
		writer.Write(value);
	}

	internal static void ItemWriterDelegateForInt(EnhancedBinaryWriter writer, int value)
	{
		writer.Write(value);
	}

	internal void WriteObjectList<ValueT>(List<ValueT> list, ItemWriterDelegate<ValueT> writeItem)
	{
		Write7BitEncodedInt(list.Count);
		foreach (ValueT item in list)
		{
			writeItem(this, item);
		}
	}

	internal void WriteObjectList<ValueT>(List<ValueT> list) where ValueT : IBinarySerializable
	{
		WriteObjectList(list, ItemWriterDelegateForIBinarySerializable);
	}

	internal void WriteObjectArray<ValueT>(ValueT[] array, ItemWriterDelegate<ValueT> writeItem)
	{
		Write7BitEncodedInt(array.Length);
		foreach (ValueT value in array)
		{
			writeItem(this, value);
		}
	}

	internal void WriteObjectArray<ValueT>(ValueT[] array) where ValueT : IBinarySerializable
	{
		WriteObjectArray(array, ItemWriterDelegateForIBinarySerializable);
	}

	internal void WriteObjectMap<KeyT, ValueT>(Dictionary<KeyT, ValueT> map, ItemWriterDelegate<KeyT> writeKey, ItemWriterDelegate<ValueT> writeValue)
	{
		Write7BitEncodedInt(map.Count);
		foreach (KeyValuePair<KeyT, ValueT> item in map)
		{
			writeKey(this, item.Key);
			writeValue(this, item.Value);
		}
	}

	internal void WriteObjectMap<KeyT, ValueT>(Dictionary<KeyT, ValueT> map, ItemWriterDelegate<KeyT> writeKey) where ValueT : IBinarySerializable
	{
		WriteObjectMap(map, writeKey, ItemWriterDelegateForIBinarySerializable);
	}

	internal void WriteObjectMap<KeyT, ValueT>(Dictionary<KeyT, ValueT> map) where KeyT : IBinarySerializable where ValueT : IBinarySerializable
	{
		WriteObjectMap(map, ItemWriterDelegateForIBinarySerializable, ItemWriterDelegateForIBinarySerializable);
	}

	internal void WriteList(List<int> list)
	{
		WriteObjectList(list, ItemWriterDelegateForInt);
	}

	internal void WriteList(List<string> list)
	{
		WriteObjectList(list, ItemWriterDelegateForString);
	}

	internal void WriteArray(int[] array)
	{
		WriteObjectArray(array, ItemWriterDelegateForInt);
	}

	internal void WriteArray(string[] array)
	{
		WriteObjectArray(array, ItemWriterDelegateForString);
	}

	internal void WriteArray(byte[] buffer, int actualLength)
	{
		Write7BitEncodedInt(actualLength);
		Write(buffer, 0, actualLength);
	}

	internal void WriteBitArray(BitArray array)
	{
		Write(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			Write(array[i]);
		}
	}

	internal void WriteMap(Dictionary<string, string> map)
	{
		WriteObjectMap(map, ItemWriterDelegateForString, ItemWriterDelegateForString);
	}

	internal void WriteObjectMap<ValueT>(Dictionary<string, ValueT> map) where ValueT : IBinarySerializable
	{
		WriteObjectMap(map, ItemWriterDelegateForString);
	}

	internal void WriteObjectMap<ValueT>(Dictionary<int, ValueT> map) where ValueT : IBinarySerializable
	{
		WriteObjectMap(map, ItemWriterDelegateForInt);
	}

	internal void WriteSerializable(object o)
	{
		Write(o != null);
		if (o != null)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using MemoryStream memoryStream = new MemoryStream();
			binaryFormatter.Serialize(memoryStream, o);
			int num = (int)memoryStream.Length;
			Write7BitEncodedInt(num);
			Write(memoryStream.GetBuffer(), 0, num);
		}
	}
}
