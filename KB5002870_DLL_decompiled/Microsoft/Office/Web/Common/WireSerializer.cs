using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.Office.Web.Common;

public class WireSerializer : AWirePrimitiveSerializer
{
	public delegate void SerializationCallback();

	private struct LevelInfo
	{
		public bool wasFirstElement;

		public bool wasWritingKey;
	}

	private interface IWireSerializerWriter
	{
		bool UseExpressionTreeGeneratedDelegates { get; }

		void Append(string value);

		void Append(char value);

		void AddKeyValuePair(string key, string value, bool willWriteKey, bool formatValueAsString = false);

		void AddKeyValuePair(string key, char value, bool willWriteKey);

		void Flush();
	}

	private class StringBuilderBasedWireSerializerWriter : IWireSerializerWriter
	{
		private const int InitialCapacity = 10240;

		public readonly StringBuilder SerializationBuilder;

		public bool UseExpressionTreeGeneratedDelegates => false;

		public StringBuilderBasedWireSerializerWriter()
		{
			SerializationBuilder = new StringBuilder(10240);
		}

		public void Append(string value)
		{
			SerializationBuilder.Append(value);
		}

		public void Append(char value)
		{
			SerializationBuilder.Append(value);
		}

		public void Flush()
		{
		}

		public void AddKeyValuePair(string key, string value, bool willWriteKey, bool formatValueAsString = false)
		{
			if (formatValueAsString)
			{
				value = FormatStringValue(value);
			}
			if (value == null)
			{
				value = "null";
			}
			if (!willWriteKey)
			{
				Append(value);
				return;
			}
			Append('"');
			Append(key);
			Append('"');
			Append(':');
			Append(value);
		}

		public void AddKeyValuePair(string key, char value, bool willWriteKey)
		{
			if (!willWriteKey)
			{
				Append(value);
				return;
			}
			Append('"');
			Append(key);
			Append('"');
			Append(':');
			Append(value);
		}

		private string FormatStringValue(string value)
		{
			if (value == null)
			{
				return null;
			}
			if (!EncodeString(value, out var encodedString))
			{
				encodedString = value;
			}
			return "\"" + encodedString + "\"";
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
	}

	private class StreamWriterBasedWireSerializerWriter : IWireSerializerWriter
	{
		private readonly StreamWriter _writer;

		public bool UseExpressionTreeGeneratedDelegates { get; }

		public StreamWriterBasedWireSerializerWriter(Stream stream)
		{
			_writer = new StreamWriter(stream, Encoding.UTF8, 1, leaveOpen: true);
			UseExpressionTreeGeneratedDelegates = Config.GetValue("UseExpressionTreeGeneratedDelegatesInWireSerializer", defaultValue: true);
		}

		public void Append(string value)
		{
			_writer.Write(value);
		}

		public void Append(char value)
		{
			_writer.Write(value);
		}

		public void Flush()
		{
			_writer.Flush();
		}

		public void AddKeyValuePair(string key, string value, bool willWriteKey, bool formatValueAsString = false)
		{
			if (!willWriteKey)
			{
				if (value == null)
				{
					Append("null");
				}
				else if (formatValueAsString)
				{
					AppendStringValue(value);
				}
				else
				{
					Append(value);
				}
				return;
			}
			Append('"');
			Append(key);
			Append('"');
			Append(':');
			if (value == null)
			{
				Append("null");
			}
			else if (formatValueAsString)
			{
				AppendStringValue(value);
			}
			else
			{
				Append(value);
			}
		}

		public void AddKeyValuePair(string key, char value, bool willWriteKey)
		{
			if (!willWriteKey)
			{
				Append(value);
				return;
			}
			Append('"');
			Append(key);
			Append('"');
			Append(':');
			Append(value);
		}

		private void AppendStringValue(string value)
		{
			Append('"');
			AppendEncodedString(value);
			Append('"');
		}

