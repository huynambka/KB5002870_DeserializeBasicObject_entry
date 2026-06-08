using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPObjectStateFormatter : IFormatter
{
	private sealed class SerializerBinaryReader : BinaryReader
	{
		public SerializerBinaryReader(Stream stream)
			: base(stream)
		{
		}

		public int ReadEncodedInt32()
		{
			return Read7BitEncodedInt();
		}
	}

	private sealed class SerializerBinaryWriter : BinaryWriter
	{
		public SerializerBinaryWriter(Stream stream)
			: base(stream)
		{
		}

		public void WriteEncoded(int value)
		{
			Write7BitEncodedInt(value);
		}
	}

	private const byte Token_Int16 = 1;

	private const byte Token_Int32 = 2;

	private const byte Token_Byte = 3;

	private const byte Token_Char = 4;

	private const byte Token_String = 5;

	private const byte Token_DateTime = 6;

	private const byte Token_Double = 7;

	private const byte Token_Single = 8;

	private const byte Token_Color = 9;

	private const byte Token_KnownColor = 10;

	private const byte Token_IntEnum = 11;

	private const byte Token_EmptyColor = 12;

	private const byte Token_Pair = 15;

	private const byte Token_Triplet = 16;

	private const byte Token_Array = 20;

	private const byte Token_StringArray = 21;

	private const byte Token_ArrayList = 22;

	private const byte Token_Hashtable = 23;

	private const byte Token_HybridDictionary = 24;

	private const byte Token_Type = 25;

	private const byte Token_Unit = 27;

	private const byte Token_EmptyUnit = 28;

	private const byte Token_IndexedStringAdd = 30;

	private const byte Token_IndexedString = 31;

	private const byte Token_StringFormatted = 40;

	private const byte Token_TypeRefAdd = 41;

	private const byte Token_TypeRefAddSystemWeb = 42;

	private const byte Token_TypeRef = 43;

	private const byte Token_BinarySerialized = 50;

	private const byte Token_SparseArray = 60;

	private const byte Token_Null = 100;

	private const byte Token_EmptyString = 101;

	private const byte Token_ZeroInt32 = 102;

	private const byte Token_True = 103;

	private const byte Token_False = 104;

	private const byte Marker_Format = byte.MaxValue;

	private const byte Marker_Version_1 = 1;

	private const int StringTableSize = 255;

	internal static readonly Assembly SystemWebAssembly = typeof(HttpContext).Assembly;

	private static readonly Type[] KnownTypes = new Type[4]
	{
		typeof(object),
		typeof(int),
		typeof(string),
		typeof(bool)
	};

	private static readonly Stack _streams = new Stack();

	private IDictionary _typeTable;

	private IDictionary _stringTable;

	private IList _typeList;

	private int _stringTableCount;

	private string[] _stringList;

	private bool _throwOnErrorDeserializing;

	private SerializationBinder _serializationBinder;

	public SerializationBinder Binder
	{
		get
		{
			return _serializationBinder;
		}
		set
		{
			_serializationBinder = value;
		}
	}

	StreamingContext IFormatter.Context
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	ISurrogateSelector IFormatter.SurrogateSelector
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public SPObjectStateFormatter()
		: this(throwOnErrorDeserializing: true)
	{
	}

	internal SPObjectStateFormatter(bool throwOnErrorDeserializing)
	{
		_throwOnErrorDeserializing = throwOnErrorDeserializing;
	}

	private void AddDeserializationStringReference(string s)
	{
		if (_stringTableCount == 255)
		{
			_stringTableCount = 0;
		}
		_stringList[_stringTableCount] = s;
		_stringTableCount++;
	}

	private void AddDeserializationTypeReference(Type type)
	{
		_typeList.Add(type);
	}

	private void AddSerializationStringReference(string s)
	{
		if (_stringTableCount == 255)
		{
			_stringTableCount = 0;
		}
		string text = _stringList[_stringTableCount];
		if (text != null)
		{
			_stringTable.Remove(text);
		}
		_stringTable[s] = _stringTableCount;
		_stringList[_stringTableCount] = s;
		_stringTableCount++;
	}

	private void AddSerializationTypeReference(Type type)
	{
		int count = _typeTable.Count;
		_typeTable[type] = count;
	}

	public object Deserialize(Stream inputStream)
	{
		if (inputStream == null)
		{
			throw new ArgumentNullException("inputStream");
		}
		Exception innerException = null;
		InitializeDeserializer();
		SerializerBinaryReader serializerBinaryReader = new SerializerBinaryReader(inputStream);
		try
		{
			byte b = serializerBinaryReader.ReadByte();
			if (b == byte.MaxValue)
			{
				byte b2 = serializerBinaryReader.ReadByte();
				if (b2 == 1)
				{
					return DeserializeValue(serializerBinaryReader);
				}
			}
		}
		catch (Exception ex)
		{
			innerException = ex;
		}
		throw new ArgumentException(WebPartPageResource.GetString("InvalidSerializedData"), innerException);
	}

	public object Deserialize(string inputString)
	{
		if (string.IsNullOrEmpty(inputString))
		{
			throw new ArgumentNullException("inputString");
		}
		byte[] array = Convert.FromBase64String(inputString);
		int count = array.Length;
		object obj = null;
		MemoryStream memoryStream = GetMemoryStream();
		try
		{
			memoryStream.Write(array, 0, count);
			memoryStream.Position = 0L;
			return Deserialize(memoryStream);
		}
		finally
		{
			ReleaseMemoryStream(memoryStream);
		}
	}

	private IndexedString DeserializeIndexedString(SerializerBinaryReader reader, byte token)
	{
		if (token == 31)
		{
			int num = reader.ReadByte();
			return new IndexedString(_stringList[num]);
		}
		string s = reader.ReadString();
		AddDeserializationStringReference(s);
		return new IndexedString(s);
	}

	private Type DeserializeType(SerializerBinaryReader reader)
	{
		byte b = reader.ReadByte();
		if (b == 43)
		{
			int index = reader.ReadEncodedInt32();
			return (Type)_typeList[index];
		}
		string typeName = reader.ReadString();
		Type type = null;
		try
		{
			SerializationBinder binder = Binder;
			type = ((b != 42) ? binder.BindToType(null, typeName) : binder.BindToType(SystemWebAssembly.FullName, typeName));
		}
		catch (Exception ex)
		{
			if (_throwOnErrorDeserializing)
			{
				throw;
			}
			ULS.SendTraceTag(3981579u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Failed to deserialize type. {0}", ex.ToString());
		}
		AddDeserializationTypeReference(type);
		return type;
	}

	private object DeserializeValue(SerializerBinaryReader reader)
	{
		byte b = reader.ReadByte();
		switch (b)
		{
		case 100:
			return null;
		case 101:
			return string.Empty;
		case 5:
			return reader.ReadString();
		case 102:
			return 0;
		case 2:
			return reader.ReadEncodedInt32();
		case 15:
			return new Pair(DeserializeValue(reader), DeserializeValue(reader));
		case 16:
			return new Triplet(DeserializeValue(reader), DeserializeValue(reader), DeserializeValue(reader));
		case 30:
		case 31:
			return DeserializeIndexedString(reader, b);
		case 22:
		{
			int num6 = reader.ReadEncodedInt32();
			ArrayList arrayList = new ArrayList(num6);
			for (int k = 0; k < num6; k++)
			{
				arrayList.Add(DeserializeValue(reader));
			}
			return arrayList;
		}
		case 103:
			return true;
		case 104:
			return false;
		case 3:
			return reader.ReadByte();
		case 4:
			return reader.ReadChar();
		case 6:
			return DateTime.FromBinary(reader.ReadInt64());
		case 7:
			return reader.ReadDouble();
		case 1:
			return reader.ReadInt16();
		case 8:
			return reader.ReadSingle();
		case 23:
		case 24:
		{
			int num8 = reader.ReadEncodedInt32();
			IDictionary dictionary = ((b != 23) ? ((IDictionary)new HybridDictionary(num8)) : ((IDictionary)new Hashtable(num8)));
			for (int m = 0; m < num8; m++)
			{
				dictionary.Add(DeserializeValue(reader), DeserializeValue(reader));
			}
			return dictionary;
		}
		case 25:
			return DeserializeType(reader);
		case 21:
		{
			int num7 = reader.ReadEncodedInt32();
			string[] array3 = new string[num7];
			for (int l = 0; l < num7; l++)
			{
				array3[l] = reader.ReadString();
			}
			return array3;
		}
		case 20:
		{
			Type elementType2 = DeserializeType(reader);
			int num5 = reader.ReadEncodedInt32();
			Array array2 = Array.CreateInstance(elementType2, num5);
			for (int j = 0; j < num5; j++)
			{
				array2.SetValue(DeserializeValue(reader), j);
			}
			return array2;
		}
		case 11:
		{
			Type enumType = DeserializeType(reader);
			int value = reader.ReadEncodedInt32();
			return Enum.ToObject(enumType, value);
		}
		case 9:
			return Color.FromArgb(reader.ReadInt32());
		case 12:
			return Color.Empty;
		case 10:
			return Color.FromKnownColor((KnownColor)reader.ReadEncodedInt32());
		case 27:
			return new Unit(reader.ReadDouble(), (UnitType)reader.ReadInt32());
		case 28:
			return Unit.Empty;
		case 60:
		{
			Type elementType = DeserializeType(reader);
			int num2 = reader.ReadEncodedInt32();
			int num3 = reader.ReadEncodedInt32();
			if (num3 > num2)
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("InvalidSerializedData"));
			}
			Array array = Array.CreateInstance(elementType, num2);
			for (int i = 0; i < num3; i++)
			{
				int num4 = reader.ReadEncodedInt32();
				if (num4 >= num2 || num4 < 0)
				{
					throw new InvalidOperationException(WebPartPageResource.GetString("InvalidSerializedData"));
				}
				array.SetValue(DeserializeValue(reader), num4);
			}
			return array;
		}
		case 40:
		{
			object result2 = null;
			Type type = DeserializeType(reader);
			string text = reader.ReadString();
			if (type != null)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(type);
				try
				{
					result2 = converter.ConvertFromInvariantString(text);
				}
				catch (Exception ex2)
				{
					if (_throwOnErrorDeserializing)
					{
						throw;
					}
					ULS.SendTraceTag(3981580u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Failed to deserialize TypeConverted value. {0}", ex2.ToString());
				}
			}
			return result2;
		}
		case 50:
		{
			int num = reader.ReadEncodedInt32();
			byte[] buffer = new byte[num];
			if (num != 0)
			{
				reader.Read(buffer, 0, num);
			}
			object result = null;
			MemoryStream memoryStream = GetMemoryStream();
			try
			{
				memoryStream.Write(buffer, 0, num);
				memoryStream.Position = 0L;
				IFormatter formatter = new BinaryFormatter();
				formatter.Binder = Binder;
				formatter.SurrogateSelector = new DataSetSurrogateSelector(XmlValidator.Default);
				result = formatter.Deserialize(memoryStream);
			}
			catch (Exception ex)
			{
				if (_throwOnErrorDeserializing)
				{
					throw;
				}
				ULS.SendTraceTag(3981581u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Failed to deserialize value. {0}", ex.ToString());
			}
			finally
			{
				ReleaseMemoryStream(memoryStream);
			}
			return result;
		}
		default:
			throw new InvalidOperationException(WebPartPageResource.GetString("InvalidSerializedData"));
		}
	}

	private static MemoryStream GetMemoryStream()
	{
		MemoryStream memoryStream = null;
		if (_streams.Count > 0)
		{
			lock (_streams)
			{
				if (_streams.Count > 0)
				{
					memoryStream = (MemoryStream)_streams.Pop();
				}
			}
		}
		if (memoryStream == null)
		{
			memoryStream = new MemoryStream(2048);
		}
		return memoryStream;
	}

	private void InitializeDeserializer()
	{
		_typeList = new ArrayList();
		for (int i = 0; i < KnownTypes.Length; i++)
		{
			AddDeserializationTypeReference(KnownTypes[i]);
		}
		_stringList = new string[255];
		_stringTableCount = 0;
	}

	private void InitializeSerializer()
	{
		_typeTable = new HybridDictionary();
		for (int i = 0; i < KnownTypes.Length; i++)
		{
			AddSerializationTypeReference(KnownTypes[i]);
		}
		_stringList = new string[255];
		_stringTable = new Hashtable();
		_stringTableCount = 0;
	}

	private static void ReleaseMemoryStream(MemoryStream stream)
	{
		stream.Position = 0L;
		stream.SetLength(0L);
		lock (_streams)
		{
			_streams.Push(stream);
		}
	}

	public string Serialize(object stateGraph)
	{
		string text = null;
		MemoryStream memoryStream = GetMemoryStream();
		try
		{
			Serialize(memoryStream, stateGraph);
			memoryStream.SetLength(memoryStream.Position);
			byte[] buffer = memoryStream.GetBuffer();
			int length = (int)memoryStream.Length;
			return Convert.ToBase64String(buffer, 0, length);
		}
		finally
		{
			ReleaseMemoryStream(memoryStream);
		}
	}

	public void Serialize(Stream outputStream, object stateGraph)
	{
		if (outputStream == null)
		{
			throw new ArgumentNullException("outputStream");
		}
		InitializeSerializer();
		SerializerBinaryWriter serializerBinaryWriter = new SerializerBinaryWriter(outputStream);
		serializerBinaryWriter.Write(byte.MaxValue);
		serializerBinaryWriter.Write((byte)1);
		SerializeValue(serializerBinaryWriter, stateGraph);
	}

	private void SerializeIndexedString(SerializerBinaryWriter writer, string s)
	{
		object obj = _stringTable[s];
		if (obj != null)
		{
			writer.Write((byte)31);
			writer.Write((byte)(int)obj);
		}
		else
		{
			AddSerializationStringReference(s);
			writer.Write((byte)30);
			writer.Write(s);
		}
	}

	private void SerializeType(SerializerBinaryWriter writer, Type type)
	{
		object obj = _typeTable[type];
		if (obj != null)
		{
			writer.Write((byte)43);
			writer.WriteEncoded((int)obj);
			return;
		}
		SerializationBinder binder = Binder;
		binder.BindToName(type, out var _, out var _);
		AddSerializationTypeReference(type);
		if (type.Assembly == SystemWebAssembly)
		{
			writer.Write((byte)42);
			writer.Write(type.FullName);
		}
		else
		{
			writer.Write((byte)41);
			writer.Write(type.AssemblyQualifiedName);
		}
	}

	private void SerializeValue(SerializerBinaryWriter writer, object value)
	{
		try
		{
			Stack stack = new Stack();
			stack.Push(value);
			do
			{
				value = stack.Pop();
				if (value == null)
				{
					writer.Write((byte)100);
					continue;
				}
				if (value is string)
				{
					string text = (string)value;
					if (text.Length == 0)
					{
						writer.Write((byte)101);
						continue;
					}
					writer.Write((byte)5);
					writer.Write(text);
					continue;
				}
				if (value is int num)
				{
					if (num == 0)
					{
						writer.Write((byte)102);
						continue;
					}
					writer.Write((byte)2);
					writer.WriteEncoded(num);
					continue;
				}
				if (value is Pair)
				{
					writer.Write((byte)15);
					Pair pair = (Pair)value;
					stack.Push(pair.Second);
					stack.Push(pair.First);
					continue;
				}
				if (value is Triplet)
				{
					writer.Write((byte)16);
					Triplet triplet = (Triplet)value;
					stack.Push(triplet.Third);
					stack.Push(triplet.Second);
					stack.Push(triplet.First);
					continue;
				}
				if (value is IndexedString)
				{
					SerializeIndexedString(writer, ((IndexedString)value).Value);
					continue;
				}
				if (value.GetType() == typeof(ArrayList))
				{
					writer.Write((byte)22);
					ArrayList arrayList = (ArrayList)value;
					writer.WriteEncoded(arrayList.Count);
					for (int num2 = arrayList.Count - 1; num2 >= 0; num2--)
					{
						stack.Push(arrayList[num2]);
					}
					continue;
				}
				if (value is bool)
				{
					if ((bool)value)
					{
						writer.Write((byte)103);
					}
					else
					{
						writer.Write((byte)104);
					}
					continue;
				}
				if (value is byte)
				{
					writer.Write((byte)3);
					writer.Write((byte)value);
					continue;
				}
				if (value is char)
				{
					writer.Write((byte)4);
					writer.Write((char)value);
					continue;
				}
				if (value is DateTime)
				{
					writer.Write((byte)6);
					writer.Write(((DateTime)value).ToBinary());
					continue;
				}
				if (value is double)
				{
					writer.Write((byte)7);
					writer.Write((double)value);
					continue;
				}
				if (value is short)
				{
					writer.Write((byte)1);
					writer.Write((short)value);
					continue;
				}
				if (value is float)
				{
					writer.Write((byte)8);
					writer.Write((float)value);
					continue;
				}
				if (value is IDictionary)
				{
					bool flag = false;
					if (value.GetType() == typeof(Hashtable))
					{
						writer.Write((byte)23);
						flag = true;
					}
					else if (value.GetType() == typeof(HybridDictionary))
					{
						writer.Write((byte)24);
						flag = true;
					}
					if (flag)
					{
						IDictionary dictionary = (IDictionary)value;
						writer.WriteEncoded(dictionary.Count);
						if (dictionary.Count == 0)
						{
							continue;
						}
						foreach (DictionaryEntry item in dictionary)
						{
							stack.Push(item.Value);
							stack.Push(item.Key);
						}
						continue;
					}
				}
				if (value is Type)
				{
					writer.Write((byte)25);
					SerializeType(writer, (Type)value);
					continue;
				}
				Type type = value.GetType();
				if (value is Array)
				{
					if (((Array)value).Rank <= 1)
					{
						Type elementType = type.GetElementType();
						if (elementType == typeof(string))
						{
							string[] array = (string[])value;
							bool flag2 = false;
							for (int i = 0; i < array.Length; i++)
							{
								if (array[i] == null)
								{
									flag2 = true;
									break;
								}
							}
							if (!flag2)
							{
								writer.Write((byte)21);
								writer.WriteEncoded(array.Length);
								for (int j = 0; j < array.Length; j++)
								{
									writer.Write(array[j]);
								}
								continue;
							}
						}
						Array array2 = (Array)value;
						if (array2.Length > 3)
						{
							int num3 = array2.Length / 4 + 1;
							int num4 = 0;
							List<int> list = new List<int>(num3);
							for (int k = 0; k < array2.Length; k++)
							{
								if (array2.GetValue(k) != null)
								{
									num4++;
									if (num4 >= num3)
									{
										break;
									}
									list.Add(k);
								}
							}
							if (num4 < num3)
							{
								writer.Write((byte)60);
								SerializeType(writer, elementType);
								writer.WriteEncoded(array2.Length);
								writer.WriteEncoded(num4);
								foreach (int item2 in list)
								{
									writer.WriteEncoded(item2);
									SerializeValue(writer, array2.GetValue(item2));
								}
								continue;
							}
						}
						writer.Write((byte)20);
						SerializeType(writer, elementType);
						writer.WriteEncoded(array2.Length);
						for (int num5 = array2.Length - 1; num5 >= 0; num5--)
						{
							stack.Push(array2.GetValue(num5));
						}
					}
					else
					{
						ULS.SendTraceTag(3981586u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Serializing an Array of Rank > 1 not supported {0}.", value.ToString());
					}
					continue;
				}
				if (type.IsEnum)
				{
					Type underlyingType = Enum.GetUnderlyingType(type);
					if (underlyingType == typeof(int))
					{
						writer.Write((byte)11);
						SerializeType(writer, type);
						writer.WriteEncoded((int)value);
						continue;
					}
				}
				if (type == typeof(Color))
				{
					Color color = (Color)value;
					if (color.IsEmpty)
					{
						writer.Write((byte)12);
					}
					else if (!color.IsNamedColor)
					{
						writer.Write((byte)9);
						writer.Write(color.ToArgb());
					}
					else
					{
						writer.Write((byte)10);
						writer.WriteEncoded((int)color.ToKnownColor());
					}
					continue;
				}
				if (value is Unit unit)
				{
					if (unit.IsEmpty)
					{
						writer.Write((byte)28);
						continue;
					}
					writer.Write((byte)27);
					writer.Write(unit.Value);
					writer.Write((int)unit.Type);
					continue;
				}
				TypeConverter converter = TypeDescriptor.GetConverter(type);
				if (CanConvertToFrom(converter, typeof(string)))
				{
					writer.Write((byte)40);
					SerializeType(writer, type);
					writer.Write(converter.ConvertToInvariantString(null, value));
					continue;
				}
				IFormatter formatter = new BinaryFormatter();
				formatter.Binder = Binder;
				MemoryStream memoryStream = new MemoryStream(256);
				formatter.Serialize(memoryStream, value);
				byte[] buffer = memoryStream.GetBuffer();
				int num6 = (int)memoryStream.Length;
				writer.Write((byte)50);
				writer.WriteEncoded(num6);
				if (buffer.Length != 0)
				{
					writer.Write(buffer, 0, num6);
				}
			}
			while (stack.Count > 0);
		}
		catch (Exception innerException)
		{
			throw new ArgumentException(WebPartPageResource.GetStringTemp("ErrorSerializingValue", value.ToString(), value.GetType().FullName), innerException);
		}
	}

	object IFormatter.Deserialize(Stream serializationStream)
	{
		return Deserialize(serializationStream);
	}

	void IFormatter.Serialize(Stream serializationStream, object stateGraph)
	{
		Serialize(serializationStream, stateGraph);
	}

	private static bool CanConvertToFrom(TypeConverter converter, Type type)
	{
		if (converter != null && converter.CanConvertTo(type) && converter.CanConvertFrom(type))
		{
			return !(converter is ReferenceConverter);
		}
		return false;
	}
}
