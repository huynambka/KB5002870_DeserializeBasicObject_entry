using System;
using System.Linq;
using Cobalt.Base.Collections;
using Cobalt.Serialization;

namespace Cobalt;

public static class TypeFactoryRegistry
{
	private static volatile CreateInstance[] _typeFactories;

	static TypeFactoryRegistry()
	{
		_typeFactories = new CreateInstance[0];
	}

	public static void Register(CreateInstance typeFactory)
	{
		lock (_typeFactories)
		{
			_typeFactories = _typeFactories.Concat(typeFactory.AsEnumerable()).ToArray();
		}
	}

	public static void Clear()
	{
		lock (_typeFactories)
		{
			_typeFactories = new CreateInstance[0];
		}
	}

	public static ICobaltSerializable CreateInstance(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader)
	{
		CreateInstance[] typeFactories = _typeFactories;
		CreateInstance[] array = typeFactories;
		foreach (CreateInstance createInstance in array)
		{
			ICobaltSerializable cobaltSerializable = createInstance(baseType, typeId, polyReader);
			if (cobaltSerializable != null)
			{
				return cobaltSerializable;
			}
		}
		throw new ErrorExceptionTag(21561491u, ErrorValue.InvalidSerialization, $"typeId not found: {typeId}");
	}
}
