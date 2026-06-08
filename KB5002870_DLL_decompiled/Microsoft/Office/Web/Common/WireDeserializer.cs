using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.Office.Web.Common;

public class WireDeserializer
{
	private class StreamBasedWireDeserializer : WireDeserializerCore
	{
		public static class StringBuilderCache
		{
			[ThreadStatic]
			private static StringBuilder CachedInstance;

			private const int MAX_BUILDER_SIZE = 360;

			public static StringBuilder Acquire(int capacity = 16)
			{
				if (capacity <= 360)
				{
					StringBuilder cachedInstance = CachedInstance;
					if (cachedInstance != null && capacity <= cachedInstance.Capacity)
					{
						CachedInstance = null;
						cachedInstance.Clear();
						return cachedInstance;
					}
				}
				return new StringBuilder(capacity);
			}

			public static void Release(StringBuilder sb)
			{
				if (sb.Capacity <= 360)
				{
					CachedInstance = sb;
				}
			}

			public static string GetStringAndRelease(StringBuilder sb)
			{
				string result = sb.ToString();
				Release(sb);
				return result;
			}
		}

		private static class DictionaryDeserializationProvider<T>
		{
			private static readonly Lazy<bool> _isSupported = new Lazy<bool>(() => typeof(T).IsPrimitive || typeof(T) == typeof(string));

			private static readonly Lazy<Func<string, T>> DeserializationDelegate = new Lazy<Func<string, T>>(CreateDeserializationDelegate);

			public static bool IsSupported => _isSupported.Value;

			public static T Deserialize(string input)
			{
				return DeserializationDelegate.Value(input);
			}

			private static Func<string, T> CreateDeserializationDelegate()
			{
				ParameterExpression parameterExpression = Expression.Parameter(typeof(string), "input");
				return Expression.Lambda<Func<string, T>>(GetConvertCall(parameterExpression), new ParameterExpression[1] { parameterExpression }).Compile();
			}

			private static Expression GetConvertCall(Expression input)
			{
				Type typeFromHandle = typeof(T);
				Expression expression = Expression.Constant(CultureInfo.InvariantCulture);
				if (typeFromHandle == typeof(sbyte))
				{
					return Expression.Call(GetConvertMethodInfo("ToSByte"), input, expression);
				}
				if (typeFromHandle == typeof(byte))
				{
					return Expression.Call(GetConvertMethodInfo("ToByte"), input, expression);
				}
				if (typeFromHandle == typeof(short))
				{
					return Expression.Call(GetConvertMethodInfo("ToInt16"), input, expression);
				}
				if (typeFromHandle == typeof(ushort))
				{
					return Expression.Call(GetConvertMethodInfo("ToUInt16"), input, expression);
				}
				if (typeFromHandle == typeof(int))
				{
					return Expression.Call(GetConvertMethodInfo("ToInt32"), input, expression);
				}
				if (typeFromHandle == typeof(uint))
				{
					return Expression.Call(GetConvertMethodInfo("ToUInt32"), input, expression);
				}
				if (typeFromHandle == typeof(long))
				{
					return Expression.Call(GetConvertMethodInfo("ToInt64"), input, expression);
				}
				if (typeFromHandle == typeof(ulong))
				{
					return Expression.Call(GetConvertMethodInfo("ToUInt64"), input, expression);
				}
				if (typeFromHandle == typeof(float))
				{
					return Expression.Call(GetConvertMethodInfo("ToSingle"), input, expression);
				}
				if (typeFromHandle == typeof(double))
				{
					return Expression.Call(GetConvertMethodInfo("ToDouble"), input, expression);
				}
				if (typeFromHandle == typeof(bool))
				{
					return Expression.Call(GetConvertMethodInfo("ToBoolean"), input, expression);
				}
				if (typeFromHandle == typeof(string))
				{
					return input;
				}
				return Expression.Convert(Expression.Call(typeof(Convert), "ChangeType", null, input, Expression.Constant(typeFromHandle), expression), typeFromHandle);
			}

