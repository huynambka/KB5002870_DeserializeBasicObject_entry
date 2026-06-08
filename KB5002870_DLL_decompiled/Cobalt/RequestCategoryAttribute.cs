using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
public sealed class RequestCategoryAttribute : Attribute
{
}
