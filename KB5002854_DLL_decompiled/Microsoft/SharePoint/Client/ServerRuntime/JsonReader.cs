using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client.ServerRuntime;

internal sealed class JsonReader : IDisposable
{
	private delegate object ReadObjectHandler(JsonReader reader);

	private static class ReadObjectHandlers
	{
		private static Dictionary<Type, ReadObjectHandler> s_handlers;

		static ReadObjectHandlers()
		{
			s_handlers = new Dictionary<Type, ReadObjectHandler>();
			s_handlers[typeof(bool)] = Read_Boolean;
			s_handlers[typeof(byte)] = Read_Byte;
			s_handlers[typeof(char)] = Read_Char;
			s_handlers[typeof(short)] = Read_Int16;
			s_handlers[typeof(ushort)] = Read_UInt16;
			s_handlers[typeof(int)] = Read_Int32;
			s_handlers[typeof(uint)] = Read_UInt32;
			s_handlers[typeof(long)] = Read_Int64;
			s_handlers[typeof(ulong)] = Read_UInt64;
			s_handlers[typeof(float)] = Read_Single;
			s_handlers[typeof(double)] = Read_Double;
			s_handlers[typeof(decimal)] = Read_Decimal;
			s_handlers[typeof(TimeSpan)] = Read_TimeSpan;
			s_handlers[typeof(DateTime)] = Read_DateTime;
			s_handlers[typeof(Guid)] = Read_Guid;
			s_handlers[typeof(string)] = Read_String;
			s_handlers[typeof(bool[])] = Read_BooleanArray;
			s_handlers[typeof(byte[])] = Read_ByteArray;
			s_handlers[typeof(short[])] = Read_Int16Array;
			s_handlers[typeof(ushort[])] = Read_UInt16Array;
			s_handlers[typeof(int[])] = Read_Int32Array;
			s_handlers[typeof(uint[])] = Read_UInt32Array;
			s_handlers[typeof(long[])] = Read_Int64Array;
			s_handlers[typeof(ulong[])] = Read_UInt64Array;
			s_handlers[typeof(float[])] = Read_SingleArray;
			s_handlers[typeof(double[])] = Read_DoubleArray;
			s_handlers[typeof(decimal[])] = Read_DecimalArray;
			s_handlers[typeof(TimeSpan[])] = Read_TimeSpanArray;
			s_handlers[typeof(DateTime[])] = Read_DateTimeArray;
			s_handlers[typeof(Guid[])] = Read_GuidArray;
			s_handlers[typeof(string[])] = Read_StringArray;
			s_handlers[typeof(StringCollection)] = Read_StringCollection;
			s_handlers[typeof(Dictionary<string, object>)] = Read_Dictionary;
			s_handlers[typeof(XElement)] = Read_XElement;
			s_handlers[typeof(XDocument)] = Read_XDocument;
		}

		public static ReadObjectHandler GetReadObjectHandler(Type type)
		{
			ReadObjectHandler value = null;
			if (s_handlers.TryGetValue(type, out value))
			{
				return value;
			}
			return null;
		}
	}

	private class Token
	{
		private JsonTokenType m_tokenType;

		private int m_position;

		private string m_stringValue;

		private long m_longValue;

		private ulong m_ulongValue;

		private double m_doubleValue;

		private bool m_boolValue;

		private DateTime m_dateTimeValue;

		private Guid m_guidValue;

		private byte[] m_byteArrayValue;

		public JsonTokenType Type => m_tokenType;

		public int Position => m_position;

		public string StringValue
		{
			get
			{
				if ((m_tokenType == JsonTokenType.Name || m_tokenType == JsonTokenType.String || m_tokenType == JsonTokenType.StreamLink) && m_stringValue != null)
				{
					return m_stringValue;
				}
				throw new InvalidOperationException();
			}
			set
			{
				if ((m_tokenType == JsonTokenType.Name || m_tokenType == JsonTokenType.String || m_tokenType == JsonTokenType.StreamLink) && value != null)
				{
					m_stringValue = value;
				}
			}
		}

		public long LongValue
		{
			get
			{
				if (m_tokenType == JsonTokenType.Long)
				{
					return m_longValue;
				}
				throw new InvalidOperationException();
			}
			set
			{
				if (m_tokenType == JsonTokenType.Long)
				{
					m_longValue = value;
					return;
				}
				throw new InvalidOperationException();
			}
		}

		public ulong ULongValue
		{
			get
			{
				if (m_tokenType == JsonTokenType.ULong)
				{
					return m_ulongValue;
				}
				throw new InvalidOperationException();
			}
			set
			{
				if (m_tokenType == JsonTokenType.ULong)
				{
					m_ulongValue = value;
					return;
				}
				throw new InvalidOperationException();
			}
		}

		public double DoubleValue
		{
			get
			{
				if (m_tokenType == JsonTokenType.Double)
				{
					return m_doubleValue;
				}
				throw new InvalidOperationException();
			}
			set
			{
				if (m_tokenType == JsonTokenType.Double)
				{
					m_doubleValue = value;
					return;
				}
				throw new InvalidOperationException();
			}
		}

		public bool BoolValue
		{
			get
			{
				if (m_tokenType == JsonTokenType.Boolean)
				{
					return m_boolValue;
				}
				throw new InvalidOperationException();
			}
			set
			{
				if (m_tokenType == JsonTokenType.Boolean)
				{
					m_boolValue = value;
					return;
				}
				throw new InvalidOperationException();
			}
		}

		public DateTime DateTimeValue
		{
			get
			{
				if (m_tokenType == JsonTokenType.DateTime)
				{
					return m_dateTimeValue;
				}
				throw new InvalidOperationException();
			}
			set
			{
				if (m_tokenType == JsonTokenType.DateTime)
				{
					m_dateTimeValue = value;
					return;
				}
				throw new InvalidOperationException();
			}
		}