			private static MethodInfo GetConvertMethodInfo(string methodName)
			{
				return typeof(Convert).GetMethod(methodName, BindingFlags.Static | BindingFlags.Public, null, CallingConventions.Any, new Type[2]
				{
					typeof(string),
					typeof(IFormatProvider)
				}, null);
			}
		}

		[ThreadStatic]
		private static char[] _unicodeArray;

		private readonly TextReader _source;

		private readonly bool _useCustomDelegatesWhenDeserializingDictionaries;

		private readonly bool _useCommonStringMatchingWhenDeserializingKeys;

		private readonly bool _logWhenKeyNotMatchedAsCommonString;

		private char[] UnicodeArray => _unicodeArray ?? (_unicodeArray = new char[4]);

		private StreamBasedWireDeserializer()
		{
			_useCustomDelegatesWhenDeserializingDictionaries = Config.GetValue("UseCustomDelegatesWhenDeserializingDictionaries", defaultValue: true);
			_useCommonStringMatchingWhenDeserializingKeys = Config.GetValue("UseCommonStringMatchingWhenDeserializingKeys", defaultValue: true);
			_logWhenKeyNotMatchedAsCommonString = Config.GetValue("LogWhenKeyNotMatchedAsCommonStringInWireDeserializer", defaultValue: false);
		}

		public StreamBasedWireDeserializer(string serialization)
			: this()
		{
			_source = new StringReader(serialization);
		}

		public StreamBasedWireDeserializer(Stream stream)
			: this()
		{
			_source = new StreamReader(stream);
		}

		public override bool MoveNext()
		{
			if (PeekCharOrThrowIfEndOfStream() == '}')
			{
				_source.Read();
				return false;
			}
			return true;
		}

		public override string GetCurrent()
		{
			return ExpectKeyAndAdvanceToValue();
		}

		public override string GetUnknownValue()
		{
			StringBuilder sb = StringBuilderCache.Acquire();
			GetUnknownValueHandler(sb);
			return StringBuilderCache.GetStringAndRelease(sb);
		}

