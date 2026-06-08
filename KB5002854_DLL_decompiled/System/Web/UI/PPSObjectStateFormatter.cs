using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI;

public sealed class PPSObjectStateFormatter : IStateFormatter, IFormatter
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

	private const byte Token_EventValidationStore = 29;

	private const byte Token_IndexedStringAdd = 30;

	private const byte Token_IndexedString = 31;

	private const byte Token_StringFormatted = 40;

	private const byte Token_TypeRefAdd = 41;

	private const byte Token_TypeRefAddLocal = 42;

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

	private static readonly Type[] KnownTypes = new Type[4]
	{
		typeof(object),
		typeof(int),
		typeof(string),
		typeof(bool)
	};

	private IList _typeList;

	private int _stringTableCount;

	private string[] _stringList;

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
			return new StreamingContext(StreamingContextStates.All);
		}
		set
		{
		}
	}

	ISurrogateSelector IFormatter.SurrogateSelector
	{
		get
		{
			return null;
		}
		set
		{
		}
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

	[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.SerializationFormatter)]
	internal object DeserializeWithAssert(Stream inputStream)
	{
		return Deserialize(inputStream);
	}

	public object Deserialize(Stream inputStream)
	{
		if (inputStream == null)
		{
			throw new ArgumentNullException("input Stream is null");
		}
		if (Binder == null)
		{
			throw new ArgumentNullException("Binder is null");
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
		throw new ArgumentException("Invalid Serialized Data", innerException);
	}

	public object Deserialize(string inputString)
	{
		if (string.IsNullOrEmpty(inputString))
		{
			throw new ArgumentNullException("input String is null");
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
		SerializationBinder binder = Binder;
		if (binder == null)
		{
			throw new ArgumentNullException("Binder is null");
		}
		type = ((b != 42) ? binder.BindToType(null, typeName) : binder.BindToType(typeof(HttpContext).Assembly.FullName, typeName));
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
				throw new InvalidOperationException("Invalid Serialized Data");
			}
			Array array = Array.CreateInstance(elementType, num2);
			for (int i = 0; i < num3; i++)
			{
				int num4 = reader.ReadEncodedInt32();
				if (num4 >= num2 || num4 < 0)
				{
					throw new InvalidOperationException("Invalid Serialized Data");
				}
				array.SetValue(DeserializeValue(reader), num4);
			}
			return array;
		}
		case 40:
		{
			object result = null;
			Type type = DeserializeType(reader);
			string text = reader.ReadString();
			if (type != null)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(type);
				result = converter.ConvertFromInvariantString(text);
			}
			return result;
		}
		case 50:
		{
			if (Binder == null)
			{
				throw new ArgumentNullException("Binder is null");
			}
			int num = reader.ReadEncodedInt32();
			byte[] buffer = new byte[num];
			if (num != 0)
			{
				reader.Read(buffer, 0, num);
			}
			object obj = null;
			MemoryStream memoryStream = GetMemoryStream();
			try
			{
				memoryStream.Write(buffer, 0, num);
				memoryStream.Position = 0L;
				IFormatter formatter = new BinaryFormatter();
				formatter.Binder = Binder;
				return formatter.Deserialize(memoryStream);
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				ReleaseMemoryStream(memoryStream);
			}
		}
		default:
			throw new InvalidOperationException("Invalid Serialized Data");
		}
	}

	private static MemoryStream GetMemoryStream()
	{
		return new MemoryStream(2048);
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

	private static void ReleaseMemoryStream(MemoryStream stream)
	{
		stream.Dispose();
	}

	object IStateFormatter.Deserialize(string serializedState)
	{
		return Deserialize(serializedState);
	}

	string IStateFormatter.Serialize(object state)
	{
		return string.Empty;
	}

	object IFormatter.Deserialize(Stream serializationStream)
	{
		return Deserialize(serializationStream);
	}

	void IFormatter.Serialize(Stream serializationStream, object stateGraph)
	{
	}
}
