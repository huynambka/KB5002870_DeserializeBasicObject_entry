using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class DataElementAttribute : Attribute
{
	public string Name { get; private set; }

	public DataElementAttribute(string name)
	{
		Name = name;
	}
}
