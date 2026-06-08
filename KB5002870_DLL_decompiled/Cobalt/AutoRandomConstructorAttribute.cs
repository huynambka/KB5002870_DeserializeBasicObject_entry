using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false)]
public sealed class AutoRandomConstructorAttribute : Attribute
{
}
