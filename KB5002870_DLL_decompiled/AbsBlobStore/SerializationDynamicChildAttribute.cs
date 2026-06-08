using System;

namespace AbsBlobStore;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class SerializationDynamicChildAttribute : Attribute
{
	public string SelectorPropertyName { get; private set; }

	public SerializationDynamicChildAttribute(string selectorPropertyName)
	{
		SelectorPropertyName = selectorPropertyName;
	}
}