		private void MoveToNextElement()
		{
			if (_source.Peek() != -1)
			{
				SkipOverWhitespace();
				if (PeekCharOrThrowIfEndOfStream() == ',')
				{
					_source.Read();
				}
				SkipOverWhitespace();
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void SkipOverWhitespace()
		{
			while (IsWhiteSpace(PeekCharOrThrowIfEndOfStream()))
			{
				_source.Read();
			}
		}

		public unsafe override string ExpectKeyAndAdvanceToValue()
		{
			SkipOverWhitespace();
			if (_source.Read() != 34)
			{
				throw new InvalidSerializationException("Expecting \" (did you forget to retrieve the value?)");
			}
			string result = null;
			if (_useCommonStringMatchingWhenDeserializingKeys)
			{
				char* ptr = stackalloc char[38];
				int num = 0;
				char c;
				while (num < 38 && (c = ReadCharOrThrowIfEndOfStream()) != '"')
				{
					*(char*)((byte*)ptr + checked(unchecked((nint)checked(num++)) * (nint)2)) = c;
				}
				if (num == 38 || !WireDeserializerCommonStringsMatching.TryGetCommonString(ptr, num, out result))
				{
					result = new string(ptr, 0, num);
					if (num == 38)
					{
						StringBuilder stringBuilder = StringBuilderCache.Acquire();
						stringBuilder.Append(result);
						while ((c = ReadCharOrThrowIfEndOfStream()) != '"')
						{
							stringBuilder.Append(c);
						}
						result = StringBuilderCache.GetStringAndRelease(stringBuilder);
					}
					if (_logWhenKeyNotMatchedAsCommonString)
					{
						Log.TraceTag(1u, (LogCategory)29, Log.Level.Verbose, "WireDeserializer.ExpectKeyAndAdvanceToValue: Key not matched: " + result);
					}
				}
				Log.ShipAssertTag(1u, (LogCategory)29, result != null, "deserialized key shouldn't be null.");
			}
			else
			{
				StringBuilder stringBuilder2 = StringBuilderCache.Acquire();
				char value;
				while ((value = ReadCharOrThrowIfEndOfStream()) != '"')
				{
					stringBuilder2.Append(value);
				}
				result = StringBuilderCache.GetStringAndRelease(stringBuilder2);
			}
			SkipOverWhitespace();
			if (!IsKeyValueSeparator((char)checked((ushort)_source.Read())))
			{
				throw new InvalidSerializationException("Expecting : between key and value");
			}
			SkipOverWhitespace();
			return result;
		}

		public override string InternalGetValueAsSimpleType(bool dontDecode = false)
		{
			bool flag = false;
			StringBuilder stringBuilder = StringBuilderCache.Acquire();
			char c = (char)checked((ushort)_source.Peek());
			bool flag2 = c == '"';
			if (flag2)
			{
				_source.Read();
				stringBuilder.Append('"');
				while (true)
				{
					c = ReadCharOrThrowIfEndOfStream();
					switch (c)
					{
					case '\\':
						flag = true;
						stringBuilder.Append(c);
						stringBuilder.Append(ReadCharOrThrowIfEndOfStream());
						continue;
					case '"':
						break;
					default:
						stringBuilder.Append(c);
						continue;
					}
					break;
				}
				stringBuilder.Append('"');
			}
			else
			{
				while (true)
				{
					c = PeekCharOrThrowIfEndOfStream();
					if (IsStartNewLevelDelimiter(c))
					{
						throw new InvalidSerializationException("Not expecting " + c);
					}
					if (c == '\\')
					{
						flag = true;
						stringBuilder.Append(c);
						_source.Read();
						stringBuilder.Append(ReadCharOrThrowIfEndOfStream());
						continue;
					}
					if (IsValuesSeparator(c) || IsEndNewLevelDelimiter(c))
					{
						break;
					}
					stringBuilder.Append(c);
					_source.Read();
				}
			}
			string text;
			if (flag2 && !dontDecode)
			{
				text = ((!flag) ? stringBuilder.ToString(1, checked(stringBuilder.Length - 2)) : DecodeString(stringBuilder));
				StringBuilderCache.Release(stringBuilder);
			}
			else
			{
				text = StringBuilderCache.GetStringAndRelease(stringBuilder);
				if (text.Length == 4 && text.Equals("null", StringComparison.OrdinalIgnoreCase))
				{
					text = null;
				}
			}
			MoveToNextElement();
			return text;
		}

		public override void InternalGetValueAsComplexType(ObjectDeserializationCallback handler)
		{
			SkipOverWhitespace();
			char c;
			if ((c = ReadCharOrThrowIfEndOfStream()) != '{')
			{
				CheckForNullString(c, "Expecting { or null during object deserialization");
			}
			else
			{
				SkipOverWhitespace();
				handler();
			}
			MoveToNextElement();
		}

		private string DecodeString(StringBuilder sb)
		{
			checked
			{
				try
				{
					int num = sb.Length - 1;
					char[] array = new char[num];
					int num2 = 1;
					int num3 = 0;
					while (num2 < num)
					{
						char c = sb[num2];
						if (c == '\\')
						{
							char c2 = sb[num2 + 1];
							switch (c2)
							{
							case '"':
							case '/':
							case '\\':
								array[num3] = c2;
								num2++;
								break;
							case 'u':
							{
								sb.CopyTo(num2 + 2, UnicodeArray, 0, 4);
								char c3 = Convert.ToChar(int.Parse(new string(UnicodeArray), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture));
								array[num3] = c3;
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
								throw new InvalidSerializationException("Encountered unexpected encoded character");
							}
						}
						else
						{
							array[num3] = c;
						}
						num2++;
						num3++;
					}
					return new string(array, 0, num3);
				}
				catch (OverflowException e)
				{
					throw new InvalidSerializationException(string.Format(CultureInfo.InvariantCulture, "Overflow exception decoding {0}", new object[1] { StringBuilderCache.GetStringAndRelease(sb) }), e);
				}
			}
		}

		public override IWireDeserializable InternalGetValueAsComplexTypeWithFactory(ClassInstanceCreator creator, ComplexTypeThroughFactoryCallback handler)
		{
			SkipOverWhitespace();
			IWireDeserializable wireDeserializable = null;
			char c = ReadCharOrThrowIfEndOfStream();
			if (c != '[')
			{
				CheckForNullString(c, "Expecting [ or null during 'object with inheritance' deserialization");
			}
			else
			{
				SkipOverWhitespace();
				int classId = GetInt();
				wireDeserializable = creator(classId);
				handler(wireDeserializable);
				_source.Read();
			}
			MoveToNextElement();
			return wireDeserializable;
		}

		public override void InternalGetListItems(GetListItemsHandler handlerForEachItem)
		{
			SkipOverWhitespace();
			char c = ReadCharOrThrowIfEndOfStream();
			if (c != '[')
			{
				CheckForNullString(c, "Execting [ or null during list deserialization");
			}
			else
			{
				SkipOverWhitespace();
				while (PeekCharOrThrowIfEndOfStream() != ']')
				{
					handlerForEachItem();
					MoveToNextElement();
				}
				_source.Read();
			}
			MoveToNextElement();
		}

		protected override bool IsTypeSupportedForDictionaryKeyAndValue<T>()
		{
			if (!_useCustomDelegatesWhenDeserializingDictionaries)
			{
				return base.IsTypeSupportedForDictionaryKeyAndValue<T>();
			}
			return DictionaryDeserializationProvider<T>.IsSupported;
		}

		protected override T DeserializeForDictionaryKeyOrValue<T>(string input)
		{
			if (!_useCustomDelegatesWhenDeserializingDictionaries)
			{
				return base.DeserializeForDictionaryKeyOrValue<T>(input);
			}
			return DictionaryDeserializationProvider<T>.Deserialize(input);
		}

		private void GetUnknownValueHandler(StringBuilder sb)
		{
			SkipOverWhitespace();
			switch (PeekCharOrThrowIfEndOfStream())
			{
			case '[':
				GetListItemsAsString(sb, GetUnknownValueHandler);
				break;
			case '{':
				GetComplexItemAsString(sb, GetUnknownValueHandler);
				break;
			default:
				sb.Append(InternalGetValueAsSimpleType(dontDecode: true));
				break;
			}
		}

		private void GetListItemsAsString(StringBuilder sb, Action<StringBuilder> handlerForEachItem)
		{
			SkipOverWhitespace();
			char c = ReadCharOrThrowIfEndOfStream();
			if (c != '[')
			{
				CheckForNullString(c, "Execting [ or null during list deserialization");
			}
			else
			{
				sb.Append('[');
				SkipOverWhitespace();
				bool flag = true;
				while (PeekCharOrThrowIfEndOfStream() != ']')
				{
					if (!flag)
					{
						sb.Append(',');
					}
					flag = false;
					handlerForEachItem(sb);
					MoveToNextElement();
				}
				sb.Append(']');
				_source.Read();
			}
			MoveToNextElement();
		}

		private void GetComplexItemAsString(StringBuilder sb, Action<StringBuilder> handlerForEachItem)
		{
			SkipOverWhitespace();
			char c = ReadCharOrThrowIfEndOfStream();
			if (c != '{')
			{
				CheckForNullString(c, "Execting { during complex type deserialization");
			}
			else
			{
				sb.Append('{');
				SkipOverWhitespace();
				bool flag = true;
				while (PeekCharOrThrowIfEndOfStream() != '}')
				{
					if (!flag)
					{
						sb.Append(',');
					}
					flag = false;
					string value = InternalGetValueAsSimpleType(dontDecode: true);
					sb.Append(value);
					SkipOverWhitespace();
					if (ReadCharOrThrowIfEndOfStream() != ':')
					{
						throw new InvalidSerializationException("Expected ':' - Something's wrong.");
					}
					sb.Append(':');
					handlerForEachItem(sb);
					MoveToNextElement();
				}
				sb.Append('}');
				_source.Read();
			}
			MoveToNextElement();
		}

		private void CheckForNullString(char c, string exceptionMessage)
		{
			char[] unicodeArray = UnicodeArray;
			unicodeArray[0] = c;
			if (_source.ReadBlock(unicodeArray, 1, 3) != 3 || !new string(unicodeArray).Equals("NULL", StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidSerializationException(exceptionMessage);
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private char ReadCharOrThrowIfEndOfStream()
		{
			int num = _source.Read();
			if (num == -1)
			{
				ThrowInvalidSerializationException();
			}
			return (char)checked((ushort)num);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private char PeekCharOrThrowIfEndOfStream()
		{
			int num = _source.Peek();
			if (num == -1)
			{
				ThrowInvalidSerializationException();
			}
			return (char)checked((ushort)num);
		}

		private static void ThrowInvalidSerializationException()
		{
			throw new InvalidSerializationException("Unexpected end of input stream.");
		}
	}

	protected delegate void ComplexTypeThroughFactoryCallback(IWireDeserializable obj);

	public delegate IWireDeserializable ClassInstanceCreator(int classId);

	public delegate void ListItemCallback();

	public delegate void ObjectDeserializationCallback();

	public delegate void KeyValueCallback();

	private abstract class WireDeserializerCore
	{
		public delegate void GetListItemsHandler();

		public abstract bool MoveNext();

		public abstract string GetCurrent();

		public abstract string GetUnknownValue();

		public abstract string ExpectKeyAndAdvanceToValue();

		public abstract string InternalGetValueAsSimpleType(bool dontDecode = false);

		public abstract void InternalGetValueAsComplexType(ObjectDeserializationCallback handler);

		public abstract IWireDeserializable InternalGetValueAsComplexTypeWithFactory(ClassInstanceCreator creator, ComplexTypeThroughFactoryCallback handler);

		public abstract void InternalGetListItems(GetListItemsHandler handlerForEachItem);

		public int GetInt()
		{
			string value = InternalGetValueAsSimpleType();
			try
			{
				return Convert.ToInt32(value, CultureInfo.InvariantCulture);
			}
			catch (FormatException e)
			{
				throw new InvalidSerializationException("Invalid format exception", e);
			}
			catch (OverflowException e2)
			{
				throw new InvalidSerializationException("Overflow exception", e2);
			}
		}

		protected bool IsStartNewLevelDelimiter(char c)
		{
			if (c != '{')
			{
				return c == '[';
			}
			return true;
		}

		protected bool IsEndNewLevelDelimiter(char c)
		{
			if (c != '}')
			{
				return c == ']';
			}
			return true;
		}

		protected bool IsValuesSeparator(char c)
		{
			return c == ',';
		}

		protected bool IsKeyValueSeparator(char c)
		{
			return c == ':';
		}

		protected bool IsWhiteSpace(char c)
		{
			return char.IsWhiteSpace(c);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public TKey ChangeTypeForDictionaryKey<TKey>()
		{
			return ChangeTypeForDictionaryKeyOrValue<TKey>("Dictionary key is of an unsupported type", "Invalid key", "Dictionary key is of an unsupported type");
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public TValue ChangeTypeForDictionaryValue<TValue>()
		{
			return ChangeTypeForDictionaryKeyOrValue<TValue>("Dictionary value is of an unsupported type", "Invalid value", "Dictionary value is of an unsupported type");
		}

		private T ChangeTypeForDictionaryKeyOrValue<T>(string invalidCastExceptionMessage, string argumentNullExceptionMessage, string otherExceptionMessage)
		{
			if (IsTypeSupportedForDictionaryKeyAndValue<T>())
			{
				string input = InternalGetValueAsSimpleType();
				try
				{
					return DeserializeForDictionaryKeyOrValue<T>(input);
				}
				catch (InvalidCastException e)
				{
					throw new InvalidSerializationException(invalidCastExceptionMessage, e);
				}
				catch (ArgumentNullException e2)
				{
					throw new InvalidSerializationException(argumentNullExceptionMessage, e2);
				}
			}
			throw new InvalidSerializationException(otherExceptionMessage);
		}

		protected virtual bool IsTypeSupportedForDictionaryKeyAndValue<T>()
		{
			if (!typeof(T).IsPrimitive)
			{
				return typeof(T) == typeof(string);
			}
			return true;
		}

		protected virtual T DeserializeForDictionaryKeyOrValue<T>(string input)
		{
			return (T)Convert.ChangeType(input, typeof(T), CultureInfo.InvariantCulture);
		}
	}

	private class StringBasedWireSerializer : WireDeserializerCore
	{
		private int _index;

		private string _serialization;

		private int _cachedLength;

		public StringBasedWireSerializer(string serialization)
		{
			SetSerialization(serialization);
		}

		public StringBasedWireSerializer(Stream stream)
		{
			using StreamReader streamReader = new StreamReader(stream);
			SetSerialization(streamReader.ReadToEnd());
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

		public override bool MoveNext()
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

		public override string GetCurrent()
		{
			return ExpectKeyAndAdvanceToValue();
		}

		internal void GetUnknownValueHandler()
		{
			switch (_serialization[_index])
			{
			case '[':
				InternalGetListItems(GetUnknownValueHandler);
				break;
			case '{':
				InternalGetValueAsComplexType(GetUnknownValueHandler);
				break;
			default:
				InternalGetValueAsSimpleType();
				break;
			}
		}

		public override string GetUnknownValue()
		{
			int index = _index;
			GetUnknownValueHandler();
			checked
			{
				int num = ((_index < _cachedLength - 1) ? (_index - 1) : _index);
				return _serialization.Substring(index, num - index);
			}
		}

		public override string ExpectKeyAndAdvanceToValue()
		{
			SkipOverWhitespace();
			if (_serialization[_index] != '"')
			{
				throw new InvalidSerializationException("Expecting \" (did you forget to retrieve the value?)");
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
					throw new InvalidSerializationException("Index out of range", e);
				}
				string result = _serialization.Substring(num + 1, _index - num - 1);
				_index++;
				SkipOverWhitespace();
				if (!IsKeyValueSeparator(_serialization[_index]))
				{
					throw new InvalidSerializationException("Expecting : between key and value");
				}
				_index++;
				SkipOverWhitespace();
				return result;
			}
		}

		public override string InternalGetValueAsSimpleType(bool dontDecode = false)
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
							throw new InvalidSerializationException("Not expecting " + _serialization[_index]);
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
					throw new InvalidSerializationException("Index out of range", e);
				}
				string text = _serialization.Substring(index, _index - index);
				string result = (flag ? DecodeString(text) : ((text.ToUpperInvariant().CompareTo("NULL") != 0) ? text : null));
				MoveToNextElement();
				return result;
			}
		}

		public override void InternalGetValueAsComplexType(ObjectDeserializationCallback handler)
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
							throw new InvalidSerializationException("Expecting { or null during object deserialization");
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
					throw new InvalidSerializationException("Serialization is not long enough", e);
				}
				catch (IndexOutOfRangeException e2)
				{
					throw new InvalidSerializationException("Index out of range", e2);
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
								throw new InvalidSerializationException("Encountered unexpected encoded character");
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

		public override IWireDeserializable InternalGetValueAsComplexTypeWithFactory(ClassInstanceCreator creator, ComplexTypeThroughFactoryCallback handler)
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
							throw new InvalidSerializationException("Expecting [ or null during 'object with inheritance' deserialization");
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
					throw new InvalidSerializationException("Serialization is not long enough", e);
				}
				catch (IndexOutOfRangeException e2)
				{
					throw new InvalidSerializationException("Index out of range", e2);
				}
			}
		}

		public override void InternalGetListItems(GetListItemsHandler handlerForEachItem)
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
							throw new InvalidSerializationException("Execting [ or null during list deserialization");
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
					throw new InvalidSerializationException("Serialization is not long enough", e);
				}
				catch (IndexOutOfRangeException e2)
				{
					throw new InvalidSerializationException("Index out of range", e2);
				}
			}
		}
	}

