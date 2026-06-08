using System;

namespace AbsBlobStore;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class SerializationElementAttribute : Attribute
{
	public string Name { get; private set; }

	public SerializationElementAttribute(string name)
	{
		Name = name;
	}
}