		private void AppendEncodedString(string str)
		{
			int length = str.Length;
			for (int i = 0; i < length; i = checked(i + 1))
			{
				char c = str[i];
				if (CharNeedsUnicodeEscaping(c))
				{
					Append('\\');
					Append('u');
					Append("0123456789ABCDEF"[(c & 0xF000) >> 12]);
					Append("0123456789ABCDEF"[(c & 0xF00) >> 8]);
					Append("0123456789ABCDEF"[(c & 0xF0) >> 4]);
					Append("0123456789ABCDEF"[c & 0xF]);
				}
				else if (c == '\\' || c == '"')
				{
					Append('\\');
					Append(c);
				}
				else
				{
					Append(c);
				}
			}
		}
	}

	private bool _isFirstElementAtCurrentLevel = true;

	protected bool _willWriteKey = true;

	private const string _hexForEncoding = "0123456789ABCDEF";

	private static readonly ushort[] ScriptCharMapSource = new ushort[96]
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

	private static readonly bool[] ScriptCharMap = ScriptCharMapSource.Select((ushort ch, int i) => i < 32 || ch != 0).ToArray();

	private readonly IWireSerializerWriter _writer;

	private Func<string> _getSerializationAsString;

	private static readonly ConcurrentDictionary<Type, Action<WireSerializer, string, object, bool>> _addDictionaryOrListDelegates = new ConcurrentDictionary<Type, Action<WireSerializer, string, object, bool>>();

	public override string Serialization => _getSerializationAsString();

	public WireSerializer()
		: this(Config.GetValue("UseStreamBasedWireSerializer", defaultValue: true))
	{
	}

	public WireSerializer(Stream stream)
		: this(stream, Config.GetValue("UseStreamBasedWireSerializer", defaultValue: true))
	{
	}

	private WireSerializer(Stream stream, bool useStreamWriterBasedWireSerializerWriter)
	{
		_getSerializationAsString = delegate
		{
			throw new InvalidOperationException("Serialization can't be read as string when stream was provided.");
		};
		if (useStreamWriterBasedWireSerializerWriter)
		{
			_writer = new StreamWriterBasedWireSerializerWriter(stream);
		}
		else
		{
			_writer = new StringBuilderBasedWireSerializerWriter();
		}
	}

	private WireSerializer(bool useStreamWriterBasedWireSerializerWriter)
	{
		if (useStreamWriterBasedWireSerializerWriter)
		{
			MemoryStream memoryStream = new MemoryStream();
			StreamWriterBasedWireSerializerWriter writer = new StreamWriterBasedWireSerializerWriter(memoryStream);
			_writer = writer;
			_getSerializationAsString = delegate
			{
				writer.Flush();
				memoryStream.Seek(0L, SeekOrigin.Begin);
				using StreamReader streamReader = new StreamReader(memoryStream);
				return streamReader.ReadToEnd();
			};
		}
		else
		{
			StringBuilderBasedWireSerializerWriter writer2 = new StringBuilderBasedWireSerializerWriter();
			_writer = writer2;
			_getSerializationAsString = () => writer2.SerializationBuilder.ToString();
		}
	}

	public static string Serialize(object obj)
	{
		return Serialize(obj, Config.GetValue("UseStreamBasedWireSerializer", defaultValue: true));
	}

	public static void Serialize(object obj, Stream stream)
	{
		Serialize(obj, stream, Config.GetValue("UseStreamBasedWireSerializer", defaultValue: true));
	}

	public static string Serialize(object obj, bool useStreamWriterBasedWireSerializerWriter)
	{
		return new WireSerializer(useStreamWriterBasedWireSerializerWriter).SerializeObject(obj);
	}

	public static void Serialize(object obj, Stream stream, bool useStreamWriterBasedWireSerializerWriter)
	{
		WireSerializer wireSerializer = new WireSerializer(stream, useStreamWriterBasedWireSerializerWriter);
		wireSerializer.SerializeObjectInternal(obj);
		if (wireSerializer._writer is StringBuilderBasedWireSerializerWriter stringBuilderBasedWireSerializerWriter)
		{
			using StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8, 1, leaveOpen: true);
			streamWriter.Write(stringBuilderBasedWireSerializerWriter.SerializationBuilder.ToString());
		}
	}

	public override string SerializeObject(object obj)
	{
		SerializeObjectInternal(obj);
		return Serialization;
	}

