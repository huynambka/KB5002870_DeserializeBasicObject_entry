using System;

namespace AbsBlobStore;

[AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false)]
public sealed class AutoRandomConstructorAttribute : Attribute
{
}
