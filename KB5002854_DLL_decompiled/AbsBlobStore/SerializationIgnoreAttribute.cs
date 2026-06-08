using System;

namespace AbsBlobStore;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class SerializationIgnoreAttribute : Attribute
{
}
