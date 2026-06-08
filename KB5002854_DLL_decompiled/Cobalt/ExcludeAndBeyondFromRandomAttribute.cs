using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public sealed class ExcludeAndBeyondFromRandomAttribute : Attribute
{
}
