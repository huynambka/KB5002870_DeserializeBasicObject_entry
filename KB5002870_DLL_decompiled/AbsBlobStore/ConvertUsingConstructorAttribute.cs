using System;

namespace AbsBlobStore;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class ConvertUsingConstructorAttribute : Attribute
{
}
