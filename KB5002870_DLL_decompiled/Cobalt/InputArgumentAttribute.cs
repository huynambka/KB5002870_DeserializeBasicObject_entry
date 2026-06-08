using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class InputArgumentAttribute : Attribute
{
}
