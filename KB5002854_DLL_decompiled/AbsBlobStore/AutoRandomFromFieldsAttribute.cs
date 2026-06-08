using System;

namespace AbsBlobStore;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
public sealed class AutoRandomFromFieldsAttribute : Attribute
{
}
