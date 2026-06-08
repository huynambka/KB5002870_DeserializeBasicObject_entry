using System;

namespace Microsoft.Vroom.Helpers;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class JsonCachePropertyNameAttribute : Attribute
{
	public string PropertyName { get; set; }
}
