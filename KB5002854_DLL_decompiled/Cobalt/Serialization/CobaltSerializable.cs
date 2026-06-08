using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Cobalt.Base.IO;

namespace Cobalt.Serialization;

public static class CobaltSerializable
{
	private static Dictionary<Type, MethodInfo> _cachedDeserializeMethods;

	static CobaltSerializable()
	{
		_cachedDeserializeMethods = new Dictionary<Type, MethodInfo>();
		TypeFactory<CobaltBaseTypeFactory>.Register();
	}

	public static Atom Serialize(ICobaltSerializable obj, BinaryHeader binaryHeader = null, int elementId = 1)
	{
		BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(binaryHeader);
		obj.Serialize(binarySerializationWriter, elementId);
		return binarySerializationWriter.FinishAndGetAtom();
	}

	public static void Serialize(ICobaltSerializable obj, CobaltBinaryWriter writer, int elementId = 1)
	{
		BinarySerializationWriter writer2 = new BinarySerializationWriter(writer);
		obj.Serialize(writer2, elementId);
	}

	public static ulong GetSerializedSize(ICobaltSerializable obj, BinaryHeader binaryHeader = null)
	{
		NullStream nullStream = new NullStream();
		BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(nullStream);
		obj.Serialize(binarySerializationWriter, 1);
		binarySerializationWriter.Flush();
		return checked((ulong)nullStream.Length);
	}

	public static object Deserialize(Type objectType, Atom data, BinaryHeader binaryHeader = null)
	{
		CobaltBinaryReader reader = new CobaltBinaryReader(data);
		binaryHeader?.Read(reader);
		MethodInfo deserializeMethod = GetDeserializeMethod(objectType, typeof(SerializationReader));
		return deserializeMethod.Invoke(null, new object[1]
		{
			new BinarySerializationReader(reader)
		});
	}

	public static T Deserialize<T>(Atom data, BinaryHeader binaryHeader = null) where T : ICobaltSerializable
	{
		return (T)Deserialize(typeof(T), data, binaryHeader);
	}

	public static T RoundtripObject<T>(T obj) where T : ICobaltSerializable
	{
		return Deserialize<T>(Serialize(obj));
	}

	public static ICobaltSerializable RoundtripObject(ICobaltSerializable obj)
	{
		Atom data = Serialize(obj);
		return (ICobaltSerializable)Deserialize(obj.GetType(), data);
	}

	private static MethodInfo GetDeserializeMethod(Type cobaltSerializableType, Type elementType)
	{
		lock (_cachedDeserializeMethods)
		{
			MethodInfo value = null;
			if (_cachedDeserializeMethods.TryGetValue(cobaltSerializableType, out value))
			{
				return value;
			}
			Type type = cobaltSerializableType;
			while (value == null)
			{
				value = type.GetMethod("Deserialize", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(SerializationReader) }, null);
				type = type.BaseType;
				if (type == null)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "CobaltSerializable type '{0}' must define a static Deserialize method for element type '{1}'", new object[2] { cobaltSerializableType, elementType }));
				}
			}
			_cachedDeserializeMethods.Add(cobaltSerializableType, value);
			return value;
		}
	}
}
