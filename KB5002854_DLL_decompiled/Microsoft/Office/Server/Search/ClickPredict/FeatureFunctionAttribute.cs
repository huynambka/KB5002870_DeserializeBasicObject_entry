using System;

namespace Microsoft.Office.Server.Search.ClickPredict;

[AttributeUsage(AttributeTargets.Method)]
public sealed class FeatureFunctionAttribute : Attribute
{
	public string Name { get; private set; }

	public int Id { get; private set; }

	public FeatureFunctionAttribute()
		: this(-1, "")
	{
	}

	public FeatureFunctionAttribute(int id)
		: this(id, "")
	{
	}

	public FeatureFunctionAttribute(string name)
		: this(-1, name)
	{
	}

	public FeatureFunctionAttribute(int id, string name)
	{
		Name = name;
		Id = id;
	}
}
