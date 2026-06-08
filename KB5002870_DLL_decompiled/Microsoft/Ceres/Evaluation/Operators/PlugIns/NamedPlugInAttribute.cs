using System;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public class NamedPlugInAttribute : Attribute
{
	public string Name { get; private set; }

	public string Namespace { get; set; }

	public string Description { get; set; }

	public string Example { get; set; }

	public NamedPlugInAttribute(string name)
	{
		Name = name;
		Namespace = string.Empty;
		Description = string.Empty;
		Example = string.Empty;
	}
}