		public Guid GuidValue
		{
			get
			{
				if (m_tokenType == JsonTokenType.Guid)
				{
					return m_guidValue;
				}
				throw new InvalidOperationException();
			}
			set
			{
				if (m_tokenType == JsonTokenType.Guid)
				{
					m_guidValue = value;
					return;
				}
				throw new InvalidOperationException();
			}
		}

		public byte[] ByteArrayValue
		{
			get
			{
				if (m_tokenType == JsonTokenType.ByteArray)
				{
					return m_byteArrayValue;
				}
				throw new InvalidOperationException();
			}
			set
			{
				if (m_tokenType == JsonTokenType.ByteArray)
				{
					m_byteArrayValue = value;
					return;
				}
				throw new InvalidOperationException();
			}
		}

		public Token(JsonTokenType tokenType, int position)
		{
			m_tokenType = tokenType;
			m_position = position;
		}
	}

	private enum ScopeType
	{
		Array,
		Object
	}

	private sealed class Scope
	{
		private int _objectCount;

		private ScopeType _type;

		public int ObjectCount
		{
			get
			{
				return _objectCount;
			}
			set
			{
				_objectCount = value;
			}
		}

		public ScopeType Type => _type;

		public Scope(ScopeType type)
		{
			_type = type;
		}
	}

	private const string DateTimePrefix = "\"\\/Date(";

	private const string GuidPrefix = "\"\\/Guid(";

	private const string ByteArrayPrefix = "\"\\/Base64Binary(";

	private const string StreamLinkPrefix = "\"\\/Binary(";

	internal static readonly long MinDateTimeTicks = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks;

	private static string MinDoubleValueAsString = double.MinValue.ToString(CultureInfo.InvariantCulture);

	private static string MaxDoubleValueAsString = double.MaxValue.ToString(CultureInfo.InvariantCulture);

	private TextPeekReader m_reader;

	private char[] m_tokenBuffer;

	private Stack<Scope> m_scopes = new Stack<Scope>();

	private JsonReaderOptions m_options;

	private static MethodInfo s_readDictionaryMethod;

	private List<Token> m_peekedTokens = new List<Token>();

	private long[] m_dateTimeComponents = new long[7];

	private char[] m_dateTimeSigns = new char[7];

	private char[] m_dateTimeHhmm = new char[4];

	private byte[] m_tryReadGuidByteBuf = new byte[8];

	private long[] m_tryReadGuidIntBuf = new long[3];

	private static int DateTimePrefixLength = "\"\\/Date(".Length;

	private static int GuidPrefixLength = "\"\\/Guid(".Length;

	private static int ByteArrayPrefixLength = "\"\\/Base64Binary(".Length;

	private static int StreamLinkPrefixLength = "\"\\/Binary(".Length;

	private StringBuilder m_decodeStringBuf = new StringBuilder();

	private char[] m_decodeStringHexChars = new char[4];

	private static MethodInfo ReadDictionaryMethod
	{
		get
		{
			MethodInfo methodInfo = s_readDictionaryMethod;
			if (methodInfo == null)
			{
				MethodInfo[] methods = typeof(JsonReader).GetMethods(BindingFlags.Instance | BindingFlags.Public);
				foreach (MethodInfo methodInfo2 in methods)
				{
					if (methodInfo2.Name == "ReadDictionary" && methodInfo2.IsGenericMethod)
					{
						methodInfo = methodInfo2;
						break;
					}
				}
				s_readDictionaryMethod = methodInfo;
			}
			return methodInfo;
		}
	}

	public JsonReader(TextReader reader, JsonReaderOptions options)
	{
		m_reader = new TextPeekReader(reader);
		m_tokenBuffer = new char[64];
		SkipWhiteSpace();
		m_options = options;
	}

