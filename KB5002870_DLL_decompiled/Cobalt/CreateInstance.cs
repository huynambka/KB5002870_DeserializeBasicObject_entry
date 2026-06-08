using System;
using Cobalt.Serialization;

namespace Cobalt;

public delegate ICobaltSerializable CreateInstance(Type baseType, uint typeId, PolymorphicTypeSerializationReader polyReader);
