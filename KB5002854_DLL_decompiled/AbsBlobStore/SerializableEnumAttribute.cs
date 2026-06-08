using System;

namespace AbsBlobStore;

[AttributeUsage(AttributeTargets.Enum, AllowMultiple = false)]
public sealed class SerializableEnumAttribute : Attribute
{
}
