using System;

namespace Cobalt.Serialization;

public interface IIdNamespace
{
	Type GetElementType(int id, bool throwIfNotFound);

	int GetElementId(Type elementType, bool throwIfNotFound);
}
