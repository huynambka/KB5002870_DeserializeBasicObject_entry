using System;
using System.Collections.Generic;
using System.Reflection;

namespace Cobalt.Serialization;

public class BinarySerializer<T>
{
	private static IBinarySerializer<T> _cachedBinarySerializer;

	public static IBinarySerializer<T> Get()
	{
		if (_cachedBinarySerializer != null)
		{
			return _cachedBinarySerializer;
		}
		IBinarySerializer<T> binarySerializer = null;
		if (typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(KeyValuePair<, >))
		{
			Type[] genericArguments = typeof(T).GetGenericArguments();
			binarySerializer = (IBinarySerializer<T>)Activator.CreateInstance(typeof(KeyValuePairBinarySerializer<, >).MakeGenericType(genericArguments));
		}
		if (typeof(T) == typeof(ulong))
		{
			binarySerializer = (IBinarySerializer<T>)UInt64BinarySerializer.Singleton;
		}
		if (typeof(T) == typeof(uint))
		{
			binarySerializer = (IBinarySerializer<T>)UInt32BinarySerializer.Singleton;
		}
		if (typeof(T) == typeof(long))
		{
			binarySerializer = (IBinarySerializer<T>)Int64BinarySerializer.Singleton;
		}
		if (typeof(T) == typeof(int))
		{
			binarySerializer = (IBinarySerializer<T>)Int32BinarySerializer.Singleton;
		}
		if (typeof(T) == typeof(byte))
		{
			binarySerializer = (IBinarySerializer<T>)ByteBinarySerializer.Singleton;
		}
		if (typeof(T) == typeof(bool))
		{
			binarySerializer = (IBinarySerializer<T>)BoolBinarySerializer.Singleton;
		}
		if (typeof(T) == typeof(double))
		{
			binarySerializer = (IBinarySerializer<T>)DoubleBinarySerializer.Singleton;
		}
		if (typeof(T) == typeof(Guid))
		{
			binarySerializer = (IBinarySerializer<T>)GuidBinarySerializer.Singleton;
		}
		if (typeof(T) == typeof(string))
		{
			binarySerializer = (IBinarySerializer<T>)StringBinarySerializer.Singleton;
		}
		if (typeof(T) == typeof(byte[]))
		{
			binarySerializer = (IBinarySerializer<T>)ByteArrayBinarySerializer.Singleton;
		}
		if (typeof(T) == typeof(DateTime))
		{
			binarySerializer = (IBinarySerializer<T>)DateTimeBinarySerializer.Singleton;
		}
		if (typeof(T) == typeof(TimeSpan))
		{
			binarySerializer = (IBinarySerializer<T>)TimeSpanBinarySerializer.Singleton;
		}
		BinarySerializerForThisTypeAttribute customAttribute = typeof(T).GetCustomAttribute<BinarySerializerForThisTypeAttribute>();
		if (customAttribute != null)
		{
			binarySerializer = (IBinarySerializer<T>)Activator.CreateInstance(customAttribute.BinarySerializerType);
		}
		if (binarySerializer != null)
		{
			_cachedBinarySerializer = binarySerializer;
			return binarySerializer;
		}
		throw new MissingCodeException();
	}
}
