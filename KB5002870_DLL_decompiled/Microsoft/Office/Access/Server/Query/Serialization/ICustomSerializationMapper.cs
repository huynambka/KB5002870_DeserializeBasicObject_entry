using System;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal interface ICustomSerializationMapper
{
	bool UniqueIdFromType(Type type, out short id);

	bool TypeFromUniqueId(short id, out Type type);
}