	private void SerializeObjectInternal(object obj)
	{
		if (obj != null)
		{
			_willWriteKey = false;
			AddValueFromType("", obj, addAsInheritedObject: false);
			_writer.Flush();
		}
	}

	public override void AddValue(string key, IWireSerializable objectToSerialize)
	{
		AddValue(key, objectToSerialize, addAsInheritedObject: false);
	}

	public override void AddInheritedObject(string key, IWireSerializable objectToSerialize)
	{
		AddValue(key, objectToSerialize, addAsInheritedObject: true);
	}

	public override void AddObjectThroughCallback(string key, SerializationCallback handler)
	{
		InternalAddThroughDelegate(key, isList: false, handler);
	}

	public override void AddValue(string key, IEnumerable list)
	{
		AddValue(key, list, addAsInheritedObjects: false);
	}

	public override void AddInheritedObjects(string key, IList list)
	{
		AddValue(key, list, addAsInheritedObjects: true);
	}

	public override void AddListThroughCallback(string key, SerializationCallback handler)
	{
		InternalAddThroughDelegate(key, isList: true, handler);
	}

	public override void AddValue(string key, IDictionary dictionary)
	{
		AddValue(key, dictionary, addAsInheritedObject: false);
	}

	public override void AddInheritedObjects(string key, IDictionary dictionary)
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
			AddKeyValuePair(key, '[');
			LevelInfo oldLevel = StartNewLevel(startingCollection: true);
			InternalAddValue("", identifiableClass.GetClassId().ToString());
			InternalAddValue("", "{");
			LevelInfo oldLevel2 = StartNewLevel(startingCollection: false);
			objectToSerialize.Serialize(this);
			EndNewLevel(oldLevel2);
			_writer.Append('}');
			EndNewLevel(oldLevel);
			_writer.Append(']');
		}
		else
		{
			AddKeyValuePair(key, '{');
			LevelInfo oldLevel3 = StartNewLevel(startingCollection: false);
			objectToSerialize.Serialize(this);
			EndNewLevel(oldLevel3);
			_writer.Append('}');
		}
		PostAddValue();
	}

	private void AddValue(string key, IEnumerable list, bool addAsInheritedObjects)
	{
		if (TryAddIEnumerableUsingExpressionTreeGeneratedDelegate(key, list, addAsInheritedObjects))
		{
			return;
		}
		PreAddValue();
		AddKeyValuePair(key, '[');
		if (list != null)
		{
			LevelInfo oldLevel = StartNewLevel(startingCollection: true);
			foreach (object item in list)
			{
				AddValueFromType("", item, addAsInheritedObjects);
			}
			EndNewLevel(oldLevel);
		}
		_writer.Append(']');
		PostAddValue();
	}

	private void AddValue(string key, IDictionary dictionary, bool addAsInheritedObject)
	{
		if (TryAddIDictionaryUsingExpressionTreeGeneratedDelegate(key, dictionary, addAsInheritedObject))
		{
			return;
		}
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
		AddKeyValuePair(key, isList ? '[' : '{');
		LevelInfo oldLevel = StartNewLevel(isList);
		handler();
		EndNewLevel(oldLevel);
		_writer.Append(isList ? ']' : '}');
		PostAddValue();
	}

	protected void AddValueFromType(string key, object value, bool addAsInheritedObject)
	{
		if (value == null)
		{
			InternalAddValue("", null);
			return;
		}
		Type type = value.GetType();
		if (type == typeof(sbyte))
		{
			AddValue("", (sbyte)value);
		}
		else if (type == typeof(byte))
		{
			AddValue("", (byte)value);
		}
		else if (type == typeof(short))
		{
			AddValue("", (short)value);
		}
		else if (type == typeof(ushort))
		{
			AddValue("", (ushort)value);
		}
		else if (type == typeof(int))
		{
			AddValue("", (int)value);
		}
		else if (type == typeof(uint))
		{
			AddValue("", (uint)value);
		}
		else if (type == typeof(long))
		{
			AddValue("", (long)value);
		}
		else if (type == typeof(Enum))
		{
			AddValue("", Convert.ToInt64(value, CultureInfo.InvariantCulture));
		}
		else if (type == typeof(ulong))
		{
			AddValue("", (ulong)value);
		}
		else if (type == typeof(float))
		{
			AddValue("", (float)value);
		}
		else if (type == typeof(double))
		{
			AddValue("", (double)value);
		}
		else if (type == typeof(bool))
		{
			AddValue("", (bool)value);
		}
		else if (type == typeof(string))
		{
			AddValue("", (string)value);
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

	protected override void AddKeyValuePair(string key, string value, bool formatValueAsString = false)
	{
		_writer.AddKeyValuePair(key, value, _willWriteKey, formatValueAsString);
	}

	private void AddKeyValuePair(string key, char value)
	{
		_writer.AddKeyValuePair(key, value, _willWriteKey);
	}

	protected override void PreAddValue()
	{
		if (!_isFirstElementAtCurrentLevel)
		{
			_writer.Append(',');
		}
	}

	protected override void PostAddValue()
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

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static bool CharNeedsUnicodeEscaping(char ch)
	{
		if (ch < '\ud800')
		{
			if (ch > '_')
			{
				return false;
			}
			return ScriptCharMap[(uint)ch];
		}
		if (ch > '\udfff')
		{
			return ch >= '\ufffe';
		}
		return true;
	}

	private bool TryAddIDictionaryUsingExpressionTreeGeneratedDelegate(string key, IDictionary dictionary, bool addAsInheritedObject)
	{
		if (_writer.UseExpressionTreeGeneratedDelegates && dictionary != null)
		{
			Type dictionaryType = dictionary.GetType();
			if (dictionaryType.IsGenericType && dictionaryType.GetGenericTypeDefinition() == typeof(Dictionary<, >))
			{
				Action<WireSerializer, string, object, bool> addDictionaryDelegate = _addDictionaryOrListDelegates.GetOrAdd(dictionaryType, (Type dt) => GenerateAddDictionaryDelegate(dt, dictionaryType.GetGenericArguments()));
				InternalAddThroughDelegate(key, isList: true, delegate
				{
					addDictionaryDelegate(this, key, dictionary, addAsInheritedObject);
				});
				return true;
			}
		}
		return false;
	}

	private bool TryAddIEnumerableUsingExpressionTreeGeneratedDelegate(string key, IEnumerable list, bool addAsInheritedObjects)
	{
		if (_writer.UseExpressionTreeGeneratedDelegates && list != null)
		{
			Type listType = list.GetType();
			if (listType.IsGenericType && listType.GetGenericTypeDefinition() == typeof(List<>))
			{
				Action<WireSerializer, string, object, bool> addListDelegate = _addDictionaryOrListDelegates.GetOrAdd(listType, (Type dt) => GenerateAddListDelegate(dt, listType.GetGenericArguments()));
				InternalAddThroughDelegate(key, isList: true, delegate
				{
					addListDelegate(this, key, list, addAsInheritedObjects);
				});
				return true;
			}
		}
		return false;
	}

	private Action<WireSerializer, string, object, bool> GenerateAddListDelegate(Type listType, Type[] typeArgumentTypes)
	{
		Type elementType = typeArgumentTypes[0];
		Type enumeratorType = listType.GetNestedType("Enumerator").MakeGenericType(elementType);
		return GenerateAddInForeachDelegate(listType, enumeratorType, elementType, (Expression current, Expression serializer, Expression addAsInheritedObject) => GetAddValueCall(elementType, serializer, current, addAsInheritedObject));
	}

	private Action<WireSerializer, string, object, bool> GenerateAddDictionaryDelegate(Type dictionaryType, Type[] typeArgumentTypes)
	{
		Type enumeratorType = dictionaryType.GetNestedType("Enumerator").MakeGenericType(typeArgumentTypes[0], typeArgumentTypes[1]);
		Type elementType = typeof(KeyValuePair<, >).MakeGenericType(typeArgumentTypes[0], typeArgumentTypes[1]);
		return GenerateAddInForeachDelegate(dictionaryType, enumeratorType, elementType, (Expression current, Expression serializer, Expression addAsInheritedObject) => Expression.Block(GetAddValueCall(typeArgumentTypes[0], serializer, Expression.Property(current, "Key"), addAsInheritedObject), GetAddValueCall(typeArgumentTypes[1], serializer, Expression.Property(current, "Value"), addAsInheritedObject)));
	}

	private Action<WireSerializer, string, object, bool> GenerateAddInForeachDelegate(Type sourceType, Type enumeratorType, Type elementType, Func<Expression, Expression, Expression, Expression> addValueCallGenerator)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(WireSerializer), "serializer");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(string), "key");
		ParameterExpression parameterExpression3 = Expression.Parameter(typeof(object), "source");
		ParameterExpression parameterExpression4 = Expression.Parameter(typeof(bool), "addAsInheritedObject");
		LabelTarget target = Expression.Label();
		ParameterExpression parameterExpression5 = Expression.Variable(sourceType, "typedSource");
		ParameterExpression parameterExpression6 = Expression.Variable(enumeratorType, "enumerator");
		ParameterExpression parameterExpression7 = Expression.Variable(elementType, "current");
		return Expression.Lambda<Action<WireSerializer, string, object, bool>>(Expression.Block(new ParameterExpression[3] { parameterExpression6, parameterExpression5, parameterExpression7 }, Expression.IfThen(Expression.Equal(parameterExpression3, Expression.Constant(null, sourceType)), Expression.Return(target)), Expression.Assign(parameterExpression5, Expression.TypeAs(parameterExpression3, sourceType)), Expression.IfThen(Expression.Equal(parameterExpression5, Expression.Constant(null, sourceType)), Expression.Return(target)), Expression.Assign(parameterExpression6, Expression.Call((Expression)parameterExpression5, "GetEnumerator", (Type[])null, (Expression[])null)), Expression.Loop(Expression.IfThenElse(Expression.NotEqual(Expression.Call((Expression)parameterExpression6, "MoveNext", (Type[])null, (Expression[])null), Expression.Constant(false, typeof(bool))), Expression.Block(Expression.Assign(parameterExpression7, Expression.Property(parameterExpression6, "Current")), addValueCallGenerator(parameterExpression7, parameterExpression, parameterExpression4)), Expression.Return(target))), Expression.Label(target)), new ParameterExpression[4] { parameterExpression, parameterExpression2, parameterExpression3, parameterExpression4 }).Compile();
	}

	private Expression GetAddValueCall(Type type, Expression serializer, Expression source, Expression addAsInheritedObject)
	{
		Expression expression = Expression.Constant("", typeof(string));
		if (type == typeof(sbyte))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(sbyte)));
		}
		if (type == typeof(byte))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(byte)));
		}
		if (type == typeof(short))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(short)));
		}
		if (type == typeof(ushort))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(ushort)));
		}
		if (type == typeof(int))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(int)));
		}
		if (type == typeof(uint))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(uint)));
		}
		if (type == typeof(long))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(long)));
		}
		if (type == typeof(Enum))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(Expression.Call(typeof(Convert), "ToInt64", null, source, Expression.Property(null, typeof(CultureInfo), "InvariantCulture")), typeof(long)));
		}
		if (type == typeof(ulong))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(ulong)));
		}
		if (type == typeof(float))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(float)));
		}
		if (type == typeof(double))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(double)));
		}
		if (type == typeof(bool))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(bool)));
		}
		if (type == typeof(string))
		{
			return Expression.Call(serializer, typeof(WireSerializer).GetMethod("AddValue", new Type[2]
			{
				typeof(string),
				typeof(string)
			}), expression, Expression.Convert(source, typeof(string)));
		}
		if (typeof(IWireSerializable).IsAssignableFrom(type))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(IWireSerializable)), addAsInheritedObject);
		}
		if (typeof(IDictionary).IsAssignableFrom(type))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(IDictionary)));
		}
		if (typeof(IEnumerable).IsAssignableFrom(type))
		{
			return Expression.Call(serializer, "AddValue", null, expression, Expression.Convert(source, typeof(IEnumerable)), addAsInheritedObject);
		}
		throw new InvalidOperationException();
	}
}
