using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
public sealed class AutoRandomUsingConstructorAttribute : Attribute
{
}