	public bool ReadBoolean()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Boolean)
		{
			return token.BoolValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_Boolean(JsonReader reader)
	{
		return reader.ReadBoolean();
	}

	public byte ReadByte()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Long)
		{
			return (byte)token.LongValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_Byte(JsonReader reader)
	{
		return reader.ReadByte();
	}

	public char ReadChar()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.String)
		{
			return token.StringValue[0];
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_Char(JsonReader reader)
	{
		return reader.ReadChar();
	}

	public short ReadInt16()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Long)
		{
			return (short)token.LongValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_Int16(JsonReader reader)
	{
		return reader.ReadInt16();
	}

	public ushort ReadUInt16()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Long)
		{
			return (ushort)token.LongValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_UInt16(JsonReader reader)
	{
		return reader.ReadUInt16();
	}

	public int ReadInt32()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Long)
		{
			return (int)token.LongValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_Int32(JsonReader reader)
	{
		return reader.ReadInt32();
	}

	public uint ReadUInt32()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Long)
		{
			return (uint)token.LongValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_UInt32(JsonReader reader)
	{
		return reader.ReadUInt32();
	}

	public long ReadInt64()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Long)
		{
			return token.LongValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_Int64(JsonReader reader)
	{
		return reader.ReadInt64();
	}

	public ulong ReadUInt64()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Long)
		{
			return (ulong)token.LongValue;
		}
		if (token.Type == JsonTokenType.ULong)
		{
			return token.ULongValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_UInt64(JsonReader reader)
	{
		return reader.ReadUInt64();
	}

	public float ReadSingle()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Long)
		{
			return token.LongValue;
		}
		if (token.Type == JsonTokenType.ULong)
		{
			return token.ULongValue;
		}
		if (token.Type == JsonTokenType.Double)
		{
			return (float)token.DoubleValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_Single(JsonReader reader)
	{
		return reader.ReadSingle();
	}

	public double ReadDouble()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Long)
		{
			return token.LongValue;
		}
		if (token.Type == JsonTokenType.ULong)
		{
			return token.ULongValue;
		}
		if (token.Type == JsonTokenType.Double)
		{
			return token.DoubleValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_Double(JsonReader reader)
	{
		return reader.ReadDouble();
	}

	public decimal ReadDecimal()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.String)
		{
			return decimal.Parse(token.StringValue, CultureInfo.InvariantCulture);
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_Decimal(JsonReader reader)
	{
		return reader.ReadDecimal();
	}

	public TimeSpan ReadTimeSpan()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.String)
		{
			return XmlConvert.ToTimeSpan(token.StringValue);
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_TimeSpan(JsonReader reader)
	{
		return reader.ReadTimeSpan();
	}

	public DateTime ReadDateTime()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.DateTime)
		{
			return token.DateTimeValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_DateTime(JsonReader reader)
	{
		return reader.ReadDateTime();
	}

	public Guid ReadGuid()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Guid)
		{
			return token.GuidValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_Guid(JsonReader reader)
	{
		return reader.ReadGuid();
	}

	public byte[] ReadByteArray()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type == JsonTokenType.ByteArray)
		{
			return token.ByteArrayValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_ByteArray(JsonReader reader)
	{
		return reader.ReadByteArray();
	}

	public string ReadString()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.String)
		{
			return token.StringValue;
		}
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	private static object Read_String(JsonReader reader)
	{
		return reader.ReadString();
	}

	public T ReadEnum<T>()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Long)
		{
			Type underlyingType = Enum.GetUnderlyingType(typeof(T));
			object obj = Convert.ChangeType(token.LongValue, underlyingType, CultureInfo.InvariantCulture);
			return (T)obj;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	public JsonTokenType PeekTokenType()
	{
		Token token = PeekToken();
		return token.Type;
	}

	internal bool PeekObjectType(out string objectType)
	{
		objectType = null;
		Token token = PeekToken(0);
		if (token.Type != JsonTokenType.ObjectStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		Token token2 = PeekToken(1);
		if (token2.Type != JsonTokenType.Name)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token2.Position));
		}
		if (token2.StringValue == "_ObjectType_")
		{
			Token token3 = PeekToken(2);
			if (token3.Type != JsonTokenType.String)
			{
				throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token3.Position));
			}
			objectType = token3.StringValue;
			return true;
		}
		return false;
	}

	private int PeekTokenPosition()
	{
		Token token = PeekToken();
		return token.Position;
	}

	public void ReadArrayStart()
	{
		Token token = ReadToken();
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
	}

	public void ReadArrayEnd()
	{
		Token token = ReadToken();
		if (token.Type != JsonTokenType.ArrayEnd)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
	}

	public void ReadObjectStart()
	{
		Token token = ReadToken();
		if (token.Type != JsonTokenType.ObjectStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
	}

	public string ReadName()
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Name)
		{
			return token.StringValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	public string PeekName()
	{
		Token token = PeekToken();
		if (token.Type == JsonTokenType.Name)
		{
			return token.StringValue;
		}
		throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
	}

	public void ReadObjectEnd()
	{
		Token token = ReadToken();
		if (token.Type != JsonTokenType.ObjectEnd)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
	}

	public bool[] ReadBooleanArray()
	{
		Token token = ReadToken();
		List<bool> list = new List<bool>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadBoolean());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_BooleanArray(JsonReader reader)
	{
		return reader.ReadBooleanArray();
	}

	public short[] ReadInt16Array()
	{
		Token token = ReadToken();
		List<short> list = new List<short>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadInt16());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_Int16Array(JsonReader reader)
	{
		return reader.ReadInt16Array();
	}

	public ushort[] ReadUInt16Array()
	{
		Token token = ReadToken();
		List<ushort> list = new List<ushort>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadUInt16());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_UInt16Array(JsonReader reader)
	{
		return reader.ReadUInt16Array();
	}

	public int[] ReadInt32Array()
	{
		Token token = ReadToken();
		List<int> list = new List<int>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadInt32());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_Int32Array(JsonReader reader)
	{
		return reader.ReadInt32Array();
	}

	public uint[] ReadUInt32Array()
	{
		Token token = ReadToken();
		List<uint> list = new List<uint>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadUInt32());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_UInt32Array(JsonReader reader)
	{
		return reader.ReadUInt32Array();
	}

	public long[] ReadInt64Array()
	{
		Token token = ReadToken();
		List<long> list = new List<long>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadInt64());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_Int64Array(JsonReader reader)
	{
		return reader.ReadInt64Array();
	}

	public ulong[] ReadUInt64Array()
	{
		Token token = ReadToken();
		List<ulong> list = new List<ulong>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadUInt64());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_UInt64Array(JsonReader reader)
	{
		return reader.ReadUInt64Array();
	}

	public float[] ReadSingleArray()
	{
		Token token = ReadToken();
		List<float> list = new List<float>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadSingle());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_SingleArray(JsonReader reader)
	{
		return reader.ReadSingleArray();
	}

	public double[] ReadDoubleArray()
	{
		Token token = ReadToken();
		List<double> list = new List<double>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadDouble());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_DoubleArray(JsonReader reader)
	{
		return reader.ReadDoubleArray();
	}

	public decimal[] ReadDecimalArray()
	{
		Token token = ReadToken();
		List<decimal> list = new List<decimal>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadDecimal());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_DecimalArray(JsonReader reader)
	{
		return reader.ReadDecimalArray();
	}

	public TimeSpan[] ReadTimeSpanArray()
	{
		Token token = ReadToken();
		List<TimeSpan> list = new List<TimeSpan>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadTimeSpan());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_TimeSpanArray(JsonReader reader)
	{
		return reader.ReadTimeSpanArray();
	}

	public DateTime[] ReadDateTimeArray()
	{
		Token token = ReadToken();
		List<DateTime> list = new List<DateTime>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadDateTime());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_DateTimeArray(JsonReader reader)
	{
		return reader.ReadDateTimeArray();
	}

	public Guid[] ReadGuidArray()
	{
		Token token = ReadToken();
		List<Guid> list = new List<Guid>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadGuid());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_GuidArray(JsonReader reader)
	{
		return reader.ReadGuidArray();
	}

	public string[] ReadStringArray()
	{
		Token token = ReadToken();
		List<string> list = new List<string>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadString());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private static object Read_StringArray(JsonReader reader)
	{
		return reader.ReadStringArray();
	}

	public T[] ReadEnumArray<T>()
	{
		Token token = ReadToken();
		List<T> list = new List<T>();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(ReadEnum<T>());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	public StringCollection ReadStringCollection()
	{
		string[] array = ReadStringArray();
		if (array == null)
		{
			return null;
		}
		StringCollection stringCollection = new StringCollection();
		stringCollection.AddRange(array);
		return stringCollection;
	}

	private static object Read_StringCollection(JsonReader reader)
	{
		return reader.ReadStringCollection();
	}

	public Dictionary<string, T> ReadDictionary<T>()
	{
		Dictionary<string, object> dictionary = ReadDictionary();
		if (dictionary == null)
		{
			return null;
		}
		Dictionary<string, T> dictionary2 = new Dictionary<string, T>();
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			if (item.Value == null && !typeof(T).IsValueType)
			{
				dictionary2[item.Key] = default(T);
			}
			else if (item.Value is T)
			{
				dictionary2[item.Key] = (T)item.Value;
			}
		}
		return dictionary2;
	}

	private static object Read_Dictionary(JsonReader reader)
	{
		return reader.ReadDictionary();
	}

	public Dictionary<string, object> ReadDictionary()
	{
		Token token = PeekToken();
		if (token.Type == JsonTokenType.Null)
		{
			ReadToken();
			return null;
		}
		ReadObjectStart();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		while ((token = PeekToken()).Type != JsonTokenType.ObjectEnd)
		{
			KeyValuePair<string, object> keyValuePair = ReadKeyValue();
			if (!(keyValuePair.Key == "_ObjectType_") || !(keyValuePair.Value is string))
			{
				dictionary[keyValuePair.Key] = keyValuePair.Value;
			}
		}
		ReadObjectEnd();
		return dictionary;
	}

	private XElement ReadXElement()
	{
		Token token = PeekToken();
		if (token.Type == JsonTokenType.Null)
		{
			ReadToken();
			return null;
		}
		XDocument parent = new XDocument();
		return ReadXmlElement(parent);
	}

	private XDocument ReadXDocument()
	{
		Token token = PeekToken();
		if (token.Type == JsonTokenType.Null)
		{
			ReadToken();
			return null;
		}
		XDocument xDocument = new XDocument();
		ReadXmlElement(xDocument);
		return xDocument;
	}

	private static object Read_XElement(JsonReader reader)
	{
		return reader.ReadXElement();
	}

	private static object Read_XDocument(JsonReader reader)
	{
		return reader.ReadXDocument();
	}

	private XElement ReadXmlElement(XContainer parent)
	{
		ReadObjectStart();
		while (ReadName() != "Name")
		{
			ReadString();
		}
		XElement xElement = new XElement(ReadString());
		parent.Add(xElement);
		Token token;
		while ((token = PeekToken()).Type != JsonTokenType.ObjectEnd)
		{
			string text = ReadName();
			if (text == "Attributes")
			{
				ReadXmlAttributes(xElement);
				continue;
			}
			if (text == "Children")
			{
				ReadXmlChildren(xElement);
				continue;
			}
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		ReadObjectEnd();
		return xElement;
	}

	private void ReadXmlAttributes(XElement elem)
	{
		Token token = PeekToken();
		if (token.Type == JsonTokenType.Null)
		{
			ReadToken();
			return;
		}
		ReadObjectStart();
		while ((token = PeekToken()).Type != JsonTokenType.ObjectEnd)
		{
			string text = ReadName();
			string value = ReadString();
			elem.Add(new XAttribute(text, value));
		}
		ReadObjectEnd();
	}

	private void ReadXmlChildren(XElement parent)
	{
		Token token = PeekToken();
		if (token.Type == JsonTokenType.Null)
		{
			ReadToken();
			return;
		}
		ReadArrayStart();
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			if (token.Type == JsonTokenType.String)
			{
				ReadToken();
				parent.Add(token.StringValue);
			}
			else
			{
				ReadXmlElement(parent);
			}
		}
		ReadArrayEnd();
	}

	private object ReadJsonObject(Type fallbackType)
	{
		ReadObjectStart();
		Dictionary<string, object> dictionary = null;
		while (PeekToken().Type != JsonTokenType.ObjectEnd)
		{
			KeyValuePair<string, object> keyValuePair = ReadKeyValue();
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
			}
			dictionary[keyValuePair.Key] = keyValuePair.Value;
		}
		ReadObjectEnd();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		return dictionary;
	}

	public KeyValuePair<string, object> ReadKeyValue()
	{
		Token token = ReadToken();
		if (token.Type != JsonTokenType.Name)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		string stringValue = token.StringValue;
		object value = ReadObject();
		return new KeyValuePair<string, object>(stringValue, value);
	}

	public T Read<T>()
	{
		Type typeFromHandle = typeof(T);
		ReadObjectHandler readObjectHandler = ReadObjectHandlers.GetReadObjectHandler(typeFromHandle);
		if (readObjectHandler != null)
		{
			return (T)readObjectHandler(this);
		}
		if (typeFromHandle.IsEnum)
		{
			return ReadEnum<T>();
		}
		if (typeFromHandle.IsArray)
		{
			Type elementType = typeFromHandle.GetElementType();
			MethodInfo method = typeof(JsonReader).GetMethod("ReadArray");
			method = method.MakeGenericMethod(elementType);
			return (T)method.Invoke(this, null);
		}
		if (typeFromHandle.IsGenericType && (typeFromHandle.GetGenericTypeDefinition() == typeof(Dictionary<string, object>).GetGenericTypeDefinition() || typeFromHandle.GetGenericTypeDefinition() == typeof(IDictionary<string, object>).GetGenericTypeDefinition()) && typeFromHandle.GetGenericArguments()[0] == typeof(string))
		{
			Type type = typeFromHandle.GetGenericArguments()[1];
			MethodInfo methodInfo = ReadDictionaryMethod.MakeGenericMethod(type);
			return (T)methodInfo.Invoke(this, null);
		}
		return (T)ReadObject(typeof(T));
	}

	public T[] ReadArray<T>()
	{
		if (typeof(T) == typeof(byte))
		{
			return ReadByteArray() as T[];
		}
		Token token = PeekToken();
		if (token.Type == JsonTokenType.Null)
		{
			ReadToken();
			return null;
		}
		List<T> list = new List<T>();
		ReadArrayStart();
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(Read<T>());
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	public List<T> ReadList<T>()
	{
		Token token = PeekToken();
		if (token.Type == JsonTokenType.Null)
		{
			ReadToken();
			return null;
		}
		List<T> list = new List<T>();
		ReadArrayStart();
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			list.Add(Read<T>());
		}
		ReadArrayEnd();
		return list;
	}

	public object ReadObject()
	{
		return ReadObject(null);
	}

	private object ReadObject(Type fallbackType)
	{
		Token token = PeekToken();
		switch (token.Type)
		{
		case JsonTokenType.Boolean:
			ReadToken();
			return token.BoolValue;
		case JsonTokenType.Null:
			ReadToken();
			return null;
		case JsonTokenType.Guid:
			ReadToken();
			return token.GuidValue;
		case JsonTokenType.DateTime:
			ReadToken();
			return token.DateTimeValue;
		case JsonTokenType.Double:
			ReadToken();
			return token.DoubleValue;
		case JsonTokenType.ULong:
			ReadToken();
			return token.ULongValue;
		case JsonTokenType.Long:
			ReadToken();
			if (token.LongValue >= int.MinValue && token.LongValue <= int.MaxValue)
			{
				return (int)token.LongValue;
			}
			return token.LongValue;
		case JsonTokenType.String:
			ReadToken();
			return token.StringValue;
		case JsonTokenType.ArrayStart:
		{
			Type fallbackElementType = null;
			if (fallbackType != null && fallbackType != typeof(object) && typeof(IEnumerable).IsAssignableFrom(fallbackType))
			{
				fallbackElementType = ExpressionUtility.GetElementType(fallbackType);
			}
			return ReadObjectArray(fallbackElementType);
		}
		case JsonTokenType.ObjectStart:
			return ReadJsonObject(fallbackType);
		case JsonTokenType.ByteArray:
			return ReadByteArray();
		case JsonTokenType.StreamLink:
			ReadToken();
			return token.StringValue;
		default:
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
	}

	public object[] ReadObjectArray()
	{
		return ReadObjectArray(null);
	}

	internal object[] ReadObjectArray(Type fallbackElementType)
	{
		Token token = ReadToken();
		if (token.Type == JsonTokenType.Null)
		{
			return null;
		}
		if (token.Type != JsonTokenType.ArrayStart)
		{
			throw new InvalidOperationException(Resources.GetString("JsonDataTypeNotMatch", token.Position));
		}
		List<object> list = new List<object>();
		while ((token = PeekToken()).Type != JsonTokenType.ArrayEnd)
		{
			object item = ReadObject(fallbackElementType);
			list.Add(item);
		}
		ReadArrayEnd();
		return list.ToArray();
	}

	private Token PeekToken()
	{
		return PeekToken(0);
	}

	private Token PeekToken(int tokenPosition)
	{
		while (m_peekedTokens.Count < tokenPosition + 1)
		{
			m_peekedTokens.Add(GetTokenPrivate());
		}
		return m_peekedTokens[tokenPosition];
	}

	private Token ReadToken()
	{
		Token token = null;
		if (m_peekedTokens.Count > 0)
		{
			token = m_peekedTokens[0];
			m_peekedTokens.RemoveAt(0);
		}
		else
		{
			token = GetTokenPrivate();
		}
		return token;
	}

	private void SkipWhiteSpace()
	{
		int num;
		while ((num = m_reader.Peek()) != -1 && char.IsWhiteSpace((char)num))
		{
			m_reader.Skip();
		}
	}

	private void SkipWhiteSpaceAndSeparator(char separator)
	{
		bool flag = false;
		int num;
		while ((num = m_reader.Peek()) != -1)
		{
			if (char.IsWhiteSpace((char)num))
			{
				m_reader.Skip();
				continue;
			}
			if (flag || num != separator)
			{
				break;
			}
			flag = true;
			m_reader.Skip();
		}
		if (!flag)
		{
			throw new FormatException(Resources.GetString("JsonNotWellFormated"));
		}
	}

	private void SkipWhiteSpaceAndSeparatorUntilBlockEnd(char separator, char blockend)
	{
		bool flag = false;
		bool flag2 = false;
		int num;
		while ((num = m_reader.Peek()) != -1)
		{
			if (char.IsWhiteSpace((char)num))
			{
				m_reader.Skip();
				continue;
			}
			if (!flag && num == separator)
			{
				flag = true;
				m_reader.Skip();
				continue;
			}
			if (num == blockend)
			{
				flag2 = true;
			}
			break;
		}
		if (!flag && !flag2)
		{
			throw new FormatException(Resources.GetString("JsonNotWellFormated"));
		}
	}

	private void SkipToNextToken()
	{
		if (m_scopes.Count > 0 && m_scopes.Peek().Type == ScopeType.Array)
		{
			SkipWhiteSpaceAndSeparatorUntilBlockEnd(',', ']');
		}
		else if (m_scopes.Count > 0 && m_scopes.Peek().Type == ScopeType.Object)
		{
			SkipWhiteSpaceAndSeparatorUntilBlockEnd(',', '}');
		}
		else
		{
			SkipWhiteSpace();
		}
	}

	private Token GetTokenPrivate()
	{
		int num = m_reader.Peek();
		if (num == -1)
		{
			throw new FormatException(Resources.GetString("JsonReachTheEndOfStream"));
		}
		Token token = null;
		int offset = m_reader.Offset;
		switch (num)
		{
		case 91:
			token = new Token(JsonTokenType.ArrayStart, offset);
			m_scopes.Push(new Scope(ScopeType.Array));
			m_reader.Skip();
			SkipWhiteSpace();
			return token;
		case 93:
			if (m_scopes.Count == 0 || m_scopes.Peek().Type != ScopeType.Array)
			{
				throw new FormatException(Resources.GetString("JsonNotWellFormated", offset));
			}
			token = new Token(JsonTokenType.ArrayEnd, offset);
			m_scopes.Pop();
			m_reader.Skip();
			SkipToNextToken();
			IncreaseObjectCount();
			return token;
		case 123:
			token = new Token(JsonTokenType.ObjectStart, offset);
			m_scopes.Push(new Scope(ScopeType.Object));
			m_reader.Skip();
			SkipWhiteSpace();
			return token;
		case 125:
			if (m_scopes.Count == 0 || m_scopes.Peek().Type != ScopeType.Object)
			{
				throw new FormatException(Resources.GetString("JsonNotWellFormated", offset));
			}
			token = new Token(JsonTokenType.ObjectEnd, offset);
			m_scopes.Pop();
			m_reader.Skip();
			SkipToNextToken();
			IncreaseObjectCount();
			return token;
		case 34:
		case 39:
			if (m_scopes.Count > 0 && m_scopes.Peek().Type == ScopeType.Object && m_scopes.Peek().ObjectCount % 2 == 0)
			{
				token = new Token(JsonTokenType.Name, offset);
				token.StringValue = DecodeString(offset, isName: true);
				SkipWhiteSpaceAndSeparator(':');
			}
			else if (m_reader.Peek(1) == 92 && m_reader.Peek(2) == 47 && (m_options & JsonReaderOptions.DoNotUseEscapedToken) == 0)
			{
				token = TryReadDateTime(offset);
				if (token != null)
				{
					return token;
				}
				token = TryReadGuid(offset);
				if (token != null)
				{
					return token;
				}
				token = TryReadByteArray(offset);
				if (token != null)
				{
					return token;
				}
				token = TryReadStreamLink(offset);
				if (token != null)
				{
					return token;
				}
			}
			else
			{
				token = new Token(JsonTokenType.String, offset);
				token.StringValue = DecodeString(offset, isName: false);
				SkipToNextToken();
			}
			IncreaseObjectCount();
			return token;
		case 116:
			token = ReadTokenTrue(offset);
			IncreaseObjectCount();
			return token;
		case 102:
			token = ReadTokenFalse(offset);
			IncreaseObjectCount();
			return token;
		case 110:
			token = ReadTokenNull(offset);
			IncreaseObjectCount();
			return token;
		case 45:
		case 48:
		case 49:
		case 50:
		case 51:
		case 52:
		case 53:
		case 54:
		case 55:
		case 56:
		case 57:
			token = ReadTokenNumber(offset);
			IncreaseObjectCount();
			return token;
		default:
			throw new FormatException(Resources.GetString("JsonNotWellFormated", offset));
		}
	}

	private bool IsTokenEnd(int ch)
	{
		if (!char.IsWhiteSpace((char)ch) && ch != 44 && ch != 58 && ch != 93 && ch != 59)
		{
			return ch == 125;
		}
		return true;
	}

	private Token ReadTokenTrue(int tokenPosition)
	{
		int num;
		if ((num = m_reader.Read()) == 116 && (num = m_reader.Read()) == 114 && (num = m_reader.Read()) == 117 && (num = m_reader.Read()) == 101)
		{
			num = m_reader.Peek();
			if (IsTokenEnd(num))
			{
				Token token = new Token(JsonTokenType.Boolean, tokenPosition);
				token.BoolValue = true;
				SkipToNextToken();
				return token;
			}
		}
		throw new FormatException(Resources.GetString("JsonUnknownData", tokenPosition));
	}

	private Token ReadTokenFalse(int tokenPosition)
	{
		int num;
		if ((num = m_reader.Read()) == 102 && (num = m_reader.Read()) == 97 && (num = m_reader.Read()) == 108 && (num = m_reader.Read()) == 115 && (num = m_reader.Read()) == 101)
		{
			num = m_reader.Peek();
			if (IsTokenEnd(num))
			{
				Token token = new Token(JsonTokenType.Boolean, tokenPosition);
				token.BoolValue = false;
				SkipToNextToken();
				return token;
			}
		}
		throw new FormatException(Resources.GetString("JsonUnknownData", tokenPosition));
	}

	private Token ReadTokenNull(int tokenPosition)
	{
		int num;
		if ((num = m_reader.Read()) == 110 && (num = m_reader.Read()) == 117 && (num = m_reader.Read()) == 108 && (num = m_reader.Read()) == 108)
		{
			num = m_reader.Peek();
			if (IsTokenEnd(num))
			{
				Token result = new Token(JsonTokenType.Null, tokenPosition);
				SkipToNextToken();
				return result;
			}
		}
		throw new FormatException(Resources.GetString("JsonUnknownData", tokenPosition));
	}

	private Token ReadTokenNumber(int tokenPosition)
	{
		int num = m_reader.Peek(m_tokenBuffer, m_tokenBuffer.Length);
		int i;
		for (i = 0; i < num; i++)
		{
			char ch = m_tokenBuffer[i];
			if (IsTokenEnd(ch))
			{
				break;
			}
		}
		if (i == 0 || i == num)
		{
			throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
		}
		string text = new string(m_tokenBuffer, 0, i);
		if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			Token token = new Token(JsonTokenType.Long, tokenPosition);
			token.LongValue = result;
			m_reader.Skip(i);
			SkipToNextToken();
			return token;
		}
		if (ulong.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
		{
			Token token = new Token(JsonTokenType.ULong, tokenPosition);
			token.ULongValue = result2;
			m_reader.Skip(i);
			SkipToNextToken();
			return token;
		}
		double result3 = 0.0;
		bool flag = false;
		if (text == MinDoubleValueAsString)
		{
			result3 = double.MinValue;
			flag = true;
		}
		else if (text == MaxDoubleValueAsString)
		{
			result3 = double.MaxValue;
			flag = true;
		}
		else if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out result3))
		{
			flag = true;
		}
		if (flag)
		{
			Token token = new Token(JsonTokenType.Double, tokenPosition);
			token.DoubleValue = result3;
			m_reader.Skip(i);
			SkipToNextToken();
			return token;
		}
		throw new FormatException(Resources.GetString("JsonUnknownData", tokenPosition));
	}

	private Token TryReadDateTime(int tokenPosition)
	{
		Token result = null;
		int i;
		for (i = 0; i < DateTimePrefixLength && m_reader.Peek(i) == "\"\\/Date("[i]; i++)
		{
		}
		if (i == DateTimePrefixLength)
		{
			result = new Token(JsonTokenType.DateTime, tokenPosition);
			m_reader.Skip(DateTimePrefixLength);
			char c = '\0';
			int num = 0;
			bool flag = false;
			bool flag2 = false;
			int j;
			for (j = 0; j < m_dateTimeComponents.Length; j++)
			{
				m_dateTimeComponents[j] = 0L;
				m_dateTimeSigns[j] = '\0';
			}
			for (num = 0; num < m_dateTimeHhmm.Length; num++)
			{
				m_dateTimeHhmm[num] = '\0';
			}
			j = 0;
			num = 0;
			bool flag3 = false;
			int num2;
			while (!flag3 && (num2 = m_reader.Read()) != -1)
			{
				switch (num2)
				{
				case 48:
				case 49:
				case 50:
				case 51:
				case 52:
				case 53:
				case 54:
				case 55:
				case 56:
				case 57:
					if (flag)
					{
						if (num >= m_dateTimeHhmm.Length)
						{
							throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
						}
						m_dateTimeHhmm[num] = (char)num2;
						num++;
					}
					else if (!flag2)
					{
						flag2 = true;
					}
					if (flag2)
					{
						m_dateTimeComponents[j] = m_dateTimeComponents[j] * 10 + (num2 - 48);
					}
					break;
				case 43:
				case 45:
					if (flag2)
					{
						if (j != 0)
						{
							throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
						}
						c = (char)num2;
						flag = true;
						flag2 = false;
					}
					else
					{
						if (m_dateTimeSigns[j] != 0)
						{
							throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
						}
						m_dateTimeSigns[j] = (char)num2;
					}
					break;
				case 44:
					flag2 = false;
					flag = false;
					j++;
					if (j >= m_dateTimeComponents.Length)
					{
						throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
					}
					break;
				case 32:
					flag2 = false;
					flag = false;
					break;
				case 41:
					flag3 = true;
					break;
				default:
					throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
				}
			}
			if (flag3 && m_reader.Read() == 92 && m_reader.Read() == 47 && m_reader.Read() == 34)
			{
				for (int k = 0; k < m_dateTimeComponents.Length; k++)
				{
					if (m_dateTimeSigns[k] == '-')
					{
						m_dateTimeComponents[k] = -m_dateTimeComponents[k];
					}
				}
				if (j == 0)
				{
					long num3 = m_dateTimeComponents[0];
					result.DateTimeValue = new DateTime(num3 * 10000 + MinDateTimeTicks, DateTimeKind.Utc);
					if (c != 0)
					{
						result.DateTimeValue = result.DateTimeValue.ToLocalTime();
					}
				}
				else
				{
					result.DateTimeValue = new DateTime((int)m_dateTimeComponents[0], (int)m_dateTimeComponents[1] + 1, (int)m_dateTimeComponents[2], (int)m_dateTimeComponents[3], (int)m_dateTimeComponents[4], (int)m_dateTimeComponents[5], (int)m_dateTimeComponents[6], DateTimeKind.Unspecified);
				}
				SkipToNextToken();
				IncreaseObjectCount();
				return result;
			}
			throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
		}
		return result;
	}

	private Token TryReadGuid(int tokenPosition)
	{
		Token result = null;
		int i;
		for (i = 0; i < GuidPrefixLength && m_reader.Peek(i) == "\"\\/Guid("[i]; i++)
		{
		}
		if (i == GuidPrefixLength)
		{
			result = new Token(JsonTokenType.Guid, tokenPosition);
			m_reader.Skip("\"\\/Guid(".Length);
			int j;
			for (j = 0; j < m_tryReadGuidByteBuf.Length; j++)
			{
				m_tryReadGuidByteBuf[j] = 0;
			}
			int k;
			for (k = 0; k < m_tryReadGuidIntBuf.Length; k++)
			{
				m_tryReadGuidIntBuf[k] = 0L;
			}
			j = 0;
			k = 0;
			int l;
			int num;
			for (l = 0; (num = m_reader.Read()) != -1; l++)
			{
				switch (num)
				{
				case 48:
				case 49:
				case 50:
				case 51:
				case 52:
				case 53:
				case 54:
				case 55:
				case 56:
				case 57:
					if (k < 3)
					{
						m_tryReadGuidIntBuf[k] = m_tryReadGuidIntBuf[k] * 16 + num - 48;
						continue;
					}
					m_tryReadGuidByteBuf[j / 2] = (byte)(m_tryReadGuidByteBuf[j / 2] * 16 + num - 48);
					j++;
					continue;
				default:
					if (num >= 65 && num <= 70)
					{
						if (k < 3)
						{
							m_tryReadGuidIntBuf[k] = m_tryReadGuidIntBuf[k] * 16 + num - 65 + 10;
							continue;
						}
						m_tryReadGuidByteBuf[j / 2] = (byte)(m_tryReadGuidByteBuf[j / 2] * 16 + num - 65 + 10);
						j++;
						continue;
					}
					if (num >= 97 && num <= 102)
					{
						if (k < 3)
						{
							m_tryReadGuidIntBuf[k] = m_tryReadGuidIntBuf[k] * 16 + num - 97 + 10;
							continue;
						}
						m_tryReadGuidByteBuf[j / 2] = (byte)(m_tryReadGuidByteBuf[j / 2] * 16 + num - 97 + 10);
						j++;
						continue;
					}
					if (num == 45)
					{
						k++;
						continue;
					}
					throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
				case 41:
					break;
				}
				break;
			}
			if (l == 36 && k == 4 && j == 16 && num == 41 && m_reader.Read() == 92 && m_reader.Read() == 47 && m_reader.Read() == 34)
			{
				Guid guidValue = new Guid((int)m_tryReadGuidIntBuf[0], (short)m_tryReadGuidIntBuf[1], (short)m_tryReadGuidIntBuf[2], m_tryReadGuidByteBuf);
				result.GuidValue = guidValue;
				SkipToNextToken();
				IncreaseObjectCount();
				return result;
			}
			throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
		}
		return result;
	}

	private Token TryReadByteArray(int tokenPosition)
	{
		Token result = null;
		int i;
		for (i = 0; i < ByteArrayPrefixLength && m_reader.Peek(i) == "\"\\/Base64Binary("[i]; i++)
		{
		}
		if (i == ByteArrayPrefixLength)
		{
			result = new Token(JsonTokenType.ByteArray, tokenPosition);
			m_reader.Skip(ByteArrayPrefixLength);
			StringBuilder stringBuilder = new StringBuilder();
			int num;
			while ((num = m_reader.Read()) != -1 && num != 41)
			{
				stringBuilder.Append((char)num);
			}
			if (num == 41 && m_reader.Read() == 92 && m_reader.Read() == 47 && m_reader.Read() == 34)
			{
				string text = stringBuilder.ToString();
				text = text.Replace("\\u002f", "/");
				text = text.Replace("\\u002F", "/");
				byte[] byteArrayValue = Convert.FromBase64String(text);
				result.ByteArrayValue = byteArrayValue;
				SkipToNextToken();
				IncreaseObjectCount();
				return result;
			}
			throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
		}
		return result;
	}

	private Token TryReadStreamLink(int tokenPosition)
	{
		Token result = null;
		int i;
		for (i = 0; i < StreamLinkPrefixLength && m_reader.Peek(i) == "\"\\/Binary("[i]; i++)
		{
		}
		if (i == StreamLinkPrefixLength)
		{
			result = new Token(JsonTokenType.StreamLink, tokenPosition);
			m_reader.Skip(StreamLinkPrefixLength);
			StringBuilder stringBuilder = new StringBuilder();
			int num;
			while ((num = m_reader.Read()) != -1 && num != 41)
			{
				stringBuilder.Append((char)num);
			}
			if (num == 41 && m_reader.Read() == 92 && m_reader.Read() == 47 && m_reader.Read() == 34)
			{
				string str = stringBuilder.ToString();
				str = HttpUtility.UrlDecode(str);
				result.StringValue = str;
				SkipToNextToken();
				IncreaseObjectCount();
				return result;
			}
			throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
		}
		return result;
	}

	private void IncreaseObjectCount()
	{
		if (m_scopes.Count > 0)
		{
			m_scopes.Peek().ObjectCount++;
		}
	}

	private bool Hex4ToInt(char[] hexChars, out int n)
	{
		n = 0;
		for (int i = 0; i < hexChars.Length; i++)
		{
			n <<= 4;
			char c = hexChars[i];
			if (c >= '0' && c <= '9')
			{
				n += c - 48;
				continue;
			}
			if (c >= 'a' && c <= 'f')
			{
				n += c - 97 + 10;
				continue;
			}
			if (c >= 'A' && c <= 'F')
			{
				n += c - 65 + 10;
				continue;
			}
			return false;
		}
		return true;
	}

	private string DecodeString(int tokenPosition, bool isName)
	{
		int num = m_reader.Read();
		if (num != 34 && num != 39)
		{
			throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
		}
		int num2 = num;
		StringBuilder decodeStringBuf = m_decodeStringBuf;
		decodeStringBuf.Length = 0;
		bool flag = false;
		char[] decodeStringHexChars = m_decodeStringHexChars;
		bool flag2 = false;
		bool flag3 = isName || (m_options & JsonReaderOptions.IgnoreStringValue) == 0;
		while (!flag && (num = m_reader.Read()) != -1)
		{
			if (flag2)
			{
				char value;
				switch (num)
				{
				case 117:
				{
					int num3 = m_reader.Read(decodeStringHexChars, 4);
					if (num3 == 4)
					{
						int n = 0;
						if (Hex4ToInt(decodeStringHexChars, out n))
						{
							value = (char)n;
							break;
						}
						throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
					}
					throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
				}
				case 116:
					value = '\t';
					break;
				case 114:
					value = '\r';
					break;
				case 110:
					value = '\n';
					break;
				case 39:
					value = '\'';
					break;
				case 34:
					value = '"';
					break;
				case 92:
					value = '\\';
					break;
				case 47:
					value = '/';
					break;
				case 98:
					value = '\b';
					break;
				case 102:
					value = '\f';
					break;
				default:
					throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
				}
				if (flag3)
				{
					decodeStringBuf.Append(value);
				}
				flag2 = false;
			}
			else if (num == 92)
			{
				flag2 = true;
			}
			else if (num == num2)
			{
				flag = true;
			}
			else if (flag3)
			{
				decodeStringBuf.Append((char)num);
			}
		}
		if (!flag)
		{
			throw new FormatException(Resources.GetString("JsonNotWellFormated", tokenPosition));
		}
		return decodeStringBuf.ToString();
	}

	public void Dispose()
	{
		if (m_reader != null)
		{
			m_reader.Dispose();
		}
	}
}