	private readonly WireDeserializerCore _core;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public string Current => _core.GetCurrent();

	public WireDeserializer(string serialization)
		: this(serialization, Config.GetValue("UseStreamBasedWireDeserializer", defaultValue: true))
	{
	}

	public WireDeserializer(Stream serialization)
		: this(serialization, Config.GetValue("UseStreamBasedWireDeserializer", defaultValue: true))
	{
	}

	internal WireDeserializer(string serialization, bool useStreamBasedDeserializer)
	{
		_core = (useStreamBasedDeserializer ? ((WireDeserializerCore)new StreamBasedWireDeserializer(serialization)) : ((WireDeserializerCore)new StringBasedWireSerializer(serialization)));
	}

	internal WireDeserializer(Stream serialization, bool useStreamBasedDeserializer)
	{
		_core = (useStreamBasedDeserializer ? ((WireDeserializerCore)new StreamBasedWireDeserializer(serialization)) : ((WireDeserializerCore)new StringBasedWireSerializer(serialization)));
	}

	public static void Deserialize<T>(string serialization, out T objectToDeserialize) where T : IWireDeserializable, new()
	{
		WireDeserializer wireDeserializer = new WireDeserializer(serialization);
		objectToDeserialize = wireDeserializer.GetObject<T>();
	}

