using System;

namespace AbsBlobStore;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public sealed class ExcludeAndBeyondFromRandomAttribute : Attribute
{
}