	public static void Deserialize<T>(Stream stream, out T objectToDeserialize) where T : IWireDeserializable, new()
	{
		WireDeserializer wireDeserializer = new WireDeserializer(stream);
		objectToDeserialize = wireDeserializer.GetObject<T>();
	}

	internal static void Deserialize<T>(string serialization, bool useStreamBasedDeserializer, out T objectToDeserialize) where T : IWireDeserializable, new()
	{
		WireDeserializer wireDeserializer = new WireDeserializer(serialization, useStreamBasedDeserializer);
		objectToDeserialize = wireDeserializer.GetObject<T>();
	}

	public sbyte GetSByte()
	{
		string value = _core.InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToSByte(value, CultureInfo.InvariantCulture);
		}
		catch (ArgumentNullException e)
		{
			throw new InvalidSerializationException("Argument null exception", e);
		}
		catch (FormatException e2)
		{
			throw new InvalidSerializationException("Invalid format exception", e2);
		}
		catch (OverflowException e3)
		{
			throw new InvalidSerializationException("Overflow exception", e3);
		}
	}

	public byte GetByte()
	{
		string value = _core.InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToByte(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException("Invalid format exception", e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException("Overflow exception", e2);
		}
	}

	public short GetShort()
	{
		string value = _core.InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToInt16(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException("Invalid format exception", e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException("Overflow exception", e2);
		}
	}

	public ushort GetUShort()
	{
		string value = _core.InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToUInt16(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException("Invalid format exception", e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException("Overflow exception", e2);
		}
	}

	public int GetInt()
	{
		return _core.GetInt();
	}

	public uint GetUInt()
	{
		string value = _core.InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException("Invalid format exception", e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException("Overflow exception", e2);
		}
	}

	public long GetLong()
	{
		string value = _core.InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToInt64(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException("Invalid format exception", e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException("Overflow exception", e2);
		}
	}

	public ulong GetUlong()
	{
		string value = _core.InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException("Invalid format exception", e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException("Overflow exception", e2);
		}
	}

	public float GetFloat()
	{
		string value = _core.InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToSingle(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException("Invalid format exception", e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException("Overflow exception", e2);
		}
	}

	public double GetDouble()
	{
		string value = _core.InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException("Invalid format exception", e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException("Overflow exception", e2);
		}
	}

	public bool GetBoolean()
	{
		string value = _core.InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException("Invalid format exception", e);
		}
	}

	public long GetEnum()
	{
		string value = _core.InternalGetValueAsSimpleType();
		try
		{
			return Convert.ToInt64(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException e)
		{
			throw new InvalidSerializationException("Invalid format exception", e);
		}
		catch (OverflowException e2)
		{
			throw new InvalidSerializationException("Overflow exception", e2);
		}
	}

	public string GetString()
	{
		return _core.InternalGetValueAsSimpleType();
	}

	public T GetObject<T>() where T : IWireDeserializable, new()
	{
		T obj = new T();
		_core.InternalGetValueAsComplexType(delegate
		{
			ref T reference = ref obj;
			WireDeserializer deserializer = this;
			reference.Deserialize(deserializer);
		});
		return obj;
	}

	public IWireDeserializable GetObjectThroughFactory(ClassInstanceCreator creator)
	{
		return _core.InternalGetValueAsComplexTypeWithFactory(creator, delegate(IWireDeserializable objectCreated)
		{
			_core.InternalGetValueAsComplexType(delegate
			{
				objectCreated.Deserialize(this);
			});
		});
	}

	public void GetObjectThroughCallback(ObjectDeserializationCallback handler)
	{
		_core.InternalGetValueAsComplexType(delegate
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
		_core.InternalGetListItems(delegate
		{
			T item = (T)Convert.ChangeType(_core.InternalGetValueAsSimpleType(), typeof(T), CultureInfo.InvariantCulture);
			list.Add(item);
		});
	}

	public void GetListOfObjects<T>(IList<T> list) where T : IWireDeserializable, new()
	{
		_core.InternalGetListItems(delegate
		{
			T newValue = new T();
			_core.InternalGetValueAsComplexType(delegate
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
		_core.InternalGetListItems(delegate
		{
			IWireDeserializable objectThroughFactory = GetObjectThroughFactory(creator);
			list.Add(objectThroughFactory);
		});
	}

	public void GetListOfObjectsThroughCallback(ListItemCallback handler)
	{
		_core.InternalGetListItems(delegate
		{
			handler();
		});
	}

	public void GetDictionary<TKey, TValue>(IDictionary<TKey, TValue> dictionary)
	{
		GetDictionaryThroughCallback(delegate
		{
			TKey key = _core.ChangeTypeForDictionaryKey<TKey>();
			TValue value = _core.ChangeTypeForDictionaryValue<TValue>();
			KeyValuePair<TKey, TValue> item = new KeyValuePair<TKey, TValue>(key, value);
			dictionary.Add(item);
		});
	}

	public void GetDictionaryThroughCallback(KeyValueCallback keyValueCallback)
	{
		_core.InternalGetListItems(delegate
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
		return _core.MoveNext();
	}

	public string GetUnknownValue()
	{
		return _core.GetUnknownValue();
	}

	public bool HandleValueForUnknownKey(string key, string configName, out string errorMessage)
	{
		bool value = Config.GetValue(configName, defaultValue: false);
		errorMessage = $"Serialized key was not handled [Key: {key}]";
		if (value)
		{
			GetUnknownValue();
			errorMessage += " and was consumed by GetUnknownValue";
			return value;
		}
		if (Config.GetValue("ThrowOnUnknownKeyInHandleValueForUnknownKey", defaultValue: false))
		{
			throw new InvalidSerializationException(errorMessage);
		}
		return value;
	}
}
